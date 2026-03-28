using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{

    /// <summary>
    /// Deactivated knowhow customer class
    /// </summary>
    [DataContract]
    public class DeactivatedKnowhowCustomer
    {
        /// <summary>
        /// Gets or sets the companyName.
        /// </summary>
        /// <value>
        /// The companyName.
        /// </value>
        [DataMember(Order = 1,EmitDefaultValue = false)]
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        [DataMember(Order = 2,EmitDefaultValue = false)]
        public int CompanyId { get; set; }
    }
}
