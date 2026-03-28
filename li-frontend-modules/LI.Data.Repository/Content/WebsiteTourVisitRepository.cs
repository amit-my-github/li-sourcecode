using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Linq;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Website tour visit repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IWebsiteTourVisitRepository" />
    public class WebsiteTourVisitRepository : RepositoryBase, IWebsiteTourVisitRepository
    {
        #region Methods

        /// <summary>
        /// Marks the started.
        /// </summary>
        /// <param name="websiteTourVisit">The website tour visit.</param>
        public void MarkStarted(WebsiteTourVisit websiteTourVisit)
        {
            if (websiteTourVisit == null) return;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.WebsiteTourVisits.FirstOrDefault(x => x.UserId == websiteTourVisit.UserId && x.WebsiteTourId == websiteTourVisit.WebsiteTourId);
                if (data != null)
                {
                    if (!data.StartDate.HasValue)
                    {
                        data.StartDate = websiteTourVisit.StartDate;
                    }
                    data.RemindMe = false;
                }
                else
                {
                    ctx.WebsiteTourVisits.Add(websiteTourVisit);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Marks the completed.
        /// </summary>
        /// <param name="websiteTourVisit">The website tour visit.</param>
        public void MarkCompleted(WebsiteTourVisit websiteTourVisit)
        {
            if (websiteTourVisit == null) return;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.WebsiteTourVisits.FirstOrDefault(x => x.UserId == websiteTourVisit.UserId && x.WebsiteTourId == websiteTourVisit.WebsiteTourId);
                if (data != null)
                {
                    data.RemindMe = false;
                    if (!data.EndDate.HasValue)
                    {
                        data.EndDate = websiteTourVisit.EndDate;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Sets the tour reminder.
        /// </summary>
        /// <param name="websiteTourVisit">The website tour visit.</param>
        public void SetTourReminder(WebsiteTourVisit websiteTourVisit)
        {
            if (websiteTourVisit == null) return;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.WebsiteTourVisits.FirstOrDefault(x => x.UserId == websiteTourVisit.UserId && x.WebsiteTourId == websiteTourVisit.WebsiteTourId);
                if (data != null)
                {
                    data.RemindMe = websiteTourVisit.RemindMe;
                    data.RemindMeOn = websiteTourVisit.RemindMeOn;
                }
                else
                {
                    ctx.WebsiteTourVisits.Add(websiteTourVisit);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the visit by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="websiteTourId">The website tour identifier.</param>
        /// <returns>
        /// Returns user create date and visit data
        /// </returns>
        public WebsiteTourVisitDTO GetVisitByUserId(int userId, long websiteTourId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.GroupJoin(ctx.WebsiteTourVisits, u => u.UserID, w => w.UserId, (u, w) => new {u, w}).SelectMany(x => x.w.Where(y => y.WebsiteTourId == websiteTourId).DefaultIfEmpty(), (user, tourVisit) => new {user, tourVisit}).Where(x => x.user.u.UserID == userId).Select(x => new WebsiteTourVisitDTO {UserCreatedOn = x.user.u.CreateDate,EndDate = x.tourVisit.EndDate , StartDate = x.tourVisit.StartDate, RemindMe = x.tourVisit != null && x.tourVisit.RemindMe, HasRecord = x.tourVisit != null , RemindMeOn = x.tourVisit.RemindMeOn}).FirstOrDefault();
            }
        }

        #endregion
    }
}
