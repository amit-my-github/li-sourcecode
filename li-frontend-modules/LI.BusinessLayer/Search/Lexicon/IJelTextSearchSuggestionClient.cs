using LI.Model.BusinessModel.Search.Lexicon;

namespace LI.BusinessLayer.Search.Lexicon
{
    /// <summary>
    /// Interface for the jel text search suggestion client.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    public interface IJelTextSearchSuggestionClient : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the jel text suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Jel text search suggestion response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        JelTextSearchSuggestionResponse GetJelTextSuggestions(string searchText, int userId);

        #endregion
    }
}
