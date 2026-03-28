using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Shared dossier dto class
    /// </summary>
    /// <seealso cref="SharedDossier" />
    [Serializable]
    public class SharedDossierDTO : SharedDossier
    {
        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the owner email address.
        /// </summary>
        /// <value>
        /// The owner email address.
        /// </value>
        public string OwnerEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the full name of the owner.
        /// </summary>
        /// <value>
        /// The full name of the owner.
        /// </value>
        public string OwnerFullName { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }
    }
}
