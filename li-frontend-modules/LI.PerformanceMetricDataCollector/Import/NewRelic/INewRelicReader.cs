namespace LI.PerformanceMetricDataCollector.Import.NewRelic
{
    /// <summary>
    /// New relic reader class
    /// </summary>
    public interface INewRelicReader
    {
        #region Methods

        /// <summary>
        /// Downloads the data.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="query">The query.</param>
        /// <param name="apiKey">The API key.</param>
        /// <returns>Return Json string</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "api")]
        string DownloadData(string requestUrl, string query, string apiKey);

        #endregion
    }
}