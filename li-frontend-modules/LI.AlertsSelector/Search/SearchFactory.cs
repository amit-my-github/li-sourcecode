using StructureMap;
using System;

namespace LI.AlertsSelector.Search
{
    /// <summary>
    /// Factory search class
    /// </summary>
    public class SearchFactory : ISearchFactory
    {
        /// <summary>
        /// Gets the manager.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns search manager instance
        /// </returns>
        public ISearchManager GetManager(string searchType)
        {
            if (string.Equals(searchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, Core.Common.Constants.SearchType.Collection, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
            {
                return ObjectFactory.GetNamedInstance<ISearchManager>("SourceSearchExecutor");
            }
            if (string.Equals(searchType, Core.Common.Constants.SearchType.Library, StringComparison.OrdinalIgnoreCase))
            {
                return ObjectFactory.GetNamedInstance<ISearchManager>("LibraryBookSearchExecutor");
            }
            if (string.Equals(searchType, Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
            {
                return ObjectFactory.GetNamedInstance<ISearchManager>("SourceCatalogSearchExecutor");
            }
            return ObjectFactory.GetNamedInstance<ISearchManager>("TextSearchExecutor");
        }
    }
}
