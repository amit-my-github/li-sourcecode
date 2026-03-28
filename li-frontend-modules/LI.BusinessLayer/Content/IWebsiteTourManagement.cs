using LI.Model.BusinessModel.Content;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the i website tour management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IWebsiteTourManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the tours.
        /// </summary>
        /// <returns>
        /// Returns tours.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<WebsiteTourVisitDetail> GetTours();

        /// <summary>
        /// Gets the tours by category.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="category">The category.</param>
        /// <returns>
        /// Returns tours by category.
        /// </returns>
        ICollection<WebsiteTourVisitDetail> GetToursByCategory(int userId, string category);

        /// <summary>
        /// Starts the website tour.
        /// </summary>
        /// <param name="request">The request.</param>
        void StartWebsiteTour(WebsiteTourVisitRequest request);

        /// <summary>
        /// Completes the website tour.
        /// </summary>
        /// <param name="request">The request.</param>
        void CompleteWebsiteTour(WebsiteTourVisitRequest request);

        /// <summary>
        /// Sets the tour reminder.
        /// </summary>
        /// <param name="request">The request.</param>
        void SetTourReminder(WebsiteTourVisitRequest request);
        
        /// <summary>
        /// Determines whether is automatic trigger tour for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <param name="now">The now.</param>
        /// <returns>
        ///   <c>true</c> if automatic trigger tour; otherwise, <c>false</c>.
        /// </returns>
        bool IsAutoTriggerTour(int userId, string websiteTourCode, DateTime now);

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns website tour response
        /// </returns>
        WebsiteTourListResponse GetWebsiteTours(int startOffset);

        /// <summary>
        /// Updates the specified website tour.
        /// </summary>
        /// <param name="websiteTour">The website tour.</param>
        /// <returns>Returns status of update.</returns>
        string Update(WebsiteTour websiteTour);

        /// <summary>
        /// Gets the unvisited tours count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns unvisited and new tours count.</returns>
        int GetUnvisitedToursCount(int userId);

        /// <summary>
        /// Updates the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void UpdateWebsiteTourPageLastVisitedOn(int userId);

        /// <summary>
        /// Determines whether tour is enable and  active for the specified website tour code.
        /// </summary>
        /// <param name="websiteTourCode">The website tour code.</param>
        /// <returns>
        /// <c>true</c> if tour is active ; otherwise, <c>false</c>.
        /// </returns>
        bool IsActiveTour(string websiteTourCode);

        #endregion
    }
}
