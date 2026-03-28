using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News user mapping repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="INewsUserMappingRepository" />
    public class NewsUserMappingRepository : RepositoryBase, INewsUserMappingRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified news user mappings.
        /// </summary>
        /// <param name="newsUserMappings">The news user mappings.</param>
        public void Save(ICollection<NewsUserMapping> newsUserMappings)
        {
            if (newsUserMappings.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    if (newsUserMappings.Count > 0)
                    {
                        ctx.NewsUserMappings.AsNoTracking();
                        ctx.NewsUserMappings.AddRange(newsUserMappings);
                        ctx.SaveChanges();
                    }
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
                var newsUserMappings = ctx.NewsUserMappings.Where(x => x.NewsId == newsId).ToList();
                if (newsUserMappings.Count > 0)
                {
                    ctx.NewsUserMappings.RemoveRange(newsUserMappings);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryNewsAccess = "DELETE FROM  NewsUserMapping  WHERE NewsId IN(SELECT Id FROM news WHERE CompID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryNewsAccess, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQueryNewsAccess = "DELETE FROM  NewsUserMapping  WHERE UserId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryNewsAccess, param));
            }
        }

        #endregion
    }
}