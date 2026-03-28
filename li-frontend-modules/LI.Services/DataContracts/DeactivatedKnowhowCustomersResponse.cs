using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Knowhow company response class
    /// </summary>
    [DataContract]
    public class DeactivatedKnowhowCustomersResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeactivatedKnowhowCustomersResponse"/> class.
        /// </summary>
        public DeactivatedKnowhowCustomersResponse()
        {
            DeactivatedKnowhowCustomers = new List<DeactivatedKnowhowCustomer>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [DataMember(Order = 1,EmitDefaultValue = false)]
        public string Message { get; set; }

        /// <summary>
        /// Gets the deactivated knowhow customers.
        /// </summary>
        /// <value>
        /// The deactivated knowhow customers.
        /// </value>
        [DataMember(Order = 2,EmitDefaultValue = false)]
        public ICollection<DeactivatedKnowhowCustomer> DeactivatedKnowhowCustomers { get; private set; }

        #endregion
    }
}
