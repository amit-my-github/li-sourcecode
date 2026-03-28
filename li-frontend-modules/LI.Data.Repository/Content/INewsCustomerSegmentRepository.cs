using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{

    /// <summary>
    /// Interface of news customer segment repository.
    /// </summary>
    public interface INewsCustomerSegmentRepository
    {
        #region Properties

        /// <summary>
        /// Gets the news customer segment ids.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns>
        /// Returns all news customer segment ids.
        /// </returns>
        ICollection<long> GetNewsCustomerSegmentIds(int newsId);

        /// <summary>
        /// Saves the news for specified news customer segments.
        /// </summary>
        /// <param name="newsCustomerSegments">The news customer segments.</param>
        void Save(ICollection<NewsCustomerSegment> newsCustomerSegments);

        /// <summary>
        /// Deletes the news by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        void DeleteByNewsId(int newsId);

        #endregion
    }
}
