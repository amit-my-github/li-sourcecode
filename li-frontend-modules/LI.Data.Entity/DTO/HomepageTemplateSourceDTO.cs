using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage template source dto class
    /// </summary>
    /// <seealso cref="HomepageTemplateSource" />
    [Serializable]
    public class HomepageTemplateSourceDTO : HomepageTemplateSource
    {
        /// <summary>
        /// Gets or sets the name of the source.
        /// </summary>
        /// <value>
        /// The name of the source.
        /// </value>
        public string SourceName { get; set; }

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }
    }
}
