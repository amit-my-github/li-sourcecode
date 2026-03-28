using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness box response class
    /// </summary>
    public class AwarenessBoxResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessBoxResponse"/> class.
        /// </summary>
        public AwarenessBoxResponse()
        {
            ResultDocuments = new List<SearchV2.Document>();
        }

        #endregion

        #region Properties 

        /// <summary>
        /// Gets or sets the result documents.
        /// </summary>
        /// <value>
        /// The result documents.
        /// </value>
        public ICollection<SearchV2.Document> ResultDocuments { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        #endregion
    }
}