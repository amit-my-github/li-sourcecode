using RssToolkit.Rss;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for Download Rss feed
    /// </summary>
    public interface IRssFeedDownloader : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Downloads the RSS document with specified URL
        /// </summary>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns>Return Rss document</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        RssDocument Download(string feedUrl);

        #endregion
    }
}
