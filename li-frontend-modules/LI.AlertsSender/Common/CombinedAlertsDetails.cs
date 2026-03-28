using System.Collections.Generic;

namespace LI.AlertsSender.Common
{
    /// <summary>
    /// Combined alerts details class
    /// </summary>
    public class CombinedAlertsDetails
    {
        #region Properties

        /// <summary>
        /// Gets or sets the combine alert items.
        /// </summary>
        /// <value>
        /// The combine alert items.
        /// </value>
        public List<CombinedAlertInfo> CombineAlertItems { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }

        /// <summary>
        /// Gets or sets the excluded alert ids.
        /// </summary>
        /// <value>
        /// The excluded alert ids.
        /// </value>
        public List<int> IncludedAlertIds { get; set; }
        
        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the awareness ids to update.
        /// </summary>
        /// <value>
        /// The awareness ids to update.
        /// </value>
        public List<SourceInfo> AwarenessIdsToUpdate { get; set; }

        /// <summary>
        /// Gets or sets the extra log information.
        /// </summary>
        /// <value>
        /// The extra log information.
        /// </value>
        public string ExtraLogInfo { get; set; }

        #endregion
    }
}