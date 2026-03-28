using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.PersonalHomepage;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.PersonalHomepage;
using RssToolkit.Rss;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Home Page Rss feeds Manager class
    /// </summary>
    public class HomepageRssFeedsManager : BusinessBase, IHomepageRssFeedsManager
    {
        #region Member variables

        /// <summary>
        /// The homepage RSS feed repository
        /// </summary>
        private readonly IHomepageRssFeedRepository _homepageRssFeedRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The RSS feed downloader
        /// </summary>
        private readonly IRssFeedDownloader _rssFeedDownloader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageRssFeedsManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="homepageRssFeedRepository">The home page RSS feed repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="log">The log.</param>
        /// <param name="rssFeedDownloader">The rssFeedDownloader class</param>
        public HomepageRssFeedsManager(string subSiteCode, IHomepageRssFeedRepository homepageRssFeedRepository, ISubSiteInformation subSiteInformation, ILogger log, IRssFeedDownloader rssFeedDownloader)
        {
            _homepageRssFeedRepository = homepageRssFeedRepository;
            _log = log;
            _subSiteInformation = subSiteInformation;
            _rssFeedDownloader = rssFeedDownloader;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _log.SubSiteCode = subSiteCode;
            _rssFeedDownloader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _rssFeedDownloader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data for saving.</param>
        /// <returns>
        /// Success if saved else another message
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string Save(HomepageRssFeedRequest requestData)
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
                    if (!_homepageRssFeedRepository.IsUrlAlreadyExist(requestData.UserId, requestData.FeedUrl, requestData.Id))
                    {
                        if (_homepageRssFeedRepository.GetRssFeedsCount(requestData.UserId) < ConfigurationParameter.MaxRssFeedOnHomepage)
                        {
                            var rssFeedDetail = Mapper.Map<HomepageRssFeedRequest, HomepageRssFeed>(requestData);
                            _homepageRssFeedRepository.Save(rssFeedDetail);
                            status = ResponseStatus.Success;
                            UsageLogForSave(requestData, requestData.Id == 0 ? EventType.PhpAddNewItem : EventType.PhpEditItem);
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
        /// Deletes the RSS feed.
        /// </summary>
        /// <param name="requestData">The request data for delete.</param>
        /// <returns>
        /// Return delete RSS operation status.
        /// </returns>
        public string Delete(HomepageRssFeedDeleteRequest requestData)
        {
            var status = false;
            if (requestData != null)
            {
                status = _homepageRssFeedRepository.DeleteRssFeedById(requestData.HomepageRssFeedId, requestData.UserId);
                UsageLogForDelete(requestData);
            }
            return status ? ResponseStatus.Success : string.Empty;
        }

        /// <summary>
        /// Gets the RSS feed.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return ICollection of RssFeedResponse
        /// </returns>
        public ICollection<RssFeedResponse> GetRssFeed(int userId)
        {
            var response = new List<RssFeedResponse>();
            var homePageRssFeeds = _homepageRssFeedRepository.GetRssFeed(userId);
            if (homePageRssFeeds.HasItem())
            {
                Parallel.ForEach(homePageRssFeeds, item => ProcessRss(item, response));
            }
            return response.OrderBy(s => s.Title).ToList();
        }

        /// <summary>
        /// Gets the RSS feed detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>Returns the details of RSS feed w.r.t user identifier and RSS feed identifier</returns>
        public RssFeedDetail GetRssFeedDetail(int userId, int rssFeedId)
        {
            if (userId > 0 && rssFeedId > 0)
            {
                var response = _homepageRssFeedRepository.GetRssFeedDetail(userId, rssFeedId);
                return Mapper.Map<Data.Entity.DTO.HomepageRssFeedDTO, RssFeedDetail>(response);
            }
            return null;
        }

        /// <summary>
        /// Gets the formatted RSS feed description.
        /// </summary>
        /// <param name="description">The description.</param>
        /// <returns>Returns Description</returns>
        private static string GetFormattedRssFeedDescription(string description)
        {
            var maxlength = ConfigurationParameter.MaxLengthRssFeedDescription;
            description = description.RemoveHtml();
            return description.Length > maxlength ? string.Format(CultureInfo.InvariantCulture, "{0}{1}", description.Substring(0, maxlength).Trim(), "...") : description;
        }

        /// <summary>
        /// Processes the RSS document.
        /// </summary>
        /// <param name="feed">The feed object of HomepageRssFeedDTO.</param>
        /// <param name="response">ICollection of RssFeedResponse as response</param>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private void ProcessRss(Data.Entity.DTO.HomepageRssFeedDTO feed, ICollection<RssFeedResponse> response)
        {
            var rssFeed = new RssFeedResponse();
            if (feed.IsEnabled)
            {
                var rssFeedDocuments = new List<RssFeedDocument>();
                var newDocumentCount = 0;
                try
                {
                    var rssDocument = GetRssDocument(feed.FeedUrl);
                    rssFeed.Title = !string.IsNullOrWhiteSpace(feed.Name) ? feed.Name : rssDocument.Channel.Title.Trim();
                    rssFeed.Description = rssDocument.Channel.Description.Trim();
                    foreach (var item in rssDocument.Channel.Items.Take(feed.MaxFeed))
                    {
                        var document = new RssFeedDocument();
                        if (!string.IsNullOrWhiteSpace(item.Description))
                        {
                            document.Description = GetFormattedRssFeedDescription(item.Description);
                        }
                        document.Title = item.Title;
                        document.Link = item.Link;
                        document.PublishedDate = item.PubDateParsed;
                        if (!feed.LastCheckOn.HasValue && item.PubDateParsed >= DateTime.Today)
                        {
                            newDocumentCount++;
                        }
                        else if (feed.LastCheckOn.HasValue && item.PubDateParsed > feed.LastCheckOn.Value)
                        {
                            newDocumentCount++;
                        }
                        rssFeedDocuments.Add(document);
                    }
                    rssFeed.NewResultCount = newDocumentCount;
                    rssFeed.Documents = rssFeedDocuments;
                    rssFeed.Id = feed.Id;
                    rssFeed.Status = ResponseStatus.Success;
                    _homepageRssFeedRepository.UpdateRssLastCheckOnDate(feed.Id);
                    _homepageRssFeedRepository.ResetRssFailure(feed.Id);
                }
                catch (Exception ex)
                {
                    rssFeed.Id = feed.Id;
                    rssFeed.Status = ResponseStatus.InError;
                    _homepageRssFeedRepository.UpdateRssLastFailure(feed.Id);
                    if (_homepageRssFeedRepository.GetFailureCount(feed.Id) >= 3)
                    {
                        _homepageRssFeedRepository.DisableRssFeed(feed.Id);
                        ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "The RSS feed with Id {0} has been marked as disabled due to feed download failures happened multiple times.", feed.Id));
                        rssFeed.Status = ResponseStatus.RssFeedUnavailable;
                    }
                    else
                    {
                        ApplicationLogManager.Logger.Error(ex + UsageLoggingControlCharacters.Linefeed + "Feed URL:" + feed.FeedUrl);
                    }
                }
            }
            else
            {
                rssFeed.Id = feed.Id;
                rssFeed.Status = ResponseStatus.RssFeedUnavailable;
            }
            response.Add(rssFeed);
        }

        /// <summary>
        /// Gets the RSS document.
        /// </summary>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns>Rss document</returns>
        private RssDocument GetRssDocument(string feedUrl)
        {
            RssDocument rss = null;
            if (!string.IsNullOrWhiteSpace(feedUrl))
            {
                if (feedUrl.Trim().IndexOf("feed://", StringComparison.Ordinal) > -1)
                {
                    feedUrl = feedUrl.Trim().Replace("feed://", "http://");
                }
                rss = _rssFeedDownloader.Download(feedUrl);
            }
            return rss;
        }

        /// <summary>
        /// Save the application usage log after saving RSS feed
        /// </summary>
        /// <param name="requestData">requested data for save</param>
        /// <param name="eventType">Type of the event.</param>
        private void UsageLogForSave(HomepageRssFeedRequest requestData, int eventType)
        {
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = eventType,
                UserId = requestData.UserId,
                CompanyId = requestData.CompanyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Rss, requestData.FeedUrl),
                Timestamp = DateTime.Now,
                Department = requestData.Department,
                FunctionArea = requestData.FunctionArea,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Save the application usage log after deleting RSS feed
        /// </summary>
        /// <param name="requestData">requested data for delete</param>
        private void UsageLogForDelete(HomepageRssFeedDeleteRequest requestData)
        {
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = EventType.PhpRemoveItem,
                UserId = requestData.UserId,
                CompanyId = requestData.CompanyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Rss, Convert.ToString(requestData.HomepageRssFeedId, CultureInfo.InvariantCulture)),
                Timestamp = DateTime.Now,
                Department = requestData.Department,
                FunctionArea = requestData.FunctionArea,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        #endregion
    }
}