using StructureMap;
using System;

namespace LI.AlertsSender.Search
{
    /// <summary>
    /// Search factory class
    /// </summary>
    public class SearchFactory : ISearchFactory
    {
        #region Methods

        /// <summary>
        /// Gets the handler.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns instance of search handler
        /// </returns>
        public ISearchManager GetManager(string searchType)
        {
            if (string.Equals(searchType, Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, Core.Common.Constants.SearchType.Collection, StringComparison.OrdinalIgnoreCase))
            {
                return ObjectFactory.GetNamedInstance<ISearchManager>("SourceSearchManager");
            }
            else if (string.Equals(searchType, Core.Common.Constants.SearchType.Library, StringComparison.OrdinalIgnoreCase))
            {
                return ObjectFactory.GetNamedInstance<ISearchManager>("LibraryBookSearchExecutor");
            }
            else if (string.Equals(searchType, Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
            {
                return ObjectFactory.GetNamedInstance<ISearchManager>("SourceCatalogSearchExecutor");
            }
            return ObjectFactory.GetNamedInstance<ISearchManager>("DefaultSearchManager");
        }

        #endregion
    }
}