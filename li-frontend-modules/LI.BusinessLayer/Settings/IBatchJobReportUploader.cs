using LI.Model.BusinessModel.Settings;

namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for batch job report uploader class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBatchJobReportUploader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Uploads the specified batch job report details.
        /// </summary>
        /// <param name="batchJobReportDetails">The batch job report details.</param>
        /// <returns>
        /// Returns the status as true if file has been uploaded otherwise false.
        /// </returns>
        bool Upload(BatchJobReportDetails batchJobReportDetails);

        #endregion
    }
}
