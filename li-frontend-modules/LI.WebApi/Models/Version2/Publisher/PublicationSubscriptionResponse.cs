using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Publisher
{
    /// <summary>
    /// Publication subscription response
    /// </summary>
    [DataContract(Name = "Response", Namespace = ApiNamespace.ModelPrefix + "Version2/Publisher")]
    public class PublicationSubscriptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationSubscriptionResponse"/> class.
        /// </summary>
        public PublicationSubscriptionResponse()
        {
            PublicationTitles = new List<PublicationTitle>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Total number of publication titles.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        [DataMember(Order = 1)]
        public int Count { get; set; }

        /// <summary>
        /// Name of customer.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        [DataMember(Order = 2)]
        public string CompanyName { get; set; }

        /// <summary>
        /// List of publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        [DataMember(Order = 3)]
        public ICollection<PublicationTitle> PublicationTitles { get; private set; }

        #endregion

    }
}