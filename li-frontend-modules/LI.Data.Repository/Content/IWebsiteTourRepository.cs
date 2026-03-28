using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Interface for the website tour repository.
    /// </summary>
    public interface IWebsiteTourRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the tours.
        /// </summary>
        /// <returns>
        /// Returns tours.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<WebsiteTourDTO> GetTours();

        /// <summary>
        /// Gets the tours by category.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="category">The category.</param>
        /// <returns>
        /// Returns tours by category for a specific user.
        /// </returns>
        ICollection<WebsiteTourDTO> GetToursByCategory(int userId, string category);

        /// <summary>
        /// Gets the active tour by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>Returns website tour</returns>
        WebsiteTour GetActiveTourByCode(string code);

        /// <summary>
        /// Gets the website tours.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns website tour response
        /// </returns>
        ICollection<WebsiteTour> GetWebsiteTours(int startOffset, int pageSize);

        /// <summary>
        /// Gets the website tours total count.
        /// </summary>
        /// <returns>
        /// Returns the website tours total count.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetWebsiteToursCount();

        /// <summary>
        /// Updates the specified website tour.
        /// </summary>
        /// <param name="websiteTour">The website tour.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool Update(WebsiteTour websiteTour);

        /// <summary>
        /// Gets the unvisited tours count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="lastVisited">The last visited.</param>
        /// <returns>Returns unvisited and new tours count.</returns>
        int GetUnvisitedToursCount(int userId, DateTime? lastVisited);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion
    }
}
