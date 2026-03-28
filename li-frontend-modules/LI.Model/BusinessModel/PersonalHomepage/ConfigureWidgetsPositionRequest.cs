using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Configure widgets position request class
    /// </summary>
    public class ConfigureWidgetsPositionRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigureWidgetsPositionRequest"/> class.
        /// </summary>
        public ConfigureWidgetsPositionRequest()
        {
            HomepageWidgetsPosition = new List<HomepageWidgetPosition>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the homepage widgets position.
        /// </summary>
        /// <value>
        /// The homepage widgets position.
        /// </value>
        public ICollection<HomepageWidgetPosition> HomepageWidgetsPosition { get; private set; } 

        #endregion
    }
}
