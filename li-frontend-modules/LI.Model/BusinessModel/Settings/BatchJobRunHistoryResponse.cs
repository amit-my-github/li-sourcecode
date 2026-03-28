using System.Collections.Generic;

namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Batch job run history response class.
    /// </summary>
    public class BatchJobRunHistoryResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchJobRunHistoryResponse"/> class.
        /// </summary>
        public BatchJobRunHistoryResponse()
        {
            BatchJobRunDetails = new List<BatchJobRunData>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <value>
        /// The batch job run details.
        /// </value>
        public ICollection<BatchJobRunData> BatchJobRunDetails { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        /// <summary>
        /// Gets or sets the batch job code.
        /// </summary>
        /// <value>
        /// The batch job code.
        /// </value>
        public string BatchJobCode { get; set; }

        #endregion
    }
}
