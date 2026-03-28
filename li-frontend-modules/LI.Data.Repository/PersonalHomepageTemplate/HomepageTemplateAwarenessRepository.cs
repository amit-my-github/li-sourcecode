using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness repository class
    /// </summary>
    public class HomepageTemplateAwarenessRepository : RepositoryBase, IHomepageTemplateAwarenessRepository
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void AddHomepageTemplateAwareness(HomepageTemplateAwareness requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.HomepageTemplateAwarenesses.Add(requestData);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="homepageTemplateAwarenessId">The homepage template awareness identifier.</param>
        public void DeleteHomepageTemplateAwareness(int homepageTemplateAwarenessId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateAwarenessItem = ctx.HomepageTemplateAwarenesses.FirstOrDefault(c => c.Id == homepageTemplateAwarenessId);
                if (homepageTemplateAwarenessItem == null) return;
                ctx.HomepageTemplateAwarenesses.Remove(homepageTemplateAwarenessItem);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the homepage template alert list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template alert DTO list with alert data
        /// </returns>
        public ICollection<HomepageTemplateAwarenessDTO> GetHomepageTemplateAlertList(int homepageTemplateId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var responseData = new List<HomepageTemplateAwarenessDTO>();
                var alertItems = (from hta in ctx.HomepageTemplateAwarenesses
                                  join alertItem in ctx.Alerts on hta.AwarenessId equals alertItem.ID
                                  join t in ctx.HomepageTemplates on hta.HomepageTemplateId equals t.Id
                                  where hta.HomepageTemplateId == homepageTemplateId && hta.AwarenessType == AwarenessFixFilterType.Alert && !alertItem.MarkDeleted && t.CompanyId == companyId && alertItem.SearchType != Core.Common.Constants.SearchType.Library
                                  select new { hta.Id, hta.HomepageTemplateId, hta.AwarenessId, alertItem.Name, hta.AwarenessType }).ToList();
                if (alertItems.Count > 0)
                {
                    responseData.AddRange(alertItems.Select(item => new HomepageTemplateAwarenessDTO { Id = item.Id, HomepageTemplateId = item.HomepageTemplateId, AwarenessId = item.AwarenessId, AwarenessName = item.Name, AwarenessType = item.AwarenessType }));
                }
                return responseData;
            }
        }

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template awareness DTO list with alert data
        /// </returns>
        public ICollection<HomepageTemplateAwarenessDTO> GetHomepageTemplateAwarenessList(int homepageTemplateId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var responseData = new List<HomepageTemplateAwarenessDTO>();
                var alertItems = (from hta in ctx.HomepageTemplateAwarenesses
                                  join alertItem in ctx.Alerts on hta.AwarenessId equals alertItem.ID
                                  join t in ctx.HomepageTemplates on hta.HomepageTemplateId equals t.Id
                                  where hta.HomepageTemplateId == homepageTemplateId && hta.AwarenessType == AwarenessFixFilterType.Alert && !alertItem.MarkDeleted && t.CompanyId == companyId && alertItem.SearchType != Core.Common.Constants.SearchType.Library
                                  select new { hta.Id, hta.HomepageTemplateId, hta.AwarenessId, alertItem.Name, hta.AwarenessType }).ToList();
                if (alertItems.Count > 0)
                {
                    responseData.AddRange(alertItems.Select(item => new HomepageTemplateAwarenessDTO { Id = item.Id, HomepageTemplateId = item.HomepageTemplateId, AwarenessId = item.AwarenessId, AwarenessName = item.Name, AwarenessType = item.AwarenessType }));
                }
                var customFilterItems = (from hta in ctx.HomepageTemplateAwarenesses
                                         join customFilterItem in ctx.PreSelectionProfiles on hta.AwarenessId equals customFilterItem.ID
                                         join t in ctx.HomepageTemplates on hta.HomepageTemplateId equals t.Id
                                         where hta.HomepageTemplateId == homepageTemplateId && hta.AwarenessType == AwarenessFixFilterType.CustomFilter && !customFilterItem.MarkDeleted && t.CompanyId == companyId
                                         select new { hta.Id, hta.HomepageTemplateId, hta.AwarenessId, customFilterItem.Name, hta.AwarenessType }).ToList();
                if (customFilterItems.Count > 0)
                {
                    responseData.AddRange(customFilterItems.Select(item => new HomepageTemplateAwarenessDTO { Id = item.Id, HomepageTemplateId = item.HomepageTemplateId, AwarenessId = item.AwarenessId, AwarenessName = item.Name, AwarenessType = item.AwarenessType }));
                }
                return responseData;
            }
        }

        /// <summary>
        /// Gets the add to homepage template awareness list.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns alert name and id in dataset
        /// </returns>
        public DataSet GetAddToHomepageTemplateAwarenessListByLiAdminUser(HomepageTemplateDTO homepageTemplateRequest, int userId, int siteId)
        {
            DataSet awarenessData;
            var sqlQuery = "SELECT Alert.ID AS AlertId,Alert.Name AS AlertName FROM Alert JOIN AppUser ON AppUser.UserID = ALERT.UserID ";
            sqlQuery += "WHERE Alert.MarkDeleted = 0 AND Alert.Type=@CompanySharingType AND AppUser.MarkDeleted='N' AND AppUser.CompID=@CompanyId AND Alert.SiteID=@SiteId ";
            sqlQuery += "AND Alert.ID NOT IN (SELECT AwarenessId FROM HomepageTemplateAwareness WHERE AwarenessType=@AwarenessType AND HomepageTemplateId=@HomepageTemplateId) AND Alert.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "' ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanySharingType", SharingTypes.Company);
                objDb.AddParameter("@CompanyId", homepageTemplateRequest.CompanyId);
                objDb.AddParameter("@SiteId", siteId);
                objDb.AddParameter("@HomepageTemplateId", homepageTemplateRequest.Id);
                objDb.AddParameter("@AwarenessType", AwarenessFixFilterType.Alert, DbType.AnsiString);
                awarenessData = objDb.ExecuteDataSet(sqlQuery);
            }
            return awarenessData;
        }

        /// <summary>
        /// Gets the add to homepage template awareness list by company admin user.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns alert name and id in dataset which are accessible for company admin user
        /// </returns>
        public DataSet GetAddToHomepageTemplateAwarenessListByCompanyAdminUser(HomepageTemplateDTO homepageTemplateRequest, int userId, int siteId)
        {
            DataSet awarenessData;
            var sqlQuery = "SELECT Alert.ID AS AlertId,Alert.Name AS AlertName FROM Alert WHERE Alert.MarkDeleted=0 AND Alert.Type=@PrivateSharingType AND ALERT.UserID=@UserId AND Alert.SiteID=@SiteId ";
            sqlQuery += "AND Alert.ID NOT IN (SELECT AwarenessId FROM HomepageTemplateAwareness WHERE AwarenessType=@AwarenessType AND HomepageTemplateId=@HomepageTemplateId) AND Alert.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "' ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SiteId", siteId);
                objDb.AddParameter("@HomepageTemplateId", homepageTemplateRequest.Id);
                objDb.AddParameter("@AwarenessType", AwarenessFixFilterType.Alert, DbType.AnsiString);
                objDb.AddParameter("@PrivateSharingType", SharingTypes.Private);
                objDb.AddParameter("@UserId", userId);
                awarenessData = objDb.ExecuteDataSet(sqlQuery);
            }
            return awarenessData;
        }

        /// <summary>
        /// Gets the add to homepage template custom filter list by company admin user.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns customfilter name and id in dataset which are accessible for company admin user
        /// </returns>
        public DataSet GetAddToHomepageTemplateCustomFilterListByCompanyAdminUser(HomepageTemplateDTO homepageTemplateRequest, int userId, int siteId)
        {
            DataSet customFilterData;
            var sqlQuery = "SELECT PreSelectionProfiles.ID,PreSelectionProfiles.Name FROM PreSelectionProfiles ";
            sqlQuery += "JOIN PreSelectionProfileSiteMapping ON PreSelectionProfileSiteMapping.PreSelectionProfileID = PreSelectionProfiles.ID ";
            sqlQuery += "WHERE PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.SharingType=@PrivateSharingType ";
            sqlQuery += "AND PreSelectionProfiles.UserID=@UserId AND PreSelectionProfileSiteMapping.SiteID=@SiteId ";
            sqlQuery += "AND PreSelectionProfiles.ID NOT IN (SELECT AwarenessId FROM HomepageTemplateAwareness WHERE AwarenessType=@AwarenessType AND HomepageTemplateId=@HomepageTemplateId)";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SiteId", siteId);
                objDb.AddParameter("@HomepageTemplateId", homepageTemplateRequest.Id);
                objDb.AddParameter("@AwarenessType", AwarenessFixFilterType.CustomFilter, DbType.AnsiString);
                objDb.AddParameter("@PrivateSharingType", SharingTypes.Private);
                objDb.AddParameter("@UserId", userId);
                customFilterData = objDb.ExecuteDataSet(sqlQuery);
            }
            return customFilterData;
        }

        /// <summary>
        /// Gets the added homepage template awareness count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template awareness count by homepage template id
        /// </returns>
        public int GetAddedHomepageTemplateAwarenessCount(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateAwarenesses.Count(item => item.HomepageTemplateId == homepageTemplateId && item.AwarenessType == AwarenessFixFilterType.Alert);
            }
        }

        /// <summary>
        /// Gets the added homepage template awareness count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="type">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template awareness count by homepage template id
        /// </returns>
        public int GetHomepageTemplateAwarenessCount(int homepageTemplateId,string type)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateAwarenesses.Count(item => item.HomepageTemplateId == homepageTemplateId && item.AwarenessType==type);
            }
        }

        /// <summary>
        /// Gets the add to awareness count.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns awareness count
        /// </returns>
        public int GetAddToAwarenessCount(ICollection<int> awarenessIds, int companyId)
        {
            int awarenessCount;
            const string sqlQuery = "SELECT DISTINCT COUNT(ID) FROM Alert INNER JOIN AppUser ON AppUser.UserID = Alert.UserID WHERE AppUser.CompID=@CompanyId AND Alert.ID IN ({0}) AND Alert.MarkDeleted = 0 ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                var param = objDb.AddParameters("a", awarenessIds.ToList());
                awarenessCount = (int)objDb.ExecuteScalar(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return awarenessCount;
        }

        /// <summary>
        /// Gets the delete awareness count check.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateAwarenessId">The homepage template awareness identifier.</param>
        /// <returns>
        /// Returns awareness count
        /// </returns>
        public int GetDeleteAwarenessCountCheck(ICollection<int> awarenessIds, int companyId, int homepageTemplateAwarenessId)
        {
            int awarenessCount;
            var sqlQuery = "SELECT DISTINCT COUNT(Alert.ID) FROM Alert ";
            sqlQuery += "INNER JOIN AppUser ON AppUser.UserID = Alert.UserID ";
            sqlQuery += "INNER JOIN HomepageTemplateAwareness ON HomepageTemplateAwareness.AwarenessId = Alert.ID ";
            sqlQuery += "WHERE AppUser.CompID=@CompanyId AND Alert.ID IN ({0}) AND Alert.MarkDeleted = 0 ";
            sqlQuery += "AND HomepageTemplateAwareness.AwarenessId IN ({0}) AND HomepageTemplateAwareness.Id=@HomepageTemplateAwarenessId";

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@HomepageTemplateAwarenessId", homepageTemplateAwarenessId);
                var param = objDb.AddParameters("a", awarenessIds.ToList());
                awarenessCount = (int)objDb.ExecuteScalar(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return awarenessCount;
        }

        /// <summary>
        /// Gets the add to custom filter count.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns custom filter count
        /// </returns>
        public int GetAddToCustomFilterCount(ICollection<int> awarenessIds, int companyId)
        {
            int customFilterCount;
            const string sqlQuery = "SELECT DISTINCT COUNT(ID) FROM PreSelectionProfiles INNER JOIN AppUser ON AppUser.UserID = PreSelectionProfiles.UserID WHERE AppUser.CompID=@CompanyId AND PreSelectionProfiles.ID IN ({0}) AND PreSelectionProfiles.MarkDeleted = 0 ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                var param = objDb.AddParameters("a", awarenessIds.ToList());
                customFilterCount = (int)objDb.ExecuteScalar(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return customFilterCount;
        }

        /// <summary>
        /// Gets the delete custom filter count check.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateAwarenessId">The homepage template awareness identifier.</param>
        /// <returns>
        /// Returns custom filter count
        /// </returns>
        public int GetDeleteCustomFilterCountCheck(ICollection<int> awarenessIds, int companyId, int homepageTemplateAwarenessId)
        {
            int customFilterCount;
            var sqlQuery = "SELECT DISTINCT COUNT(PreSelectionProfiles.ID) FROM PreSelectionProfiles ";
            sqlQuery += "INNER JOIN AppUser ON AppUser.UserID = PreSelectionProfiles.UserID ";
            sqlQuery += "INNER JOIN HomepageTemplateAwareness ON HomepageTemplateAwareness.AwarenessId = PreSelectionProfiles.ID ";
            sqlQuery += "WHERE AppUser.CompID=@CompanyId AND PreSelectionProfiles.ID IN ({0}) AND PreSelectionProfiles.MarkDeleted = 0 ";
            sqlQuery += "AND HomepageTemplateAwareness.AwarenessId IN ({0}) AND HomepageTemplateAwareness.Id=@HomepageTemplateAwarenessId";

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@HomepageTemplateAwarenessId", homepageTemplateAwarenessId);
                var param = objDb.AddParameters("a", awarenessIds.ToList());
                customFilterCount = (int)objDb.ExecuteScalar(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return customFilterCount;
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageTemplateAwareness WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN ({0}))";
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
            const string sqlQuery = "DELETE FROM HomepageTemplateAwareness WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN(select CompID from AppUser where UserID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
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
                var homePageTemplateAlerts = ctx.HomepageTemplateAwarenesses.Where(c => c.AwarenessId == customFilterId && c.AwarenessType == AwarenessFixFilterType.CustomFilter).ToList();
                if (homePageTemplateAlerts.Any())
                {
                    foreach (var homePageAlert in homePageTemplateAlerts)
                    {
                        ctx.HomepageTemplateAwarenesses.Remove(homePageAlert);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void DeleteByAlertId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homePageTemplateAlerts = ctx.HomepageTemplateAwarenesses.Where(c => c.AwarenessId == alertId && c.AwarenessType == AwarenessFixFilterType.Alert).ToList();
                if (homePageTemplateAlerts.Any())
                {
                    foreach (var homePageAlert in homePageTemplateAlerts)
                    {
                        ctx.HomepageTemplateAwarenesses.Remove(homePageAlert);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion

        #region Custom Filter Methods

        /// <summary>
        /// Adds the homepage template customFilter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void CustomFilter(HomepageTemplateAwareness requestData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                ctx.HomepageTemplateAwarenesses.Add(requestData);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the added homepage template customFilter count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template customFilter count by homepage template id
        /// </returns>
        public int GetCustomFilterCount(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateAwarenesses.Count(item => item.HomepageTemplateId == homepageTemplateId && item.AwarenessType == AwarenessFixFilterType.CustomFilter);
            }
        }

        /// <summary>
        /// Gets the homepage template customFilter list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template customFilter DTO list with alert data
        /// </returns>
        public ICollection<HomepageTemplateAwarenessDTO> GetHomepageTemplateCustomFilters(int homepageTemplateId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var responseData = new List<HomepageTemplateAwarenessDTO>();
                var customFilters = (from hta in ctx.HomepageTemplateAwarenesses
                                     join customFilterItem in ctx.PreSelectionProfiles on hta.AwarenessId equals customFilterItem.ID
                                     join t in ctx.HomepageTemplates on hta.HomepageTemplateId equals t.Id
                                     where hta.HomepageTemplateId == homepageTemplateId && hta.AwarenessType == AwarenessFixFilterType.CustomFilter && !customFilterItem.MarkDeleted && t.CompanyId == companyId
                                     select new HomepageTemplateAwarenessDTO { Id = hta.Id, HomepageTemplateId = hta.HomepageTemplateId, AwarenessId = hta.AwarenessId, AwarenessName = customFilterItem.Name, AwarenessType = hta.AwarenessType }).ToList();
                if (customFilters.Count > 0)
                {
                    responseData.AddRange(customFilters.Select(item => new HomepageTemplateAwarenessDTO { Id = item.AwarenessId, HomepageTemplateId = item.HomepageTemplateId, AwarenessName = item.AwarenessName }));
                }
                return responseData;
            }
        }

        /// <summary>
        /// Deletes the homepage template custom filter.
        /// </summary>
        /// <param name="id">The homepage template customFilter identifier.</param>
        public void DeleteCustomFilter(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateCustomFilterItem = ctx.HomepageTemplateAwarenesses.FirstOrDefault(c => c.AwarenessId == id && c.AwarenessType == AwarenessFixFilterType.CustomFilter);
                if (homepageTemplateCustomFilterItem == null) return;
                ctx.HomepageTemplateAwarenesses.Remove(homepageTemplateCustomFilterItem);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the add to homepage template custom filter list by li admin user.
        /// </summary>
        /// <param name="homepageTemplateRequest">The homepage template request.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns custom filter name and id in data set which are accessible for li admin user
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public DataSet GetCustomFiltersByLiAdmin(HomepageTemplateDTO homepageTemplateRequest, int siteId)
        {
            DataSet customFilterData;
            var sqlQuery = "SELECT PreSelectionProfiles.ID AS CustomFilterId,PreSelectionProfiles.Name AS CustomFilterName FROM PreSelectionProfiles JOIN AppUser ON AppUser.UserID = PreSelectionProfiles.UserID ";
            sqlQuery += "JOIN PreSelectionProfileSiteMapping ON PreSelectionProfileSiteMapping.PreSelectionProfileID = PreSelectionProfiles.ID ";
            sqlQuery += "WHERE PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.SharingType=@CompanySharingType AND AppUser.MarkDeleted='N' AND AppUser.CompID=@CompanyId AND PreSelectionProfileSiteMapping.SiteID=@SiteId ";
            sqlQuery += "AND PreSelectionProfiles.ID NOT IN (SELECT AwarenessId FROM HomepageTemplateAwareness WHERE AwarenessType=@AwarenessType AND HomepageTemplateId=@HomepageTemplateId) ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanySharingType", SharingTypes.Company);
                objDb.AddParameter("@CompanyId", homepageTemplateRequest.CompanyId);
                objDb.AddParameter("@SiteId", siteId);
                objDb.AddParameter("@HomepageTemplateId", homepageTemplateRequest.Id);
                objDb.AddParameter("@AwarenessType", AwarenessFixFilterType.CustomFilter, DbType.AnsiString);
                customFilterData = objDb.ExecuteDataSet(sqlQuery);
            }
            return customFilterData;
        }

        /// <summary>
        /// Gets the added homepage template awareness count.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns homepage template awareness count by homepage template id
        /// </returns>
        public int GetAddedHomepageTemplateCustomFilterCount(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageTemplateAwarenesses.Count(item => item.HomepageTemplateId == homepageTemplateId && item.AwarenessType == AwarenessFixFilterType.CustomFilter);
            }
        }

        #endregion
    }
}
