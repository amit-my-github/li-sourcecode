using AutoMapper;
using LI.Core.Common.Constants;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Entity;
using LI.Logging.Log4NetLogger;
using LI.BusinessLayer.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using LI.BusinessLayer.Configuration;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{ 
    /// <summary>
    /// Home Page Rss feeds Manager class
    /// </summary>
    public class HomepageTemplateRssManager: BusinessBase, IHomepageTemplateRssManager
    {

        #region Member variables

        /// <summary>
        /// The homepage RSS feed repository
        /// </summary>
        private readonly IHomepageTemplateRssRepository _homepageTemplateRssRepository;

        /// <summary>
        /// The RSS feed downloader
        /// </summary>
        private readonly IRssFeedDownloader _rssFeedDownloader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageRssFeedsManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageRssFeedRepository">The home page RSS feed repository.</param>
        /// <param name="rssFeedDownloader">The rssFeedDownloader class</param>
        public HomepageTemplateRssManager(string subSiteCode, IHomepageTemplateRssRepository homepageRssFeedRepository, IRssFeedDownloader rssFeedDownloader)
        {
            _homepageTemplateRssRepository = homepageRssFeedRepository;
            _rssFeedDownloader = rssFeedDownloader;
            SubSiteCode = subSiteCode;
        }

        #endregion

        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data for saving.</param>
        /// <returns>
        /// Success if saved else another message
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string Save(HomepageRssFeedTemplateRequest requestData)
        {
            var status = string.Empty;
            if (requestData != null)
            {
                try
                {
                    GetRssDocument(requestData.FeedUrl);
                }
                catch (Exception ex)
                {
                    status = ResponseStatus.InError;
                    ApplicationLogManager.Logger.Error(ex + UsageLoggingControlCharacters.Linefeed + "Feed URL:" + requestData.FeedUrl);
                }
                if (string.IsNullOrWhiteSpace(status))
                {
                    if (!_homepageTemplateRssRepository.IsUrlAlreadyExist(requestData.FeedUrl, requestData.HomepageTemplateId))
                    {
                        if (_homepageTemplateRssRepository.GetRssFeedsCount(requestData.HomepageTemplateId) < ConfigurationParameter.MaxRssFeedOnHomepage)
                        {
                            var rssFeedDetail = Mapper.Map<HomepageRssFeedTemplateRequest, HomepageTemplateRssFeed>(requestData);
                            _homepageTemplateRssRepository.Save(rssFeedDetail);
                            status = ResponseStatus.Success;
                        }
                        else
                        {
                            status = ResponseStatus.RssMaximumLimitReached;
                        }
                    }
                    else
                    {
                        status = ResponseStatus.RssFeedUrlAlreadyExist;
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the homepage template Rss list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template awareness list response model list
        /// </returns>
        public ICollection<HomepageTemplateRssListResponse> GetRssFeeds(int? homepageTemplateId)
        {
            var response = new List<HomepageTemplateRssListResponse>();
            var rssFeedItems = _homepageTemplateRssRepository.GetRssFeeds(homepageTemplateId);
            if (rssFeedItems != null && rssFeedItems.Count > 0)
            {
                response.AddRange(rssFeedItems.Select(rssItem => new HomepageTemplateRssListResponse { Id = rssItem.Id, HomepageTemplateId = rssItem.HomepageTemplateId, Name = rssItem.Name}).OrderBy(a => a.Name));
            }
            return response;
        }

        /// <summary>
        /// Deletes the homepage template rss.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        public string Delete(HomepageRssFeedTemplateRequest requestData)
        {
            if (requestData != null)
            {
                _homepageTemplateRssRepository.Delete(requestData.Id);
            }
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the RSS document.
        /// </summary>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns>Rss document</returns>
        // ReSharper disable once UnusedMethodReturnValue.Local
        private void GetRssDocument(string feedUrl)
        {
            if (!string.IsNullOrWhiteSpace(feedUrl))
            {
                if (feedUrl.Trim().IndexOf("feed://", StringComparison.Ordinal) > -1)
                {
                    feedUrl = feedUrl.Trim().Replace("feed://", "http://");
                }
                _rssFeedDownloader.Download(feedUrl);
            }
        }
    }
}
