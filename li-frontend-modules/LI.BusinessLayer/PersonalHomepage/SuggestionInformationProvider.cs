using LI.Data.Repository.User;
using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Suggestion information provider class
    /// </summary>
    public class SuggestionInformationProvider : BusinessBase, ISuggestionInformationProvider
    {
        #region Member variables

        /// <summary>
        /// The recent search repository
        /// </summary>
        private readonly IRecentSearchRepository _recentSearchRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SuggestionInformationProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="recentSearchRepository">The recent search repository.</param>
        public SuggestionInformationProvider(string subSiteCode, IRecentSearchRepository recentSearchRepository)
        {
            _recentSearchRepository = recentSearchRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the recent search by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recordLimit">The record limit.</param>
        /// <returns>
        /// Returns list of recent search term userwise
        /// </returns>
        public List<RecentSearch> GetRecentSearchByUserId(int userId, int recordLimit)
        {
            return _recentSearchRepository.GetRecentSearchByUserId(userId, recordLimit);
        }

        #endregion

    }
}