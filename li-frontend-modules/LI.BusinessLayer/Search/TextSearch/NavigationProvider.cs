using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Navigation provider class
    /// </summary>
    public class NavigationProvider : BusinessBase, INavigationProvider
    {
        #region Member variables

        /// <summary>
        /// The text searcher
        /// </summary>
        private readonly ITextSearcher _textSearcher;

        /// <summary>
        /// The navigation parser
        /// </summary>
        private readonly INavigationParser _navigationParser;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="navigationParser">The navigation parser.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public NavigationProvider(string subSiteCode, ITextSearcher textSearcher, INavigationParser navigationParser, IAppUserRepository appUserRepository)
        {
            _textSearcher = textSearcher;
            _navigationParser = navigationParser;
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
            _textSearcher.SubSiteCode = subSiteCode;
            _navigationParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _textSearcher.UiCultureCode = uiCultureCode;
            _navigationParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns navigation groups
        /// </returns>
        public ICollection<NavigationGroup> GetNavigation(SearchRequest request)
        {
            if (request == null) return new List<NavigationGroup>();
            request.StartOffset = 0;
            request.Rows = 0;
            _textSearcher.UserId = request.UserId;
            var userData = _appUserRepository.GetBasicInformation(request.UserId);
            if (userData != null)
            {
                _textSearcher.CompanyId = userData.CompID;
            }
            return Execute(request);
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns navigation groups</returns>
        private ICollection<NavigationGroup> Execute(SearchRequest request)
        {
            var navigationGroups = new List<NavigationGroup>();
            _textSearcher.Caller = SolrQueryCaller.FilterSearch;
            var result = _textSearcher.Search(request);
            if (result.NumberFound > 0)
            {
                navigationGroups = ParseNavigation(result, request.UserId) as List<NavigationGroup>;
            }
            return navigationGroups;
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns navigation groups</returns>
        private IEnumerable<NavigationGroup> ParseNavigation(SolrResult result, int userId)
        {
            if (_navigationParser.GroupSortingPriority.Count == 0)
            {
                _navigationParser.GroupSortingPriority.AddRange(NavigationUtility.GetGroupSortingPriority());
            }
            var navigationParseResult = _navigationParser.Parse(result, userId);
            return navigationParseResult != null ? navigationParseResult.NavigationGroups : new List<NavigationGroup>();
        }

        #endregion
    }
}
