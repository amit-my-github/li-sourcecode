using LI.Services.DataContracts;

namespace LI.Services.Implementation
{
    /// <summary>
    /// Interface for the document open manager.
    /// </summary>
    public interface IDocumentOpenManager
    {
        #region Methods

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document open response
        /// </returns>
        DocumentOpenResponse GetDocument(DocumentOpenRequest request);

        /// <summary>
        /// Gets the fallback status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Fallback status response
        /// </returns>
        FallbackStatusResponse GetFallbackStatus(DocumentOpenRequest request);

        /// <summary>
        /// Clears the library book cache.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        void ClearLibraryBookCache(string documentId, string subSiteCode);

        /// <summary>
        /// Gets the PDF.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the pdf response</returns>
        PdfResponse GetPdf(PdfRequest request);

        #endregion
    }
}
