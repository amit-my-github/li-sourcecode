using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// News security role repository class
    /// </summary>
    public class NewsSecurityRoleRepository : RepositoryBase,INewsSecurityRoleRepository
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
                var newsSecurityRoles = ctx.NewsSecurityRoles.Where(x => x.NewsId == newsId).ToList();
                if (newsSecurityRoles.Count > 0)
                {
                    foreach (var newsSecurityRole in newsSecurityRoles)
                    {
                        ctx.NewsSecurityRoles.Remove(newsSecurityRole);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the specified news security role.
        /// </summary>
        /// <param name="newsSecurityRole">The news security role.</param>
        public void Save(NewsSecurityRole newsSecurityRole)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.NewsSecurityRoles.Add(newsSecurityRole);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the news security roles.
        /// </summary>
        /// <param name="newsId">The news identifier.</param>
        /// <returns>Returns all news security roles</returns>
        public ICollection<string> GetNewsSecurityRoles(int newsId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NewsSecurityRoles.Where(x => x.NewsId == newsId).Select(x => x.Authority).ToList();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryNewsSecurity = "DELETE FROM  NewsSecurityRole  where NewsId in(select Id from news where CompID  IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryNewsSecurity, param));
            }
        }

        #endregion
    }
}