using LI.Services.DataContracts;
using System.ServiceModel;

namespace LI.Services.ServiceContracts
{
    /// <summary>
    /// Interface for the document open service.
    /// </summary>
    [ServiceContract]
    public interface IDocumentOpenService
    {
        #region Methods

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document open response
        /// </returns>
        [OperationContract]
        [FaultContract(typeof(DocumentOpenFault))]
        DocumentOpenResponse GetDocument(DocumentOpenRequest request);

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Fallback status response
        /// </returns>
        [OperationContract]
        [FaultContract(typeof(DocumentOpenFault))]
        FallbackStatusResponse GetFallbackStatus(DocumentOpenRequest request);

        /// <summary>
        /// Clears the library book cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="siteCode">The site code.</param>
        [OperationContract]
        [FaultContract(typeof(DocumentOpenFault))]
        void ClearLibraryBookCache(string documentId, string siteCode);

        /// <summary>
        /// Gets the PDF.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the pdf response</returns>
        [OperationContract]
        [FaultContract(typeof(DocumentOpenFault))]
        PdfResponse GetPdf(PdfRequest request);

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>
        /// Returns Health status
        /// </returns>
        [OperationContract]
        [FaultContract(typeof(DocumentOpenFault))]
        HealthStatus CheckHealth();

        #endregion
    }
}
