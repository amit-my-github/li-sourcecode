using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{

    /// <summary>
    /// Document identifier mapping class
    /// </summary>
    [DataContract]
    public class DocumentIdMapping
    {
        #region Properties

        /// <summary>
        /// Gets or sets the old identifier.
        /// </summary>
        /// <value>
        /// The old identifier.
        /// </value>
        [DataMember]
        public string OldId { get; set; }

        /// <summary>
        /// Creates new id.
        /// </summary>
        /// <value>
        /// The new identifier.
        /// </value>
        [DataMember]
        public string NewId { get; set; }

        #endregion
    }
}
