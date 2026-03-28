using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Publisher provider class
    /// </summary>
    public class PublisherProvider : BusinessBase, IPublisherProvider
    {
        #region Member variables

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly IResultParser _resultParser;

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The excluded publishers
        /// </summary>
        private readonly List<string> _excludedPublishers = new List<string> { "Bibis", "Adlib", "Soutron", "Stibbe", "Symphony", "Cardbox", "NetDocuments", "Crow"};

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public PublisherProvider(string subSiteCode, IResultParser resultParser, ISolrIndexSearcher solrIndexSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, ISubSiteInformation subSiteInformation, IAppUserRepository appUserRepository)
        {
            _resultParser = resultParser;
            _solrIndexSearcher = solrIndexSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _subSiteInformation = subSiteInformation;
            _appUserRepository = appUserRepository;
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
            _resultParser.SubSiteCode = subSiteCode;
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
            _resultParser.UiCultureCode = uiCultureCode;
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// get the publishers
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns publisher list</returns>
        public SourceCategoryResponse GetPublishers(SourceCategoryRequest request)
        {
            var response = new SourceCategoryResponse();
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.Fields.Clear();
            if (request == null)
            {
                return null;
            }
            if (request.IsCompanyAccessRequested && request.CompanyId.HasValue)
            {
                if (request.SubSiteId.HasValue && request.SubSiteId.Value != 0)
                {
                    var subSiteInfo = _subSiteInformation.GetSiteById(request.SubSiteId.Value);
                    _accessCodeFilterProvider.SubSiteCode = subSiteInfo != null ? subSiteInfo.Code : SubSiteCode;
                }
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByCompany(request.CompanyId.Value);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
                _accessCodeFilterProvider.SubSiteCode = SubSiteCode;
            }
            else
            {
                var userId = request.UserId ?? 0;
                var userData = _appUserRepository.GetBasicInformation(userId);
                var companyId = userData?.CompID ?? 0;
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
            }
            _solrIndexSearcher.Start = 0;
            _solrIndexSearcher.Rows = 0;
            _solrIndexSearcher.Facet = new FacetParameters
            {
                Facets = new Collection<ISolrFacet> { new SolrFacetField(SearchIndex.Publisher) }
            };            
            AddDocumentFilterQuery(request);
            var filterQuery = LanguageHelper.GetLanguageCodeFilterForSource(UiCultureCode);
            if (filterQuery != null)
            {
                _solrIndexSearcher.FilterQueries.Add(filterQuery);
            }
            _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
            var result = _solrIndexSearcher.Execute();
            ParseResult(result, response, request.UserId);
            return response;
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        public ICollection<string> GetPublishers(int userId)
        {
            var publishers = new List<string>();
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Start = 0;
            _solrIndexSearcher.Rows = 0;
            _solrIndexSearcher.Facet = new FacetParameters
            {
                Facets = new Collection<ISolrFacet> { new SolrFacetField(SearchIndex.Publisher) }
            };
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Internal).Not());
            _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
            var result = _solrIndexSearcher.Execute();
            if (result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(SearchIndex.Publisher))
            {
                var solrFacetData = result.FacetFields[SearchIndex.Publisher].Where(item => !string.IsNullOrWhiteSpace(item.Key) && !_excludedPublishers.Contains(item.Key, StringComparer.OrdinalIgnoreCase)).ToList();
                if (solrFacetData.Any())
                {
                    publishers.AddRange(solrFacetData.Select(x => x.Key).OrderBy(x => x).ToList());
                }
            }
            return publishers;
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        /// <param name="userId">The user identifier.</param>
        private void ParseResult(SolrResult result, SourceCategoryResponse response, int? userId)
        {
            if (result == null) return;
            _resultParser.ParseNavigation(result, userId);
            if (_resultParser.Navigation != null && _resultParser.Navigation.Count > 0)
            {
                response.Navigation = ((List<NavigationGroup>)_resultParser.Navigation)[0].NavigationItems;
            }
        }

        /// <summary>
        /// Adds the document filter query.
        /// </summary>
        /// <param name="request">The request.</param>
        private void AddDocumentFilterQuery(SourceCategoryRequest request)
        {
            if (request.IncludeCatalog)
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Internal).Not() }, QueryOperator.And), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Catalog) }, QueryOperator.Or));
            }
            else
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Internal).Not());
            }

            if (request.PreventLibraryBook)
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb).Not());
            }
        }

        #endregion
    }
}
