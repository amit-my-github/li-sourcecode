using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the auto complete provider.
    /// </summary>
    public interface IAutoCompleteProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the text search suggestions.
        /// </summary>
        /// <param name="autoCompleteSuggestionRequest">The auto complete suggestion request.</param>
        /// <returns>
        /// Returns the text search suggestions.
        /// </returns>
        ICollection<AutoCompleteGroup> GetTextSearchSuggestions(AutoCompleteSuggestionRequest autoCompleteSuggestionRequest);

        /// <summary>
        /// Gets the author suggestions.
        /// </summary>
        /// <param name="authorSearchText">The author search text.</param>
        /// <returns>
        /// Returns the author suggestions.
        /// </returns>
        ICollection<string> GetAuthorSuggestions(string authorSearchText);

        /// <summary>
        /// Gets the law suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns the law suggestions.
        /// </returns>
        ICollection<string> GetLawSuggestions(string searchText);

        #endregion
    }
}
