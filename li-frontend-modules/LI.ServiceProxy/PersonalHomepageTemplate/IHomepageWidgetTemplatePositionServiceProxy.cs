using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// IHomepageWidget TemplatePositionServiceProxy Interface
    /// </summary>
    public interface IHomepageWidgetTemplatePositionServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns></returns>
        ICollection<HomepageTemplateWidgetPosition> GetHomepageWidgetsPositionByTemplateId(int templateId);

        /// <summary>
        /// Gets the homepage layout columns by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template layout</returns>
        int GetHomepageLayoutColumnsByTemplateId(int templateId);

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        void SaveWidgetsPosition(ConfigureTemplateWidgetsPositionRequest configureWidgetsPositionRequest);
    }
}
