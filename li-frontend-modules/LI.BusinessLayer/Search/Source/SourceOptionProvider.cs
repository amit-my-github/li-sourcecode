using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Source;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source option provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISourceOptionProvider" />
    public class SourceOptionProvider : BusinessBase, ISourceOptionProvider
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The fallback status provider
        /// </summary>
        private readonly IFallbackStatusProvider _fallbackStatusProvider;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The source option unit of work
        /// </summary>
        private readonly ISourceOptionUnitOfWork _sourceOptionUnitOfWork;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceOptionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="fallbackStatusProvider">The fallback status provider.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="sourceOptionUnitOfWork">The source option unit of work.</param>
        public SourceOptionProvider(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, IFallbackStatusProvider fallbackStatusProvider, ISubSiteInformation subSiteInformation, ISourceOptionUnitOfWork sourceOptionUnitOfWork)
        {
            _solrIndexSearcher = solrIndexSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _fallbackStatusProvider = fallbackStatusProvider;
            _subSiteInformation = subSiteInformation;
            _sourceOptionUnitOfWork = sourceOptionUnitOfWork;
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
            _solrIndexSearcher.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _fallbackStatusProvider.UiCultureCode = uiCultureCode;
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the source option.
        /// </summary>
        /// <param name="sourceRequest">The source request.</param>
        /// <returns>Returns list of Source option</returns>
        public SourceOptionResponse GetSourceOption(SourceOptionRequest sourceRequest)
        {
            SourceOptionResponse response = null;
            if (sourceRequest != null && sourceRequest.SourceOptionRequestMetadata.Count > 0)
            {
                var displayCodes = sourceRequest.SourceOptionRequestMetadata.Where(x => !string.IsNullOrWhiteSpace(x.DisplayCode)).Select(x => x.DisplayCode).ToList();
                var result = GetSourceFromSolr(sourceRequest, displayCodes);
                response = new SourceOptionResponse();
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    var homePageSources = _sourceOptionUnitOfWork.HomepageBronnenRepository.GetHomepageBronnen(sourceRequest.UserId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID, ConfigurationParameter.MaxPinnedSourcesOnHomepage);
                    var documents = result.Documents.Where(x => displayCodes.Contains(x.GetValue<string[]>(SearchIndex.Source)[0].ToString())).ToList();
                    var documentsAddedInDossier = GetDocumentsAddedInDossier(sourceRequest.UserId, documents.Select(x => x.GetValue<string>(SearchIndex.Id)).ToList());
                    foreach (var document in documents)
                    {
                        response.SourceOptionResponseMetadata.Add(ParseResult(document, sourceRequest.UserId, sourceRequest.CompanyId, homePageSources.ToList(), documentsAddedInDossier));
                    }
                }
                SetCatalogOptions(sourceRequest, response);
            }
            return response;
        }

        /// <summary>
        /// Sets the catalog options.
        /// </summary>
        /// <param name="sourceRequest">The source request.</param>
        /// <param name="response">The response.</param>
        private void SetCatalogOptions(SourceOptionRequest sourceRequest, SourceOptionResponse response)
        {
            var catalogItems = sourceRequest.SourceOptionRequestMetadata.Where(x => !string.IsNullOrWhiteSpace(x.DocumentId) && string.IsNullOrWhiteSpace(x.DisplayCode)).ToList();
            var homepageCatalogs = _sourceOptionUnitOfWork.HomepageLibraryCatalogRepository.GetHomepageCatalogs(sourceRequest.UserId);
            if (catalogItems.Count > 0)
            {
                var documentsAddedInDossier = GetDocumentsAddedInDossier(sourceRequest.UserId, catalogItems.Where(x => !string.IsNullOrWhiteSpace(x.DocumentId)).Select(x => x.DocumentId).ToList());
                foreach (var documentId in catalogItems.Select(x=>x.DocumentId))
                {
                    var catalogResponse = new SourceOptionResponseMetadata
                    {
                        DocumentId = documentId,
                        IsSourceInBookshelf = documentsAddedInDossier.Contains(documentId),
                        IsCatalogOnHomepage = homepageCatalogs.Any(item => item.DocumentId == documentId && item.IsPinned)
                    };
                    response.SourceOptionResponseMetadata.Add(catalogResponse);
                }
            }
        }

        /// <summary>
        /// Gets the source from solr.
        /// </summary>
        /// <param name="sourceRequest">The source request.</param>
        /// <param name="displayCodes">The display codes.</param>
        /// <returns>Returns solr result</returns>
        private SolrResult GetSourceFromSolr(SourceOptionRequest sourceRequest, IReadOnlyCollection<string> displayCodes)
        {
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Start = 0;
            _solrIndexSearcher.Rows = Math.Min(50, sourceRequest.SourceOptionRequestMetadata.Count);
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(sourceRequest.UserId, sourceRequest.CompanyId);
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
            }

            _solrIndexSearcher.Fields.AddRange(new[] { SearchIndex.Id, SearchIndex.Source, LanguageField.GetTitleTextField(UiCultureCode), SearchIndex.SourceType, SearchIndex.SourceId, SearchIndex.Publisher, SearchIndex.Url });
            _solrIndexSearcher.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Id, sourceRequest.SourceOptionRequestMetadata.Select(x => x.DocumentId).ToList()) && new SolrMultipleValueFieldQuery(SearchIndex.Source, displayCodes));
            _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
            _solrIndexSearcher.Caller = SolrQueryCaller.SourcePreview;
            return _solrIndexSearcher.Execute();
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homePageSources">The home page sources.</param>
        /// <param name="documentsAddedInDossier">The documents added in dossier.</param>
        /// <returns>
        /// Returns source option metadata
        /// </returns>
        private SourceOptionResponseMetadata ParseResult(SolrDocument document, int userId, int companyId, IReadOnlyCollection<HomepageBronnenDTO> homePageSources, ICollection<string> documentsAddedInDossier)
        {
            var sourceId = document.GetValue<int?>(SearchIndex.SourceId);
            var displayCode = document.GetValue<string[]>(SearchIndex.Source)[0];
            var response = new SourceOptionResponseMetadata
            {
                DocumentId = document.GetValue<string>(SearchIndex.Id),
                SourceId = sourceId ?? 0,
                DisplayCode = displayCode
            };
            var sourceType = document.GetValue<string>(SearchIndex.SourceType);
            if (homePageSources != null)
            {
                response.IsSourceOnHomepage = homePageSources.Any(item => item.TitleId == response.SourceId && item.IsPinned);
            }
            response.IsSourceInBookshelf = documentsAddedInDossier != null && documentsAddedInDossier.Contains(response.DocumentId);
            var url = document.GetValue<string>(SearchIndex.Url);
            bool? showAllResultsLink = SourceUtility.IsSearchableSource(url) || SourceUtility.IsDigibiebSource(url);
            response.ShowAlertLink = showAllResultsLink.Value;
            SetFallbackStatus(displayCode, response, document, companyId);
            if (!string.IsNullOrWhiteSpace(sourceType) && string.Equals(sourceType, SourceType.Digibieb, StringComparison.OrdinalIgnoreCase) && _sourceOptionUnitOfWork.DocumentBookmarkRepository.GetBookmarkCount(userId, response.SourceId) > 0)
            {
                response.HasBookmark = true;
            }
            return response;
        }

        /// <summary>
        /// Sets the fallback status.
        /// </summary>
        /// <param name="displayCode">The display code.</param>
        /// <param name="response">The response.</param>
        /// <param name="document">The document.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SetFallbackStatus(string displayCode, SourceOptionResponseMetadata response, SolrDocument document, int companyId)
        {
            _fallbackStatusProvider.Sources.Clear();
            _fallbackStatusProvider.Sources.Add(displayCode);
            _fallbackStatusProvider.Publisher = document.GetValue<string>(SearchIndex.Publisher);
            _fallbackStatusProvider.IsKluwerEipEnabledForCompany = _sourceOptionUnitOfWork.CompanyRepository.GetKluwerStatus(companyId);
            response.IsFallbackOn = _fallbackStatusProvider.GetStatus();
            response.IsBook = SourceUtility.IsBook(document.GetValue<string>(SearchIndex.SourceType));
        }

        /// <summary>
        /// Gets the documents added in dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>Return document added dossier</returns>
        private ICollection<string> GetDocumentsAddedInDossier(int userId, ICollection<string> documentIds)
        {
            var relatedDossiers = new List<string>();
            if (userId > 0 && documentIds.Any(x => !string.IsNullOrWhiteSpace(x)))
            {
                _sourceOptionUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierCountInformation = _sourceOptionUnitOfWork.DossierRepository.GetDocumentsAddedInDossier(userId, documentIds.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x).ToList());
                if (dossierCountInformation.HasData())
                {
                    relatedDossiers.AddRange(from DataRow dossier in dossierCountInformation.Tables[0].Rows select dossier.Field<string>("DocumentID"));
                }
            }
            return relatedDossiers;
        }

        #endregion
    }
}
