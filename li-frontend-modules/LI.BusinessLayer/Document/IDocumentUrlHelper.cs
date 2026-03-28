namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the i document URL helper.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDocumentUrlHelper : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the redirect url from content viewer service.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns redirect url from content viewer service.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetContentViewerRedirectUrl(string documentId, string url);

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns special feature URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetSpecialFeatureUrl(string documentId, string specialFeatureName);

        #endregion
    }
}