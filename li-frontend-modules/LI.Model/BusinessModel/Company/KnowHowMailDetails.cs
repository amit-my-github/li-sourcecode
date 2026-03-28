using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Knowhow mail details class
    /// </summary>
    public class KnowhowMailDetails
    {
        /// <summary>
        /// Gets or sets the name of the contact person.
        /// </summary>
        /// <value>
        /// The name of the contact person.
        /// </value>
        public string ContactPersonName { get; set; }

        /// <summary>
        /// Gets or sets the contact person email.
        /// </summary>
        /// <value>
        /// The contact person email.
        /// </value>
        public string ContactPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the contact person telephone.
        /// </summary>
        /// <value>
        /// The contact person telephone.
        /// </value>
        public string ContactPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the name of the technical person.
        /// </summary>
        /// <value>
        /// The name of the technical person.
        /// </value>
        public string TechnicalPersonName { get; set; }

        /// <summary>
        /// Gets or sets the technical person email.
        /// </summary>
        /// <value>
        /// The technical person email.
        /// </value>
        public string TechnicalPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the technical person telephone.
        /// </summary>
        /// <value>
        /// The technical person telephone.
        /// </value>
        public string TechnicalPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the name of the registration.
        /// </summary>
        /// <value>
        /// The name of the registration.
        /// </value>
        public string RegistrationName { get; set; }

        /// <summary>
        /// Gets or sets the registration code.
        /// </summary>
        /// <value>
        /// The registration code.
        /// </value>
        public string RegistrationCode { get; set; }

        /// <summary>
        /// Gets or sets the note.
        /// </summary>
        /// <value>
        /// The note.
        /// </value>
        public string Note { get; set; }

        /// <summary>
        /// Gets or sets the synchronize program download path.
        /// </summary>
        /// <value>
        /// The synchronize program download path.
        /// </value>
        public string SyncProgramDownloadPath { get; set; }

        /// <summary>
        /// Gets or sets the knowhow customer integration data.
        /// </summary>
        /// <value>
        /// The knowhow customer integration data.
        /// </value>
        public ICollection<KnowhowCustomerIntegrationData> KnowhowCustomerIntegrationData { get; set; }
    }
}