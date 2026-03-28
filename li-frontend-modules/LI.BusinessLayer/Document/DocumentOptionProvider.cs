using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document option provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDocumentOptionProvider" />
    public class DocumentOptionProvider : BusinessBase, IDocumentOptionProvider
    {
        #region Member variables

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The library catalog provider
        /// </summary>
        private readonly ILibraryCatalogProvider _libraryCatalogProvider;

        /// <summary>
        /// The document option unit of work
        /// </summary>
        private readonly IDocumentOptionUnitOfWork _documentOptionUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="libraryCatalogProvider">The library catalog provider.</param>
        /// <param name="documentOptionUnitOfWork">The document option unit of work.</param>
        public DocumentOptionProvider(string subSiteCode, IFallbackStatusProvider fallbackStatusProvider, ISourceInformationProvider sourceInformationProvider, IAccessCodeFilterProvider accessCodeFilterProvider, ISolrIndexSearcher solrIndexSearcher, ILibraryCatalogProvider libraryCatalogProvider, IDocumentOptionUnitOfWork documentOptionUnitOfWork)
        {
            _fallbackStatusProvider = fallbackStatusProvider;
            _sourceInformationProvider = sourceInformationProvider;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _solrIndexSearcher = solrIndexSearcher;
            _libraryCatalogProvider = libraryCatalogProvider;
            _documentOptionUnitOfWork = documentOptionUnitOfWork;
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
            _fallbackStatusProvider.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _solrIndexSearcher.SubSiteCode = subSiteCode;
            _libraryCatalogProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _libraryCatalogProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the document option.
        /// </summary>
        /// <param name="documentOptionRequest">The document option request.</param>
        /// <returns>Returns document option response</returns>
        public DocumentOptionResponse GetOption(DocumentOptionRequest documentOptionRequest)
        {
            DocumentOptionResponse objDocumentOptionResponse = null;
            if (documentOptionRequest != null && documentOptionRequest.DocumentOptionRequestMetadata.Any() && documentOptionRequest.UserId > 0)
            {
                objDocumentOptionResponse = new DocumentOptionResponse();
                _documentOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var documentMetadata = documentOptionRequest.DocumentOptionRequestMetadata.Where(s => s.IsDocument).ToList();
                if (documentMetadata.Any())
                {
                    SetDocumentOptions(documentOptionRequest.SearchType, documentMetadata, objDocumentOptionResponse.DocumentOptionResponseMetadata, documentOptionRequest.UserId);
                }
                var sourceMetadata = documentOptionRequest.DocumentOptionRequestMetadata.Where(s => s.IsSourcePreview).ToList();
                if (sourceMetadata.Any() && documentOptionRequest.CompanyId > 0)
                {
                    SetSourceOptions(documentOptionRequest, sourceMetadata, objDocumentOptionResponse.DocumentOptionResponseMetadata);
                }
                var ecliGroupMetadata = documentOptionRequest.DocumentOptionRequestMetadata.Where(s => s.IsEcliGroup).ToList();
                if (ecliGroupMetadata.Any())
                {
                    SetEcliGroupOptions(ecliGroupMetadata, objDocumentOptionResponse.DocumentOptionResponseMetadata);
                }
            }
            return objDocumentOptionResponse;
        }

        /// <summary>
        /// Sets the document options.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="documentOptionRequestMetadata">The document option request metadata.</param>
        /// <param name="documentOptionResponseMetadata">The document option response metadata.</param>
        /// <param name="userId">The user identifier.</param>
        private void SetDocumentOptions(string searchType, ICollection<DocumentOptionRequestMetadata> documentOptionRequestMetadata, ICollection<DocumentOptionResponseMetadata> documentOptionResponseMetadata, int userId)
        {
            if (documentOptionRequestMetadata.Any())
            {
                var lawBrowserSources = !documentOptionRequestMetadata.All(x => x.IsLibraryCatalog) ? _fallbackStatusProvider.GetLawBrowserSources() : new List<string>();
                var documentsAssociatedWithEntityIds = GetDocumentsAssociatedEntityIds(searchType, documentOptionRequestMetadata, userId);
                var documentsAddedInDossier = GetDocumentsAddedInDossier(userId, documentOptionRequestMetadata.Select(x => x.DocumentId).ToList());
                foreach (var document in documentOptionRequestMetadata)
                {
                    if (!string.IsNullOrWhiteSpace(document.DocumentId))
                    {
                        var documentOptionMetadata = new DocumentOptionResponseMetadata { DocumentId = document.DocumentId, IsDocument = true };
                        var url = DocumentUtility.GetDocumentUrl(document.DocumentId);
                        documentOptionMetadata.PermalinkUrl = url;
                        if (string.Equals(searchType, SearchType.LibraryCatalogs, StringComparison.OrdinalIgnoreCase) && documentsAssociatedWithEntityIds.ContainsKey(document.DocumentId))
                        {
                            documentOptionMetadata.LibraryCatalogId = documentsAssociatedWithEntityIds[document.DocumentId];
                            documentOptionMetadata.LibraryCatalogBookAvailability = _libraryCatalogProvider.LibraryCatalogBookAvailabilityStatus(documentsAssociatedWithEntityIds[document.DocumentId]);
                        }
                        else if (string.Equals(searchType, SearchType.InternalContents, StringComparison.OrdinalIgnoreCase) && documentsAssociatedWithEntityIds.ContainsKey(document.DocumentId))
                        {
                            documentOptionMetadata.InternalContentId = documentsAssociatedWithEntityIds[document.DocumentId];
                        }
                        else
                        {
                            if (!document.IsLibraryCatalog)
                            {
                                if (document.Sources.Any() && lawBrowserSources.Any() && document.Sources.Intersect(lawBrowserSources).Any())
                                {
                                    var queryStringGenerator = new QueryStringGenerator { OpenFrom = searchType, Fallback = false };
                                    documentOptionMetadata.WithoutFallbackUrl = url + queryStringGenerator.Generate();
                                }
                                documentOptionMetadata.WithoutHighlightingUrl = GetWithoutHighlightUrl(searchType, url);
                            }
                        }
                        documentOptionMetadata.RelatedDossierCount = documentsAddedInDossier?.Count(x => x == document.DocumentId) ?? 0;
                        documentOptionResponseMetadata.Add(documentOptionMetadata);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the source options.
        /// </summary>
        /// <param name="documentOptionRequest">The document option request.</param>
        /// <param name="documentOptionRequestMetadata">The document option request metadata.</param>
        /// <param name="documentOptionResponseMetadata">The document option response metadata.</param>
        private void SetSourceOptions(DocumentOptionRequest documentOptionRequest, ICollection<DocumentOptionRequestMetadata> documentOptionRequestMetadata, ICollection<DocumentOptionResponseMetadata> documentOptionResponseMetadata)
        {
            if (documentOptionRequestMetadata.Any())
            {
                var sources = new List<string>();
                foreach (var documentOptionMetadata in documentOptionRequestMetadata.Where(s => s.Sources.Any()))
                {
                    sources.AddRange(documentOptionMetadata.Sources);
                }
                if (sources.Any())
                {
                    var documentIds = new List<string>();
                    var sourceResults = SearchSources(documentOptionRequest, sources);
                    if (sourceResults?.Documents != null && sourceResults.Documents.Count > 0)
                    {
                        documentIds.AddRange(sourceResults.Documents.Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());
                        documentIds.AddRange(documentOptionRequestMetadata.Where(x => !string.IsNullOrEmpty(x.DocumentId)).Select(x => x.DocumentId).ToList());
                        var documentsAddedInDossier = GetDocumentsAddedInDossier(documentOptionRequest.UserId, documentIds);
                        foreach (var document in sourceResults.Documents)
                        {
                            var currentSource = document.GetValue<string[]>(SearchIndex.Source)[0];
                            var currentSourceId = document.GetValue<string>(SearchIndex.Id);
                            var documentOptionMetadata = new DocumentOptionResponseMetadata { Source = currentSource, SourceId = currentSourceId, IsSource = true };
                            _fallbackStatusProvider.Sources.Clear();
                            _fallbackStatusProvider.Sources.Add(currentSource);
                            _fallbackStatusProvider.Publisher = document.GetValue<string>(SearchIndex.Publisher);
                            _fallbackStatusProvider.IsKluwerEipEnabledForCompany = documentOptionRequest.CompanyId > 0 ? _documentOptionUnitOfWork.CompanyRepository.GetKluwerStatus(documentOptionRequest.CompanyId) : null;
                            var isFallbackOn = _fallbackStatusProvider.GetStatus();
                            var sourceType = document.GetValue<string>(SearchIndex.SourceType);
                            var isBook = SourceUtility.IsBook(sourceType);
                            documentOptionMetadata.ShowInOriginalSource = !isFallbackOn && isBook;
                            var documentId = document.GetValue<string>(SearchIndex.Id);
                            var sourceId = document.GetValue<int?>(SearchIndex.SourceId);
                            documentOptionMetadata.RelatedDossierCount = documentsAddedInDossier != null && documentsAddedInDossier.Count > 0 ? documentsAddedInDossier.Where(x => x == documentId).ToList().Count : 0;
                            if (!string.IsNullOrWhiteSpace(sourceType) && string.Equals(sourceType, SourceType.Digibieb, StringComparison.OrdinalIgnoreCase) && _documentOptionUnitOfWork.DocumentBookmarkRepository.GetBookmarkCount(documentOptionRequest.UserId, sourceId ?? 0) > 0)
                            {
                                documentOptionMetadata.HasBookmark = true;
                            }
                            documentOptionResponseMetadata.Add(documentOptionMetadata);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sets the ecli group options.
        /// </summary>
        /// <param name="ecliGroupMetadata">The ecli group metadata.</param>
        /// <param name="documentOptionResponseMetadata">The document option response metadata.</param>
        private static void SetEcliGroupOptions(ICollection<DocumentOptionRequestMetadata> ecliGroupMetadata, ICollection<DocumentOptionResponseMetadata> documentOptionResponseMetadata)
        {
            if (ecliGroupMetadata != null && ecliGroupMetadata.Count > 0)
            {
                var groups = ecliGroupMetadata.Where(x => !string.IsNullOrWhiteSpace(x.GroupValue)).Select(x => x).ToList();
                foreach (var group in groups)
                {
                    var documentOptionMetadata = new DocumentOptionResponseMetadata { GroupValue = group.GroupValue, IsEcliGroup = true };
                    if (!string.IsNullOrWhiteSpace(group.PrimaryDocumentId))
                    {
                        documentOptionMetadata.PermalinkUrl = DocumentUtility.GetDocumentUrl(group.PrimaryDocumentId);
                    }
                    else
                    {
                        var filter = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", SearchIndex.Search2Fc, NavigationUtility.EscapeFieldValueSeparator(group.GroupValue));
                        documentOptionMetadata.PermalinkUrl = string.Format(CultureInfo.InvariantCulture, "search?q=*&fq={0}", filter.ToUrlEncode());
                    }
                    documentOptionResponseMetadata.Add(documentOptionMetadata);
                }
            }
        }

        /// <summary>
        /// Searches the sources.
        /// </summary>
        /// <param name="documentOptionRequest">The document option request.</param>
        /// <param name="sources">The sources.</param>
        /// <returns>
        /// Returns solr result of sources.
        /// </returns>
        private SolrResult SearchSources(DocumentOptionRequest documentOptionRequest, ICollection<string> sources)
        {
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Start = 0;
            _solrIndexSearcher.Rows = sources.Count;
            var accessCodeFilter = documentOptionRequest.DossierId.HasValue ? _accessCodeFilterProvider.GetAllSubSiteFilterForDossierByUser(documentOptionRequest.UserId, documentOptionRequest.CompanyId, documentOptionRequest.DossierId.Value) : _accessCodeFilterProvider.GetFilterByUser(documentOptionRequest.UserId, documentOptionRequest.CompanyId);
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            _solrIndexSearcher.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, sources) { Operator = QueryOperator.Or });
            _solrIndexSearcher.Fields.AddRange(new[] { SearchIndex.Source, SearchIndex.SourceType, SearchIndex.Publisher, SearchIndex.Id, SearchIndex.SourceId });
            _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
            _solrIndexSearcher.Caller = SolrQueryCaller.SourcePreview;
            return _solrIndexSearcher.Execute();
        }

        /// <summary>
        /// Gets the documents associated catalog ids.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="documentOptionRequestMetadata">The document option request metadata.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns documents associated catalog identifier.
        /// </returns>
        private IDictionary<string, long> GetDocumentsAssociatedEntityIds(string searchType, ICollection<DocumentOptionRequestMetadata> documentOptionRequestMetadata, int userId)
        {
            var documentsAssociatedEntityIds = new Dictionary<string, long>();
            if (string.Equals(searchType, SearchType.LibraryCatalogs, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, SearchType.InternalContents, StringComparison.OrdinalIgnoreCase))
            {
                var companyId = _documentOptionUnitOfWork.AppUserRepository.GetCompanyId(userId) ?? 0;
                if (companyId > 0)
                {
                    var documentIds = documentOptionRequestMetadata.Select(x => x.DocumentId).ToList();
                    if (documentIds.Any())
                    {
                        if (string.Equals(searchType, SearchType.LibraryCatalogs, StringComparison.OrdinalIgnoreCase))
                        {
                            var libraryCatalogs = _libraryCatalogProvider.GetDocumentAssociatedCatalogIds(documentIds, companyId);
                            if (libraryCatalogs != null && libraryCatalogs.Count > 0)
                            {
                                documentsAssociatedEntityIds.AddRange(libraryCatalogs);
                            }
                        }
                        else if (string.Equals(searchType, SearchType.InternalContents, StringComparison.OrdinalIgnoreCase))
                        {
                            var internalContents = _documentOptionUnitOfWork.InternalContentRepository.GetInternalContentIds(documentIds, companyId);
                            if (internalContents != null && internalContents.Count > 0)
                            {
                                documentsAssociatedEntityIds.AddRange(internalContents);
                            }
                        }
                    }
                }
            }
            return documentsAssociatedEntityIds;
        }

        /// <summary>
        /// Gets the without highlight URL.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="documentUrl">The document URL.</param>
        /// <returns>
        /// Returns without highlight url.
        /// </returns>
        private static string GetWithoutHighlightUrl(string searchType, string documentUrl)
        {
            var highlightingQueryStringGenerator = new QueryStringGenerator { OpenFrom = searchType, Highlight = false };
            return string.Concat(documentUrl, highlightingQueryStringGenerator.Generate());
        }

        /// <summary>
        /// Gets the documents added in dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Return document added dossier</returns>
        private ICollection<string> GetDocumentsAddedInDossier(int userId, ICollection<string> documentIds)
        {
            List<string> relatedDossiers = null;
            var dossierCountInformation = _documentOptionUnitOfWork.DossierRepository.GetDocumentsAddedInDossier(userId, documentIds);
            if (dossierCountInformation.HasData())
            {
                relatedDossiers = (from DataRow dossier in dossierCountInformation.Tables[0].Rows select dossier["DocumentID"].ToString()).ToList();
            }
            return relatedDossiers;
        }

        #endregion
    }
}