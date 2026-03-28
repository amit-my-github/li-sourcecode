using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
    /// <summary>
    /// Pdf response class
    /// </summary>
    [DataContract]
    public class PdfResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PdfResponse"/> class.
        /// </summary>
        public PdfResponse()
        {
            FailedIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the data.
        /// </summary>
        /// <value>
        /// The data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        [DataMember]
        public byte[] Data { get; set; }

        /// <summary>
        /// Gets the failed ids.
        /// </summary>
        /// <value>
        /// The failed ids.
        /// </value>
        [DataMember]
        public ICollection<string> FailedIds { get; private set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        [DataMember]
        public string Status { get; set; }

        #endregion
    }
}
