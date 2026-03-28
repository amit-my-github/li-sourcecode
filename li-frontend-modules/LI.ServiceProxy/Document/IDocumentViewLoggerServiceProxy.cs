using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{

    /// <summary>
    /// Interface for the i document view logger service proxy.
    /// </summary>
    public interface IDocumentViewLoggerServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Documents the view log usage.
        /// </summary>
        /// <param name="request">The request.</param>
        void DocumentViewLogUsage(DocumentViewLoggerRequest request);

        #endregion
    }
}
