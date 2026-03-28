using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Home page Rss feed Repository class
    /// </summary>
    public class HomepageTemplateRssRepository : RepositoryBase, IHomepageTemplateRssRepository
    {

        #region Method

        /// <summary>
        /// Determines whether the specified user identifier's URL already exist
        /// </summary>
        /// <param name="urlFeed">The URL feed.</param>
        /// <param name="rssFeedId">The RSS feed identifier.</param>
        /// <returns>
        ///   <c>true</c> if URL already exist for the specified user identifier; otherwise <c>false</c>.
        /// </returns>
        public bool IsUrlAlreadyExist(string urlFeed, int? rssFeedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateRssFeeds.Count(item => item.FeedUrl.Equals(urlFeed) && item.HomepageTemplateId == rssFeedId) > 0;
            }
        }

        /// <summary>
        /// Save RSS feed
        /// </summary>
        /// <param name="rssFeedData">The RSS feed identifier.</param>
        /// <returns>
        /// Return true is saved else false
        /// </returns>
        public void Save(HomepageTemplateRssFeed rssFeedData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var rssFeed = ctx.HomepageTemplateRssFeeds.FirstOrDefault(x => x.Id.Equals(rssFeedData.Id));
                if (rssFeed != null)
                {
                    rssFeed.FeedUrl = rssFeedData.FeedUrl;
                    rssFeed.MaxFeed = rssFeedData.MaxFeed;
                    rssFeed.Name = rssFeedData.Name;
                }
                else
                {
                    ctx.HomepageTemplateRssFeeds.Add(rssFeedData);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the RSS feeds count.
        /// </summary>
        /// <param name="homepageTemplateId">The user identifier.</param>
        /// <returns>
        /// Total number of RSS feeds
        /// </returns>
        public int GetRssFeedsCount(int? homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateRssFeeds.Count(item => item.HomepageTemplateId == homepageTemplateId);
            }
        }

        /// <summary>
        /// Gets the homepage template Rss list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template customFilter DTO list with alert data
        /// </returns>
        public ICollection<HomepageTemplateRssFeedDTO> GetRssFeeds(int? homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var responseData = new List<HomepageTemplateRssFeedDTO>();
                var rsssFilters = (from hta in ctx.HomepageTemplateRssFeeds
                                     where hta.HomepageTemplateId == homepageTemplateId
                                     select new HomepageTemplateRssFeedDTO { HomepageTemplateId = hta.HomepageTemplateId,Name = hta.Name,Id = hta.Id }).ToList();
                if (rsssFilters.Count > 0)
                {
                    responseData.AddRange(rsssFilters.Select(item => new HomepageTemplateRssFeedDTO { Id=item.Id, HomepageTemplateId = item.HomepageTemplateId, Name = item.Name }));
                }
                return responseData;
            }
        }

        /// <summary>
        /// Deletes the homepage template Rss.
        /// </summary>
        /// <param name="id">The homepage template Rss identifier.</param>
        public void Delete(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateRssFilterItem = ctx.HomepageTemplateRssFeeds.FirstOrDefault(c => c.Id == id);
                if ((homepageTemplateRssFilterItem == null)) return;
                ctx.HomepageTemplateRssFeeds.Remove(homepageTemplateRssFilterItem);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the homepage template rss list by template identifier.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of HomepageTemplateRssFeedDTO
        /// </returns>
        public ICollection<HomepageTemplateRssFeedDTO> GetRssFeedsByTemplateId(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from hs in ctx.HomepageTemplateRssFeeds
                        where hs.HomepageTemplateId == homepageTemplateId
                        select new HomepageTemplateRssFeedDTO { Id = hs.Id, HomepageTemplateId = hs.HomepageTemplateId,FeedUrl = hs.FeedUrl,MaxFeed = hs.MaxFeed}).ToList();
            }
        }

          /// <summary>
        /// Deletes by company identifier.HomepageTemplateSource
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateRssFeed WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateRssFeed WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN(select CompID from AppUser where UserID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
