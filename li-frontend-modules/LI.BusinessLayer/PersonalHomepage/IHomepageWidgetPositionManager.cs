using LI.Data.Entity;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using HomepageWidgetPosition = LI.Model.BusinessModel.PersonalHomepage.HomepageWidgetPosition;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for homepage widget position manager
    /// </summary>
    public interface IHomepageWidgetPositionManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the widgets position with rows and columns</returns>
        ICollection<HomepageWidgetPosition> GetHomepageWidgetsPositionByUserId(int userId);

        /// <summary>
        /// Adjusts the widget position.
        /// </summary>
        /// <param name="userPreference">The user preference.</param>
        /// <param name="userPreferenceRequest">The user preference request.</param>
        void AdjustWidgetPosition(UserPreference userPreference, UserPreferenceRequest userPreferenceRequest);

        /// <summary>
        /// Deletes all widget position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteAllWidgetPositionByUserId(int userId);

        /// <summary>
        /// Gets the homepage layout by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the homepage widget layout wether it is 2 or 3 column layout</returns>
        int GetHomepageLayoutByUserId(int userId);

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        void SaveWidgetsPosition(ConfigureWidgetsPositionRequest configureWidgetsPositionRequest);

        #endregion
    }
}
