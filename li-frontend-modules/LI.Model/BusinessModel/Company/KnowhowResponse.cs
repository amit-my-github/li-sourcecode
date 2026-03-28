using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Knowhow response class
    /// </summary>
    public class KnowhowResponse
    {
        /// <summary>
        /// Gets or sets the knowhow customer details.
        /// </summary>
        /// <value>
        /// The knowhow customer details.
        /// </value>
        public KnowhowCustomerData KnowhowCustomerDetails { get; set; }
        
        /// <summary>
        /// Gets or sets the knowhow customer integration list.
        /// </summary>
        /// <value>
        /// The knowhow customer integration list.
        /// </value>
        public ICollection<KnowhowCustomerIntegrationData> KnowhowCustomerIntegrationList { get; set; }

        /// <summary>
        /// Gets or sets the synchronize program registration list.
        /// </summary>
        /// <value>
        /// The synchronize program registration list.
        /// </value>
        public ICollection<SyncProgramRegistrationData> SyncProgramRegistrationList { get; set; }

        /// <summary>
        /// Gets or sets the knowhow library system list.
        /// </summary>
        /// <value>
        /// The knowhow library system list.
        /// </value>
        public Dictionary<int, string> KnowhowLibrarySystemList { get; set; }

        /// <summary>
        /// Gets or sets the synchronize program registration code identifier.
        /// </summary>
        /// <value>
        /// The synchronize program registration code identifier.
        /// </value>
        public int? SyncProgramRegistrationCodeId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

    }
}