using LI.BusinessLayer.Document.Data;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document checker.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentChecker : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        string DocumentUrl { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Checks the status.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document check response
        /// </returns>
        DocumentCheckResponse CheckStatus(DocumentCheckRequest request);

        /// <summary>
        /// Gets the URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="documentUrl">The document URL.</param>
        /// <returns>
        /// Returns URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        string GetUrl(string documentId, string documentUrl);

        #endregion
    }
}
