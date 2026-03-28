using LI.WebApi.Core.Constants;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Publisher
{
    /// <summary>
    /// Customer
    /// </summary>
    [DataContract(Namespace = ApiNamespace.ModelPrefix + "Version2/Publisher/Customer")]
    public class Customer
    {
        /// <summary>
        /// Customer identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [DataMember(Order = 1)]
        public int Id { get; set; }

        /// <summary>
        /// Name of customer.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [DataMember(Order = 2)]
        public string Name { get; set; }
    }
}