namespace LI.BusinessLayer.Search.Spellcheck
{
    /// <summary>
    /// Interface for the suggestion provider.
    /// </summary>
    public interface ISuggestionProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the suggestions.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns suggestion for searchtext
        /// </returns>
        Model.BusinessModel.Search.SpellcheckResult GetSuggestions(string searchText);

        #endregion
    }
}