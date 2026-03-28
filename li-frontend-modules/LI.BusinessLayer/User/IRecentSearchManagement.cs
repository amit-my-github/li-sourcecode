using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Recent search management interface.
    /// </summary>
    public interface IRecentSearchManagement : IBusinessBase
    {
        /// <summary>
        /// Inserts the recent search.
        /// </summary>
        /// <param name="recentSearchData">The recent search data.</param>
        /// <param name="maximumSearch">The maximum search.</param>
        void InsertRecentSearch(RecentSearch recentSearchData, int maximumSearch);
    }
}
