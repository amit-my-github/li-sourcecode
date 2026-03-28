using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Home page awareness repository class
    /// </summary>
    public class HomepageAwarenessRepository : RepositoryBase, IHomepageAwarenessRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company-alert access
        /// Delete home page alert
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if successfully deleted data else false.
        /// </returns>
        public bool Delete(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homePageAlerts = ctx.HomepageAwarenesses.Where(c => c.UserId == userId && c.AwarenessType == AwarenessFixFilterType.Alert).ToList();
                if (homePageAlerts.Any())
                {
                    foreach (var homePageAlert in homePageAlerts)
                    {
                        ctx.HomepageAwarenesses.Remove(homePageAlert);
                    }
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Deletes the by department.
        /// Employee is moved to another dept. of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void DeleteByDepartment(int userId, string department)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE FROM HomepageAwareness WHERE AwarenessType=@AwarenessType AND UserID=@UserId AND AwarenessId IN ");
            sqlQuery.Append("(select AlertID from SharedAlerts where userid=@UserId and alertid in (select alertid from ShareAlertDept where departmentname=@DepartmentName) and AddedFrom=@AddedFrom)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@AwarenessType", AwarenessFixFilterType.Alert, DbType.AnsiString);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.AddParameter("@AddedFrom", "D", DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageAwareness WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Removes the unpinned homepage awareness suggestion.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void RemoveUnpinnedHomepageAwarenessSuggestion(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwareness = ctx.HomepageAwarenesses.Where(item => !item.IsPinned && item.UserId == userId && (item.IsDeleted == null || item.IsDeleted == false)).Select(item => item).ToList();
                if (homepageAwareness.HasItem())
                {
                    foreach (var awareness in homepageAwareness)
                    {
                        awareness.IsDeleted = true;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether is pinned awareness exist on homepage the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <returns>Return true if alert is pinned on php else false.</returns>
        public bool IsPinnedAwarenessExistOnHomepage(int userId, int awarenessId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Any(item => item.UserId == userId && item.AwarenessId == awarenessId && item.IsPinned && !(item.IsDeleted.HasValue && item.IsDeleted.Value));
            }
        }

        /// <summary>
        /// Deletes by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void DeleteByCustomFilterId(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homePageAlerts = ctx.HomepageAwarenesses.Where(c => c.AwarenessId == customFilterId && c.AwarenessType == AwarenessFixFilterType.CustomFilter).ToList();
                if (homePageAlerts.Any())
                {
                    foreach (var homePageAlert in homePageAlerts)
                    {
                        ctx.HomepageAwarenesses.Remove(homePageAlert);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by custom filter identifier.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteByCustomFilterId(int profileId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwarenessDetail = ctx.HomepageAwarenesses.FirstOrDefault(x => x.UserId == userId && x.AwarenessId == profileId && x.AwarenessType == AwarenessFixFilterType.CustomFilter);
                if (homepageAwarenessDetail != null)
                {
                    ctx.HomepageAwarenesses.Remove(homepageAwarenessDetail);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the awareness on homepage.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        public void AddAwarenessOnHomepage(HomepageAwareness homepageAwareness)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var awarenessDataonPersonalHomePage = ctx.HomepageAwarenesses.FirstOrDefault(item => item.UserId == homepageAwareness.UserId && item.AwarenessId == homepageAwareness.AwarenessId && item.AwarenessType == homepageAwareness.AwarenessType);
                if (awarenessDataonPersonalHomePage != null)
                {
                    awarenessDataonPersonalHomePage.IsPinned = homepageAwareness.IsPinned;
                    awarenessDataonPersonalHomePage.ModifiedDate = homepageAwareness.ModifiedDate;
                    awarenessDataonPersonalHomePage.IsDeleted = false;
                }
                else
                {
                    ctx.HomepageAwarenesses.Add(homepageAwareness);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the selected awareness item user identifier.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        /// <returns>
        /// Return userids
        /// </returns>
        public ICollection<int> GetSelectedAwarenessItemUserIdList(int awarenessId, string awarenessType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Where(item => item.AwarenessId == awarenessId && item.AwarenessType == awarenessType).Select(item => item.UserId).ToList();
            }
        }

        /// <summary>
        /// Adds the awareness on homepage from template.
        /// </summary>
        /// <param name="userIds">The userIds identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        /// <param name="maxLimitForAwareness">The maximum limit for awareness.</param>
        /// <returns>
        /// Return user ids
        /// </returns>
        public ICollection<int> AddAwarenessOnHomepageFromTemplate(ICollection<int> userIds, int awarenessId, string awarenessType, int maxLimitForAwareness)
        {
            var assignedUserIdList = new List<int>();
            if (userIds != null && userIds.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var countData = ctx.HomepageAwarenesses.Where(x => userIds.Contains(x.UserId) && x.IsPinned).GroupBy(x => x.UserId).Select(g => new HomepageAwarenessDTO() { UserId = g.Key, Count = g.Count() }).ToList();
                    var existingData = ctx.HomepageAwarenesses.Where(x => userIds.Contains(x.UserId) && x.AwarenessId == awarenessId).Select(x => x).ToList();
                    foreach (var userId in userIds)
                    {
                        if (countData.Count > 0 && countData.Exists(x => x.UserId == userId && x.Count >= maxLimitForAwareness))
                        {
                            continue;
                        }
                        var awareness = existingData.Find(x => x.UserId == userId);
                        if (awareness != null)
                        {
                            if (awareness.IsDeleted != null && awareness.IsDeleted.Value)
                            {
                                awareness.IsPinned = true;
                                awareness.IsDeleted = null;
                            }
                        }
                        else
                        {
                            var homepageAwareness = new HomepageAwareness { AwarenessId = awarenessId, UserId = userId, AwarenessType = awarenessType, IsPinned = true };
                            ctx.HomepageAwarenesses.Add(homepageAwareness);
                            assignedUserIdList.Add(userId);
                        }
                    }
                    ctx.SaveChanges();
                }
            }
            return assignedUserIdList;
        }

        /// <summary>
        /// Deletes the homepage awareness.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteHomepageAwareness(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwarenessDetails = ctx.HomepageAwarenesses.Where(x => x.UserId == userId);
                if (homepageAwarenessDetails.Any())
                {
                    foreach (var homepageAwarenessDetail in homepageAwarenessDetails)
                    {
                        ctx.HomepageAwarenesses.Remove(homepageAwarenessDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Changes the pinned awareness status of personal homepage.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        public void ChangePinnedAwarenessStatusOfPersonalHomepage(HomepageAwareness pinnedUnpinnedAwarenessFromHomepageRequest)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwarenessDetail = ctx.HomepageAwarenesses.FirstOrDefault(item => item.Id == pinnedUnpinnedAwarenessFromHomepageRequest.Id && item.AwarenessId == pinnedUnpinnedAwarenessFromHomepageRequest.AwarenessId && item.IsPinned == pinnedUnpinnedAwarenessFromHomepageRequest.IsPinned);
                if (homepageAwarenessDetail == null) return;
                homepageAwarenessDetail.IsPinned = !pinnedUnpinnedAwarenessFromHomepageRequest.IsPinned;
                homepageAwarenessDetail.ModifiedDate = System.DateTime.Now;
                homepageAwarenessDetail.IsDeleted = pinnedUnpinnedAwarenessFromHomepageRequest.IsDeleted;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the un pinned awareness item count for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>
        /// Return the unpinned count.
        /// </returns>
        public int GetUnpinnedAwarenessItemCountForUser(int userId, string type)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Count(item => item.UserId == userId && !item.IsPinned && item.AwarenessType == type && (item.IsDeleted == null || item.IsDeleted == false));
            }
        }

        /// <summary>
        /// Determines whether is awareness exist on homepage
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="awarenessType">Type of the awareness.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if awareness exists on homepage else false
        /// </returns>
        public bool IsAwarenessExistOnHomepage(int awarenessId, string awarenessType, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Any(item => item.UserId == userId && item.AwarenessId == awarenessId && item.AwarenessType == awarenessType);
            }
        }

        /// <summary>
        /// Updates the awareness on homepage.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        /// <param name="isEditAwarenessOnHomepage">if set to <c>true</c> is edit awareness on homepage.</param>
        public void UpdateAwarenessOnHomepage(HomepageAwareness homepageAwareness, bool isEditAwarenessOnHomepage)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwarenessItem = ctx.HomepageAwarenesses.FirstOrDefault(item => item.UserId == homepageAwareness.UserId && item.AwarenessId == homepageAwareness.AwarenessId && item.AwarenessType == homepageAwareness.AwarenessType);
                if (homepageAwarenessItem == null) return;
                homepageAwarenessItem.ModifiedDate = homepageAwareness.ModifiedDate;
                if (isEditAwarenessOnHomepage)
                {
                    homepageAwarenessItem.IsPinned = homepageAwareness.IsPinned;
                    homepageAwarenessItem.IsDeleted = !homepageAwareness.IsPinned;
                }
                else
                {
                    homepageAwarenessItem.IsDeleted = false;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Update the unpinned item.
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        public void UpdateUnpinnedItem(HomepageAwareness homepageAwareness)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwarenessDetail = ctx.HomepageAwarenesses.Where(item => !item.IsPinned && item.AwarenessType == homepageAwareness.AwarenessType && (item.IsDeleted == null || item.IsDeleted == false) && item.UserId == homepageAwareness.UserId).OrderBy(item => item.ModifiedDate).FirstOrDefault();
                if (homepageAwarenessDetail != null)
                {
                    homepageAwarenessDetail.UserId = homepageAwareness.UserId;
                    homepageAwarenessDetail.AwarenessId = homepageAwareness.AwarenessId;
                    homepageAwarenessDetail.AwarenessType = homepageAwareness.AwarenessType;
                    homepageAwarenessDetail.IsPinned = false;
                    homepageAwarenessDetail.IsDeleted = false;
                    homepageAwarenessDetail.ModifiedDate = System.DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether [is un pinned awareness deleted] [the specified homepage awareness].
        /// </summary>
        /// <param name="homepageAwareness">The homepage awareness.</param>
        /// <returns>
        /// Returns the status of deleted awareness exist or not.
        /// </returns>
        public bool IsUnpinnedAwarenessDeleted(HomepageAwareness homepageAwareness)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var activationDate = System.DateTime.Now.AddDays(-30);
                return ctx.HomepageAwarenesses.Count(item => item.UserId == homepageAwareness.UserId && item.AwarenessId == homepageAwareness.AwarenessId && item.AwarenessType == homepageAwareness.AwarenessType && item.IsDeleted == true && item.ModifiedDate > activationDate) > 0;
            }
        }

        /// <summary>
        /// Removes the unused unpinned awareness items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns the list of all removal homepage awareness Ids.</returns>
        public ICollection<int> RemoveUnusedUnpinnedAwarenessItems(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var automaticRemovalDate = System.DateTime.Now.AddDays(-7);
                var unusedUnpinnedAwarenessItems = ctx.HomepageAwarenesses.Where(item => item.UserId == userId && !item.IsPinned && (item.IsDeleted == null || item.IsDeleted == false) && item.ModifiedDate < automaticRemovalDate).ToList();
                var awarenessIds = new List<int>();
                if (unusedUnpinnedAwarenessItems.Any())
                {
                    foreach (var unpinnedAwarenessItem in unusedUnpinnedAwarenessItems)
                    {
                        unpinnedAwarenessItem.IsDeleted = true;
                        unpinnedAwarenessItem.ModifiedDate = System.DateTime.Now;
                        awarenessIds.Add(unpinnedAwarenessItem.AwarenessId);
                    }
                    ctx.SaveChanges();
                }
                return awarenessIds;
            }
        }

        /// <summary>
        /// Gets the custom filters count for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns custom filters count
        /// </returns>
        public int GetCustomFiltersCountForUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Count(item => item.UserId == userId && item.IsPinned && item.AwarenessType.Equals(AwarenessFixFilterType.CustomFilter));
            }
        }

        /// <summary>
        /// Gets the homepage awareness count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the homepage awareness count.
        /// </returns>
        public int GetHomepageAwarenessCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Count(item => item.UserId == userId && item.IsPinned && item.AwarenessType.Equals(AwarenessFixFilterType.Alert));
            }
        }

        /// <summary>
        /// Gets the pinned custom filter count for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns pinned custom filter count for user.
        /// </returns>
        public int GetPinnedCustomFilterCountForUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Count(item => item.UserId == userId && item.IsPinned && item.AwarenessType.Equals(AwarenessFixFilterType.CustomFilter));
            }
        }

        /// <summary>
        /// Deletes the alert from homepage awareness.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteAlertFromHomepageAwareness(int alertId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwarenessDetails = ctx.HomepageAwarenesses.Where(x => x.AwarenessType == AwarenessFixFilterType.Alert && x.AwarenessId == alertId && x.UserId == userId);
                if (homepageAwarenessDetails.Any())
                {
                    foreach (var homepageAwarenessDetail in homepageAwarenessDetails)
                    {
                        ctx.HomepageAwarenesses.Remove(homepageAwarenessDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the homepage awareness by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void DeleteHomepageAwarenessByAlertId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageAwarenessDetails = ctx.HomepageAwarenesses.Where(x => x.AwarenessType == AwarenessFixFilterType.Alert && x.AwarenessId == alertId);
                if (homepageAwarenessDetails.Any())
                {
                    foreach (var homepageAwarenessDetail in homepageAwarenessDetails)
                    {
                        ctx.HomepageAwarenesses.Remove(homepageAwarenessDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageAwareness WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the pinned homepage item identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="awarenessType">Type of awareness.</param>
        /// <returns>
        /// Returns id of pinned item on homepage.
        /// </returns>
        public int GetPinnedHomepageItemId(int userId, int customFilterId, string awarenessType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageAwarenesses.Where(x => x.IsPinned && (x.IsDeleted == null || x.IsDeleted == false) && x.UserId == userId && x.AwarenessId == customFilterId && x.AwarenessType.Equals(awarenessType)).Select(x => x.Id).FirstOrDefault();
            }
        }

        #endregion
    }
}