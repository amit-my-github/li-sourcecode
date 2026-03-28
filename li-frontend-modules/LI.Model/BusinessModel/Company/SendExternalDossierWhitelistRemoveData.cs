using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// The send external dossier white list remove data class.
    /// </summary>
    public class SendExternalDossierWhitelistRemoveData
    {
        /// <summary>
        /// Gets or sets the shared dossier identifier.
        /// </summary>
        /// <value>
        /// The shared dossier identifier.
        /// </value>
        public long SharedDossierId { get; set; }

        /// <summary>
        /// Gets or sets the company name.
        /// </summary>
        /// <value>
        /// The company name.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the owner name.
        /// </summary>
        /// <value>
        /// The owner name.
        /// </value>
        public string OwnerName { get; set; }

        /// <summary>
        /// Gets or sets the dossier name.
        /// </summary>
        /// <value>
        /// The email dossier name.
        /// </value>
        public string DossierName { get; set; }

        /// <summary>
        /// Gets or sets the owner email.
        /// </summary>
        /// <value>
        /// The owner email.
        /// </value>
        public string OwnerEmail { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        public string UserEmail { get; set; }

        /// <summary>
        /// Gets or sets the global placeholders.
        /// </summary>
        /// <value>
        /// The global placeholders.
        /// </value>
        public Dictionary<string, string> GlobalPlaceholders { get; set; }
    }
}
