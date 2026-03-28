using LI.BusinessLayer.Logging.Data;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the source data filler.
    /// </summary>
    public interface ISourceDataFiller : IBusinessBase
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
