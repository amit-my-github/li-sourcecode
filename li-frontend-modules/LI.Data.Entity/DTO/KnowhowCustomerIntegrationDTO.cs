using System;

namespace LI.Data.Entity.DTO
{
    /// <summary>
    /// Knowhow customer integration dto class
    /// </summary>
    /// <seealso cref="KnowhowCustomerIntegration" />
    [Serializable]
    public class KnowhowCustomerIntegrationDTO : KnowhowCustomerIntegration
    {
        /// <summary>
        /// Gets or sets the name of the library system.
        /// </summary>
        /// <value>
        /// The name of the library system.
        /// </value>
        public string LibrarySystemName { get; set; }
    }
}
