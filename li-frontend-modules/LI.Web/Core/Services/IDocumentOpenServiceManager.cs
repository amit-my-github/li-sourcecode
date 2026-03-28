using LI.Web.Services.DocumentOpen;

namespace LI.Web.Core.Services
{
    /// <summary>
    /// Interface for the document open service manager.
    /// </summary>
    public interface IDocumentOpenServiceManager
    {
        #region Methods

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchFrom">The search from.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Fallback status response
        /// </returns>
        FallbackStatusResponse GetFallbackStatus(DocumentOpenRequest request, string searchFrom, string searchText);

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="searchFrom">The search from.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Document open response
        /// </returns>
        DocumentOpenServiceResponse GetDocument(DocumentOpenRequest request, string searchFrom, string searchText);

        /// <summary>
        /// Gets the PDF.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns export pdf response</returns>
        ExportPdfServiceResponse GetPdf(PdfRequest request);

        /// <summary>
        /// Checks the health.
        /// </summary>
        /// <returns>
        /// Return wcf service dependencies health status 
        /// </returns>
        HealthStatus CheckHealth();

        /// <summary>
        /// Clears the digibieb cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="siteCode">The site code.</param>
        void ClearDigibiebCache(string documentId, string siteCode);

        #endregion
    }
}
