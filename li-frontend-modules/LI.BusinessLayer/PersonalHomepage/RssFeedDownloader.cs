using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using RssToolkit.Rss;
using System;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// class for download Rss feed document
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class RssFeedDownloader : BusinessBase, IRssFeedDownloader
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="RssFeedDownloader" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public RssFeedDownloader(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion region

        #region Method

        /// <summary>
        /// Downloads the RSS document with specified URL
        /// </summary>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns>
        /// Return Rss document
        /// </returns>

        public RssDocument Download(string feedUrl)
        {
            RssConfiguration.RequestTimeout = ConfigurationParameter.RssRequestTimeout;
            RssConfiguration.TempDirectoryBasePath = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.TempDirectoryBasePath, SubSiteCode);
            return RssDocument.Load(new Uri(feedUrl));
        }

        #endregion region
    }
}
