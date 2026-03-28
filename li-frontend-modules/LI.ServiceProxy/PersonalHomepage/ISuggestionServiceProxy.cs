using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for the suggestion service proxy.
    /// </summary>
    public interface ISuggestionServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the new homepage suggestions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the list of suggestions.
        /// </returns>
        ICollection<HomepageSuggestion> GetHomepageSuggestions(int userId);

        #endregion
    }
}
