using LI.BusinessLayer.Search.Navigation;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.CustomFilter
{
    /// <summary>
    /// Advance filter parser class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAdvanceFilterParser" />
    public class AdvanceFilterParser : BusinessBase, IAdvanceFilterParser
    {
        #region Member variables

        /// <summary>
        /// The navigation selection parser
        /// </summary>
        private readonly INavigationSelectionParser _navigationSelectionParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AdvanceFilterParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="navigationSelectionParser">The navigation selection parser.</param>
        public AdvanceFilterParser(string subSiteCode, INavigationSelectionParser navigationSelectionParser)
        {
            _navigationSelectionParser = navigationSelectionParser;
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
            _navigationSelectionParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _navigationSelectionParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="advanceFilters">The advance filters.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        public ISolrQuery GetQuery(ICollection<AdvanceFilter> advanceFilters)
        {
            ISolrQuery query = null;
            if (advanceFilters != null && advanceFilters.Count > 0)
            {
                var filterQueries = new List<ISolrQuery>();
                foreach (var advanceFilter in advanceFilters)
                {
                    if (advanceFilter?.Filters != null && advanceFilter.Filters.Count > 0)
                    {
                        _navigationSelectionParser.Navigations.Clear();
                        _navigationSelectionParser.Navigations.AddRange(advanceFilter.Filters);
                        _navigationSelectionParser.AutoClickNavigations.Clear();
                        _navigationSelectionParser.Parse();
                        if (_navigationSelectionParser.Filters != null && _navigationSelectionParser.Filters.Count > 0)
                        {
                            filterQueries.Add(new SolrMultipleCriteriaQuery(_navigationSelectionParser.Filters, QueryOperator.And));
                        }
                    }
                }
                if (filterQueries.Count > 0)
                {
                    query = new SolrMultipleCriteriaQuery(filterQueries, QueryOperator.Or);
                }
            }
            return query;
        }

        #endregion

    }
}
