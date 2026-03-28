using LI.WebApi.Core.Constants;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.WebApi.Models.Version2.Publisher
{
    /// <summary>
    /// Publication title
    /// </summary>
    [DataContract(Namespace = ApiNamespace.ModelPrefix + "Version2/Publisher/PublicationTitle")]
    public class PublicationTitle
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationTitle"/> class.
        /// </summary>
        public PublicationTitle()
        {
            PublisherCodes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Name of publication title.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [DataMember(Order = 1)]
        public string Name { get; set; }

        /// <summary>
        /// Code of publication title.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        [DataMember(Order = 2)]
        public string Code { get; set; }

        /// <summary>
        /// List of publisher codes.
        /// </summary>
        /// <value>
        /// The publisher codes.
        /// </value>
        [DataMember(Order = 2)]
        public ICollection<string> PublisherCodes { get; private set; }

        #endregion
    }
}