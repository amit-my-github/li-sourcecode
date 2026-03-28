using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage template awareness dto class
    /// </summary>
    /// <seealso cref="HomepageTemplateAwareness" />
    [Serializable]
    public class HomepageTemplateAwarenessDTO : HomepageTemplateAwareness
    {
        /// <summary>
        /// Gets or sets the name of the awareness.
        /// </summary>
        /// <value>
        /// The name of the awareness.
        /// </value>
        public string AwarenessName { get; set; }
    }
}