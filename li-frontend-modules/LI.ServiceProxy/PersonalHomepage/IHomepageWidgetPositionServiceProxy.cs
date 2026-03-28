using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for homepage widget position
    /// </summary>
    public interface IHomepageWidgetPositionServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the widgets position with rows and columns</returns>
        ICollection<HomepageWidgetPosition> GetHomepageWidgetsPositionByUserId(int userId);

        /// <summary>
        /// Gets the homepage layout by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the homepage widget layout whether it is 2 column or 3 column</returns>
        int GetHomepageLayoutByUserId(int userId);

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        void SaveWidgetsPosition(ConfigureWidgetsPositionRequest configureWidgetsPositionRequest);

        #endregion
    }
}
