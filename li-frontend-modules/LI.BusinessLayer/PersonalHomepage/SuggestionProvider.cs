using LI.BusinessLayer.Configuration;
using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Suggestion provider class
    /// </summary>
    public class SuggestionProvider : BusinessBase, ISuggestionProvider
    {
        #region Member variables

        /// <summary>
        /// The _suggestion information provider
        /// </summary>
        private readonly ISuggestionInformationProvider _suggestionInformationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SuggestionProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="suggestionInformationProvider">The suggestion information provider.</param>
        public SuggestionProvider(string subSiteCode, ISuggestionInformationProvider suggestionInformationProvider)
        {
            _suggestionInformationProvider = suggestionInformationProvider;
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
            _suggestionInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _suggestionInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the homepage suggestions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of home page suggestion.
        /// </returns>
        public ICollection<HomepageSuggestion> GetHomepageSuggestions(int userId)
        {
            var recentSearchSuggestion = new List<HomepageSuggestion>();
            var recentSearches = _suggestionInformationProvider.GetRecentSearchByUserId(userId, ConfigurationParameter.MaxRecentSearchesShownOnHomepage);
            if (recentSearches != null && recentSearches.Count > 0)
            {
                recentSearchSuggestion.AddRange(recentSearches.Select(recentSearch => new HomepageSuggestion { Timestamp = recentSearch.SearchDate, SearchText = recentSearch.SearchText }));
            }
            return recentSearchSuggestion;
        }

        #endregion
    }
}