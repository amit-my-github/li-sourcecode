using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News access code repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="INewsAccessCodeRepository" />
    public class NewsAccessCodeRepository : RepositoryBase, INewsAccessCodeRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        public void DeleteByNewsId(int newsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var newsAccessCodes = ctx.NewsAccessCodes.Where(x => x.NewsId == newsId);
                foreach (var newsAccessCode in newsAccessCodes)
                {
                    ctx.NewsAccessCodes.Remove(newsAccessCode);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the news access code ids.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns>
        /// Returns all news access code ids.
        /// </returns>
        public ICollection<int> GetNewsAccessCodeIds(int newsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsAccessCodes.Where(x => x.NewsId == newsId).Select(x => x.AccessCodeId).ToList();
            }
        }

        /// <summary>
        /// Saves the specified news access code.
        /// </summary>
        /// <param name="newsAccessCodes">The news access codes.</param>
        public void Save(ICollection<NewsAccessCode> newsAccessCodes)
        {
            if (newsAccessCodes != null && newsAccessCodes.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.NewsAccessCodes.AsNoTracking();
                    foreach (var newsAccessCode in newsAccessCodes)
                    {
                        ctx.NewsAccessCodes.Add(newsAccessCode);
                    }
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
            const string sqlQueryNewsAccess = "DELETE FROM  NewsAccessCode  where NewsId in(select Id from news where CompID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryNewsAccess, param));
            }
        }

        #endregion
    }
}
