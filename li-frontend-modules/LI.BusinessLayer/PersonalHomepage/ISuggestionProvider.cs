using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for the suggestion provider.
    /// </summary>
    public interface ISuggestionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the new homepage suggestions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of new home page suggestion.
        /// </returns>
        ICollection<HomepageSuggestion> GetHomepageSuggestions(int userId);

        #endregion
    }
}