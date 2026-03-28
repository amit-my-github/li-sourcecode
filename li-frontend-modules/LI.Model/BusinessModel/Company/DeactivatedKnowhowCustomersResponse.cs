using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Deactivated knowhow customers response class
    /// </summary>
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

        public string Message { get; set; }

        /// <summary>
        /// Gets the deactivated knowhow customers.
        /// </summary>
        /// <value>
        /// The deactivated knowhow customers.
        /// </value>
       public ICollection<DeactivatedKnowhowCustomer> DeactivatedKnowhowCustomers { get; private set; }

        #endregion

    }
}
