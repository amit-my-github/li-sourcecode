using System.Collections.Specialized;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Interface for the text search auto complete suggestions reader.
    /// </summary>
    public interface ITextSearchAutoCompleteSuggestionsReader : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Downloads the data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="timeout">The timeout in milliseconds.</param>
        /// <param name="parameters">The configuration parameter.</param>
        /// <returns>
        /// Returns JSON string
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        string DownloadData(string requestUrl, int? timeout, NameValueCollection parameters);

        #endregion
    }
}
