using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Homepage template dossier dto class
    /// </summary>
    /// <seealso cref="HomepageTemplateDossier" />
    [Serializable]
    public class HomepageTemplateDossierDTO : HomepageTemplateDossier
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is company admin; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyAdmin { get; set; }
    }
}
