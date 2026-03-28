using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Batch job run detail repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IBatchJobRunDetailRepository" />
    public class BatchJobRunDetailRepository : RepositoryBase, IBatchJobRunDetailRepository
    {
        #region Methods

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <returns>
        /// Returns batch job run details.
        /// </returns>
        public ICollection<BatchJobRunDetail> GetBatchJobRunDetails(long batchJobId, int startOffset, int pageSize)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobRunDetails.Where(x => x.BatchJobId == batchJobId).Select(x => x).OrderByDescending(c => c.Id).Skip(startOffset).Take(pageSize).ToList();
            }
        }

        /// <summary>
        /// Gets the total run history count.
        /// </summary>
        /// <param name="batchJobId">The batch job identifier.</param>
        /// <returns>
        /// Returns the total run history count.
        /// </returns>
        public int GetTotalRunHistoryCount(long batchJobId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.BatchJobRunDetails.Count(x => x.BatchJobId == batchJobId);
            }
        }

        /// <summary>
        /// Adds the specified batch job run detail.
        /// </summary>
        /// <param name="batchJobRunDetail">The batch job run detail.</param>
        /// <returns>
        /// Returns the batch job run detail id.
        /// </returns>
        public long Add(BatchJobRunDetail batchJobRunDetail)
        {
            long batchJobRunId = 0;
            if (batchJobRunDetail != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.BatchJobRunDetails.Add(batchJobRunDetail);
                    ctx.SaveChanges();
                    batchJobRunId = batchJobRunDetail.Id;
                }
            }
            return batchJobRunId;
        }

        /// <summary>
        /// Updates the specified batch job run detail.
        /// </summary>
        /// <param name="batchJobRunDetail">The batch job run detail.</param>
        public void Update(BatchJobRunDetail batchJobRunDetail)
        {
            if (batchJobRunDetail != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var batchJobDetails = ctx.BatchJobRunDetails.FirstOrDefault(x => x.Id == batchJobRunDetail.Id);
                    if (batchJobDetails != null)
                    {
                        batchJobDetails.Status = batchJobRunDetail.Status;
                        batchJobDetails.ReportUploadPath = batchJobRunDetail.ReportUploadPath;
                        batchJobDetails.EndTime = batchJobRunDetail.EndTime;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        #endregion

    }
}