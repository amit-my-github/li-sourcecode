using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage awareness list response class
    /// </summary>
    public class HomepageAwarenessListResponse
    {
        #region MyRegion

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageAwarenessListResponse"/> class.
        /// </summary>
        public HomepageAwarenessListResponse()
        {
            CustomFilters = new List<HomepageCustomFilterItem>();
            Alerts = new List<HomepageAlertItem>();
        }

        #endregion

        #region MyRegion

        /// <summary>
        /// Gets or sets the custom filters.
        /// </summary>
        /// <value>
        /// The custom filters.
        /// </value>
        public ICollection<HomepageCustomFilterItem> CustomFilters { get; private set; }

        /// <summary>
        /// Gets or sets the alerts.
        /// </summary>
        /// <value>
        /// The alerts.
        /// </value>
        public ICollection<HomepageAlertItem> Alerts { get; private set; }

        #endregion
    }
}
