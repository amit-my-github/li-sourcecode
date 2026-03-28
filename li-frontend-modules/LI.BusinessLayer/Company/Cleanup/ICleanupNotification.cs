using LI.Data.Entity;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Interface for the company notification mail class.
    /// </summary>
    public interface ICleanupNotification : IBusinessBase
    {
        /// <summary>
        /// Sends the company cleanup notification.
        /// </summary>
        /// <param name="report">The report.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="batchJobDetails">The batch job details.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        bool SendCompanyCleanupNotification(byte[] report, string mode, string fileName, BatchJob batchJobDetails);
    }
}
