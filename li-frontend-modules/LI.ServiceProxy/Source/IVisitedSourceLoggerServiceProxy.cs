using LI.Model.BusinessModel.Source;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Interface for the visited source logger service proxy.
    /// </summary>
    public interface IVisitedSourceLoggerServiceProxy : IServiceProxyBase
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
