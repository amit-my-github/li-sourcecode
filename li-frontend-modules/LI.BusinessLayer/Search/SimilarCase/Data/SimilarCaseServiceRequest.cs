using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SimilarCase.Data
{
    /// <summary>
    /// Similar case service request class
    /// </summary>
    public class SimilarCaseServiceRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SimilarCaseServiceRequest"/> class.
        /// </summary>
        public SimilarCaseServiceRequest()
        {
            ChunkIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        [JsonIgnore]
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        [JsonIgnore]
        public int Rows { get; set; }

        /// <summary>
        /// Gets or sets the source document identifier.
        /// </summary>
        /// <value>
        /// The source document identifier.
        /// </value>
        [JsonProperty("sourceDocumentId")]
        public string SourceDocumentId { get; set; }

        /// <summary>
        /// Gets the chunk ids.
        /// </summary>
        /// <value>
        /// The chunk ids.
        /// </value>
        [JsonProperty("chunkIds")]
        public ICollection<string> ChunkIds { get; private set; }

        #endregion
    }
}
