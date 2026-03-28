namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Interface for the search text cleaner.
    /// </summary>
    public interface ISearchTextCleaner
    {
        #region Methods
        
        /// <summary>
        /// Cleanups the specified search text.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>Returns filter search text</returns>
        string Cleanup(string searchText);

        #endregion
    }
}