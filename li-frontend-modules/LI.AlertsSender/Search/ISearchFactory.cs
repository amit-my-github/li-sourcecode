namespace LI.AlertsSender.Search
{
    /// <summary>
    /// Interface for the search factory.
    /// </summary>
    public interface ISearchFactory
    {
        #region Methods

        /// <summary>
        /// Gets the handler.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns instance of search handler
        /// </returns>
        ISearchManager GetManager(string searchType);

        #endregion
    }
}