using System.Collections.Generic;

namespace LI.AlertsSender.Common
{
    /// <summary>
    /// Global setting class
    /// </summary>
    public static class GlobalSetting
    {
        /// <summary>
        /// Gets or sets the default site code.
        /// </summary>
        /// <value>
        /// The default site code.
        /// </value>
        public static string DefaultSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public static ICollection<Model.BusinessModel.SubSite.SubSiteInformation> SubSites { get; set; }
    }
}