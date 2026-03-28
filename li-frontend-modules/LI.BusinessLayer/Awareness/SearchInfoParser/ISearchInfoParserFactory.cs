namespace LI.BusinessLayer.Awareness.SearchInfoParser
{
    /// <summary>
    /// Search Info Parser Factory Interface
    /// </summary>
    public interface ISearchInfoParserFactory : IBusinessBase
    {
        /// <summary>
        /// Gets the search information parser.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>Returns name instance of search info parser based on search type</returns>
        ISearchInfoParser GetSearchInfoParser(string searchType);
    }
}