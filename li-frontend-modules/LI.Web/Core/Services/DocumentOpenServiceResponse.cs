using LI.Web.Services.DocumentOpen;

namespace LI.Web.Core.Services
{
    /// <summary>
    /// Document open service response class
    /// </summary>
    public class DocumentOpenServiceResponse
    {
        #region Property

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public DocumentOpenResponse Response { get; set; }

        /// <summary>
        /// Gets or sets the redirect URL on error.
        /// </summary>
        /// <value>
        /// The redirect URL on error.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string RedirectUrlOnError { get; set; }

        /// <summary>
        /// Gets or sets the error identifier.
        /// </summary>
        /// <value>
        /// The error identifier.
        /// </value>
        public string ErrorId { get; set; }

        #endregion
    }
}