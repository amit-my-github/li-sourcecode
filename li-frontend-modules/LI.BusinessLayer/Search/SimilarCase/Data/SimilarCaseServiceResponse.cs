using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SimilarCase.Data
{
    /// <summary>
    /// Similar case service response class
    /// </summary>
    public class SimilarCaseServiceResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SimilarCaseServiceResponse"/> class.
        /// </summary>
        public SimilarCaseServiceResponse()
        {
            DocumentsIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the total documents.
        /// </summary>
        /// <value>
        /// The total documents.
        /// </value>
        [JsonProperty("totalDocuments")]
        public int TotalDocuments { get; set; }

        /// <summary>
        /// Gets the documents ids.
        /// </summary>
        /// <value>
        /// The documents ids.
        /// </value>
        [JsonProperty("documentsIds")]
        public ICollection<string> DocumentsIds { get; private set; }

        #endregion
    }
}
