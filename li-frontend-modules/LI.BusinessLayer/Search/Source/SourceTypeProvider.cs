using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source type provider class
    /// </summary>
    public class SourceTypeProvider : BusinessBase, ISourceTypeProvider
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceTypeProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public SourceTypeProvider(string subSiteCode, IResultParser resultParser, ISolrIndexSearcher solrIndexSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, ISubSiteInformation subSiteInformation, IAppUserRepository appUserRepository)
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
        /// Gets the Source type.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source type list 
        /// </returns>
        public SourceCategoryResponse GetSourceTypes(SourceCategoryRequest request)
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
                Facets = new Collection<ISolrFacet>
                {
                    new SolrFacetField(LanguageField.GetSourceHfField(UiCultureCode))
                    {
                        Prefix = new List<string> {"0|"}
                    }
                }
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
        /// Determines whether the specified source is book.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns true if source type is book
        /// </returns>
        public bool IsBook(string source)
        {
            if (!string.IsNullOrWhiteSpace(source))
            {
                var filterQueries = new List<ISolrQuery>();
                _solrIndexSearcher.FilterQueries.Clear();
                _solrIndexSearcher.Fields.Clear();
                filterQueries.Add(new SolrFieldQuery(SearchIndex.Source, source));
                filterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
                filterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.BookKiosk));
                _solrIndexSearcher.Start = 0;
                _solrIndexSearcher.Rows = 1;
                _solrIndexSearcher.Fields.Add(SearchIndex.SourceType);
                _solrIndexSearcher.FilterQueries.AddRange(filterQueries);
                _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
                var result = _solrIndexSearcher.Execute();
                if (result != null && result.Documents.HasItem())
                {
                    var document = result.Documents[0];
                    return SourceUtility.IsBook(document.GetValue<string>(SearchIndex.SourceType));
                }
            }   
            return false;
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
