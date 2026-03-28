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
    /// Homepage source repository class
    /// </summary>
    public class HomepageBronnenRepository : RepositoryBase, IHomepageBronnenRepository
    {
        #region Methods

        /// <summary>
        /// Determines whether source already exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceIds">The source identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return true if source exist else return false
        /// </returns>
        public ICollection<int> CheckSourcesAlreadyExist(int userId, ICollection<int> sourceIds, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageBronnens.Where(item => sourceIds.Contains(item.TitleId) && item.UserId == userId && item.SiteId == siteId && (item.IsDeleted == null || item.IsDeleted == false) && item.IsPinned).Select(p => p.TitleId).ToList();
            }
        }

        /// <summary>
        /// Gets the added source on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return source count which are added to personal home page
        /// </returns>
        public int GetAddedSourceOnHomepageCount(int userId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageBronnens.Count(item => item.UserId == userId && item.SiteId == siteId && item.IsPinned);
            }
        }

        /// <summary>
        /// Gets the un pinned added source on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return source count which are added to personal home page
        /// </returns>
        public int GetUnpinnedAddedSourceOnHomepageCount(int userId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageBronnens.Count(item => item.UserId == userId && item.SiteId == siteId && !item.IsPinned && (item.IsDeleted == null || item.IsDeleted == false));
            }
        }

        /// <summary>
        /// Adds the source on homepage.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        public void AddSourceOnHomepage(HomepageBronnen sourceData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sourceDataofPersonalHomepage = ctx.HomepageBronnens.FirstOrDefault(item => item.UserId == sourceData.UserId && item.SiteId == sourceData.SiteId && item.TitleId == sourceData.TitleId);
                if (sourceDataofPersonalHomepage != null)
                {
                    sourceDataofPersonalHomepage.IsPinned = sourceData.IsPinned;
                    sourceDataofPersonalHomepage.ModifiedDate = sourceData.ModifiedDate;
                    sourceDataofPersonalHomepage.IsDeleted = false;
                }
                else
                {
                    ctx.HomepageBronnens.Add(sourceData);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Adds the source on homepage from template.
        /// </summary>
        /// <param name="userIds">The user ids identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="maxLimitForSource">The maximum limit for source.</param>
        public void AddSourceOnHomepageFromTemplate(ICollection<int> userIds, int sourceId, int siteId, int maxLimitForSource)
        {
            if (userIds != null && userIds.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var countData = ctx.HomepageBronnens.Where(x => userIds.Contains(x.UserId) && x.IsPinned && x.SiteId == siteId).GroupBy(x => x.UserId).Select(g => new HomepageBronnenDTO() { UserId = g.Key, Count = g.Count() }).ToList();
                    var existingData = ctx.HomepageBronnens.Where(x => userIds.Contains(x.UserId) && x.TitleId == sourceId && x.SiteId == siteId).Select(x => x).ToList();
                    foreach (var userId in userIds)
                    {
                        if (countData.Count > 0 && countData.Exists(x => x.UserId == userId && x.Count >= maxLimitForSource))
                        {
                            continue;
                        }
                        var data = existingData.Find(item => item.UserId == userId); 
                        if (data != null)
                        {
                            if (data.IsDeleted != null && data.IsDeleted.Value)
                            {
                                data.IsPinned = true;
                                data.IsDeleted = null;
                            }
                        }
                        else
                        {
                            ctx.HomepageBronnens.Add(new HomepageBronnen
                            {
                                TitleId = sourceId,
                                UserId = userId,
                                SiteId = siteId,
                                IsPinned = true
                            });
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the homepage bronnen.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="maximumLimit">The maximum limit.</param>
        /// <returns>Returns the homepage bronnens.</returns>
        public List<HomepageBronnenDTO> GetHomepageBronnen(int userId, int siteId, int maximumLimit)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageBronnens.Where(item => item.UserId == userId && item.SiteId == siteId && (item.IsDeleted == null || item.IsDeleted == false)).Select(item => new HomepageBronnenDTO { TitleId = item.TitleId, IsPinned = item.IsPinned, ModifiedDate = item.ModifiedDate, IsDeleted = item.IsDeleted, LastSearchDate = item.LastSearchDate }).ToList();
            }
        }

        /// <summary>
        /// changed pinned source status.
        /// </summary>
        /// <param name="homepageBronnen">The homepage bronnen.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void ChangePinnedSourceStatusOfPersonalHomepage(HomepageBronnen homepageBronnen, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sourceDataofPersonalHomepage = ctx.HomepageBronnens.FirstOrDefault(item => item.UserId == homepageBronnen.UserId && item.TitleId == homepageBronnen.TitleId && item.SiteId == subSiteId);
                if (sourceDataofPersonalHomepage == null) return;
                sourceDataofPersonalHomepage.IsPinned = !homepageBronnen.IsPinned;
                sourceDataofPersonalHomepage.ModifiedDate = DateTime.Now;
                sourceDataofPersonalHomepage.IsDeleted = homepageBronnen.IsDeleted;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether source already exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return true if source exist else return false
        /// </returns>
        public bool IsSourceAlreadyExistBySiteId(int userId, int sourceId, int siteId)
        {
            bool status;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                status = ctx.HomepageBronnens.Count(item => item.TitleId == sourceId && item.UserId == userId && item.SiteId == siteId) > 0;
            }
            return status;
        }

        /// <summary>
        /// Updates the source on homepage.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        public void UpdateSource(HomepageBronnen sourceData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageSourceItem = ctx.HomepageBronnens.FirstOrDefault(item => item.TitleId == sourceData.TitleId && item.UserId == sourceData.UserId && item.SiteId == sourceData.SiteId);
                if (homepageSourceItem == null) return;
                homepageSourceItem.ModifiedDate = sourceData.ModifiedDate;
                homepageSourceItem.IsDeleted = false;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the last search date of source.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        public void UpdateLastSearchDateOfSource(HomepageBronnen sourceData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageSourceItem = ctx.HomepageBronnens.FirstOrDefault(item => item.TitleId == sourceData.TitleId && item.UserId == sourceData.UserId && item.SiteId == sourceData.SiteId && (item.IsDeleted == null || item.IsDeleted == false));
                if (homepageSourceItem == null) return;
                homepageSourceItem.LastSearchDate = sourceData.LastSearchDate;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Update the unpinned item.
        /// </summary>
        /// <param name="homepageBronnen">The homepage bronnen.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void UpdateUnpinnedItem(HomepageBronnen homepageBronnen, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sourceDataofPersonalHomepage = ctx.HomepageBronnens.
                                                       Where(item => item.UserId == homepageBronnen.UserId && item.SiteId == subSiteId && !item.IsPinned && (item.IsDeleted == null || item.IsDeleted == false))
                                                      .OrderBy(item => item.ModifiedDate).FirstOrDefault();
                if (sourceDataofPersonalHomepage == null) return;
                sourceDataofPersonalHomepage.TitleId = homepageBronnen.TitleId;
                sourceDataofPersonalHomepage.SiteId = subSiteId;
                sourceDataofPersonalHomepage.UserId = homepageBronnen.UserId;
                sourceDataofPersonalHomepage.IsPinned = false;
                sourceDataofPersonalHomepage.IsDeleted = false;
                sourceDataofPersonalHomepage.ModifiedDate = DateTime.Now;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Removes the unpinned homepage bronnen suggestion.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void RemoveUnpinnedHomepageBronnenSuggestion(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageSources = ctx.HomepageBronnens.Where(item => !item.IsPinned && item.UserId == userId && (item.IsDeleted == null || item.IsDeleted == false)).Select(item => item).ToList();
                if (homepageSources.HasItem())
                {
                    foreach (var source in homepageSources)
                    {
                        source.IsDeleted = true;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether [is un pinned bronnen deleted] [the specified homepage bronnen].
        /// </summary>
        /// <param name="homepageBronnen">The homepage bronnen.</param>
        /// <returns>
        /// Returns the status of deleted bronnen exist or not.
        /// </returns>
        public bool IsUnpinnedBronnenDeleted(HomepageBronnen homepageBronnen)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var activationDate = DateTime.Now.AddDays(-30);
                return ctx.HomepageBronnens.Count(item => item.UserId == homepageBronnen.UserId && item.TitleId == homepageBronnen.TitleId && item.SiteId == homepageBronnen.SiteId && item.IsDeleted == true && item.ModifiedDate > activationDate) > 0;
            }
        }

        /// <summary>
        /// Removes the unused unpinned source items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>   
        /// <returns>
        /// Returns the removal homepage source Ids.
        /// </returns>
        public ICollection<int> RemoveUnusedUnpinnedSourceItems(int userId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var automaticRemovalDate = DateTime.Now.AddDays(-7);
                var unusedUnpinnedSourceItems = ctx.HomepageBronnens.Where(item => item.UserId == userId && !item.IsPinned && item.SiteId == siteId && (item.IsDeleted == null || item.IsDeleted == false) && item.ModifiedDate < automaticRemovalDate).ToList();
                if (unusedUnpinnedSourceItems.Any())
                {
                    var sourceIds = new List<int>();
                    foreach (var unpinnedSourceItem in unusedUnpinnedSourceItems)
                    {
                        unpinnedSourceItem.IsDeleted = true;
                        unpinnedSourceItem.ModifiedDate = DateTime.Now;
                        sourceIds.Add(unpinnedSourceItem.TitleId);
                    }
                    ctx.SaveChanges();
                    return sourceIds;
                }
                return new List<int>();
            }
        }

        /// <summary>
        /// Deletes the bronnen by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteBronnenByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sources = ctx.HomepageBronnens.Where(x => x.UserId.Equals(userId)).ToList();
                foreach (var source in sources)
                {
                    if (source != null)
                    {
                        ctx.HomepageBronnens.Remove(source);
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the bronnen by user identifier.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        public void DeleteBronnenByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageBronnen WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the bronnen by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteBronnenByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageBronnen WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the homepage pinned source identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Returns the source id of pinned source on homepage.</returns>
        public int GetHomepagePinnedSourceId(int userId, int titleId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageBronnens.Where(x => x.IsPinned && (x.IsDeleted == null || x.IsDeleted == false) && x.UserId == userId && x.TitleId == titleId && x.SiteId == siteId).Select(x => x.Id).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the last search date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="titleId">The title identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns last search date.
        /// </returns>
        public DateTime? GetLastSearchDate(int userId, int titleId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageBronnens.Where(item => item.UserId == userId && item.TitleId == titleId && (item.IsDeleted == null || item.IsDeleted == false) && item.SiteId == subSiteId).Select(item => item.LastSearchDate).FirstOrDefault();
            }
        }

        #endregion
    }
}