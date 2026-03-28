using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Homepage widget position service proxy class
    /// </summary>
    public class HomepageWidgetPositionServiceProxy : ServiceProxyBase, IHomepageWidgetPositionServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageWidgetPositionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageWidgetPositionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/HomepageWidgetPosition/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the widgets position with rows and columns
        /// </returns>
        public ICollection<HomepageWidgetPosition> GetHomepageWidgetsPositionByUserId(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<HomepageWidgetPosition>>("GetHomepageWidgetsPositionByUserId", queryParam);
        }

        /// <summary>
        /// Gets the homepage layout by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return the homepage widget layout whether it is 2 column or 3 column
        /// </returns>
        public int GetHomepageLayoutByUserId(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<int>("GetHomepageLayoutByUserId", queryParam);
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        public void SaveWidgetsPosition(ConfigureWidgetsPositionRequest configureWidgetsPositionRequest)
        {
            MakeRequest<object, ConfigureWidgetsPositionRequest>("SaveWidgetsPosition", ServiceRequestType.Post, configureWidgetsPositionRequest);
        }

        #endregion
    }
}
