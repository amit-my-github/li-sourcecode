using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document.Content;
using LI.Core.Common.Constants.Document;
using LI.Core.IO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// External content provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IExternalContentProvider" />
    [ExcludeFromCodeCoverage]
    public class ExternalContentProvider : BusinessBase, IExternalContentProvider
    {
        #region Member variables
        
        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        /// <summary>
        /// The encoding list
        /// </summary>
        private static Dictionary<string, string> _encodingList;

        /// <summary>
        /// The locker
        /// </summary>
        private static readonly ReaderWriterLockSlim Locker = new ReaderWriterLockSlim();

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalContentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        public ExternalContentProvider(string subSiteCode, IFileWrapper fileWrapper)
        {
            _fileWrapper = fileWrapper;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content encoding.
        /// </summary>
        /// <value>
        /// The content encoding.
        /// </value>
        public string ContentEncoding { get; set; }

        /// <summary>
        /// Gets or sets the absolute URL.
        /// </summary>
        /// <value>
        /// The absolute URL.
        /// </value>
        public string AbsoluteUrl { get; set; }

        /// <summary>
        /// Gets or sets the custom exception.
        /// </summary>
        /// <value>
        /// The custom exception.
        /// </value>
        public string CustomException { get; set; }

        /// <summary>
        /// Gets or sets the length of the content.
        /// </summary>
        /// <value>
        /// The length of the content.
        /// </value>
        public long ContentLength { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public string GetContent(string url)
        {
            ContentEncoding = string.Empty;
            AbsoluteUrl = string.Empty;
            CustomException = string.Empty;
            ContentLength = 0;
            var request = (HttpWebRequest)WebRequest.Create(new Uri(url));
            HttpWebResponse response = null;
            StreamReader streamReader = null;
            try
            {
                var data = string.Empty;
                ContentTypeDetector.AddUserAgent(ref request, url, DocumentOpenConfiguration.HttpRequestUserAgent);
                request.Timeout = ConfigurationParameter.DocumentDownloadRequestTimeout;
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, ssl) => true;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections

                response = (HttpWebResponse)request.GetResponse();
                ContentLength = response.ContentLength;
                CustomException = DocumentContentProvider.CheckMaxLength(response.ContentLength);
                if (!string.IsNullOrWhiteSpace(CustomException))
                {
                    return string.Empty;
                }
                AbsoluteUrl = response.ResponseUri.OriginalString;
                var responseStream = response.GetResponseStream();
                if (responseStream != null)
                {
                    var charEncoding = response.CharacterSet;
                    if (!string.IsNullOrWhiteSpace(charEncoding))
                    {
                        charEncoding = charEncoding.Trim().ToLower(CultureInfo.InvariantCulture);
                        charEncoding = charEncoding.Replace("\"", "");
                    }
                    switch (charEncoding ?? "")
                    {
                        case "iso-8859-1":
                            {
                                streamReader = new StreamReader(responseStream, Encoding.GetEncoding("ISO-8859-1"));
                                ContentEncoding = "ISO-8859-1";
                                break;
                            }
                        case "windows-1256":
                            {
                                streamReader = new StreamReader(responseStream, Encoding.GetEncoding("windows-1256"));
                                ContentEncoding = "windows-1256";
                                break;
                            }
                        case "utf-8":
                            {
                                streamReader = new StreamReader(responseStream, Encoding.GetEncoding("utf-8"));
                                ContentEncoding = "utf-8";
                                break;
                            }

                        default:
                            {
                                streamReader = new StreamReader(responseStream);
                                break;
                            }
                    }
                    if (!string.IsNullOrWhiteSpace(url))
                    {
                        var encodings = GetEncodings();
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                        foreach (var key in encodings.Keys)
                        {
                            if (url.Trim().StartsWith(key, StringComparison.OrdinalIgnoreCase))
                            {
                                var resultEncoding = Encoding.GetEncoding(encodings[key]);
                                streamReader = new StreamReader(responseStream, resultEncoding, true);
                                ContentEncoding = encodings[key];
                            }
                        }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
                    }
                    data = streamReader.ReadToEnd();
                    if (ContentLength == -1)
                    {
                        ContentLength = Encoding.GetEncoding(ContentEncoding).GetByteCount(data);
                        CustomException = DocumentContentProvider.CheckMaxLength(ContentLength);
                        if (!string.IsNullOrWhiteSpace(CustomException))
                        {
                            return string.Empty;
                        }
                    }
                }
                return data;
            }
            catch (Exception ex)
            {
                if (!ex.Data.Contains("FailedURL"))
                {
                    ex.Data.Add("FailedURL", url);
                }
                throw;
            }
            finally
            {
                streamReader?.Close();
                response?.Close();
            }
        }

        /// <summary>
        /// Gets the encodings.
        /// </summary>
        /// <returns>
        /// Returns encodings
        /// </returns>
        private Dictionary<string, string> GetEncodings()
        {
            Locker.EnterUpgradeableReadLock();
            try
            {
                if (_encodingList == null)
                {
                    Locker.EnterWriteLock();
                    try
                    {
#pragma warning disable S2696 // Instance members should not write to "static" fields
                        _encodingList = GetEncodingWebsiteWise();
#pragma warning restore S2696 // Instance members should not write to "static" fields
                    }
                    finally
                    {
                        Locker.ExitWriteLock();
                    }
                }
                return _encodingList;
            }
            finally
            {
                Locker.ExitUpgradeableReadLock();
            }
        }

        /// <summary>
        /// Gets the encoding website wise.
        /// </summary>
        /// <returns>
        /// Returns encoding website wise
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        private Dictionary<string, string> GetEncodingWebsiteWise()
        {
            var encodings = new Dictionary<string, string>();
            var encodingListFile = AppDomain.CurrentDomain.BaseDirectory + @"Config\Encoding.xml";
            if (_fileWrapper.Exists(encodingListFile))
            {
                using (var dsEncodingList = new DataSet { Locale = CultureInfo.InvariantCulture })
                {
                    dsEncodingList.ReadXml(encodingListFile);
                    if (dsEncodingList.Tables.Count > 0 && dsEncodingList.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in dsEncodingList.Tables[0].Rows)
                        {
                            var urlStartWith = dr.Field<string>("URLStartsWith");
                            var encodingType = dr.Field<string>("EncodingType");
                            if (!string.IsNullOrWhiteSpace(urlStartWith) && !string.IsNullOrWhiteSpace(encodingType) && !encodings.ContainsKey(urlStartWith.Trim().ToLower(CultureInfo.InvariantCulture)))
                            {
                                encodings.Add(urlStartWith.Trim().ToLower(CultureInfo.InvariantCulture), encodingType.Trim());
                            }
                        }
                    }
                }
            }
            return encodings;
        }

        #endregion
    }
}
