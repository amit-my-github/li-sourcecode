using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Knowhow request class
    /// </summary>
    public class KnowhowRequest
    {
        /// <summary>
        /// Gets or sets the knowhow customer details.
        /// </summary>
        /// <value>
        /// The knowhow customer details.
        /// </value>
        public KnowhowCustomerData KnowhowCustomerDetails { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the synchronize program registration code identifier.
        /// </summary>
        /// <value>
        /// The synchronize program registration code identifier.
        /// </value>
        public int? SyncProgramRegistrationCodeId { get; set; }

        /// <summary>
        /// Gets or sets the knowhow customer integration data.
        /// </summary>
        /// <value>
        /// The knowhow customer integration data.
        /// </value>
        public ICollection<KnowhowCustomerIntegrationData> KnowhowCustomerIntegrationData { get; set; }

    }
}