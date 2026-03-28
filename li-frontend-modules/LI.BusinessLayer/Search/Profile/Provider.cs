using LI.Model.BusinessModel.SearchV2.Profile;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.Profile
{
    /// <summary>
    /// Profile provider class
    /// </summary>
    public class Provider : BusinessBase, IProvider
    {
        #region Member variables

        /// <summary>
        /// The profile searcher
        /// </summary>
        private readonly ISearcher _profileSearcher;

        /// <summary>
        /// The profile parser
        /// </summary>
        private readonly IParser _profileParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the ProfileProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="profileSearcher">The profile searcher.</param>
        /// <param name="profileParser">The profile parser.</param>
        public Provider(string subSiteCode, ISearcher profileSearcher, IParser profileParser)
        {
            _profileSearcher = profileSearcher;
            _profileParser = profileParser;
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
            _profileSearcher.SubSiteCode = subSiteCode;
            _profileParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _profileSearcher.UiCultureCode = uiCultureCode;
            _profileParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the profile data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Profile data
        /// </returns>
        public ProfileData GetProfileData(ProfileRequest request)
        {
            ProfileData profileResponse = null;
            if (!string.IsNullOrWhiteSpace(request?.SearchText))
            {
                var searchResponse = _profileSearcher.Search(request);
                if (searchResponse?.ExtendedResult != null)
                {
                    profileResponse = _profileParser.Parse(searchResponse.ExtendedResult);
                }
            }
            return profileResponse;
        }

        /// <summary>
        /// Gets the auto filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns auto filters
        /// </returns>
        public ICollection<string> GetAutoFilters(ProfileRequest request)
        {
            var filters = new List<string>();
            if (!string.IsNullOrWhiteSpace(request?.SearchText))
            {
                var result = _profileSearcher.Search(request);
                if (result?.ExtendedResult?.AutoFilters?.Count > 0)
                {
                    filters.AddRange(result.ExtendedResult.AutoFilters.Where(x => !string.IsNullOrWhiteSpace(x.Filter)).Select(x => x.Filter).ToList());
                }
            }
            return filters;
        }

        #endregion

    }
}
