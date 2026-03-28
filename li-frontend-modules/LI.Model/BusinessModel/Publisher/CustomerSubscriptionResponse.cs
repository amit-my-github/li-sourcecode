using System.Collections.Generic;

namespace LI.Model.BusinessModel.Publisher
{
    /// <summary>
    /// Customer subscription response class
    /// </summary>
    public class CustomerSubscriptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerSubscriptionResponse"/> class.
        /// </summary>
        public CustomerSubscriptionResponse()
        {
            Customers = new List<Customer>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the customers.
        /// </summary>
        /// <value>
        /// The customers.
        /// </value>
        public ICollection<Customer> Customers { get; private set; }

        #endregion
    }
}
