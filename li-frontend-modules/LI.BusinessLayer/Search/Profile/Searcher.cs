using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SearchV2.Profile;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System.Linq;

namespace LI.BusinessLayer.Search.Profile
{
    /// <summary>
    /// Profile searcher
    /// </summary>
    public class Searcher : BusinessBase, ISearcher
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ProfileSearcher class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        public Searcher(string subSiteCode, ISolrIndexSearcher solrIndexSearcher)
        {
            _solrIndexSearcher = solrIndexSearcher;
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
            _solrIndexSearcher.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search result
        /// </returns>
        public SolrResult Search(ProfileRequest request)
        {
            SolrResult result = null;
            if (request != null)
            {
                _solrIndexSearcher.SolrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
                _solrIndexSearcher.Rows = 0;
                _solrIndexSearcher.Fields.Clear();

                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, Language = UiCultureCode }, SubSiteCode);
                _solrIndexSearcher.Query = string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrQuery(queryConstructor.Query);
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    _solrIndexSearcher.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
                if (request.ExcludedFilters.HasItem())
                {
                    _solrIndexSearcher.ExcludedFilterQueries.AddRange(request.ExcludedFilters.Where(excludedFilter => NavigationUtility.IsValidFilter(excludedFilter)).Select(excludedFilter => new SolrQuery(excludedFilter)).Cast<ISolrQuery>().ToList());
                }
                result = _solrIndexSearcher.Execute();
            }
            return result;
        }

        #endregion
    }
}
