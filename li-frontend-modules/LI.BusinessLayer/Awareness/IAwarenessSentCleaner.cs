using System;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the awareness sent cleaner.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAwarenessSentCleaner : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Cleans up record.
        /// </summary>
        /// <param name="cleanupRecordsTillDateTime">The cleanup records till date time.</param>
        void CleanUpRecord(DateTime cleanupRecordsTillDateTime);

        #endregion
    }
}