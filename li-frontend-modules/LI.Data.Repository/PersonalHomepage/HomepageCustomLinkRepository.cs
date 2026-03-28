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
    /// Custom link repository class
    /// </summary>
    public class HomepageCustomLinkRepository : RepositoryBase, IHomepageCustomLinkRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the custom links by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageCustomLink WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the custom links by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageCustomLink WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customLinks = ctx.HomepageCustomLinks.Where(x => x.UserId == userId).ToList();
                foreach (var customLink in customLinks.Where(customLink => customLink != null))
                {
                    ctx.HomepageCustomLinks.Remove(customLink);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the custom links by custom link identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns true if deleted else false</returns>
        public bool DeleteByCustomLinkId(int userId, long customLinkId)
        {
            var status = false;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customLink = ctx.HomepageCustomLinks.FirstOrDefault(x => x.Id == customLinkId && x.UserId == userId);
                if (customLink != null)
                {
                    ctx.HomepageCustomLinks.Remove(customLink);
                    ctx.SaveChanges();
                    status = true;
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the custom link detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns custom link detail with respect to given user identifier and custom link id</returns>
        public HomepageCustomLinkDTO GetCustomLinkDetail(int userId, long customLinkId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageCustomLinks.Where(x => x.UserId == userId && x.Id == customLinkId).Select(item => new HomepageCustomLinkDTO { Id = item.Id, Name = item.Name, Url = item.Url }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return all the custom links with respect to given user identifier</returns>
        public ICollection<HomepageCustomLinkDTO> GetCustomLinksByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageCustomLinks.Where(x => x.UserId == userId).Select(item => new HomepageCustomLinkDTO { Id = item.Id, Name = item.Name, Url = item.Url }).OrderBy(item => item.Name).ToList();
            }
        }

        /// <summary>
        /// Gets the count by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the total number of custom links saved with respect to the user identifier</returns>
        public int GetCountByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageCustomLinks.Count(item => item.UserId == userId);
            }
        }

        /// <summary>
        /// Saves the specified homepage custom link.
        /// </summary>
        /// <param name="homepageCustomLink">The homepage custom link.</param>
        public void Save(HomepageCustomLink homepageCustomLink)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customLink = ctx.HomepageCustomLinks.FirstOrDefault(x => x.Id == homepageCustomLink.Id && x.UserId == homepageCustomLink.UserId);
                if (customLink != null)
                {
                    customLink.Name = homepageCustomLink.Name;
                    customLink.Url = homepageCustomLink.Url;
                    customLink.DateModified = DateTime.Now;
                }
                else
                {
                    ctx.HomepageCustomLinks.Add(homepageCustomLink);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the rss link on homepage from template.
        /// </summary>
        /// <param name="userIds">The userIds identifier.</param>
        /// <param name="customUrl">The customUrl identifier.</param>
        /// <param name="name">The MaxFeed identifier.</param>
        /// <param name="maxLimitForCustomLink">The maximum limit for custom link.</param>
        public void AddCustomLinkOnHomepageFromTemplate(ICollection<int> userIds, string customUrl, string name, int maxLimitForCustomLink)
        {
            if (userIds != null && userIds.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var countData = ctx.HomepageCustomLinks.Where(x => userIds.Contains(x.UserId)).GroupBy(x => x.UserId).Select(g => new HomepageCustomLinkDTO { UserId = g.Key, Count = g.Count() }).ToList();
                    var customLinkDetails = GetCustomLinkDetails(userIds, customUrl);
                    foreach (var userIdValue in userIds)
                    {
                        if (countData.Count > 0 && countData.Exists(x => x.UserId == userIdValue && x.Count >= maxLimitForCustomLink))
                        {
                            continue;
                        }
                        var customLinkDetail = customLinkDetails.FirstOrDefault(x => x.UserId == userIdValue);
                        if (customLinkDetail == null)
                        {
                            var homepageCustomLink = new HomepageCustomLink { Url = customUrl, UserId = userIdValue, Name = name, DateModified = DateTime.Now };
                            ctx.HomepageCustomLinks.Add(homepageCustomLink);
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the custom link details.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="feedUrl">The feed URL.</param>
        /// <returns>Return custom link details</returns>
        private static ICollection<HomepageCustomLink> GetCustomLinkDetails(ICollection<int> userIds, string feedUrl)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageCustomLinks.Where(x => userIds.Contains(x.UserId) && x.Url == feedUrl).ToList();
            }
        }

        #endregion
    }
}