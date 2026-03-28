using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Home page Rss feed Repository class
    /// </summary>
    public class HomepageRssFeedRepository : RepositoryBase, IHomepageRssFeedRepository
    {
        #region Method

        /// <summary>
        /// Determines whether the specified user identifier's URL already exist
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="urlFeed">The URL feed.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>
        ///   <c>true</c> if URL already exist for the specified user identifier; otherwise <c>false</c>.
        /// </returns>
        public bool IsUrlAlreadyExist(int userId, string urlFeed, int rssFeedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageRssFeeds.Count(item => item.UserId.Equals(userId) && item.FeedUrl.Equals(urlFeed) && item.Id != rssFeedId) > 0;
            }
        }

        /// <summary>
        /// Gets the RSS feeds count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Total number of RSS feeds
        /// </returns>
        public int GetRssFeedsCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageRssFeeds.Count(item => item.UserId.Equals(userId));
            }
        }

        /// <summary>
        /// Save RSS feed
        /// </summary>
        /// <param name="rssFeedData">The RSS feed identifier.</param>
        /// <returns>
        /// Return true is saved else false
        /// </returns>
        public void Save(HomepageRssFeed rssFeedData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedData.Id) && x.UserId.Equals(rssFeedData.UserId));
                if (rssFeed != null)
                {
                    rssFeed.FeedUrl = rssFeedData.FeedUrl;
                    rssFeed.MaxFeed = rssFeedData.MaxFeed;
                    rssFeed.Name = rssFeedData.Name;
                    rssFeed.LastFailureOn = null;
                    rssFeed.FailureCount = 0;
                    rssFeed.IsEnabled = true;
                }
                else
                {
                    rssFeedData.IsEnabled = true;
                    ctx.HomepageRssFeeds.Add(rssFeedData);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Delete RSS feed
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>Return true</c> if RSS exist for the specified user identifier; otherwise <c>false</c>.
        /// </returns>
        public bool DeleteRssFeedById(int rssFeedId, int userId)
        {
            var status = false;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedId) && x.UserId.Equals(userId));
                if (rssFeed != null)
                {
                    ctx.HomepageRssFeeds.Remove(rssFeed);
                    ctx.SaveChanges();
                    status = true;
                }
            }
            return status;
        }

        /// <summary>
        /// Update the last checked date of RSS feed.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        public void UpdateRssLastCheckOnDate(int rssFeedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedId));
                if (rssFeed != null)
                {
                    rssFeed.LastCheckOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Get all the RSS feeds with respect to userId
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return Collections of HomepageRssFeedDTO
        /// </returns>
        public ICollection<HomepageRssFeedDTO> GetRssFeed(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageRssFeeds.Where(x => x.UserId.Equals(userId)).Select(item => new HomepageRssFeedDTO() { Id = item.Id, FeedUrl = item.FeedUrl, LastCheckOn = item.LastCheckOn, MaxFeed = item.MaxFeed, Name = item.Name, FailureCount = item.FailureCount, LastFailureOn = item.LastFailureOn, IsEnabled = item.IsEnabled }).ToList();
            }
        }

        /// <summary>
        /// Gets the RSS feed detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>Returns the detail of RSS feed w.r.t user identifier and RSS feed identifier</returns>
        public HomepageRssFeedDTO GetRssFeedDetail(int userId, int rssFeedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageRssFeeds.Where(x => x.UserId.Equals(userId) && x.Id.Equals(rssFeedId)).Select(item => new HomepageRssFeedDTO() { FeedUrl = item.FeedUrl, MaxFeed = item.MaxFeed, Name = item.Name }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the RSS feeds by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteRssFeedsByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeeds = ctx.HomepageRssFeeds.Where(x => x.UserId.Equals(userId)).ToList();
                foreach (var feed in rssFeeds)
                {
                    if (feed != null)
                    {
                        ctx.HomepageRssFeeds.Remove(feed);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the RSS feeds by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteRssFeedsByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageRssFeed WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the RSS feeds by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteRssFeedsByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageRssFeed WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Adds the rss link on homepage from template.
        /// </summary>
        /// <param name="userIds">The userIds identifier.</param>
        /// <param name="feedUrl">The FeedUrl identifier.</param>
        /// <param name="maxFeed">The MaxFeed identifier.</param>
        /// <param name="name">The MaxFeed identifier.</param>
        /// <param name="maxLimitForRss">The maximum limit for rss.</param>
        public void AddRssLinkOnHomepageFromTemplate(ICollection<int> userIds, string feedUrl, int maxFeed, string name, int maxLimitForRss)
        {
            if (userIds != null && userIds.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var countData = ctx.HomepageRssFeeds.Where(x => userIds.Contains(x.UserId)).GroupBy(x => x.UserId).Select(g => new HomepageRssFeedDTO { UserId = g.Key, Count = g.Count() }).ToList();
                    var rssDetails = GetRssDetails(userIds, feedUrl);
                    foreach (var userIdValue in userIds)
                    {
                        if (countData.Count > 0 && countData.Exists(x => x.UserId == userIdValue && x.Count >= maxLimitForRss))
                        {
                            continue;
                        }
                        var rssDetail = rssDetails.FirstOrDefault(x => x.UserId == userIdValue);
                        if (rssDetail == null)
                        {
                            var homepageRss = new HomepageRssFeed { FeedUrl = feedUrl, UserId = userIdValue, MaxFeed = maxFeed, Name = name, LastCheckOn = DateTime.Now };
                            ctx.HomepageRssFeeds.Add(homepageRss);
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the RSS details.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns>Return Rss details</returns>
        private static ICollection<HomepageRssFeed> GetRssDetails(ICollection<int> userIds, string feedUrl)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageRssFeeds.Where(x => userIds.Contains(x.UserId) && x.FeedUrl == feedUrl).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Updates the last failure of RSS feed.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        public void UpdateRssLastFailure(int rssFeedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedId));
                if (rssFeed != null && (rssFeed.LastFailureOn == null || DateTime.UtcNow.Subtract(rssFeed.LastFailureOn.Value.ToUniversalTime()).TotalHours >= 12))
                {
                    rssFeed.LastFailureOn = DateTime.Now;
                    rssFeed.FailureCount = rssFeed.FailureCount + 1;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Resets the RSS failure.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        public void ResetRssFailure(int rssFeedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedId));
                if (rssFeed != null)
                {
                    rssFeed.LastFailureOn = null;
                    rssFeed.FailureCount = 0;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the failure count.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>
        /// Returns failure count.
        /// </returns>
        public int GetFailureCount(int rssFeedId)
        {
            var count = 0;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedId));
                if (rssFeed != null)
                {
                    count = rssFeed.FailureCount;
                }
            }
            return count;
        }

        /// <summary>
        /// Disables the RSS feed.
        /// </summary>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        public void DisableRssFeed(int rssFeedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedId));
                if (rssFeed != null)
                {
                    rssFeed.IsEnabled = false;
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
