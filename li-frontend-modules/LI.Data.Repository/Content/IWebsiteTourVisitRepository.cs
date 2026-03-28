using LI.Data.Entity;
using LI.Data.Entity.DTO;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the i website tour visit repository.
    /// </summary>
    public interface IWebsiteTourVisitRepository
    {
        #region Methods

        /// <summary>
        /// Marks the started.
        /// </summary>
        /// <param name="websiteTourVisit">The website tour visit.</param>
        void MarkStarted(WebsiteTourVisit websiteTourVisit);

        /// <summary>
        /// Marks the completed.
        /// </summary>
        /// <param name="websiteTourVisit">The website tour visit.</param>
        void MarkCompleted(WebsiteTourVisit websiteTourVisit);

        /// <summary>
        /// Sets the tour reminder.
        /// </summary>
        /// <param name="websiteTourVisit">The website tour visit.</param>
        void SetTourReminder(WebsiteTourVisit websiteTourVisit);

        /// <summary>
        /// Gets the visit by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="websiteTourId">The website tour identifier.</param>
        /// <returns>
        /// Returns user create date and visit data
        /// </returns>
        WebsiteTourVisitDTO GetVisitByUserId(int userId, long websiteTourId);

        #endregion
    }
}
