using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Site access code mapping dto class
    /// </summary>
    /// <seealso cref="SiteAccessCodeMapping" />
    [Serializable]
    public class SiteAccessCodeMappingDTO : SiteAccessCodeMapping
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string Code { get; set; }
    }
}
