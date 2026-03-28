using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Suggestion service proxy class
    /// </summary>
    public class SuggestionServiceProxy : ServiceProxyBase, ISuggestionServiceProxy
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SuggestionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SuggestionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/Suggestion/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the new homepage suggestions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of suggestions
        /// </returns>
        public ICollection<HomepageSuggestion> GetHomepageSuggestions(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<ICollection<HomepageSuggestion>>("GetHomepageSuggestions", queryParam);
        }

        #endregion
    }
}
