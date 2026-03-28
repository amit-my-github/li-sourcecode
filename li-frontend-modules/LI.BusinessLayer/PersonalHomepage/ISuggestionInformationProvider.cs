using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for the suggestion information provider.
    /// </summary>
    public interface ISuggestionInformationProvider : IBusinessBase
    {

        /// <summary>
        /// Gets the recent search by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recordLimit">The record limit.</param>
        /// <returns>
        /// Returns list of recent search term userwise
        /// </returns>
        List<RecentSearch> GetRecentSearchByUserId(int userId, int recordLimit);

    }
}