using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Document fallback dto class.
    /// </summary>
    /// <seealso cref="DocumentFallback" />
    [Serializable]
    public class DocumentFallbackDTO : DocumentFallback
    {
        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }
    }
}