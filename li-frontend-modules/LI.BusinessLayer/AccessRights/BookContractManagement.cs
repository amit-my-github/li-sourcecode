using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Settings;
using System;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Book contract management class.
    /// </summary>
    public class BookContractManagement : BusinessBase, IBookContractManagement
    {
        #region Member variables

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The book access manager
        /// </summary>
        private readonly IBookAccessManager _bookAccessManager;

        /// <summary>
        /// The book collection access manager
        /// </summary>
        private readonly IBookCollectionAccessManager _bookCollectionAccessManager;


        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookContractManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookAccessManager">The book access manager.</param>
        /// <param name="bookCollectionAccessManager">The book collection access manager.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        public BookContractManagement(string subSiteCode, IBookAccessManager bookAccessManager, IBookCollectionAccessManager bookCollectionAccessManager, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager)
        {
            _batchJobProvider = batchJobProvider;
            _batchJobManager = batchJobManager;
            _bookAccessManager = bookAccessManager;
            _bookCollectionAccessManager = bookCollectionAccessManager;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _batchJobProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
            _bookAccessManager.SubSiteCode = subSiteCode;
            _bookCollectionAccessManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _bookAccessManager.UiCultureCode = uiCultureCode;
            _bookCollectionAccessManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Applies the book contract.
        /// </summary>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string ApplyBookContract()
        {
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BookContract
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (_batchJobProvider.GetStatus(BatchJobCodes.BookContract))
            {
                var BookAccessStatus = _bookAccessManager.ApplyBookAccess(batchJobRunData);
                var bookCollectionAccessStatus = _bookCollectionAccessManager.ApplyLibraryBookCollectionAccess();
                var batchJobRunDetailStatus = string.Equals(BookAccessStatus, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(bookCollectionAccessStatus, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                    ? BatchJobExecutionStatus.Success
                    : BatchJobExecutionStatus.Failed;
                UpdateBatchJobExecutionDetails(batchJobRunData, batchJobRunDetailStatus);
                if (string.Equals(BookAccessStatus, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(bookCollectionAccessStatus, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return ResponseStatus.Success;
                }
                return !string.IsNullOrWhiteSpace(BookAccessStatus) ? BookAccessStatus : ResponseStatus.NoDataFound;
            }
            UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Inactive);
            return ResponseStatus.BatchJobNotActive;
        }

        /// <summary>
        /// Updates the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <param name="batchJobExecutionStatus">The batch job execution status.</param>
        private void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData, string batchJobExecutionStatus)
        {
            batchJobRunData.Status = batchJobExecutionStatus;
            batchJobRunData.EndTime = DateTime.Now;
            _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
        }

        #endregion
    }
}