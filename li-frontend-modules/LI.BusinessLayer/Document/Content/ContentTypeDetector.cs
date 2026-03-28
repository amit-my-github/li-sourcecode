using LI.BusinessLayer.Configuration;
using LI.Core.Caching.MemoryCache;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Model.BusinessModel.Documents.Content;
using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;

namespace LI.BusinessLayer.Document.Content
{
    /// <summary>
    /// Content type detector class.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class ContentTypeDetector : BusinessBase, IContentTypeDetector
    {
        #region Member variables

        /// <summary>
        /// The cache locker
        /// </summary>
        private static readonly ReaderWriterLockSlim CacheLocker = new ReaderWriterLockSlim();

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentTypeDetector"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public ContentTypeDetector(string subSiteCode, IFileWrapper fileWrapper)
        {
            _fileWrapper = fileWrapper;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the type of the content.
        /// </summary>
        /// <param name="documentContentTypeRequest">The document content type request.</param>
        /// <returns>Return content type details</returns>
        public DocumentContentTypeResponse GetContentType(DocumentContentTypeRequest documentContentTypeRequest)
        {
            var contentTypeResponse = new DocumentContentTypeResponse();
            const string pdfDocumentUrLCacheKey = "PDFDocumentURLsCache";
            if (!string.IsNullOrWhiteSpace(documentContentTypeRequest.Url))
            {
                //Check for pdf special url list
                //e.g 1. http://resolver.kb.nl/resolve?urn=sgd:mpeg21:19861987:0006458&role=pdf
                //2. http://eur-lex.europa.eu/LexUriServ/LexUriServ.do?uri=OJ:L:2004:157:0045:0086:NL:PDF
                var specialPdfData = MemoryCacheClient.GetItem<DataSet>(pdfDocumentUrLCacheKey);
                if (specialPdfData == null)
                {
                    CacheLocker.EnterUpgradeableReadLock();
                    try
                    {
                        CacheLocker.EnterWriteLock();
                        try
                        {
                            specialPdfData = MemoryCacheClient.GetItem<DataSet>(pdfDocumentUrLCacheKey);
                            if (specialPdfData == null)
                            {
                                var pdfDocListFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\PDFDocumentURLs.xml";
                                if (_fileWrapper.Exists(pdfDocListFilePath))
                                {
                                    var dsList = new DataSet { Locale = CultureInfo.InvariantCulture };
                                    dsList.ReadXml(pdfDocListFilePath);
                                    MemoryCacheClient.Put(pdfDocumentUrLCacheKey, dsList);
                                    specialPdfData = dsList;
                                }
                            }
                        }
                        finally
                        {
                            CacheLocker.ExitWriteLock();
                        }
                    }
                    finally
                    {
                        CacheLocker.ExitUpgradeableReadLock();
                    }
                }
                contentTypeResponse.ContentType = GetPdfContentType(specialPdfData, documentContentTypeRequest.Url);
                if (documentContentTypeRequest.GetContentTypeFromHttpRequest && string.IsNullOrWhiteSpace(contentTypeResponse.ContentType) && !string.IsNullOrWhiteSpace(documentContentTypeRequest.Url))
                {
                    HttpWebResponse response = null;
                    try
                    {
                        var request = (HttpWebRequest)WebRequest.Create(new Uri(documentContentTypeRequest.Url));
                        request.CookieContainer = new CookieContainer();
                        AddUserAgent(ref request, documentContentTypeRequest.Url, documentContentTypeRequest.UserAgent);
                        request.Timeout = ConfigurationParameter.DocumentDownloadRequestTimeout;
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                        ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidationCb;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections
                        response = (HttpWebResponse)request.GetResponse();
                        contentTypeResponse.ContentType = response.ContentType;
                        contentTypeResponse.DocumentSize = response.ContentLength;
                    }
                    finally
                    {
                        response?.Close();
                    }
                }
            }
            return contentTypeResponse;
        }

        /// <summary>
        /// Adds the user agent.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentUrl">The document URL.</param>
        /// <param name="userAgent">The user agent.</param>
        [SuppressMessage("Microsoft.Design", "CA1045:DoNotPassTypesByReference", MessageId = "0#")]
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        public static void AddUserAgent(ref HttpWebRequest request, string documentUrl, string userAgent)
        {
            if (request != null && !string.IsNullOrWhiteSpace(documentUrl) && !string.IsNullOrWhiteSpace(userAgent))
            {
                var urlRegex = new Regex(@"(^http(s)?://europa\.eu/|^http(s)?://curia\.europa\.eu/|^http(s)?://www\.afm\.nl/|^http(s)?://eur-lex\.europa\.eu/)", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                if (urlRegex.IsMatch(documentUrl))
                {
                    request.UserAgent = userAgent;
                }
            }
        }

        /// <summary>
        /// Gets the type of the PDF content.
        /// </summary>
        /// <param name="specialPdfData">The special PDF data.</param>
        /// <param name="url">The URL.</param>
        /// <returns>Return pdf content type</returns>
        private static string GetPdfContentType(DataSet specialPdfData, string url)
        {
            var contentType = string.Empty;
            if (specialPdfData != null && specialPdfData.Tables.Count > 0 && specialPdfData.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in specialPdfData.Tables[0].Rows)
                {
                    var flagStart = 0;
                    var flagContain = 0;
                    if (dr.Field<string>("StartsWith") != null && !string.IsNullOrWhiteSpace(dr.Field<string>("StartsWith").Trim()))
                    {
                        flagStart = url.Trim().StartsWith(dr.Field<string>("StartsWith").Trim(), StringComparison.OrdinalIgnoreCase) ? 1 : 2;
                    }
                    var flagEnd = 0;
                    if (dr.Field<string>("EndsWith") != null && !string.IsNullOrWhiteSpace(dr.Field<string>("EndsWith").Trim()))
                    {
                        flagEnd = url.Trim().EndsWith(dr.Field<string>("EndsWith").Trim(), StringComparison.OrdinalIgnoreCase) ? 1 : 2;
                    }
                    if (dr.Field<string>("Contains") != null && !string.IsNullOrWhiteSpace(dr.Field<string>("Contains").Trim()))
                    {
                        flagContain = url.Trim().ToLower(CultureInfo.CurrentCulture).Contains(dr.Field<string>("Contains").Trim().ToLower(CultureInfo.CurrentCulture)) ? 1 : 2;
                    }
                    if (!((flagStart == 0 && flagEnd == 0 && flagContain == 0) || flagStart == 2 || flagEnd == 2 || flagContain == 2))
                    {
                        contentType = ContentType.Pdf;
                        break;
                    }
                }
            }
            return contentType;
        }

        /// <summary>
        /// Remotes the certificate validation cb.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="certificate">The certificate.</param>
        /// <param name="chain">The chain.</param>
        /// <param name="sslPolicyErrors">The SSL policy errors.</param>
        /// <returns>Return true if validate certificate otherwise return false</returns>
        private bool RemoteCertificateValidationCb(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        #endregion
    }
}