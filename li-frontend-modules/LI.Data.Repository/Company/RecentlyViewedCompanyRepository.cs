using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Recently viewed company repository class.
    /// </summary>
    public class RecentlyViewedCompanyRepository : RepositoryBase, IRecentlyViewedCompanyRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds, int loggedInUserId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recentlyViewedCompanies = ctx.RecentlyViewedCompanies.Where(x => companyIds.Contains(x.CompID) && x.UserID == loggedInUserId);
                if (recentlyViewedCompanies.Any())
                {
                    foreach (var recentlyViewedCompany in recentlyViewedCompanies)
                    {
                        ctx.RecentlyViewedCompanies.Remove(recentlyViewedCompany);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets all.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns recently viewed companies.
        /// </returns>
        public ICollection<Entity.RecentlyViewedCompany> GetAll(int loggedInUserId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.RecentlyViewedCompanies.Where(r => r.UserID == loggedInUserId).OrderByDescending(o => o.ViewedOn).ToList();
            }
        }

        /// <summary>
        /// Gets the last viewed company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns last recently viewed company.
        /// </returns>
        public Entity.RecentlyViewedCompany GetLastViewedCompany(int companyId, int loggedInUserId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.RecentlyViewedCompanies.Where(r => r.UserID == loggedInUserId && r.CompID == companyId).OrderByDescending(o => o.ViewedOn).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the last viewed company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        public void UpdateLastViewedCompany(int companyId,int loggedInUserId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recentlyViewedCompany = ctx.RecentlyViewedCompanies.Where(r => r.UserID == loggedInUserId).OrderBy(o => o.ViewedOn).FirstOrDefault();
                if (recentlyViewedCompany != null)
                {
                    recentlyViewedCompany.CompID = companyId;
                    recentlyViewedCompany.ViewedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        public void Update(int companyId, int loggedInUserId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recentlyViewedCompany = ctx.RecentlyViewedCompanies.Where(r => r.UserID == loggedInUserId && r.CompID == companyId).OrderByDescending(o => o.ViewedOn).FirstOrDefault();
                if (recentlyViewedCompany != null)
                {
                    recentlyViewedCompany.ViewedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        public void Add(int companyId, int loggedInUserId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recentlyViewedCompany = new Entity.RecentlyViewedCompany
                    {
                        CompID = companyId,
                        UserID = loggedInUserId,
                        ViewedOn = DateTime.Now
                    };
                ctx.RecentlyViewedCompanies.Add(recentlyViewedCompany);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM RecentlyViewedCompany WHERE UserID IN ({0})"; 
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion

    }
}
