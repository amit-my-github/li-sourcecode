using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Publisher
{
    /// <summary>
    /// Customer subscription response
    /// </summary>
    [DataContract(Name = "Response", Namespace = ApiNamespace.ModelPrefix + "Version2/Publisher")]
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
        /// Total number of customers.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 1)]
        public int Count { get; set; }

        /// <summary>
        /// List of customers.
        /// </summary>
        /// <value>
        /// The customers.
        /// </value>
        [DataMember(Order = 2)]
        public ICollection<Customer> Customers { get; private set; }

        #endregion
    }
}