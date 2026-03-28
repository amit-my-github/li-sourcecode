using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News language mapping repository class
    /// </summary>
    public class NewsLanguageMappingRepository : RepositoryBase, INewsLanguageMappingRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified news language mappings.
        /// </summary>
        /// <param name="newsLanguageMappings">The news language mappings.</param>
        public void Save(ICollection<NewsLanguageMapping> newsLanguageMappings)
        {
            if (newsLanguageMappings.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    if (newsLanguageMappings.Count > 0)
                    {
                        ctx.NewsLanguageMappings.AsNoTracking();
                        ctx.NewsLanguageMappings.AddRange(newsLanguageMappings);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the by news identifier.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        public void DeleteByNewsId(int newsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var newsLanguageMappings = ctx.NewsLanguageMappings.Where(x => x.NewsId == newsId).ToList();
                if (newsLanguageMappings.Count > 0)
                {
                    ctx.NewsLanguageMappings.RemoveRange(newsLanguageMappings);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the news language mapping ids.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns></returns>
        public ICollection<long> GetNewsLanguageMappingIds(int newsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsLanguageMappings.Where(x => x.NewsId == newsId).Select(x => x.LanguageId).ToList();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryNewsAccess = "DELETE FROM  NewsLanguageMapping  WHERE NewsId IN(SELECT Id FROM news WHERE CompID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryNewsAccess, param));
            }
        }

        #endregion
    }
}