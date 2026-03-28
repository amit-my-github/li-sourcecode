using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// HomepageWidget TemplatePositionServiceProxy Class
    /// </summary>
    public class HomepageWidgetTemplatePositionServiceProxy :  ServiceProxyBase, IHomepageWidgetTemplatePositionServiceProxy
    {
        #region Constructors & Finalizers
        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageWidgetTemplatePositionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageWidgetTemplatePositionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/HomepageTemplateWidgetPosition/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>>Return the template collection of details</returns>
        public ICollection<HomepageTemplateWidgetPosition> GetHomepageWidgetsPositionByTemplateId(int templateId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"templateId", templateId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<HomepageTemplateWidgetPosition>>("GetHomepageWidgetsPositionByTemplateId", queryParam);
        }

        /// <summary>
        /// Gets the homepage layout columns by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template layout</returns>
        public int GetHomepageLayoutColumnsByTemplateId(int templateId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"templateId", templateId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<int>("GetHomepageLayoutColumnsByTemplateId", queryParam);
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        public void SaveWidgetsPosition(ConfigureTemplateWidgetsPositionRequest configureWidgetsPositionRequest)
        {
            MakeRequest<object, ConfigureTemplateWidgetsPositionRequest>("SaveWidgetsPosition", ServiceRequestType.Post, configureWidgetsPositionRequest);
        }

        #endregion
    }
}
