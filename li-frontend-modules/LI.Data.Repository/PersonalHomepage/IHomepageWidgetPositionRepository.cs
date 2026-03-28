using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for homepage widget position repository
    /// </summary>
    public interface IHomepageWidgetPositionRepository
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
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns position of widgets with rows and columns</returns>
        ICollection<HomepageWidgetPositionDTO> GetHomepageWidgetsPositionByUserId(int userId);

        /// <summary>
        /// Deletes the widget position by user identifier and widget identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="widget">The widget.</param>
        void DeleteWidgetPositionByUserIdAndWidgetId(int userId, string widget);

        /// <summary>
        /// Adds the homepage widget postion.
        /// </summary>
        /// <param name="widgetPosition">The widget position.</param>
        void AddHomepageWidgetPosition(HomepageWidgetPosition widgetPosition);

        /// <summary>
        /// Updates the homepage widget position.
        /// </summary>
        /// <param name="widgetPosition">The widget position.</param>
        void UpdateHomepageWidgetPosition(HomepageWidgetPositionDTO widgetPosition);

        /// <summary>
        /// Deletes all widget position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteAllWidgetPositionByUserId(int userId);

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="homepageWidgetPositions">The homepage widget positions.</param>
        void SaveWidgetsPosition(int userId, ICollection<HomepageWidgetPosition> homepageWidgetPositions);

        /// <summary>
        /// Determines whether is widget exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="widgetName">Name of the widget.</param>
        /// <returns>
        ///  True if widget exist with the specified user identifier; otherwise, false.
        /// </returns>
        bool IsWidgetExist(int userId, string widgetName);

        /// <summary>
        /// Deletes the widget position by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteWidgetPositionByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the widget position by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteWidgetPositionByUserId(ICollection<int> userIds);

        #endregion
    }
}