using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Document identifier update request class
    /// </summary>
    [DataContract]
    public class DocumentIdUpdateRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentIdUpdateRequest"/> class.
        /// </summary>
        public DocumentIdUpdateRequest()
        {
            DocumentIdMappings = new List<DocumentIdMapping>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the document identifier mappings.
        /// </summary>
        /// <value>
        /// The document identifier mappings.
        /// </value>
        [DataMember]
        public ICollection<DocumentIdMapping> DocumentIdMappings { get; private set; }

        #endregion
    }
}
