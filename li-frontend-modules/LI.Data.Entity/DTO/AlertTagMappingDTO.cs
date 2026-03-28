using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Alert tag mapping dto class
    /// </summary>
    /// <seealso cref="AlertTagMapping" />
    [Serializable]
    public class AlertTagMappingDTO : AlertTagMapping
    {
        /// <summary>
        /// Gets or sets the name of the tag.
        /// </summary>
        /// <value>
        /// The name of the tag.
        /// </value>
        public string TagName { get; set; }
    }
}
