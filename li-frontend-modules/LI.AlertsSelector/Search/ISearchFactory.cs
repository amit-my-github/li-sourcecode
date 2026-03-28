namespace LI.AlertsSelector.Search
{
    /// <summary>
    /// Interface for the search factory.
    /// </summary>
    public interface ISearchFactory
    {
        /// <summary>
        /// Gets the manager.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns search manager instance
        /// </returns>
        ISearchManager GetManager(string searchType); 
    }
}