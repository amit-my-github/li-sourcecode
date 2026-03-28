namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the external content provider.
    /// </summary>
    public interface IExternalContentProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the content encoding.
        /// </summary>
        /// <value>
        /// The content encoding.
        /// </value>
        string ContentEncoding { get; set; }

        /// <summary>
        /// Gets or sets the absolute URL.
        /// </summary>
        /// <value>
        /// The absolute URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        string AbsoluteUrl { get; set; }

        /// <summary>
        /// Gets or sets the custom exception.
        /// </summary>
        /// <value>
        /// The custom exception.
        /// </value>
        string CustomException { get; set; }

        /// <summary>
        /// Gets or sets the length of the content.
        /// </summary>
        /// <value>
        /// The length of the content.
        /// </value>
        long ContentLength { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        string GetContent(string url);

        #endregion
    }
}
