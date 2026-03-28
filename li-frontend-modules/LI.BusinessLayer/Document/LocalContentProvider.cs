using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Content;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Local content provider class.
    /// </summary>
    public class LocalContentProvider : BusinessBase, ILocalContentProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalContentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public LocalContentProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the thumbnail image.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Document content
        /// </returns>
        [ExcludeFromCodeCoverage]
        public DocumentContent GetThumbnailImage(string documentId, string isbn)
        {
#pragma warning disable S3358 // Ternary operators should not be nested
            return !string.IsNullOrWhiteSpace(documentId) || !string.IsNullOrWhiteSpace(isbn)
                ? !string.IsNullOrWhiteSpace(documentId) ? GetDocumentContentByDocumentId(documentId) : GetDocumentContentByIsbn(isbn)
                : null;
#pragma warning restore S3358 // Ternary operators should not be nested
        }

        /// <summary>
        /// Gets the document content through isbn.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns book image
        /// </returns>
        [ExcludeFromCodeCoverage]
        public DocumentContent GetDocumentContentByIsbn(string isbn)
        {
            DocumentContent documentContent = null;
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                var imageDocumentId = GetImageDocumentId(isbn);
                if (!string.IsNullOrWhiteSpace(imageDocumentId))
                {
                    var contentRequest = new ContentRequest
                    {
                        DocumentId = imageDocumentId
                    };
                    documentContent = GetContent(contentRequest);
                }
            }
            return documentContent;
        }

        /// <summary>
        /// Gets the document content through document identifier.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns book image
        /// </returns>
        [ExcludeFromCodeCoverage]
        public DocumentContent GetDocumentContentByDocumentId(string documentId)
        {
            DocumentContent documentContent = null;
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                var documentVisibility = GetDocumentVisibility(documentId);
                if (!string.IsNullOrWhiteSpace(documentVisibility) && string.Equals(DocumentVisibility.Image, documentVisibility, StringComparison.OrdinalIgnoreCase))
                {
                    var contentRequest = new ContentRequest
                    {
                        DocumentId = documentId
                    };
                    documentContent = GetContent(contentRequest);
                }
            }
            return documentContent;
        }

        /// <summary>
        /// Gets the query string.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="documentUrl">The document url.</param>
        /// <param name="fragment">if set to <c>true</c> then fragment.</param>
        /// <param name="highlighting">if set to <c>true</c> highlighting.</param>
        /// <returns>
        /// Returns the query string
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        private static string GetQueryString(string documentId, string documentUrl, bool fragment, bool highlighting)
        {
            var queryString = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                queryString.Append(string.Format(CultureInfo.InvariantCulture, "?documentId={0}", documentId.ToUrlEncode()));
                if (fragment)
                {
                    queryString.Append("&fragment=true");
                }
                if (highlighting)
                {
                    queryString.Append("&highlighting=true");
                }
            }
            else
            {
                if (DocumentUtility.IsProtectedContentUrl(documentUrl))
                {
                    var docUrl = new Uri(documentUrl);
                    queryString.Append(docUrl.Query.Trim());
                }
                else
                {
                    queryString.Append(string.Format(CultureInfo.InvariantCulture, "?url={0}", documentUrl.ToUrlEncode()));
                    if (fragment)
                    {
                        queryString.Append("&fragment=true");
                    }
                }
            }
            return queryString.ToString();
        }

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="contentRequest">The content request.</param>
        /// <returns>
        /// Returns document content
        /// </returns>
        /// <exception cref="WebException">Throws WebException if any exception occurs while getting data</exception>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
        [ExcludeFromCodeCoverage]
        public DocumentContent GetContent(ContentRequest contentRequest)
        {
            if (contentRequest == null || (string.IsNullOrWhiteSpace(contentRequest.DocumentId) && string.IsNullOrWhiteSpace(contentRequest.DocumentUrl))) return null;
            var queryString = GetQueryString(contentRequest.DocumentId, contentRequest.DocumentUrl, contentRequest.IsFragment, contentRequest.ParallelPrecedentHighlighting);
            var localPresentationServiceUrl = string.Format(CultureInfo.InvariantCulture, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LocalPresentationServiceUrl, SubSiteCode), queryString);
            var request = (HttpWebRequest)WebRequest.Create(new Uri(localPresentationServiceUrl));
            request.Timeout = ConfigurationParameter.DocumentDownloadRequestTimeout;
            HttpWebResponse response = null;
            try
            {
                response = (HttpWebResponse)request.GetResponse();
                var documentContent = new DocumentContent
                {
                    ContentType = GetContentType(response.ContentType),
                    CharSet = !string.IsNullOrWhiteSpace(response.CharacterSet) ? response.CharacterSet.Replace("\"", "") : response.CharacterSet
                };
                var responseStream = response.GetResponseStream();
                if (responseStream != null)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        responseStream.CopyTo(memoryStream);
                        documentContent.Content = memoryStream.ToArray();
                    }
                }
                return documentContent;
            }
            catch (WebException ex)
            {
                var remoteApplicationUrl = Environment.NewLine + ErrorLogDetails.RemoteApplicationUrl + localPresentationServiceUrl + Environment.NewLine;
                throw new WebException(ex.Message + remoteApplicationUrl, ex);
            }
            finally
            {
                response?.Close();
            }
        }

        /// <summary>
        /// Gets the image document identifier.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>Returns cover image document id</returns>
        [ExcludeFromCodeCoverage]
        private string GetImageDocumentId(string isbn)
        {
            var documentId = string.Empty;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queries = new List<ISolrQuery>
            {
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Image),
                new SolrFieldQuery(SearchIndex.IsbnIssn, isbn)
            };
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Id },
                FilterQueries = queries
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.NumberFound > 0)
            {
                documentId = result.Documents[0].GetValue<string>(SearchIndex.Id);
            }
            return documentId;
        }

        /// <summary>
        /// Gets the document visibility.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns the document visibility.
        /// </returns>
        private string GetDocumentVisibility(string documentId)
        {
            var documentVisibility = string.Empty;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.DocumentVisibility },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.Id, documentId)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.Documents.HasItem())
            {
                var visibility = result.Documents.FirstOrDefault().GetValue<string[]>(SearchIndex.DocumentVisibility)[0];
                if (!string.IsNullOrWhiteSpace(visibility))
                {
                    documentVisibility = visibility;
                }
            }
            return documentVisibility;
        }

        /// <summary>
        /// Gets the type of the content.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <returns>Return content type</returns>
        private static string GetContentType(string contentType)
        {
            if (!string.IsNullOrWhiteSpace(contentType))
            {
                var result = contentType.Split(';');
                contentType = result.Length > 0 ? result[0] : string.Empty;
            }
            return contentType;
        }

        #endregion
    }
}
