using LI.BusinessLayer.Logging.Data;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the application usage log data filler.
    /// </summary>
    public interface IApplicationUsageLogDataFiller : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void FillData(ApplicationUsageLog logData);

        #endregion
    }
}
