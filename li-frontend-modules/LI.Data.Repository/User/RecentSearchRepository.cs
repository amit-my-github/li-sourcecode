using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Recent search repository class
    /// </summary>
    public class RecentSearchRepository : RepositoryBase, IRecentSearchRepository
    {

        #region Methods

        /// <summary>
        /// Gets the recent search by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="recordLimit">The record limit.</param>
        /// <returns>
        /// Returns list of recent search term user wise
        /// </returns>
        public List<RecentSearch> GetRecentSearchByUserId(int userId, int recordLimit)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.RecentSearches.Where(item => item.UserID == userId).OrderByDescending(item => item.SearchDate).Take(recordLimit).ToList();
            }
        }

        /// <summary>
        /// Deletes the recent searches.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteRecentSearches(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userRecentSearchDetails = ctx.RecentSearches.Where(x => x.UserID == userId);
                if (userRecentSearchDetails.Any())
                {
                    foreach (var userRecentSearchDetail in userRecentSearchDetails)
                    {
                        ctx.RecentSearches.Remove(userRecentSearchDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM RecentSearches WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }
        
        /// <summary>
        /// Gets the recent searches.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        public ICollection<RecentSearch> GetRecentSearches(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.RecentSearches.Where(item => item.UserID == userId).OrderBy(item => item.SearchDate).ToList();
            }
        }

        /// <summary>
        /// Updates the duplicate search.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void UpdateDuplicateSearch(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var duplicateSearch = ctx.RecentSearches.FirstOrDefault(x => x.ID == id);
                if (duplicateSearch != null)
                {
                    duplicateSearch.SearchDate = System.DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the oldest search.
        /// </summary>
        public void UpdateOldestSearch(RecentSearch recentSearch)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recentSearches = ctx.RecentSearches.Where(item => item.UserID == recentSearch.UserID).OrderBy(item => item.SearchDate).FirstOrDefault();
                if (recentSearches != null)
                {
                    recentSearches.SearchText = recentSearch.SearchText;
                    recentSearches.SearchDate = System.DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the specified recent search.
        /// </summary>
        /// <param name="recentSearch">The recent search.</param>
        public void Save(RecentSearch recentSearch)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.RecentSearches.Add(recentSearch);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the oldest search.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="maximumSearch">The maximum search.</param>
        public void DeleteOldestSearch(int userId, int maximumSearch)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var recentSearches = ctx.RecentSearches.Where(item => item.UserID == userId).OrderByDescending(item => item.SearchDate).Skip(maximumSearch).ToList();
                ctx.RecentSearches.RemoveRange(recentSearches);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the recent search suggestions by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="recordLimit">The record limit.</param>
        /// <returns>
        /// Returns the list of recent search suggestions
        /// </returns>
        public ICollection<string> GetRecentSearchSuggestionsByUserId(int userId, string searchText, int recordLimit)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.RecentSearches.Where(item => item.UserID == userId && item.SearchText.StartsWith(searchText)).OrderByDescending(item => item.SearchDate).Take(recordLimit).Select(item => item.SearchText).ToList();
            }
        }

        #endregion

    }
}