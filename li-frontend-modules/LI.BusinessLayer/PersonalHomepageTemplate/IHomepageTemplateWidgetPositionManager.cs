using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    ///  HomepageTemplate WidgetPositionManager Interface
    /// </summary>
    public interface IHomepageTemplateWidgetPositionManager : IBusinessBase
    {
        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template collection of details</returns>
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
