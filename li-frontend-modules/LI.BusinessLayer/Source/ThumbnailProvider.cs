using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Source;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Source list thumbnail provider class
    /// </summary>
    public class ThumbnailProvider : BusinessBase, IThumbnailProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The local content provider
        /// </summary>
        private readonly ILocalContentProvider _localContentProvider;

        /// <summary>
        /// The library catalog provider
        /// </summary>
        private readonly ILibraryCatalogProvider _libraryCatalogProvider;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ThumbnailProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="localContentProvider">The local content provider.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="libraryCatalogProvider">The library catalog provider.</param>
        public ThumbnailProvider(string subSiteCode, ISolrSearcher solrSearcher, ILocalContentProvider localContentProvider, IFileWrapper fileWrapper, ILibraryCatalogProvider libraryCatalogProvider)
        {
            _solrSearcher = solrSearcher;
            _localContentProvider = localContentProvider;
            _fileWrapper = fileWrapper;
            _libraryCatalogProvider = libraryCatalogProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _libraryCatalogProvider.SubSiteCode = subSiteCode;
            _localContentProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryCatalogProvider.UiCultureCode = uiCultureCode;
            _localContentProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the source thumbnail image.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns source thumbnail images
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public DocumentContent GetSourceThumbnail(SourceThumbnailRequest request)
        {
            DocumentContent documentContent = null;
            if (request != null)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(request.DocumentId) && !string.IsNullOrWhiteSpace(request.DocumentType) && string.Equals(request.DocumentType, ResultDocumentType.Catalog, StringComparison.OrdinalIgnoreCase))
                    {
                        documentContent = GetDocumentContentForCatalog(request.DocumentId, request.CompanyId);
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(request.Isbn))
                        {
                            documentContent = _localContentProvider.GetDocumentContentByIsbn(request.Isbn);
                        }
                        else if (!string.IsNullOrWhiteSpace(request.DocumentId))
                        {
                            documentContent = _localContentProvider.GetDocumentContentByDocumentId(request.DocumentId);
                        }
                        if (documentContent == null || documentContent.Content.Length == 0)
                        {
                            documentContent = GetPublisherThumbnail(request.DocumentId, request.Isbn, string.Empty);
                        }
                    }
                }
                catch (Exception)
                {
                    documentContent = GetPublisherThumbnail(request.DocumentId, request.Isbn, string.Empty);
                }
            }
            return documentContent;
        }

        /// <summary>
        /// Gets the publisher image.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <returns></returns>
        private DocumentContent GetPublisherThumbnail(string documentId, string isbn, string publisherName)
        {
            DocumentContent documentContent = null;
            if (string.IsNullOrWhiteSpace(publisherName))
            {
                publisherName = GetPublisherName(documentId, isbn);
            }
            if (!string.IsNullOrWhiteSpace(publisherName))
            {
                documentContent = GetPublisherImage(publisherName);
            }
            return documentContent;
        }

        /// <summary>
        /// Gets the name of the publisher.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="isbn">The isbn.</param>
        /// <returns>Returns publisher names</returns>
        private string GetPublisherName(string documentId, string isbn)
        {
            var publisher = string.Empty;
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queries = new List<ISolrQuery>
            {
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
            };
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                queries.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, isbn));
            }
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                queries.Add(new SolrFieldQuery(SearchIndex.Id, documentId));
            }
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Publisher },
                FilterQueries = queries
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.NumberFound > 0 && result.Documents != null && result.Documents.Count > 0)
            {
                publisher = result.Documents[0].GetValue<string>(SearchIndex.Publisher);
            }
            return publisher;
        }

        /// <summary>
        /// Gets the publisher image.
        /// </summary>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <returns>Return publisher thumbnail image </returns>
        private DocumentContent GetPublisherImage(string publisherName)
        {
            var content = new DocumentContent();
            var filepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", @"Images\Publisher\", publisherName.Trim(), ".png"));
            if (_fileWrapper.Exists(filepath))
            {
                content.Content = _fileWrapper.ReadAllBytes(filepath);
                content.ContentType = ContentType.Png;
            }
            else
            {
                filepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Images\Publisher\No_image_available.gif");
                content.Content = _fileWrapper.ReadAllBytes(filepath);
                content.ContentType = ContentType.Gif;
            }
            return content;
        }

        /// <summary>
        /// Gets the document content for catalog.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Document content
        /// </returns>
        private DocumentContent GetDocumentContentForCatalog(string documentId, int? companyId)
        {
            DocumentContent documentContent = null;
            var catalog = _libraryCatalogProvider.GetLibraryCatalogCoverDetail(documentId, companyId);
            if (catalog != null)
            {
                documentContent = GetPublisherThumbnail(string.Empty, string.Empty, catalog.Publisher);
                if (documentContent != null)
                {
                    documentContent.FileName = catalog.CoverImageFile;
                }
            }
            return documentContent;
        }

        #endregion
    }
}
