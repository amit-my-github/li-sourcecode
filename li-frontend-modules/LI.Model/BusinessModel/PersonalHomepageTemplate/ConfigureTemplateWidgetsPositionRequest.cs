using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepageTemplate
{
    /// <summary>
    ///  Configure TemplateWidgets PositionRequest class
    /// </summary>
    public class ConfigureTemplateWidgetsPositionRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigureTemplateWidgetsPositionRequest"/> class.
        /// </summary>
        public ConfigureTemplateWidgetsPositionRequest()
        {
            HomepageTemplateWidgetsPosition = new List<HomepageTemplateWidgetPosition>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the template identifier.
        /// </summary>
        /// <value>
        /// The template identifier.
        /// </value>
        public int TemplateId { get; set; }

        /// <summary>
        /// Gets or sets the homepage widgets position.
        /// </summary>
        /// <value>
        /// The homepage widgets position.
        /// </value>
        public ICollection<HomepageTemplateWidgetPosition> HomepageTemplateWidgetsPosition { get; private set; }

        #endregion
    }
}
