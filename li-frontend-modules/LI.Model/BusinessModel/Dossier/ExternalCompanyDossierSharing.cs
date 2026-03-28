using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    
    /// <summary>
    /// External company dossier sharing class
    /// </summary>
    public class ExternalCompanyDossierSharing
    {
        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        public Dictionary<string, string> GlobalPlaceholders { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }

        /// <summary>
        /// Gets or sets the owner email.
        /// </summary>
        /// <value>
        /// The owner email.
        /// </value>
        public string OwnerEmail { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }


        /// <summary>
        /// Gets or sets the shared dossier emails.
        /// </summary>
        /// <value>
        /// The shared dossier emails.
        /// </value>
        public List<SharedDossierEmailInformation> SharedDossierEmails { get; set; }

        /// <summary>
        /// Gets or sets the admin email.
        /// </summary>
        /// <value>
        /// The admins email.
        /// </value>
        public List<string> AdminEmail { get; set; }

    }
}
