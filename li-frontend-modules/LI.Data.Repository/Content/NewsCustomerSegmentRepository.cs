using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News customer segment repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="INewsCustomerSegmentRepository" />
    public class NewsCustomerSegmentRepository : RepositoryBase, INewsCustomerSegmentRepository
    {
        #region Methods

        /// <summary>
        /// Gets the news customer segment ids.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns>
        /// Returns all news customer segment ids.
        /// </returns>
        public ICollection<long> GetNewsCustomerSegmentIds(int newsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsCustomerSegments.Where(x => x.NewsId == newsId).Select(x => x.CustomerSegmentId).ToList();
            }
        }

        /// <summary>
        /// Saves the news for specified news customer segments.
        /// </summary>
        /// <param name="newsCustomerSegments">The news customer segments.</param>
        public void Save(ICollection<NewsCustomerSegment> newsCustomerSegments)
        {
            if (newsCustomerSegments.HasItem()) 
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.NewsCustomerSegments.AsNoTracking();
                    foreach (var newsCustomerSegment in newsCustomerSegments)
                    {
                        ctx.NewsCustomerSegments.Add(newsCustomerSegment);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the news by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        public void DeleteByNewsId(int newsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var newsCustomerSegments = ctx.NewsCustomerSegments.Where(x => x.NewsId == newsId);
                foreach (var newsCustomerSegment in newsCustomerSegments)
                {
                    ctx.NewsCustomerSegments.Remove(newsCustomerSegment);
                }
                ctx.SaveChanges();
            }
        }

        #endregion
    }
   
}
