namespace LI.BusinessLayer.Document.Decaf
{
    /// <summary>
    /// An interface for decisions, claims, arguments and facts related information reader.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IDecafReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Downloads the data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="token"></param>
        /// <returns>Return JSON string..</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        string DownloadData(string requestUrl, string token);

        /// <summary>
        /// Gets the authentication token.
        /// </summary>
        /// <returns>
        /// Returns the token.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        string GetAccessToken();

        #endregion
    }
}