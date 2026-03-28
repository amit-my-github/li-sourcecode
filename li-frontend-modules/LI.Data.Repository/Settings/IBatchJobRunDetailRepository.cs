using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Interface for batch job run detail repository class
    /// </summary>
    public interface IBatchJobRunDetailRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns batch job run details.
        /// </returns>
        ICollection<BatchJobRunDetail> GetBatchJobRunDetails(long batchJobId, int startOffset, int pageSize);

        /// <summary>
        /// Gets the total run history count.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns the total run history count.
        /// </returns>
        int GetTotalRunHistoryCount(long batchJobId);

        /// <summary>
        /// Add the specified batch job run detail.
        /// </summary>
        /// <param name="batchJobRunDetail">The batch job run detail.</param>
        /// <returns>
        /// Returns the batch job run detail id.
        /// </returns>
        long Add(BatchJobRunDetail batchJobRunDetail);

        /// <summary>
        /// Updates the specified batch job run detail.
        /// </summary>
        /// <param name="batchJobRunDetail">The batch job run detail.</param>
        void Update(BatchJobRunDetail batchJobRunDetail);

        #endregion
    }
}
