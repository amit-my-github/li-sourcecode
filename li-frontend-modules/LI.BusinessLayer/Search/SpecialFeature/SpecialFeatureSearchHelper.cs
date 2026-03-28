using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search helper class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISpecialFeatureSearchHelper" />
    public class SpecialFeatureSearchHelper : BusinessBase, ISpecialFeatureSearchHelper
    {
        #region Member variables

        /// <summary>
        /// The special feature search information provider
        /// </summary>
        private readonly ISpecialFeatureSearchInformationProvider _specialFeatureSearchInformationProvider;

        /// <summary>
        /// The special feature navigation provider
        /// </summary>
        private readonly ISpecialFeatureNavigationProvider _specialFeatureNavigationProvider;
        
        /// <summary>
        /// The navigation parser
        /// </summary>
        private readonly INavigationParser _navigationParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureSearchHelper"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="specialFeatureSearchInformationProvider">The special feature search information provider.</param>
        /// <param name="specialFeatureNavigationProvider">The special feature navigation provider.</param>
        /// <param name="navigationParser">The navigation parser.</param>
        public SpecialFeatureSearchHelper(string subSiteCode, ISpecialFeatureSearchInformationProvider specialFeatureSearchInformationProvider, ISpecialFeatureNavigationProvider specialFeatureNavigationProvider, INavigationParser navigationParser)
        {
            _specialFeatureSearchInformationProvider = specialFeatureSearchInformationProvider;
            _specialFeatureNavigationProvider = specialFeatureNavigationProvider;
            _navigationParser = navigationParser;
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
            _navigationParser.SubSiteCode = subSiteCode;
            _specialFeatureSearchInformationProvider.SubSiteCode = subSiteCode;
            _specialFeatureNavigationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _navigationParser.UiCultureCode = uiCultureCode;
            _specialFeatureSearchInformationProvider.UiCultureCode = uiCultureCode;
            _specialFeatureNavigationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the special feature search data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="preventMetadata">if set to <c>true</c> prevent metadata.</param>
        /// <returns>
        /// Returns special feature search data and set new filters.
        /// </returns>
        public SpecialFeatureSearchData GetSpecialFeatureSearchData(SearchRequest request, int companyId, bool preventMetadata)
        {
            SpecialFeatureSearchData specialFeatureSearchData = null;
            if (request != null)
            {
                _specialFeatureSearchInformationProvider.Reset();
                _specialFeatureSearchInformationProvider.CompanyId = companyId;
                _specialFeatureSearchInformationProvider.UserId = request.UserId;
                _specialFeatureSearchInformationProvider.SpecialFeatureSearch = request.SpecialFeatureSearch;
                _specialFeatureSearchInformationProvider.PreventMetadata = preventMetadata;
                specialFeatureSearchData = _specialFeatureSearchInformationProvider.GetInformation();
            }
            return specialFeatureSearchData;
        }

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="specialFeatureSearchData">The special feature search data.</param>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <returns>Returns Navigation groups.</returns>
        public ICollection<NavigationGroup> GetNavigation(SpecialFeatureSearchData specialFeatureSearchData, ICollection<NavigationGroup> navigationGroups)
        {
            _specialFeatureNavigationProvider.Reset();
            _specialFeatureNavigationProvider.SpecialFeatureSearchData = specialFeatureSearchData;
            return _specialFeatureNavigationProvider.GetNavigation(navigationGroups);
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns navigation parse result
        /// </returns>
        public NavigationParseResult ParseNavigation(SolrResult result, int? userId)
        {
            if (_navigationParser.GroupSortingPriority.Count == 0)
            {
                _navigationParser.GroupSortingPriority.AddRange(NavigationUtility.GetGroupSortingPriority());
            }
            return _navigationParser.Parse(result, userId);
        }

        #endregion
    }
}
