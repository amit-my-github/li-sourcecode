using LI.Model.BusinessModel.Source;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Interface for the visited source logger.
    /// </summary>
    public interface IVisitedSourceLogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Logs the usage for visited source.
        /// </summary>
        /// <param name="request">The request.</param>
        void LogUsageForVisitedSource(VisitedSourceLoggerRequest request);

        #endregion
    }
}
