using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Homepage knowhow filter repository class.
    /// </summary>
    public class HomepageKnowhowFilterRepository : RepositoryBase, IHomepageKnowhowFilterRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var filters = ctx.HomepageKnowhowFilters.Where(x => x.UserId.Equals(userId)).ToList();
                foreach (var filter in filters.Where(filter => filter != null))
                {
                    ctx.HomepageKnowhowFilters.Remove(filter);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageKnowhowFilter WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by filter identifier.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteByFilterId(long filterId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var filter = ctx.HomepageKnowhowFilters.FirstOrDefault(x => x.Id == filterId && x.UserId == userId);
                if (filter != null)
                {
                    ctx.HomepageKnowhowFilters.Remove(filter);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether filter is already exist to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filter">The filter.</param>
        /// <param name="filterId">The filter identifier.</param>
        /// <returns>True, if already exist; otherwise, false.</returns>
        public bool IsAlreadyExist(int userId, string filter, long filterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageKnowhowFilters.Count(item => item.UserId.Equals(userId) && item.Filter.Equals(filter) && item.Id != filterId) > 0;
            }
        }

        /// <summary>
        /// Gets the filter count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the count of filters added by user.</returns>
        public int GetFilterCountByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageKnowhowFilters.Count(item => item.UserId.Equals(userId));
            }
        }

        /// <summary>
        /// Gets the homepage filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns homepage knowhow filters</returns>
        public ICollection<HomepageKnowhowFilter> GetHomepageFilters(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageKnowhowFilters.Where(x => x.UserId == userId).ToList();
            }
        }

        /// <summary>
        /// Gets the filter.
        /// </summary>
        /// <param name="filterId">The filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns filter with all its details.</returns>
        public HomepageKnowhowFilter GetFilter(long filterId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageKnowhowFilters.FirstOrDefault(x => x.Id == filterId && x.UserId == userId);
            }
        }

        /// <summary>
        /// Saves the specified homepage knowhow filter.
        /// </summary>
        /// <param name="homepageKnowhowFilter">The homepage knowhow filter.</param>
        public void Save(HomepageKnowhowFilter homepageKnowhowFilter)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var filter = ctx.HomepageKnowhowFilters.FirstOrDefault(x => x.Id == homepageKnowhowFilter.Id && x.UserId == homepageKnowhowFilter.UserId);
                if (filter == null)
                {
                    homepageKnowhowFilter.DateAdded = DateTime.Now;
                    ctx.HomepageKnowhowFilters.Add(homepageKnowhowFilter);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the visited date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filterId">The filter identifier.</param>
        public void UpdateVisitedDate(int userId, long filterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var filter = ctx.HomepageKnowhowFilters.FirstOrDefault(x => x.Id == filterId && x.UserId == userId);
                if (filter != null)
                {
                    filter.DateVisited = DateTime.Now;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageKnowhowFilter WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
