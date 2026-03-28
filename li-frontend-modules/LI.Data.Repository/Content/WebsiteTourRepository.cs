using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Website tour repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IWebsiteTourRepository" />
    public class WebsiteTourRepository : RepositoryBase, IWebsiteTourRepository
    {
        #region Methods

        /// <summary>
        /// Gets the tours.
        /// </summary>
        /// <returns>
        /// Returns tours.
        /// </returns>
        public ICollection<WebsiteTourDTO> GetTours()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var now = DateTime.Now;
                return ctx.WebsiteTours.Where(x => x.IsEnabled && x.StartDate <= now).Select(item => new WebsiteTourDTO(){Category = item.Category, SortingPriority = item.SortingPriority}).ToList();
            }
        }

        /// <summary>
        /// Gets the tours by category.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="category">The category.</param>
        /// <returns>
        /// Returns tours by category for a specific user.
        /// </returns>
        public ICollection<WebsiteTourDTO> GetToursByCategory(int userId, string category)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var now = DateTime.Now;
                return (from websiteTour in ctx.WebsiteTours
                    join websiteTourVisits in ctx.WebsiteTourVisits.Where(x => x.UserId == userId)
                        on websiteTour.Id equals websiteTourVisits.WebsiteTourId into websiteMap
                    from websiteTourVisits in websiteMap.DefaultIfEmpty()
                    where websiteTour.Category == category && websiteTour.IsEnabled && websiteTour.StartDate <= now
                    select new WebsiteTourDTO
                    {
                        Code = websiteTour.Code,
                        Category = category,
                        TourVisitStartDate = websiteTourVisits.StartDate,
                        TourVisitEndDate = websiteTourVisits.EndDate,
                        SortingPriority = websiteTour.SortingPriority
                    }).ToList();
            }
        }

        /// <summary>
        /// Gets the active tour by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Returns website tour
        /// </returns>
        public WebsiteTour GetActiveTourByCode(string code)
        {
            var now = DateTime.Now;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.WebsiteTours.FirstOrDefault(x => x.Code.Equals(code) && x.IsEnabled && x.StartDate <= now);
            }
        }

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns website tour response
        /// </returns>
        public ICollection<WebsiteTour> GetWebsiteTours(int startOffset, int pageSize)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.WebsiteTours.Select(x => x).OrderBy(x => x.Code).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the website tours total count.
        /// </summary>
        /// <returns>
        /// Returns the website tours total count.
        /// </returns>
        public int GetWebsiteToursCount()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.WebsiteTours.Count();
            }
        }

        /// <summary>
        /// Updates the specified website tour.
        /// </summary>
        /// <param name="websiteTour">The website tour.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Update(WebsiteTour websiteTour)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (websiteTour.Id > 0)
                {
                    var websiteTourRecord = ctx.WebsiteTours.FirstOrDefault(m => m.Id == websiteTour.Id);
                    if (websiteTourRecord != null)
                    {
                        websiteTourRecord.StartDate = websiteTour.StartDate;
                        websiteTourRecord.Category = websiteTour.Category;
                        websiteTourRecord.IsNewFeature = websiteTour.IsNewFeature;
                        websiteTourRecord.IsEnabled = websiteTour.IsEnabled;
                        websiteTourRecord.AutoTrigger = websiteTour.AutoTrigger;
                        websiteTourRecord.DateModified = DateTime.Now;
                        websiteTourRecord.ModifiedBy = websiteTour.ModifiedBy;
                        websiteTourRecord.SortingPriority = websiteTour.SortingPriority;
                        ctx.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Gets the tours count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="lastVisited">The last visited.</param>
        /// <returns>
        /// Returns unvisited and new tours count.
        /// </returns>
        public int GetUnvisitedToursCount(int userId, DateTime? lastVisited)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var unvisitedTourCount = ctx.WebsiteTours.Where(x => x.IsEnabled && !x.WebsiteTourVisits.Where(y => y.UserId == userId).Select(y => y.WebsiteTourId).Contains(x.Id));
                if (lastVisited.HasValue)
                {
                    unvisitedTourCount = unvisitedTourCount.Where(x => x.StartDate > lastVisited.Value);
                }
                return unvisitedTourCount.Count();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM WebsiteTourVisit WHERE UserId IN (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM WebsiteTourVisit WHERE UserId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
