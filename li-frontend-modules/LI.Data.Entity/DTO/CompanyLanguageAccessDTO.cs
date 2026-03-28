using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Company language access dto class
    /// </summary>
    /// <seealso cref="CompanyLanguageAccess" />
    [Serializable]
    public class CompanyLanguageAccessDTO : CompanyLanguageAccess
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public string CultureCode { get; set; }
    }
}