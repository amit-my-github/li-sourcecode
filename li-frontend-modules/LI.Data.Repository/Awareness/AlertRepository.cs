using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert repository class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class AlertRepository : RepositoryBase, IAlertRepository
    {
        #region Methods

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Alert
        /// </returns>
        public AlertDTO GetAlertDetails(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(a => a.ID == id && !a.MarkDeleted).Select(a => new AlertDTO { Name = a.Name, UserID = a.UserID, SearchType = a.SearchType, SearchInfo = a.SearchInfo, Remarks = a.Remarks, Type = a.Type, SendNotification = a.SendNotification, CompanyAccessRights = a.CompanyAccessRights, NoAlertToOwner = a.NoAlertToOwner, CopyTo = a.CopyTo, SendAlertEmail = a.SendAlertEmail, IsSeparateCC = a.IsSeparateCC, Frequency = a.Frequency, Day = a.Day }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <returns>Return alert details</returns>
        public DataSet GetAlertDetails(int profileId, int userId, int sharingType)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ID,PastPreselectionProfileData FROM Alert Where ID IN (SELECT Alertid FROM AlertPreselectionProfileMapping WHERE PreselectionProfileID=@ProfileID) ");
            sqlQuery.Append(sharingType == SharingTypes.Private ? " AND UserId <> @userId " : " AND UserId = @userId ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@ProfileID", profileId);
                objDb.AddParameter("@userID", userId);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
            }
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>Return alert details</returns>
        public DataSet GetAlertDetails(ICollection<int> alertIds)
        {
            var query = "SELECT ID,Name,0 AS IsSharedUser,UserID,'W' AS AccessRights,Alert.Type FROM Alert WHERE MarkDeleted=0 AND ID IN({0}) ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("a", alertIds.Distinct().ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, query, param));
            }
        }

        /// <summary>
        /// Updates the type of the awareness sharing.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="applyNewSharingType">Type of the apply new sharing.</param>
        /// <param name="privateSharingType">Type of the private sharing.</param>
        public void UpdateAwarenessSharingType(int awarenessId, int applyNewSharingType, int privateSharingType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var awarenessItem = (from alert in ctx.Alerts
                                     where alert.ID == awarenessId
                                     select alert).FirstOrDefault();
                if (awarenessItem == null || awarenessItem.Type != privateSharingType) return;
                awarenessItem.Type = applyNewSharingType;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the preselection profile for alert.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns preselection profiles
        /// </returns>
        public DataSet GetPreSelectionProfileForAlert(ICollection<int> alertIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Alert.ID AS AlertID,Alert.UserID AS AlertOwnerID,AM.PreSelectionProfileID,PreSelectionProfiles.UserID AS ProfileOwnerID,PreSelectionProfiles.SharingType ");
            sqlQuery.Append("FROM Alert ");
            sqlQuery.Append("INNER JOIN AlertPreselectionProfileMapping AS AM ON Alert.ID=AM.AlertID ");
            sqlQuery.Append("INNER JOIN PreSelectionProfiles ON PreSelectionProfiles.ID=AM.PreSelectionProfileID ");
            sqlQuery.Append("WHERE Alert.ID IN ({0})");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("cf", alertIds.ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Deletes the alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        public void DeleteAlerts(int userId, ICollection<int> alertIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertDetails = ctx.Alerts.Where(x => x.UserID == userId);
                alertDetails = (alertIds != null && alertIds.Any()) ? alertDetails.Where(x => !alertIds.Contains(x.ID)) : alertDetails;
                foreach (var alertDetail in alertDetails)
                {
                    alertDetail.MarkDeleted = true;
                    alertDetail.DeletedOn = DateTime.Now;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the used profile data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return used profile data.
        /// </returns>
        public DataSet GetUsedProfileData(int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Select Alert.ID,AppUser.CompID,TBL1.ProfileData,TBL1.TextFilterData,Alert.PastPreselectionProfileData,Alert.IsExternalPreSelectionProfileUsed,AM.PreselectionProfileID");
            sqlQuery.Append(" FROM Alert INNER JOIN AlertPreselectionProfileMapping AS AM ON Alert.ID=AM.AlertID");
            sqlQuery.Append(" INNER JOIN (SELECT P.ID,P.UserID,P.ProfileData,P.TextFilterData FROM PreSelectionProfiles P ");
            sqlQuery.Append(" INNER JOIN AppUser U ON P.UserID=U.UserID WHERE P.UserID=@UserID AND P.SharingType <> @SharingType) TBL1 ");
            sqlQuery.Append(" ON TBL1.ID=AM.PreSelectionProfileID AND TBL1.UserID<>Alert.UserID ");
            sqlQuery.Append(" INNER JOIN AppUser ON Alert.UserID=AppUser.UserID");

            DataSet alertData;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@SharingType", SharingTypes.Private);
                alertData = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            return alertData;
        }

        /// <summary>
        /// Updates the alert data.
        /// </summary>
        /// <param name="pastPreSelectionProfileData">The past pre selection profile data.</param>
        /// <param name="isExternalPreSelectionProfileUsed">if set to <c>true</c> [is external pre selection profile used].</param>
        /// <param name="alertId">The alert identifier.</param>
        public void UpdateAlertData(string pastPreSelectionProfileData, bool isExternalPreSelectionProfileUsed, int alertId)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append(" UPDATE Alert SET PastPreselectionProfileData=@PastPreselectionProfileData,IsExternalPreSelectionProfileUsed=@IsExternalPreSelectionProfileUsed Where ID=@ID;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@PastPreselectionProfileData", pastPreSelectionProfileData);
                objDb.AddParameter("@IsExternalPreSelectionProfileUsed", isExternalPreSelectionProfileUsed);
                objDb.AddParameter("@ID", alertId);
                objDb.ExecuteNonQuery(sqlQueryPart.ToString());
            }
        }

        /// <summary>
        /// Deletes the alert pre selection profile mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="preSelectionProfileId">The pre selection profile identifier.</param>
        public void DeleteAlertPreSelectionProfileMapping(int alertId, int preSelectionProfileId)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append(" DELETE From AlertPreselectionProfileMapping WHERE AlertID=@ID AND PreselectionProfileID=@PreselectionProfileID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@ID", alertId);
                objDb.AddParameter("@PreselectionProfileID", preSelectionProfileId);
                objDb.ExecuteNonQuery(sqlQueryPart.ToString());
            }
        }

        /// <summary>
        /// Gets the alert overview report data.
        /// </summary>
        /// <param name="alertOverviewReportCriteria">The alert overview report criteria.</param>
        /// <returns>
        /// Returns alert overview data along with total count
        /// </returns>
        public DataSet GetAlertOverviewReportData(AlertOverviewReportCriteria alertOverviewReportCriteria)
        {
            return alertOverviewReportCriteria != null ? GetAlertReportData(alertOverviewReportCriteria) : null;
        }
        
        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        public void ChangeAlertOwnerOnDelete(int userId, int newOwnerId, ICollection<int> alertIds)
        {
            if (alertIds != null && alertIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var alertDetails = ctx.Alerts.Where(x => x.UserID == userId && alertIds.Contains(x.ID)).ToList();
                    foreach (var alertDetail in alertDetails)
                    {
                        alertDetail.UserID = newOwnerId;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// The accessible alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="alertAuthorizationMode">The alert authorization mode.</param>
        /// <returns>Returns the accessible alerts.</returns>
        public DataSet GetAccessibleAlerts(int userId, ICollection<int> alertIds, AlertAuthorizationMode alertAuthorizationMode)
        {
            DataSet accessibleAlerts;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sql = " SELECT Alert.ID AS AlertId FROM Alert INNER JOIN AppUser ON AppUser.UserID = Alert.UserID INNER JOIN Company ON Company.CompID = AppUser.CompID WHERE Alert.MarkDeleted <> 1 AND Alert.UserID=@UserId AND Alert.ID IN ({0}) ";
                if (alertAuthorizationMode == AlertAuthorizationMode.WriteAccess)
                {
                    sql += " UNION ";
                    sql += " SELECT SharedAlerts.AlertID AS AlertId FROM SharedAlerts INNER JOIN AppUser ON AppUser.UserID = SharedAlerts.UserID INNER JOIN Company ON Company.CompID = AppUser.CompID  WHERE SharedAlerts.UserID=@UserId AND SharedAlerts.AlertID IN ({0})  AND SharedAlerts.AccessRights=" + "'" + SharingAccessType.Write + "'";
                }
                else if (alertAuthorizationMode == AlertAuthorizationMode.Access)
                {
                    sql += " UNION ";
                    sql += " SELECT SharedAlerts.AlertID AS AlertId FROM SharedAlerts INNER JOIN AppUser ON AppUser.UserID = SharedAlerts.UserID INNER JOIN Company ON Company.CompID = AppUser.CompID WHERE SharedAlerts.UserID=@UserId AND SharedAlerts.AlertID IN ({0})";
                }
                objDb.AddParameter("@UserId", userId);
                var alertIdParams = objDb.AddParameters("a", alertIds.Distinct().ToList());
                accessibleAlerts = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sql, alertIdParams));
            }
            return accessibleAlerts;
        }

        /// <summary>
        /// Gets the accessible custom filter.
        /// </summary>
        /// <param name="preSelectionProfileData">The pre selection profile data.</param>
        /// <param name="customFilterAuthorizationMode">The custom filter authorization mode.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns the accessible custom filter.
        /// </returns>
        public DataSet GetAccessibleCustomFilter(PreSelectionProfileDTO preSelectionProfileData, CustomFilterAuthorizationMode customFilterAuthorizationMode, int subSiteId)
        {
            if (preSelectionProfileData != null)
            {
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    var sql = " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles WHERE PreSelectionProfiles.MarkDeleted <> 1 AND PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.ID=@customFilterId";
                    if (customFilterAuthorizationMode == CustomFilterAuthorizationMode.Access)
                    {
                        sql += " UNION ";
                        sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.MarkDeleted = 0 AND PreselectionProfileSiteMapping.SiteID=@SiteId AND PreSelectionProfiles.ID=@customFilterId";
                        sql += " UNION ";
                        sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID IN(SELECT UserId FROM AppUser Where CompID=@CompId) AND PreSelectionProfiles.UserID<>@UserId AND SharingType=@SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteID  AND PreSelectionProfiles.ID=@customFilterId";
                        sql += " UNION ";
                        sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserId) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompId) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId) AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID=@customFilterId";
                        sql += " UNION ";
                        sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserId AND SharePreSelectionProfiles.IsAccess=1 AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID=@customFilterId";
                    }
                    else if (customFilterAuthorizationMode == CustomFilterAuthorizationMode.WriteAccess)
                    {
                        sql += " UNION ";
                        sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.ID=@customFilterId  AND PreSelectionProfiles.CompanyAccessRights=@AccessRights AND SharingType=@SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.UserID IN(SELECT UserId FROM AppUser Where CompID=@CompId)  AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.UserID<>@UserId ";
                        sql += " UNION ";
                        sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserId) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompId) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId) AND PreselectionProfileSiteMapping.SiteID=@SiteID AND SharePreSelectionProfileDept.AccessRights=@AccessRights AND PreSelectionProfiles.ID=@customFilterId ";
                        sql += " UNION ";
                        sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserId AND SharePreSelectionProfiles.IsAccess=1 AND SharePreSelectionProfiles.AccessRights=@AccessRights AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID = @customFilterId ";
                        objDb.AddParameter("@AccessRights", SharingAccessType.Write, DbType.AnsiString);
                    }

                    objDb.AddParameter("@SiteID", subSiteId);
                    objDb.AddParameter("@UserId", preSelectionProfileData.UserID);
                    objDb.AddParameter("@SharingTypeCompany", SharingTypes.Company);
                    objDb.AddParameter("@SharingTypeGroup", SharingTypes.Group);
                    objDb.AddParameter("@CompId", preSelectionProfileData.CompanyId);
                    objDb.AddParameter("@customFilterId", preSelectionProfileData.AwarenessId);
                    return objDb.ExecuteDataSet(sql);
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetAlerts(ICollection<int> alertIds)
        {
            var sqlQuery = new StringBuilder();
            var ids = string.Join(",", alertIds.Select(x => x));
            sqlQuery.Append("SELECT Alert.ID,IsNull(SearchInfo,'') as SearchInfo,SearchType,ISNULL(SendAlertEmail,1) AS SendAlertEmail,Alert.Name,ISNULL(IsSeparateCC,1) AS IsSeparateCC,SiteID,SiteInformation.Code AS SiteCode,Frequency,ISNULL(CopyTo,'') AS CopyTo,ISNULL(NoAlertToOwner,0) AS NoAlertToOwner,ISNULL(AlertsSent,0) AS AlertsSent,ISNULL(Remarks,'') AS Remarks,UserID,ISNULL(Day,0) AS Day,isnull(CriteriaModifiedOn, DateCreated) as SaveDate,ISNULL(FilterQueries,'') AS FilterQueries,MarkDeleted,(SELECT CASE WHEN (Select Count(DossierHeaderAlertMapping.AlertId) From DossierHeaderAlertMapping WHERE DossierHeaderAlertMapping.AlertId=Alert.ID) > 0 THEN 1 ELSE 0 END) as ConnetedWithNewsletter ");
            sqlQuery.Append("FROM Alert INNER JOIN SiteInformation ON SiteInformation.ID = Alert.SiteID WHERE Alert.ID IN (" + ids + ") ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the alerts for eligibility.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns the alerts for eligibility.
        /// </returns>
        public DataSet GetAlertsForEligibility(int alertId, int subSiteId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Alert.ID FROM Alert ");
            sqlQuery.Append("INNER JOIN AppUser ON Alert.UserID = AppUser.UserId ");
            sqlQuery.Append("INNER JOIN Company ON Company.CompID = AppUser.CompID ");
            sqlQuery.Append("INNER JOIN CompanySiteAccess ON CompanySiteAccess.CompID=Company.CompID ");
            sqlQuery.Append("LEFT OUTER JOIN CustomerSSODetail ON CustomerSSODetail.CompID=Company.CompID ");
            sqlQuery.Append("WHERE Alert.Active=1 AND AppUser.MarkDeleted <> 'y' AND Company.MarkDeleted <> 'y' AND Alert.MarkDeleted=0 AND (ISNULL(Alert.SendAlertEmail,1)=1 OR (IsNull(Alert.SendAlertEmail,1)=0 AND EXISTS(Select DossierHeaderAlertMapping.AlertId From DossierHeaderAlertMapping WHERE DossierHeaderAlertMapping.AlertId=Alert.Id))) AND Alert.SiteID=@SiteId AND Alert.Id=@AlertId AND (AppUser.StartDate IS NULL OR AppUser.StartDate <= dbo.ufn_getDateOnly(GETDATE())) AND (AppUser.EndDate IS NULL OR AppUser.EndDate >= dbo.ufn_getDateOnly(GETDATE())) AND (Company.Contract_Start <= dbo.ufn_getDateOnly(GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= dbo.ufn_getDateOnly(GETDATE())) AND CompanySiteAccess.SiteID=@SiteId ");
            sqlQuery.Append("AND dbo.ufn_GetVerifiedEmailAddress(AppUser.Email, ISNULL(CustomerSSODetail.UseAlternativeUserIdentification,0),AppUser.IsEmailVerified) <>'' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@SiteId", subSiteId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the alerts data for eligibility.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the alerts data for eligibility.
        /// </returns>
        public DataSet GetAlertsDataForEligibility(int alertId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ID FROM SharedAlerts WHERE AlertID=@AlertID AND UserID=@UserID AND IsSubscribedForEmail=1");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@UserID", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the alert detail with access data.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns alert detail with access data</returns>
        public DataSet GetAlertDetailWithAccessData(int alertId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Alert.ID, Alert.UserID, Alert.Name, Alert.Remarks, Alert.SearchType, IsNull(CriteriaModifiedOn, DateCreated) as SaveDate, Alert.SearchInfo, Alert.FilterQueries, PastPreselectionprofileData, ISNULL(IsExternalPreSelectionProfileUsed,0) As IsExternalPreSelectionProfileUsed, Alert.SiteID, Alert.Frequency, ");
            sqlQuery.Append("ISNULL((CASE WHEN Alert.UserID=@UserId THEN Alert.LastSearchDate ELSE SharedAlerts.LastSearchDate END), ISNULL(CriteriaModifiedOn, DateCreated)) AS LastSearchDate, Alert.CriteriaModifiedOn ");
            sqlQuery.Append("FROM Alert INNER JOIN AppUser ON Alert.UserID=AppUser.UserID ");
            sqlQuery.Append("INNER JOIN Company ON AppUser.CompID=Company.CompID ");
            sqlQuery.Append("LEFT OUTER JOIN SharedAlerts ON SharedAlerts.AlertID=Alert.ID AND SharedAlerts.UserID=@UserId ");
            sqlQuery.Append("WHERE Alert.ID=@AlertId AND (Alert.UserId=@UserId OR SharedAlerts.UserId=@UserId) AND Alert.MarkDeleted=0 AND AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
            sqlQuery.Append("AND Company.Contract_Start <= CONVERT(DATETIME,CONVERT(Date, GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) ");
            sqlQuery.Append("AND (AppUser.StartDate IS NULL OR AppUser.StartDate <= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) AND (AppUser.EndDate IS NULL OR AppUser.EndDate >= CONVERT(DATETIME,CONVERT(Date, GETDATE())))");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the alert detail for replay.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns alert detail</returns>
        public DataSet GetAlertDetailForReplay(int alertId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Alert.ID, Alert.UserID, Alert.Name, Alert.Remarks, Alert.SearchType, IsNull(CriteriaModifiedOn, DateCreated) as SaveDate, Alert.SearchInfo, Alert.Frequency, AppUser.CompID, SiteInformation.Code AS SiteCode ");
            sqlQuery.Append("FROM Alert INNER JOIN AppUser ON Alert.UserID=AppUser.UserID ");
            sqlQuery.Append("INNER JOIN Company ON AppUser.CompID=Company.CompID ");
            sqlQuery.Append("INNER JOIN SiteInformation ON SiteInformation.ID = Alert.SiteID ");
            sqlQuery.Append("WHERE Alert.ID=@AlertId AND Alert.MarkDeleted=0 AND AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
            sqlQuery.Append("AND Company.Contract_Start <= CONVERT(DATETIME,CONVERT(Date, GETDATE())) AND (Company.Contract_End IS NULL OR Company.Contract_End >= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) ");
            sqlQuery.Append("AND (AppUser.StartDate IS NULL OR AppUser.StartDate <= CONVERT(DATETIME,CONVERT(Date, GETDATE()))) AND (AppUser.EndDate IS NULL OR AppUser.EndDate >= CONVERT(DATETIME,CONVERT(Date, GETDATE())))");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void UpdateLastSearchDate(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alert = ctx.Alerts.FirstOrDefault(x => x.ID == alertId);
                if (alert != null)
                {
                    alert.LastSearchDate = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        ///Return all alerttag based on ownerId and alertId.
        ///</summary>
        ///<param name="ownerId">The Owner Id.</param>
        ///<param name="alertId">The alert Id.</param>
        public IEnumerable<AlertTagMappingDTO> GetAllAlertTagsByOwnerId(int ownerId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AlertTagMappings.Join(ctx.AlertTags, atm => atm.AlertTagID, at => at.ID, (atm, at) =>
                    new { ALertTagMap = atm, alertTag = at }).Select(x =>
                          new AlertTagMappingDTO
                          {
                              UserID = x.ALertTagMap.UserID,
                              Alert = x.ALertTagMap.Alert,
                              AlertID = x.ALertTagMap.AlertID,
                              AlertTagID = x.ALertTagMap.AlertTagID,
                              ID = x.ALertTagMap.ID,
                              AlertTag = x.ALertTagMap.AlertTag,
                              TagName = x.alertTag.TagName
                          }).Where(p => p.UserID == ownerId && p.AlertID == alertId).ToList();
            }
        }

        /// <summary>
        /// Gets the alert profile mapping data by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns alert profile mapping data by custom filter identifier.
        /// </returns>
        public DataSet GetAlertProfileMappingData(int customFilterId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Id, CompId, PastPreselectionProfileData, IsExternalPreSelectionProfileUsed ");
            sqlQuery.Append("FROM Alert INNER JOIN AppUser ON Alert.UserId = AppUser.UserId WHERE Id IN ");
            sqlQuery.Append("(SELECT AlertId FROM AlertPreselectionProfileMapping WHERE PreselectionProfileId = @CustomFilterId) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CustomFilterId", customFilterId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the sharing information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Alert
        /// </returns>
        public AlertDTO GetSharingInformation(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(a => a.ID == alertId && !a.MarkDeleted).Select(a => new AlertDTO
                { Type = a.Type, UserID = a.UserID }).FirstOrDefault();

            }
        }

        /// <summary>
        /// Gets the awareness for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns alert details
        /// </returns>
        public DataSet GetAwarenessForHomepage(int userId, int siteId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ID,Name,SearchInfo,SearchType,SendAlertEmail,IsSeparateCC FROM(SELECT ID,Name,SearchInfo,SearchType,SendAlertEmail,IsSeparateCC FROM Alert WHERE UserID = @UserId AND SiteID=@SiteID AND MarkDeleted = 0 AND Alert.ID NOT IN (SELECT AwarenessId FROM HomepageAwareness where AwarenessType = @FilterType AND HomepageAwareness.UserId =@UserId And ISNULL(HomepageAwareness.IsDeleted,'0')<>1 AND IsPinned=1 ) AND Alert.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "' ");
            sqlQuery.Append("UNION ALL SELECT AL.ID,AL.Name,AL.SearchInfo,AL.SearchType,AL.SendAlertEmail,AL.IsSeparateCC FROM Alert AL INNER  JOIN SharedAlerts SA ON SA.AlertID = AL.ID WHERE SA.UserID = @UserId AND AL.SiteID = @SiteID AND AL.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y') AND AL.MarkDeleted = 0 AND AL.ID NOT IN (SELECT AwarenessId FROM HomepageAwareness where AwarenessType = @FilterType AND HomepageAwareness.UserId =@UserId And ISNULL(HomepageAwareness.IsDeleted,'0')<>1 AND IsPinned=1 ) AND AL.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "' ) AS A ORDER BY A.NAME");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@SiteID", siteId);
                objDb.AddParameter("@FilterType", AwarenessFixFilterType.Alert, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the awareness data for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns awareness data for homepage
        /// </returns>
        public DataSet GetAwarenessDataForHomepage(int userId, int siteId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT HomepageAwareness.Id AS HomepageAwarenessId,HomepageAwareness.AwarenessId AS AwarenessId,Alert.Name,Alert.SearchInfo,Alert.SearchType,Alert.SendAlertEmail,Alert.IsSeparateCC,HomepageAwareness.IsPinned AS IsPinned,HomepageAwareness.IsDeleted AS IsDeleted,HomepageAwareness.ModifiedDate AS ModifiedDate, Alert.Type, Alert.Remarks, Alert.Frequency ");
            sqlQuery.Append(" FROM Alert INNER JOIN HomepageAwareness ON HomepageAwareness.AwarenessId = Alert.ID WHERE HomepageAwareness.UserID=@UserId and Alert.SiteID=@SiteID and Alert.markdeleted=0 and ISNULL(HomepageAwareness.IsDeleted,'0')<>1");
            sqlQuery.Append(" AND Alert.ID IN (SELECT AwarenessId FROM HomepageAwareness where AwarenessType=@FilterType AND HomepageAwareness.UserId=@UserId) ");
            sqlQuery.Append(" AND Alert.ID IN (SELECT Alert.ID FROM Alert INNER JOIN AppUser ON AppUser.UserID = Alert.UserID WHERE Alert.MarkDeleted=0 AND Alert.UserID=@UserId AND AppUser.MarkDeleted = 'N' UNION ");
            sqlQuery.Append(" SELECT SharedAlerts.AlertID FROM SharedAlerts INNER JOIN AppUser ON AppUser.UserID = SharedAlerts.UserID WHERE SharedAlerts.UserID=@UserId AND AppUser.MarkDeleted = 'N') AND Alert.SearchType <> '" + Core.Common.Constants.SearchType.Library + "' ");
            sqlQuery.Append("order by IsPinned desc,ModifiedDate desc,Alert.Name asc ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@SiteID", siteId);
                objDb.AddParameter("@FilterType", AwarenessFixFilterType.Alert, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the awareness data for homepage preview.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns awareness data for homepage preview
        /// </returns>
        public DataSet GetAwarenessDataForHomepagePreview(int alertId, int userId, int siteId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT HomepageAwareness.AwarenessId AS AwarenessId, Alert.SearchInfo, Alert.SearchType, Alert.Type, Alert.Remarks, Alert.Frequency ");
            sqlQuery.Append(" FROM Alert INNER JOIN HomepageAwareness ON HomepageAwareness.AwarenessId = Alert.ID WHERE HomepageAwareness.UserID=@UserId and HomepageAwareness.AwarenessType=@FilterType and Alert.markdeleted=0 and ISNULL(HomepageAwareness.IsDeleted,'0')<>1");
            sqlQuery.Append(" AND Alert.ID IN (SELECT Alert.ID FROM Alert INNER JOIN AppUser ON AppUser.UserID = Alert.UserID WHERE Alert.MarkDeleted=0 AND Alert.UserID=@UserId AND AppUser.MarkDeleted = 'N' UNION ");
            sqlQuery.Append(" SELECT SharedAlerts.AlertID FROM SharedAlerts INNER JOIN AppUser ON AppUser.UserID = SharedAlerts.UserID WHERE SharedAlerts.UserID=@UserId AND AppUser.MarkDeleted = 'N') ");
            sqlQuery.Append(" AND Alert.ID=@AlertID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@SiteID", siteId);
                objDb.AddParameter("@FilterType", AwarenessFixFilterType.Alert, DbType.AnsiString);
                objDb.AddParameter("@AlertID", alertId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the alert details for execute.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns alert details.
        /// </returns>
        public AlertDTO GetAlertDetailsForExecute(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(a => a.ID == id && !a.MarkDeleted).Select(a => new AlertDTO { SendAlertEmail = a.SendAlertEmail, SearchType = a.SearchType, ID = a.ID, LastSearchDate = a.LastSearchDate, CriteriaModifiedOn = a.CriteriaModifiedOn, DateCreated = a.DateCreated, SearchInfo = a.SearchInfo }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alerts information.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert information.
        /// </returns>
        public DataSet GetAlertsInformation(ICollection<int> alertIds, int userId)
        {
            var sqlQuery = new StringBuilder();
            DataSet alertRemarks;
            sqlQuery.Append("SELECT ID,Name,0 AS IsSharedUser,UserID,'W' AS AccessRights,Alert.Type FROM Alert WHERE MarkDeleted=0 AND userid=@UserID AND ID IN({0}) ");
            sqlQuery.Append("UNION SELECT SharedAlerts.AlertID AS ID,Name,1 AS IsSharedUser,SharedAlerts.UserID,SharedAlerts.AccessRights,Alert.Type FROM Alert ");
            sqlQuery.Append("INNER JOIN SharedAlerts ON Alert.ID = SharedAlerts.AlertID WHERE Alert.MarkDeleted=0 AND SharedAlerts.UserID=@UserID AND SharedAlerts.AlertID IN({0})");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                var param = objDb.AddParameters("a", alertIds.Distinct().ToList());
                alertRemarks = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
            return alertRemarks;
        }

        /// <summary>
        /// Updates the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void UpdateAlert(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alert = ctx.Alerts.FirstOrDefault(c => c.ID == alertId);
                if (alert != null)
                {
                    alert.MarkDeleted = true;
                    alert.DeletedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the accessible custom filters from ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="customFilterAuthorizationMode">The custom filter authorization mode.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetAccessibleCustomFilters(int userId, int companyId, ICollection<int> customFilterIds, CustomFilterAuthorizationMode customFilterAuthorizationMode, int subSiteId)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sql = " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles WHERE PreSelectionProfiles.MarkDeleted <> 1 AND PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.ID IN ({0} )";
                if (customFilterAuthorizationMode == CustomFilterAuthorizationMode.Access)
                {
                    sql += " UNION ";
                    sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.MarkDeleted = 0 AND PreselectionProfileSiteMapping.SiteID=@SiteId AND PreSelectionProfiles.ID IN ( {0} )";
                    sql += " UNION ";
                    sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID IN(SELECT UserId FROM AppUser Where CompID=@CompId) AND PreSelectionProfiles.UserID<>@UserId AND SharingType=@SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteID  AND PreSelectionProfiles.ID IN ( {0} )";
                    sql += " UNION ";
                    sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserId) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompId) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId) AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID IN ( {0} )";
                    sql += " UNION ";
                    sql += " SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserId AND SharePreSelectionProfiles.IsAccess=1 AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID IN ( {0} )";
                }

                objDb.AddParameter("@SiteID", subSiteId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@SharingTypeCompany", SharingTypes.Company);
                objDb.AddParameter("@SharingTypeGroup", SharingTypes.Group);
                objDb.AddParameter("@CompId", companyId);
                var customFilterIdParams = objDb.AddParameters("a", customFilterIds.Distinct().ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sql, customFilterIdParams));
            }
        }

        /// <summary>
        /// Gets the alerts data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="orderBy">The order by.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public DataSet GetAlertsData(int userId, int startOffset, int? pageSize, string searchText, string orderBy, int subSiteId)
        {
            var alertsQuery = new StringBuilder();
            var countQuery = new StringBuilder();
            alertsQuery.Append("SELECT * FROM (SELECT ROW_NUMBER() OVER(ORDER BY " + ParseAlertSortOrder(orderBy) + ") AS RowNum, * FROM (");
            alertsQuery.Append("SELECT  Id, Name, Searchtype,(SELECT COUNT(*) FROM SharedAlerts WHERE SharedAlerts.AlertID = al.Id) AS Shared, AlertsSent, DateCreated, isnull(DateModified, DateCreated) AS SaveDateSort, SearchInfo, FilterQueries FROM alert AS al ");
            alertsQuery.Append("WHERE (al.userid = @UserId) AND al.MarkDeleted = 0 AND al.SiteID = @SiteId AND al.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "' ");
            alertsQuery.Append("UNION ALL ");
            alertsQuery.Append("SELECT alert.id, Name, Searchtype,(SELECT COUNT(*) FROM SharedAlerts WHERE SharedAlerts.AlertID = Alert.Id ) AS Shared, Alert.AlertsSent, Alert.DateCreated, isnull(Alert.DateModified, Alert.DateCreated) AS SaveDateSort, Alert.SearchInfo, FilterQueries FROM alert  ");
            alertsQuery.Append("INNER JOIN SharedAlerts on alert.ID = SharedAlerts.Alertid WHERE Alert.MarkDeleted = 0 AND Alert.SiteID = @SiteId AND SharedAlerts.userId = @UserId AND Alert.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "' ");
            alertsQuery.Append(") AS Alertdata ");
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                alertsQuery.Append("WHERE Name like @SearchText");
            }
            alertsQuery.Append(" ) AS Alerts ");
            if (pageSize.HasValue)
            {
                alertsQuery.Append("WHERE Alerts.RowNum BETWEEN @StartOffset AND @PageSize ");
            }

            countQuery.Append("SELECT SUM(Count) AS Count FROM  ");
            countQuery.Append("(SELECT  COUNT(*) AS Count  FROM alert AS al  WHERE (al.userid = @UserId) AND al.SiteID = @SiteId AND al.MarkDeleted = 0 ");
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                countQuery.Append("AND al.Name like @SearchText ");
            }
            countQuery.Append("UNION ALL ");
            countQuery.Append("SELECT COUNT(*) AS Count FROM alert ");
            countQuery.Append("INNER JOIN SharedAlerts on alert.ID = SharedAlerts.Alertid where Alert.MarkDeleted = 0 AND Alert.SiteID = @SiteId AND ");
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                countQuery.Append("Alert.Name like @SearchText AND  ");
            }
            countQuery.Append(" SharedAlerts.userId = @UserId) AS TotalAlerts");

            var alerts = GetAlertData(userId, startOffset, pageSize, searchText, subSiteId, alertsQuery);
            var totalCount = GetAlertData(userId, 0, null, searchText, subSiteId, countQuery);

            var dsFinal = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            if (alerts != null && alerts.Tables.Count > 0)
            {
                alerts.Tables[0].TableName = "Alerts";
                dsFinal.Tables.Add(alerts.Tables[0].Copy());
            }
            if (totalCount != null && totalCount.Tables.Count > 0)
            {
                totalCount.Tables[0].TableName = "TotalAlerts";
                dsFinal.Tables.Add(totalCount.Tables[0].Copy());
            }
            return dsFinal;
        }

        /// <summary>
        /// Gets the data of alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns the data of alerts.
        /// </returns>
        public ICollection<AlertDTO> GetAlertsData(ICollection<int> alertIds, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(a => alertIds.Contains(a.ID) && !a.MarkDeleted && a.SiteID == siteId).Select(item => new AlertDTO { ID = item.ID, Name = item.Name, UserID = item.UserID }).ToList();
            }
        }

        /// <summary>
        /// Gets the name of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert name.
        /// </returns>
        public string GetAlertName(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(x => x.ID == alertId && !x.MarkDeleted).Select(x => x.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userId">The login user identifier.</param>
        /// <returns>
        /// Returns data set
        /// </returns>
        public DataSet GetAlertsInformationForPreview(ICollection<int> alertIds, int userId)
        {
            var sqlQuery = new StringBuilder();
            DataSet alertInformation;
            sqlQuery.Append("SELECT Alert.Name as Name,ISNULL(Remarks,'') as Remarks, DateCreated, DateModified, UserID,Frequency,ISNULL(SendAlertEmail,1) as SendAlertEmail,AlertsSent,SearchType,");
            sqlQuery.Append(" ISNULL(Alert.isSeparateCC,1) as isSeparateCC,Alert.SearchInfo,");
            sqlQuery.Append(" ISNULL(NoAlertToOwner,0) as NoAlertToOwner,");
            sqlQuery.Append(" Type as TypeID,CompanyAccessRights,");
            sqlQuery.Append(" (SELECT FullName FROM AppUser WHERE AppUser.UserID=Alert.UserID) AS Owner,");
            sqlQuery.Append(" (SELECT COUNT(*) FROM SharedAlerts WHERE SharedAlerts.AlertId = Alert.ID AND ");
            sqlQuery.Append(" SharedAlerts.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y')) AS TotalUserShared,");
            sqlQuery.Append(" (SELECT COUNT(*) FROM ShareAlertDept WHERE ShareAlertDept.AlertId = Alert.ID AND ");
            sqlQuery.Append(" ShareAlertDept.DepartmentName IN (SELECT DISTINCT Department FROM AppUser WHERE MarkDeleted <> 'Y')) ");
            sqlQuery.Append(" AS TotalDeptShared,");
            sqlQuery.Append(" (Case ISNULL(Alert.SendAlertEmail,1) When '0' then 'Nee' Else 'Ja' End) AS EmailText, ");
            sqlQuery.Append(" (SELECT TOP 1 AccessRights FROM SharedAlerts WHERE SharedAlerts.AlertId = Alert.ID AND ");
            sqlQuery.Append(" UserID=@LoginUserID ) AS ToMeSharedAsUser,");
            sqlQuery.Append(" (SELECT TOP 1 AccessRights FROM ShareAlertDept WHERE ShareAlertDept.AlertId = Alert.ID");
            sqlQuery.Append(" AND DepartmentName IN (SELECT Department FROM AppUser WHERE UserID=@LoginUserID ");
            sqlQuery.Append(" AND MarkDeleted <> 'Y')) AS ToMeSharedAsDept,(SiteInformation.Code) as SiteCode,(SiteInformation.Name) as SiteName, Alert.ID as AlertId");
            sqlQuery.Append(" FROM Alert,SiteInformation WHERE Alert.ID IN({0})  and SiteInformation.ID= Alert.SiteID;");
            sqlQuery.Append("SELECT UserID,AlertID,AlertsSent,IsSubscribedForEmail FROM SharedAlerts WHERE AlertID IN({0}) AND UserID=@LoginUserID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@LoginUserID", userId);
                var param = objDb.AddParameters("a", alertIds.Distinct().ToList());
                alertInformation = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
            return alertInformation;
        }

        /// <summary>
        /// Gets the alert shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alerts count 
        /// </returns>
        public int GetAlertSharedUsersWithWriteAccess(int alertId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT SUM(t.sharingCount) FROM( ");
            sqlQuery.Append(" (SELECT COUNT(appuser.userid) as sharingCount FROM SharedAlerts,Appuser ");
            sqlQuery.Append(" WHERE appuser.Markdeleted='N' AND SharedAlerts.userid=appuser.userid ");
            sqlQuery.Append(" AND alertid=@AlertID AND (AddedFrom=@Individual OR AddedFrom=@Company OR AddedFrom=@Department) AND AccessRights = @WriteAccess) ");
            sqlQuery.Append(" UNION ALL ");
            sqlQuery.Append("(SELECT COUNT(ShareAlertDept.AlertID) as sharingCount  FROM ShareAlertDept WHERE alertid=@AlertID AND AccessRights = @WriteAccess) ");
            sqlQuery.Append(" )t ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertID", alertId);
                objDb.AddParameter("@Individual", AlertSharingAddedFromType.Individual, DbType.AnsiString);
                objDb.AddParameter("@Company", AlertSharingAddedFromType.Company, DbType.AnsiString);
                objDb.AddParameter("@Department", AlertSharingAddedFromType.Department, DbType.AnsiString);
                objDb.AddParameter("@WriteAccess", SharingAccessType.Write, DbType.AnsiString);
                return Convert.ToInt32(objDb.ExecuteScalar(sqlQuery.ToString()), CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Gets the alerts by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns alerts for specific user.
        /// </returns>
        public DataSet GetAlertsByUserId(int userId, int subSiteId)
        {
            var sqlQuery = new StringBuilder();
            DataSet alerts;
            sqlQuery.Append("SELECT Alert.id AS id,Alert.name AS name FROM Alert, ");
            sqlQuery.Append("(SELECT u.* FROM appuser U, Company C WHERE (c.compid = u.compid) AND (Contract_Start <= dbo.ufn_getDateOnly(getdate()))");
            sqlQuery.Append("AND (Contract_End IS NULL OR Contract_End >= dbo.ufn_getDateOnly(getdate()))) AS T  ");
            sqlQuery.Append("WHERE(Alert.userid = T.UserId  AND Alert.Userid=@UserID AND (StartDate IS NULL OR StartDate <= dbo.ufn_getDateOnly(getdate()))) ");
            sqlQuery.Append("AND (EndDate IS NULL OR EndDate >= dbo.ufn_getDateOnly(getdate())) AND T.MarkDeleted <> 'y' AND Alert.MarkDeleted=0 AND Alert.SiteID= @SiteID  AND Alert.SearchType <> 'Dossiers' AND Alert.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "'");
            sqlQuery.Append("UNION SELECT Alert.id AS id, Alert.name AS name FROM Alert,sharedalerts, ");
            sqlQuery.Append("(SELECT u.* FROM appuser U, Company C WHERE (c.compid = u.compid) AND (Contract_Start <= dbo.ufn_getDateOnly(getdate())) AND (Contract_End IS NULL OR Contract_End >= dbo.ufn_getDateOnly(getdate()))) AS T  WHERE(Alert.userid = T.UserId AND sharedalerts.Userid=@UserID AND (StartDate IS NULL OR StartDate <= dbo.ufn_getDateOnly(getdate()))) ");
            sqlQuery.Append("AND (EndDate IS NULL OR EndDate >= dbo.ufn_getDateOnly(getdate())) AND T.MarkDeleted <> 'y' AND Alert.ID=sharedalerts.AlertID AND Alert.MarkDeleted=0 AND Alert.SiteID= @SiteID  AND Alert.SearchType <> 'Dossiers' AND Alert.SearchType <>  '" + Core.Common.Constants.SearchType.Library + "' ORDER BY Alert.name ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@SiteID", subSiteId);
                alerts = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            return alerts;
        }


        /// <summary>
        /// Gets the alert owner information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert owner information.
        /// </returns>
        public AppUser GetAlertOwnerInformation(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from alert in ctx.Alerts
                        join appUser in ctx.AppUsers on alert.UserID equals appUser.UserID
                        where alert.ID == alertId
                        select appUser).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alert name by identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert name.
        /// </returns>
        public string GetAlertNameById(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(x => x.ID == alertId).Select(x => x.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether is alert exist the specified alert name.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// True if is alert exist the specified alert name otherwise, false.
        /// </returns>
        public bool IsAlertExist(string alertName, int userId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Count(item => item.Name.Equals(alertName) && item.UserID == userId && item.SiteID == siteId && !item.MarkDeleted) > 0;
            }
        }

        /// <summary>
        /// Determines whether is alert exist the specified alert name.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// True if is alert exist the specified alert name otherwise, false.
        /// </returns>
        public bool IsAlertExist(string alertName, int userId, int siteId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Count(item => item.Name.Equals(alertName) && item.UserID == userId && item.SiteID == siteId && !item.MarkDeleted && item.ID != alertId) > 0;
            }
        }

        /// <summary>
        /// Gets the count alerts by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alerts count 
        /// </returns>
        public int GetAlertsCountByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Count(item => item.UserID == userId && !item.MarkDeleted);
            }
        }

        /// <summary>
        /// Gets the shared alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// It returns the alert details.
        /// </returns>
        public AlertDTO GetAlert(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(x => x.ID == alertId && !x.MarkDeleted).Select(x => new AlertDTO { Name = x.Name, Remarks = x.Remarks, SendAlertEmail = x.SendAlertEmail, UserID = x.UserID, NoAlertToOwner = x.NoAlertToOwner, MarkDeleted = x.MarkDeleted, Type = x.Type }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the no alert to owner.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isPrivateType">if Private type set to true.</param>
        public void UpdateNoAlertToOwner(int alertId, int userId, bool isPrivateType)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("UPDATE Alert SET NoAlertToOwner=@NoAlertToOwner Where ID=@AlertId and userid =@UserId;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@NoAlertToOwner", true);
                objDb.ExecuteNonQuery(sqlQueryPart.ToString());
            }
        }

        /// <summary>
        /// Updates the is subscribed for email for shared user.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isSubscribedForEmail">if is subscribed for email set to true.</param>
        public void UpdateIsSubscribedForEmailForSharedUser(int alertId, int userId, bool isSubscribedForEmail)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("UPDATE SharedAlerts SET IsSubscribedForEmail=@IsSubscribedForEmail Where AlertID=@AlertID and userid =@UserId;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertID", alertId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@IsSubscribedForEmail", isSubscribedForEmail);
                objDb.ExecuteNonQuery(sqlQueryPart.ToString());
            }
        }

        /// <summary>
        /// Gets the email address of the user.
        /// </summary>
        /// <param name="userId">The userid identifier.</param>
        /// <returns>
        /// Returns user email address.
        /// </returns>
        public string GetUserEmailAddressByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(user => user.UserID == userId).Select(x => x.Email).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="userId">The alert identifier.</param>
        /// <returns>
        /// Returns alert information
        /// </returns>
        public ICollection<AlertDTO> GetAlertInformationByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(x => x.UserID == userId && !x.MarkDeleted).Select(item => new AlertDTO { ID = item.ID }).ToList();

            }
        }

        /// <summary>
        ///  Change Dossier OwnerInformation the specified dossier identifier.
        /// </summary>
        /// <param name="newOwnerUserId">The dossier identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void ChangeOwnerInformation(int newOwnerUserId, long alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertDetail = ctx.Alerts.FirstOrDefault(x => x.ID == alertId);
                if (alertDetail != null)
                {
                    alertDetail.UserID = newOwnerUserId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the type of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="type">The alert identifier.</param>
        /// <param name="userId">The alert identifier.</param>
        /// <returns>
        /// Returns alert type.
        /// </returns>
        public int GetNewOwnerUserId(long alertId, int userId, string type)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Join(ctx.AppUsers, shareAlert => shareAlert.UserID, user => user.UserID, (shareAlert, user) => new { shareAlert, user }).Where(x => x.user.MarkDeleted != "Y" && x.shareAlert.AlertID == alertId && x.shareAlert.AccessRights == type && x.shareAlert.UserID != userId).Select(x => x.user.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Change alert is shared.
        /// </summary>
        /// <param name="alertId">The alert id.</param>
        public bool CheckAlertIsShared(long alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Count(x => x.AlertID == alertId) > 0;
            }
        }

        /// <summary>
        /// Deletes the alert by companyId.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteAlertByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM Alert WHERE userID in (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the alert by userId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteAlertByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM Alert WHERE userID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Get alert owner list.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        public ICollection<int> GetOwners(ICollection<int> alertIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(a => alertIds.Contains(a.ID)).Select(a => a.UserID).ToList();
            }
        }

        /// <summary>
        /// Get alert owner name.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        public Dictionary<int, string> GetAlertsName(ICollection<int> alertIds)
        {
            using (LegalIntelligenceEntitiesExtended ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(a => alertIds.Contains(a.ID)).ToDictionary(d => d.ID, d => d.Name);
            }
        }

        /// <summary>
        /// Gets the change alertOwner.
        /// </summary>
        /// <param name="alertId">The AlertId.</param>
        /// <param name="oldOwnerId">The OldOwnerId.</param>
        /// <param name="newOwnerId">The NewOwnerId.</param>
        /// <param name="isPreventShareAccessToOldOwner">set to <c>true</c> if it prevents share access to old owner.</param>
        public void ChangeAlertOwner(int alertId, int oldOwnerId, int newOwnerId, bool isPreventShareAccessToOldOwner)
        {
            var sqlQuery = new StringBuilder();
            bool existingNoAlertToOwner = false;
            bool existingIsSubscribedForEmail = false;

            sqlQuery.Append("SELECT ISNULL(NoAlertToOwner,0) AS NoAlertToOwner FROM Alert WHERE ID=@AlertID AND MarkDeleted=0; SELECT IsSubscribedForEmail FROM SharedAlerts WHERE AlertID=@AlertID AND UserID=@NewOwnerID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                DataSet dsInfo;
                objDb.AddParameter("@AlertID", alertId);
                objDb.AddParameter("@NewOwnerID", newOwnerId);
                dsInfo = objDb.ExecuteDataSet(sqlQuery.ToString());
                if (dsInfo.HasData())
                {
                    if (dsInfo.Tables[0].Rows.Count > 0)
                    {
                        existingNoAlertToOwner = Convert.ToBoolean(dsInfo.Tables[0].Rows[0]["NoAlertToOwner"], CultureInfo.InvariantCulture);
                    }
                    if (dsInfo.Tables.Count == 2 && dsInfo.Tables[1].Rows.Count > 0)
                    {
                        existingIsSubscribedForEmail = Convert.ToBoolean(dsInfo.Tables[1].Rows[0]["IsSubscribedForEmail"], CultureInfo.InvariantCulture);
                    }
                }
            }
            var sql = new StringBuilder();
            sql.Append("SELECT ISNULL(NoAlertToOwner,0) AS NoAlertToOwner FROM Alert WHERE ID=@AlertID AND MarkDeleted=0; SELECT IsSubscribedForEmail FROM SharedAlerts WHERE AlertID=@AlertID AND UserID=@NewOwnerID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NewOwnerID", newOwnerId);
                objDb.AddParameter("@NoAlertToOwner", !existingIsSubscribedForEmail);
                objDb.AddParameter("@AlertID", alertId);
                objDb.ExecuteNonQuery(sql.ToString());

            }
            var sqlUpdate = new StringBuilder();
            sqlUpdate.Append("update alert set UserID=@NewOwnerID,NoAlertToOwner=@NoAlertToOwner where id=@AlertID ");
            using (DatabaseHelper objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NewOwnerID", newOwnerId);
                objDb.AddParameter("@NoAlertToOwner", !existingIsSubscribedForEmail);
                objDb.AddParameter("@AlertID", alertId);
                objDb.ExecuteNonQuery(sqlUpdate.ToString());
            }
            var sqlSharedDelete = new StringBuilder();
            sqlSharedDelete.Append("delete from sharedalerts where alertid=@AlertID  And userid =@NewOwnerID ");
            using (DatabaseHelper objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@NewOwnerID", newOwnerId);
                objDb.AddParameter("@AlertID", alertId);
                objDb.ExecuteNonQuery(sqlSharedDelete.ToString());
            }
            var sqlSharedDeleteOldUser = new StringBuilder();
            sqlSharedDeleteOldUser.Append("delete from sharedalerts where alertid=@AlertID  And userid = @OldOwnerID ");
            using (DatabaseHelper objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertID", alertId);
                objDb.AddParameter("@OldOwnerID", oldOwnerId);
                objDb.ExecuteNonQuery(sqlSharedDeleteOldUser.ToString());
            }
            if (!isPreventShareAccessToOldOwner)
            {
                var sqlSharedInsert = new StringBuilder();
                sqlSharedInsert.Append("insert into sharedalerts(AlertID,UserID,AccessRights,IsSubscribedForEmail) values( @AlertID ,@OldOwnerID ,'W',@IsSubscribedForEmail)");
                using (DatabaseHelper objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@AlertID", alertId);
                    objDb.AddParameter("@OldOwnerID", oldOwnerId);
                    objDb.AddParameter("@IsSubscribedForEmail", !existingNoAlertToOwner);
                    objDb.ExecuteNonQuery(sqlSharedInsert.ToString());
                }
            }
            RemoveHeaderMappingForUnsharedAlerts(alertId);
        }

        /// <summary>
        /// Gets the change alertOwner.
        /// </summary>
        /// <param name="alertId">The user ids.</param>
        public void RemoveHeaderMappingForUnsharedAlerts(int alertId)
        {
            using (LegalIntelligenceEntitiesExtended ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharedAlerts = ctx.SharedAlerts.Where(f => f.AlertID == alertId).Select(f => f.UserID);
                var dossierHeaderAlertMappings = (from head in ctx.DossierHeaderAlertMappings
                                                  join alrt in ctx.Alerts on head.AlertID equals alrt.ID
                                                  where head.AlertID == alertId && head.MappedBy != alrt.UserID && !sharedAlerts.Contains(head.MappedBy)
                                                  select head).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    ctx.DossierHeaderAlertMappings.RemoveRange(dossierHeaderAlertMappings);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets all alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="isIntradayRun">if set to <c>true</c> is intraday run.</param>
        /// <returns>
        /// Returns all alerts.
        /// </returns>
        public DataSet GetAllAlerts(ICollection<int> alertIds, ICollection<int> userIds, int siteId, bool isIntradayRun)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var sqlQuery = new StringBuilder();
                var idWhere = string.Empty;
                var userIdWhere = string.Empty;
                var alertIdWhere = string.Empty;
                sqlQuery.Append("SET DATEFIRST 1; SELECT Alert.ID,Alert.UserID,Alert.DateCreated AS SaveDate,Alert.CriteriaModifiedOn,Alert.SearchType,Alert.SearchInfo,Alert.Name,Alert.Type,T.FullName,T.Email,Alert.CopyTo,(SELECT FullName FROM AppUser WHERE UserID=Alert.UserID) AS username,ISNULL(NoAlertToOwner,0) AS NoAlertToOwner,ISNULL(FilterQueries,'') AS FilterQueries, Alert.IsExternalPreSelectionProfileUsed,ISNULL(T.CompID,0) CompID,Alert.PastPreselectionProfileData, (SELECT CASE WHEN (SELECT COUNT(DossierHeaderAlertMapping.AlertId) FROM DossierHeaderAlertMapping WHERE DossierHeaderAlertMapping.AlertId=Alert.ID) > 0 THEN 1 ELSE 0 END) AS ConnetedWithNewsletter, ISNULL(Alert.IsSeparateCC,1) AS IsSeparateCC ");
                sqlQuery.Append("FROM Alert, ");
                sqlQuery.Append("(SELECT U.UserID,U.CompID,U.FullName,U.Email,U.StartDate,U.EndDate,U.MarkDeleted,dbo.ufn_GetVerifiedEmailAddress(U.Email,(ISNULL((SELECT UseAlternativeUserIdentification FROM CustomerSSODetail WHERE CustomerSSODetail.CompID=C.CompID),0)),U.IsEmailVerified) AS VerifiedEmail FROM AppUser U INNER JOIN Company C ON C.CompID = U.CompID INNER JOIN CompanySiteAccess SA ON SA.CompID=C.CompID ");
                sqlQuery.Append("WHERE (Contract_Start <= dbo.ufn_getDateOnly(GETDATE())) ");
                sqlQuery.Append("AND (Contract_End IS NULL OR Contract_End >= dbo.ufn_getDateOnly(GETDATE())) AND SA.SiteID=@SiteId ");
                sqlQuery.Append(") as T ");
                sqlQuery.Append("WHERE (Alert.UserID = T.UserId AND T.VerifiedEmail <> '' AND Alert.Active=1 AND (StartDate IS NULL OR StartDate <= dbo.ufn_getDateOnly(GETDATE()))) ");
                sqlQuery.Append("AND (EndDate IS NULL OR EndDate >= dbo.ufn_getDateOnly(GETDATE())) AND T.MarkDeleted <> 'y' AND Alert.MarkDeleted=0 AND (ISNULL(Alert.SendAlertEmail, 1)=1 OR ( ISNULL(Alert.SendAlertEmail, 1)=0  AND EXISTS(SELECT DossierHeaderAlertMapping.AlertId FROM DossierHeaderAlertMapping WHERE DossierHeaderAlertMapping.AlertId=Alert.ID))) AND SiteID=@SiteId ");
                if (alertIds.HasItem() || userIds.HasItem())
                {
                    if (alertIds.HasItem())
                    {
                        var alertIdsParam = objDb.AddParameters("a", alertIds.ToList());
                        alertIdWhere = "Alert.Id IN (" + alertIdsParam + ")";
                    }
                    if (userIds.HasItem())
                    {
                        var userIdsParam = objDb.AddParameters("u", userIds.ToList());
                        userIdWhere = "Alert.UserId IN (" + userIdsParam + ")";
                    }
                    if (!string.IsNullOrWhiteSpace(alertIdWhere) && !string.IsNullOrWhiteSpace(userIdWhere))
                    {
                        idWhere = " AND (" + alertIdWhere + " OR " + userIdWhere + ")";
                    }
                    else if (!string.IsNullOrWhiteSpace(alertIdWhere))
                    {
                        idWhere = " AND (" + alertIdWhere + ")";
                    }
                    else if (!string.IsNullOrWhiteSpace(userIdWhere))
                    {
                        idWhere = " AND (" + userIdWhere + ")";
                    }
                }
                sqlQuery.Append(idWhere);
                if (isIntradayRun)
                {
                    sqlQuery.Append(" AND Alert.Frequency = @Frequency");
                    objDb.AddParameter("@Frequency", AlertFrequency.Intraday, DbType.AnsiString);
                }
                sqlQuery.Append(" ORDER BY Alert.UserID ");
                objDb.AddParameter("@SiteId", siteId);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
            }
        }

        /// <summary>
        /// Deletes the specified alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void Delete(long alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertDetail = ctx.Alerts.FirstOrDefault(x => x.ID == alertId);
                if (alertDetail != null)
                {
                    alertDetail.MarkDeleted = true;
                    alertDetail.DeletedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns Alert DTO
        /// </returns>
        public AlertDTO GetAlertInformation(int alertId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(item => item.ID == alertId && item.SiteID == siteId && !item.MarkDeleted).Select(item => new AlertDTO { Name = item.Name, Remarks = item.Remarks, SendAlertEmail = item.SendAlertEmail, Frequency = item.Frequency, Day = item.Day, UserID = item.UserID, IsSeparateCC = item.IsSeparateCC, SearchInfo = item.SearchInfo }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Saves the library alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="isEdit">The is edit.</param>
        public void SaveLibraryAlert(Alert requestData, bool isEdit)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (requestData.ID > 0)
                {
                    var alertData = ctx.Alerts.FirstOrDefault(x => x.ID == requestData.ID);
                    if (alertData == null) return;
                    alertData.Remarks = requestData.Remarks;
                    alertData.SendAlertEmail = requestData.SendAlertEmail;
                    alertData.Frequency = requestData.Frequency;
                    alertData.Day = requestData.Day;
                    alertData.DateModified = requestData.DateModified;
                    alertData.CriteriaModifiedOn = requestData.CriteriaModifiedOn;
                    alertData.Name = requestData.Name;
                    if (!isEdit)
                    {
                        alertData.LanguageId = requestData.LanguageId;
                    }
                    ctx.SaveChanges();
                }
                else
                {
                    requestData.IsSeparateCC = false;
                    requestData.Active = true;
                    requestData.AlertsSent = 0;
                    requestData.Type = SharingTypes.Private;
                    requestData.SendNotification = false;
                    ctx.Alerts.Add(requestData);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the alert identifier.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns Alert id
        /// </returns>
        public int GetAlertId(string name, int userId, int siteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(x => x.Name == name && x.SiteID == siteId && x.UserID == userId && x.MarkDeleted.Equals(false)).Select(x => x.ID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the awareness sent count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void UpdateAwarenessSentCount(int userId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alerts = ctx.Alerts.Where(c => c.ID == alertId && c.UserID == userId);
                if (alerts.Any())
                {
                    foreach (var alert in alerts)
                    {
                        alert.AlertsSent = (alert.AlertsSent ?? 0) + 1;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the book by company.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <param name="orderBy">The order by.</param>
        /// <returns>
        /// Return library alert
        /// </returns>
        public DataSet GetLibraryAlert(int userId, string searchText, int startRow, int endRow, string orderBy)
        {
            var query = new StringBuilder();
            query.Append("WITH Data_CTE AS ( ");
            query.Append("SELECT  Id, Name, Searchtype,AlertsSent, DateCreated, isnull(DateModified, DateCreated) AS SaveDateSort,SearchInfo,(SELECT CASE WHEN EXISTS (Select Top 1 ID From SharedAlerts WHERE SharedAlerts.AlertID=Alert.ID) THEN 1 ELSE 0 END) AS Shared, FilterQueries FROM Alert ");
            query.Append("WHERE Alert.userid = @UserId AND Alert.MarkDeleted = 0 AND Searchtype='" + Core.Common.Constants.SearchType.Library + "'");
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query.Append("AND Alert.Name LIKE  @SearchText ");
            }
            query.Append("),Count_CTE AS (  SELECT COUNT(*) AS Count FROM Data_CTE ) ");
            query.Append(",CrossJoin_CTE AS (SELECT *,ROW_NUMBER() OVER(ORDER BY Data_CTE." + ParseAlertSortOrder(orderBy) + ") AS RowFilter FROM Data_CTE CROSS JOIN Count_CTE ) ");
            query.Append("SELECT * FROM CrossJoin_CTE WHERE RowFilter BETWEEN @Start AND @End ORDER BY " + ParseAlertSortOrder(orderBy) + "");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@Start", startRow);
                objDb.AddParameter("@End", endRow);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Removes the library alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userId">The user identifier.</param>
        public void RemoveLibraryAlerts(ICollection<int> alertIds, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alerts = ctx.Alerts.Where(x => alertIds.Contains(x.ID));
                foreach (var alert in alerts)
                {
                    alert.MarkDeleted = true;
                    alert.DeletedOn = DateTime.Now;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the library alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns library alert data
        /// </returns>
        public AlertDTO GetEditAlertInformation(int userId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(a => a.ID == alertId && !a.MarkDeleted && a.UserID == userId).Select(a => new AlertDTO { Name = a.Name, Remarks = a.Remarks, SendAlertEmail = a.SendAlertEmail, Frequency = a.Frequency, Day = a.Day, SearchInfo = a.SearchInfo }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the library alert count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return total number of count
        /// </returns>
        public int GetLibraryAlertCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Count(item => item.UserID == userId && !item.MarkDeleted && item.SearchType.Equals(Core.Common.Constants.SearchType.Library));
            }
        }

        /// <summary>
        /// Gets the alert count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns total no of alerts made by user
        /// </returns>
        public int GetAlertCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Count(item => item.UserID == userId);
            }
        }

        /// <summary>
        /// Saves the alert.
        /// </summary>
        /// <param name="alert">The request data.</param>
        /// <param name="isEdit">The is edit.</param>
        /// <returns>
        /// return alert id
        /// </returns>
        public int SaveAlert(Alert alert, bool isEdit)
        {
            var alertId = 0;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (alert.ID > 0)
                {
                    var alertData = ctx.Alerts.FirstOrDefault(x => x.ID == alert.ID);
                    if (alertData == null) return alertId;
                    alertData.Remarks = alert.Remarks;
                    alertData.SendAlertEmail = alert.SendAlertEmail;
                    alertData.Frequency = alert.Frequency;
                    alertData.Day = alert.Day;
                    if (alert.DateModified.HasValue)
                    {
                        alertData.DateModified = alert.DateModified;
                    }
                    if (alert.CriteriaModifiedOn.HasValue)
                    {
                        alertData.CriteriaModifiedOn = alert.CriteriaModifiedOn;
                    }
                    alertData.IsSeparateCC = alert.IsSeparateCC;
                    if (isEdit)
                    {
                        alertData.Name = alert.Name;
                    }
                    else
                    {
                        alertData.FilterQueries = alert.FilterQueries;
                        alertData.SearchInfo = alert.SearchInfo;
                        alertData.SearchType = alert.SearchType;
                        alertData.LanguageId = alert.LanguageId;
                    }
                    ctx.SaveChanges();
                    alertId = alertData.ID;
                }
                else
                {
                    alert.Active = true;
                    alert.AlertsSent = 0;
                    alert.Type = SharingTypes.Private;
                    alert.SendNotification = false;
                    ctx.Alerts.Add(alert);
                    ctx.SaveChanges();
                    alertId = alert.ID;
                }
            }
            return alertId;
        }

        /// <summary>
        /// Updates the shared alert.
        /// </summary>
        /// <param name="alert">The alert.</param>
        public void UpdateSharedAlert(Alert alert)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertData = ctx.Alerts.FirstOrDefault(c => c.ID == alert.ID);
                if (alertData != null)
                {
                    alertData.Type = alert.Type;
                    alertData.CompanyAccessRights = alert.CompanyAccessRights;
                    alertData.SendNotification = alert.SendNotification;
                    if (alertData.NoAlertToOwner != alert.NoAlertToOwner || !string.Equals(alertData.CopyTo, alert.CopyTo, StringComparison.OrdinalIgnoreCase))
                    {
                        alertData.NoAlertToOwner = alert.NoAlertToOwner;
                        alertData.CopyTo = alert.CopyTo;
                        alertData.DateModified = DateTime.Now;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Changes the alert to private.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void ChangeAlertToPrivate(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alert = ctx.Alerts.FirstOrDefault(c => c.ID == alertId);
                if (alert != null)
                {
                    alert.Type = SharingTypes.Private;
                    alert.CompanyAccessRights = null;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the alert information by identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert information
        /// </returns>
        public AlertDTO GetAlertDetailByAlertIdAndUserId(int alertId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from alert in ctx.Alerts
                        join sharedAlerts in ctx.SharedAlerts on alert.ID equals sharedAlerts.AlertID into gj
                        from asha in gj.DefaultIfEmpty()
                        where alert.ID == alertId && (alert.UserID == userId || asha.UserID == userId)
                        select new AlertDTO { Name = alert.Name, Remarks = alert.Remarks, SendAlertEmail = alert.SendAlertEmail, Frequency = alert.Frequency, Day = alert.Day, UserID = alert.UserID, DateCreated = alert.DateCreated, CriteriaModifiedOn = alert.CriteriaModifiedOn, AlertsSent = alert.AlertsSent, SearchType = alert.SearchType, IsSeparateCC = alert.IsSeparateCC, SearchInfo = alert.SearchInfo, LastSearchDate = alert.UserID == userId ? alert.LastSearchDate : asha.LastSearchDate }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alert listing.
        /// </summary>
        /// <param name="alertOverviewCriteria">The alert overview criteria.</param>
        /// <returns>
        /// Returns the alert listing.
        /// </returns>
        public DataSet GetAlertListing(AlertOverviewCriteria alertOverviewCriteria)
        {
            DataSet data = null;
            if (alertOverviewCriteria != null)
            {
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@UserId", alertOverviewCriteria.UserId);
                    objDb.AddParameter("@FromRow", alertOverviewCriteria.FromRow);
                    objDb.AddParameter("@ToRow", alertOverviewCriteria.ToRow);
                    objDb.AddParameter("@SortBy", ParseAlertSortOrder(alertOverviewCriteria.SortBy));
                    objDb.AddParameter("@TypeWhereClause", alertOverviewCriteria.Types.Count > 0 ? " AND Alert.Type IN (" + string.Join(",", alertOverviewCriteria.Types).ToSafeSqlString() + ")" : string.Empty);
                    objDb.AddParameter("@ShareWhereClause", alertOverviewCriteria.ShareTypes.Count > 0 ? " where Share IN ('" + string.Join(",", alertOverviewCriteria.ShareTypes).ToSafeSqlString() + "')" : string.Empty);
                    objDb.AddParameter("@EmailWhereClause", alertOverviewCriteria.SendAlertEmail.Count > 0 ? " AND Isnull(Alert.SendAlertEmail,1) IN (" + string.Join(",", alertOverviewCriteria.SendAlertEmail) + ")" : string.Empty);
                    objDb.AddParameter("@AlertNameClause", !string.IsNullOrWhiteSpace(alertOverviewCriteria.SearchText) ? " and ( Alert.Name LIKE '%" + alertOverviewCriteria.SearchText.Trim().ToSafeSqlString().EscapeSqlLikeWildcardCharacter() + "%'  or Alert.Remarks LIKE '%" + alertOverviewCriteria.SearchText.Trim().ToSafeSqlString().EscapeSqlLikeWildcardCharacter() + "%' )" : string.Empty);
                    objDb.AddParameter("@SiteID", alertOverviewCriteria.SubSiteId);
                    objDb.AddParameter("@TagNameClause", alertOverviewCriteria.TagIds.Count > 0 ? " AND AlertTag.ID IN ('" + string.Join(",", alertOverviewCriteria.TagIds).ToSafeSqlString() + "')" : string.Empty);
                    objDb.AddParameter("@OwnerNameClause", alertOverviewCriteria.UserIds.Count > 0 ? " AND Alert.UserID IN ('" + string.Join(",", alertOverviewCriteria.UserIds).ToSafeSqlString() + "')" : string.Empty);
                    objDb.AddParameter("@ShowPHPAlert", alertOverviewCriteria.IsApplyPhpAlert);
                    objDb.AddParameter("@ShowNewsletter", alertOverviewCriteria.IsApplyNewsletterClause);
                    data = objDb.ExecuteDataSet(StoredProcedureName.GetUserAlerts, CommandType.StoredProcedure);
                }
            }
            return data;
        }

        /// <summary>
        /// Gets the alert information for authenticate alert replay.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns alert information</returns>
        public DataSet GetAlertInformationForAuthenticateAlertReplay(int alertId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Alert.SearchType,AppUser.CompID,Alert.SearchInfo FROM Alert ");
            sqlQuery.Append("JOIN AppUser ON Alert.UserID = AppUser.UserID ");
            sqlQuery.Append("JOIN Company ON AppUser.CompID = Company.CompID ");
            sqlQuery.Append("WHERE Alert.ID = @AlertID AND (Contract_Start <= dbo.ufn_getDateOnly(GetDate())) AND (Contract_End is null or Contract_End >= dbo.ufn_getDateOnly(GetDate())) AND (StartDate Is null Or StartDate <= dbo.ufn_getDateOnly(GetDate())) AND (EndDate is null or EndDate >= dbo.ufn_getDateOnly(GetDate())) AND AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' AND Alert.MarkDeleted = 0 ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertID", alertId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the company identifier by alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns companyID for specific alertId</returns>
        public int GetCompanyIdByAlert(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from alert in ctx.Alerts
                        join appuser in ctx.AppUsers on alert.UserID equals appuser.UserID
                        join company in ctx.Companies on appuser.CompID equals company.CompID
                        where alert.ID == alertId
                        select company.CompID).FirstOrDefault();
            }

        }

        /// <summary>
        /// Gets the alert search information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alert search information with type
        /// </returns>
        public AlertDTO GetAlertSearchProfileDetails(int alertId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Where(x => x.ID == alertId && !x.MarkDeleted && x.UserID == userId).Select(x => new AlertDTO { SearchInfo = x.SearchInfo, SearchType = x.SearchType }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the alert names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="currentSubSiteId">The current sub site identifier.</param>
        /// <returns>
        /// Returns list of alert names for specific user
        /// </returns>
        public ICollection<string> GetAlertNames(string searchText, int userId, int currentSubSiteId)
        {
            var sqlQuery = new StringBuilder();
            DataSet alertInfo;
            sqlQuery.Append("SELECT AlertName ");
            sqlQuery.Append("FROM (SELECT Name AS AlertName ");
            sqlQuery.Append("FROM Alert WHERE Alert.SearchType<>'Library' AND userid=@UserId AND Alert.SiteID=@CurrentSubsiteId AND Alert.markdeleted=0 ");
            sqlQuery.Append("AND (Alert.Name LIKE @SearchText OR Alert.Remarks LIKE @SearchText) ");
            sqlQuery.Append("UNION ALL SELECT Name AS AlertName ");
            sqlQuery.Append("FROM Alert INNER JOIN SharedAlerts ON Alert.ID = SharedAlerts.Alertid ");
            sqlQuery.Append("WHERE Alert.SearchType <> 'Library' AND SharedAlerts.UserID =@UserId AND Alert.SiteID = @CurrentSubsiteId ");
            sqlQuery.Append("AND Alert.userid IN(SELECT userid FROM appuser WHERE markdeleted<> 'Y') AND Alert.markdeleted = 0 ");
            sqlQuery.Append("AND (Alert.Name LIKE @SearchText OR Alert.Remarks LIKE @SearchText) ) AS AlertCollection ");
            sqlQuery.Append("ORDER BY AlertName ASC");
            using (var dbInfo = new DatabaseHelper(ConnectionString))
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    dbInfo.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                dbInfo.AddParameter("@UserId", userId);
                dbInfo.AddParameter("@CurrentSubsiteId", currentSubSiteId);
                alertInfo = dbInfo.ExecuteDataSet(sqlQuery.ToString());
            }
            return alertInfo.HasData()
                ? alertInfo.Tables[0].AsEnumerable().Select(itm => itm["AlertName"].ToString()).ToList()
                : new List<string>();
        }

        /// <summary>
        /// Gets the alert mapping detail.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return alert detail</returns>
        public ICollection<AlertDTO> GetAlertMappingDetails(int siteId, int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Alerts.Join(ctx.AppUsers, alert => alert.UserID, user => user.UserID, (alert, user) => new { alert, user }).Join(ctx.AlertPreselectionProfileMappings, preSelection => preSelection.alert.ID, profile => profile.AlertID, (preSelection, profile) => new { preSelection, profile }).Where(x => x.preSelection.alert.SiteID == siteId && x.profile.PreselectionProfileID == profileId).Select(a => new AlertDTO { ID = a.preSelection.alert.ID, CompanyId = a.profile.Alert.AppUser.CompID, PastPreselectionProfileData = a.profile.Alert.PastPreselectionProfileData, IsExternalPreSelectionProfileUsed = a.preSelection.alert.IsExternalPreSelectionProfileUsed }).ToList();
            }
        }

        /// <summary>
        /// Gets the alert profile mapping.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">The sharingType identifier.</param>
        /// <returns>Return alert profile mapping data</returns>
        public DataSet GetAlertProfileMapping(int profileId, int userId, int sharingType)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ID,PastPreselectionProfileData FROM Alert Where ID IN (");
            sqlQuery.Append(" SELECT Alert.ID FROM Alert INNER JOIN AppUser ON Alert.UserID=AppUser.UserID WHERE Alert.ID IN (SELECT Alertid FROM AlertPreselectionProfileMapping WHERE PreselectionProfileID=@ProfileID) ");
            sqlQuery.Append(" AND AppUser.CompID NOT IN (SELECT AppUser.CompID FROM PreSelectionProfiles INNER JOIN AppUser ON PreSelectionProfiles.UserID=AppUser.UserID WHERE ID=@ProfileID))");
            sqlQuery.Append(sharingType == SharingTypes.Private ? " AND UserId <> @userId " : " AND UserId = @userId ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@ProfileID", profileId);
                objDb.AddParameter("@userID", userId);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
            }
        }

        /// <summary>
        /// Updates the past pre selection profile.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="isExternal">if set to true else is external false.</param>
        /// <param name="updatedPastProfileData">The updated past profile data.</param>
        public void UpdatePastPreSelectionProfile(int alertId, int siteId, bool isExternal, string updatedPastProfileData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertDetail = ctx.Alerts.FirstOrDefault(a => a.ID == alertId && a.SiteID == siteId);
                if (alertDetail != null)
                {
                    alertDetail.PastPreselectionProfileData = updatedPastProfileData;
                    alertDetail.IsExternalPreSelectionProfileUsed = isExternal;
                }
            }
        }

        /// <summary>
        /// Updates the past pre selection profile data.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="pastPreSelectionProfileData">The past pre selection profile data.</param>
        public void UpdatePastPreSelectionProfileData(int alertId, string pastPreSelectionProfileData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alertData = ctx.Alerts.FirstOrDefault(c => c.ID == alertId);
                if (alertData != null)
                {
                    alertData.PastPreselectionProfileData = pastPreSelectionProfileData;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the alert preview information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert preview information
        /// </returns>
        public DataSet GetAlertPreviewInformation(int alertId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT Alert.Name AS Name,Isnull(Remarks,'') AS Remarks,UserID,Frequency,Isnull(SendAlertEmail,1) AS SendAlertEmail,SearchType,");
            sqlQuery.Append(" ISNULL(Alert.isSeparateCC,1) AS isSeparateCC,Alert.SearchInfo,");
            sqlQuery.Append(" ISNULL(NoAlertToOwner,0) AS NoAlertToOwner,");
            sqlQuery.Append(" Type AS TypeID,CompanyAccessRights,");
            sqlQuery.Append(" (SELECT FullName FROM AppUser WHERE AppUser.UserID=Alert.UserID) AS Owner,");
            sqlQuery.Append(" (SELECT COUNT(*) FROM SharedAlerts WHERE SharedAlerts.AlertId = Alert.ID AND");
            sqlQuery.Append(" SharedAlerts.UserID IN (SELECT UserID FROM AppUser WHERE MarkDeleted <> 'Y')) AS TotalUserShared,");
            sqlQuery.Append(" (SELECT COUNT(*) FROM ShareAlertDept WHERE ShareAlertDept.AlertId = Alert.ID AND");
            sqlQuery.Append(" ShareAlertDept.DepartmentName IN (SELECT DISTINCT Department FROM AppUser WHERE MarkDeleted <> 'Y'))");
            sqlQuery.Append(" AS TotalDeptShared,");
            sqlQuery.Append(" (SELECT TOP 1 AccessRights FROM SharedAlerts WHERE SharedAlerts.AlertId = Alert.ID AND");
            sqlQuery.Append(" UserID=@UserId ) AS ToMeSharedAsUser,");
            sqlQuery.Append(" (SELECT TOP 1 AccessRights FROM ShareAlertDept WHERE ShareAlertDept.AlertId = Alert.ID");
            sqlQuery.Append(" AND DepartmentName IN (SELECT Department FROM AppUser WHERE UserID=@UserId");
            sqlQuery.Append(" AND MarkDeleted <> 'Y')) AS ToMeSharedAsDept,");
            sqlQuery.Append(" (SELECT TOP 1 TimeSent FROM AwarenessSent WHERE AlertID=@AlertId AND UserID=@UserId ORDER BY TimeSent DESC) AS LastAlertSendDate,");
            sqlQuery.Append(" (CASE WHEN (SELECT COUNT(SharedAlerts.AlertID) AS Total FROM SharedAlerts WHERE AlertID=@AlertId AND UserID=@UserId) = 1  THEN (SELECT ISNULL(SharedAlerts.AlertsSent,0) FROM SharedAlerts WHERE AlertID=@AlertId AND UserID=@UserId) ELSE ISNULL(Alert.AlertsSent,0) END) AS AlertsSent");
            sqlQuery.Append(" ,(SiteInformation.Name) AS SiteName, DateCreated, DateModified ");
            sqlQuery.Append(" FROM Alert INNER JOIN SiteInformation ON SiteInformation.ID= Alert.SiteID WHERE Alert.ID=@AlertId AND Alert.MarkDeleted=0 ;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
            }
        }

        /// <summary>
        /// Gets the user identifier identifier by alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns owner's Id of alert
        /// </returns>
        public int GetAlertOwnerId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from alert in ctx.Alerts
                        join appuser in ctx.AppUsers on alert.UserID equals appuser.UserID
                        where alert.ID == alertId
                        select alert.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Sets the alert as private.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void SetAlertAsPrivate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alerts = ctx.Alerts.Where(c => c.UserID == userId).Select(x => x).ToList();
                if (alerts.Count > 0)
                {
                    foreach (var alert in alerts)
                    {
                        alert.Type = SharingTypes.Private;
                        alert.CompanyAccessRights = null;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Parses the alert overview report sort order.
        /// </summary>
        /// <param name="alertReportSortOrder">The alert report sort order.</param>
        /// <returns>
        /// Returns sort order for alert report
        /// </returns>
        private static string ParseAlertOverviewReportSortOrder(string alertReportSortOrder)
        {
            switch (alertReportSortOrder)
            {
                case AlertReportSortOptions.Owner:
                    return "AppUser.FullName, Alert.Name";
                case AlertReportSortOptions.SharingType:
                    return "Alert.Type, Alert.Name";
                case AlertReportSortOptions.Status:
                    return "SendAlertEmail, Alert.Name";
                default:
                    return "Alert.Name";
            }
        }

        /// <summary>
        /// Parses the name of the alert overview report sort order search by user name.
        /// </summary>
        /// <param name="alertReportSortOrder">The alert report sort order.</param>
        /// <returns>
        /// Returns sort order for alert report when search by user name
        /// </returns>
        private static string ParseAlertOverviewReportSortOrderSearchByUserName(string alertReportSortOrder)
        {
            switch (alertReportSortOrder)
            {
                case AlertReportSortOptions.Owner:
                    return "FullName, Name";
                case AlertReportSortOptions.SharingType:
                    return "Type, Name";
                case AlertReportSortOptions.Status:
                    return "SendAlertEmail, Name";
                default:
                    return "Name";
            }
        }

        /// <summary>
        /// Alerts the data.
        /// </summary>
        /// <param name="alertOverviewReportCriteria">The alert overview report criteria.</param>
        /// <param name="alertListQuery">The alert list query.</param>
        /// <returns>
        /// Returns alert data set
        /// </returns>
        private DataSet AlertData(AlertOverviewReportCriteria alertOverviewReportCriteria, StringBuilder alertListQuery)
        {
            DataSet alertData;
            using (var objDbForAlertData = new DatabaseHelper(ConnectionString))
            {
                objDbForAlertData.AddParameter("@CompanyId", alertOverviewReportCriteria.CompanyId);
                objDbForAlertData.AddParameter("@UserId", alertOverviewReportCriteria.UserId);
                if (!string.IsNullOrWhiteSpace(alertOverviewReportCriteria.SearchText))
                {
                    objDbForAlertData.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", alertOverviewReportCriteria.SearchText.Trim()));
                }
                if (alertOverviewReportCriteria.Department != null)
                {
                    objDbForAlertData.AddParameter("@Department", alertOverviewReportCriteria.Department.Trim(), DbType.AnsiString);
                }
                if (alertOverviewReportCriteria.PageSize.HasValue)
                {
                    objDbForAlertData.AddParameter("@startOffset", alertOverviewReportCriteria.StartOffset);
                    objDbForAlertData.AddParameter("@pageSize", alertOverviewReportCriteria.PageSize.Value);
                }

                alertData = objDbForAlertData.ExecuteDataSet(alertListQuery.ToString());
            }
            return alertData;
        }

        /// <summary>
        /// Gets alert related data
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="query">The alerts query.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private DataSet GetAlertData(int userId, int startOffset, int? pageSize, string searchText, int subSiteId, StringBuilder query)
        {
            DataSet alertData;
            using (var objDbForAlertData = new DatabaseHelper(ConnectionString))
            {
                objDbForAlertData.AddParameter("@UserId", userId);
                objDbForAlertData.AddParameter("@SiteId", subSiteId);
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    objDbForAlertData.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                if (pageSize.HasValue)
                {
                    objDbForAlertData.AddParameter("@StartOffset", startOffset + 1);
                    objDbForAlertData.AddParameter("@PageSize", startOffset + pageSize.Value);
                }

                alertData = objDbForAlertData.ExecuteDataSet(query.ToString());
            }
            return alertData;
        }

        /// <summary>
        /// Gets the alert report data.
        /// </summary>
        /// <param name="alertOverviewReportCriteria">The alert overview report criteria.</param>
        /// <returns> Returns alert overview data along with total count</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private DataSet GetAlertReportData(AlertOverviewReportCriteria alertOverviewReportCriteria)
        {
            var alertListQuery = new StringBuilder();
            var alertListUnionQuery = new StringBuilder();
            var totalQuery = new StringBuilder();
            var commonQuery = new StringBuilder();
            var commonUnionQuery = new StringBuilder();
            var isSearchByUserName = !string.IsNullOrWhiteSpace(alertOverviewReportCriteria.SearchText) && string.Equals(alertOverviewReportCriteria.SearchBy, AlertReportSearchByOptions.UserName);

            commonQuery.Append("FROM Alert, AppUser, Company, SiteInformation ");
            commonQuery.Append("WHERE Alert.UserID=AppUser.UserID AND Company.CompID = Appuser.CompID AND Alert.SiteID = SiteInformation.ID AND Alert.MarkDeleted = 0 ");
            commonQuery.Append("AND Alert.UserID IN (SELECT UserID FROM AppUser U, Company C WHERE C.CompID = U.CompID AND C.MarkDeleted <> 'Y' AND U.MarkDeleted <> 'Y') ");
            commonQuery.Append("AND AppUser.CompID = @CompanyId AND AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");

            if (!string.IsNullOrWhiteSpace(alertOverviewReportCriteria.SearchText) && string.Equals(alertOverviewReportCriteria.SearchBy, AlertReportSearchByOptions.AlertName))
            {
                commonQuery.Append("AND Alert.Name like @SearchText ");
            }

            if (!string.IsNullOrWhiteSpace(alertOverviewReportCriteria.SearchText) && string.Equals(alertOverviewReportCriteria.SearchBy, AlertReportSearchByOptions.OwnerName))
            {
                commonQuery.Append("AND AppUser.FullName like @SearchText ");
            }
            if (isSearchByUserName || alertOverviewReportCriteria.UserId > 0)
            {
                alertListUnionQuery.Append("UNION ALL ");
                alertListUnionQuery.Append("SELECT Alert.Id, Alert.UserId, AU.Department, ");
                alertListUnionQuery.Append(alertOverviewReportCriteria.UserId > 0 ? "AU.FullName as UserName, " : "SAU.FullName as UserName, ");
                alertListUnionQuery.Append("AU.FullName, Alert.Name, Alert.SearchType, (SELECT COUNT(*) FROM SharedAlerts WHERE SharedAlerts.AlertID = Alert.Id AND SharedAlerts.UserID IN (SELECT UserID FROM AppUser U, Company C WHERE C.CompID = U.CompID AND U.MarkDeleted <> 'Y' AND C.MarkDeleted <> 'Y')) AS TotalSharedDocuments, ");
                alertListUnionQuery.Append("Alert.Type, CriteriaModifiedOn, DateCreated, Alert.Active, SendAlertEmail, SiteInformation.Code ");
                commonUnionQuery.Append("FROM Alert INNER JOIN AppUser as AU on Alert.UserID = AU.UserID ");
                commonUnionQuery.Append("INNER JOIN Company on Company.CompID = AU.CompID ");
                commonUnionQuery.Append("INNER JOIN SiteInformation on Alert.SiteID = SiteInformation.ID ");
                commonUnionQuery.Append("INNER JOIN SharedAlerts on Alert.ID = SharedAlerts.Alertid ");

                if (alertOverviewReportCriteria.UserId > 0)
                {
                    commonQuery.Append("AND Alert.UserID = @UserId ");
                    commonUnionQuery.Append("WHERE  Alert.MarkDeleted = 0 AND SharedAlerts.UserID = @UserId ");
                }
                else
                {
                    commonQuery.Append("AND AppUser.FullName like @SearchText ");
                    commonUnionQuery.Append("LEFT JOIN AppUser as SAU on SharedAlerts.UserID = SAU.UserID ");
                    commonUnionQuery.Append("WHERE  Alert.MarkDeleted = 0 AND SAU.FullName like @SearchText ");
                    commonUnionQuery.Append("AND Alert.UserID IN (SELECT UserID FROM AppUser U, Company C WHERE C.CompID = U.CompID AND C.MarkDeleted <> 'Y' AND U.MarkDeleted <> 'Y') AND AU.CompID = @CompanyId AND AU.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
                }
                commonUnionQuery.Append("AND Alert.UserID IN (SELECT UserID FROM AppUser U, Company C WHERE C.CompID = U.CompID AND C.MarkDeleted <> 'Y' AND U.MarkDeleted <> 'Y') AND AU.CompID = @CompanyId AND AU.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
                alertListUnionQuery.Append(commonUnionQuery);
            }

            if (alertOverviewReportCriteria.Department != null)
            {
                commonQuery.Append(string.IsNullOrWhiteSpace(alertOverviewReportCriteria.Department) ? "AND (AppUser.Department IS NULL OR LTRIM(RTRIM(AppUser.Department)) = '') " : "AND AppUser.Department = @Department ");
            }
            alertListQuery.Append("SELECT * FROM ( ");

            if (isSearchByUserName || alertOverviewReportCriteria.UserId > 0)
            {
                alertListQuery.Append("SELECT ROW_NUMBER() OVER(ORDER BY " + ParseAlertOverviewReportSortOrderSearchByUserName(alertOverviewReportCriteria.SortOrder) + ") AS RowNum, Id, UserId, Department, UserName, FullName, Name, SearchType, TotalSharedDocuments, Type, CriteriaModifiedOn, DateCreated, Active, SendAlertEmail, Code FROM ");
                alertListQuery.Append("( SELECT ");
                totalQuery.Append("SELECT SUM(Count) AS Count FROM (");
            }
            else
            {
                alertListQuery.Append("SELECT ROW_NUMBER() OVER(ORDER BY " + ParseAlertOverviewReportSortOrder(alertOverviewReportCriteria.SortOrder) + ") AS RowNum, ");
            }
            alertListQuery.Append("Alert.Id, Alert.UserId, AppUser.Department, AppUser.FullName as UserName, AppUser.FullName, Alert.Name, Alert.SearchType, ");
            alertListQuery.Append("(SELECT COUNT(*) FROM SharedAlerts WHERE SharedAlerts.AlertID = Alert.Id AND SharedAlerts.UserID IN (SELECT UserID FROM AppUser U, Company C WHERE C.CompID = U.CompID AND U.MarkDeleted <> 'Y' AND C.MarkDeleted <> 'Y')) AS TotalSharedDocuments, ");
            alertListQuery.Append("Alert.Type, CriteriaModifiedOn, DateCreated, Alert.Active, SendAlertEmail, SiteInformation.Code ");
            alertListQuery.Append(commonQuery);
            totalQuery.Append("SELECT COUNT(*) AS Count ");
            totalQuery.Append(commonQuery);
            if (isSearchByUserName || alertOverviewReportCriteria.UserId > 0)
            {
                alertListQuery.Append(alertListUnionQuery);
                totalQuery.Append("UNION ALL SELECT COUNT(*) AS Count ");
                totalQuery.Append(commonUnionQuery + ") As TotalAlert");
            }
            alertListQuery.Append(") As AlertReportList ");

            if (isSearchByUserName || alertOverviewReportCriteria.UserId > 0)
            {
                alertListQuery.Append(") As AlertReport ");
                if (alertOverviewReportCriteria.PageSize.HasValue)
                {
                    alertListQuery.Append("WHERE AlertReport.RowNum BETWEEN @startOffset AND @pageSize ORDER BY RowNum");
                }
            }
            else if (alertOverviewReportCriteria.PageSize.HasValue)
            {
                alertListQuery.Append("WHERE AlertReportList.RowNum BETWEEN @startOffset AND @pageSize ORDER BY RowNum");
            }

            var alertData = AlertData(alertOverviewReportCriteria, alertListQuery);
            var alertCount = AlertData(alertOverviewReportCriteria, totalQuery);
            var dsFinal = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            if (alertData != null && alertData.Tables.Count > 0)
            {
                alertData.Tables[0].TableName = "AlertData";
                dsFinal.Tables.Add(alertData.Tables[0].Copy());
            }
            if (alertCount != null && alertCount.Tables.Count > 0)
            {
                alertCount.Tables[0].TableName = "AlertTotal";
                dsFinal.Tables.Add(alertCount.Tables[0].Copy());
            }
            return dsFinal;
        }

        /// <summary>
        /// Parses the alert sort order.
        /// </summary>
        /// <param name="alertSortOrder">The alert sort order.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string ParseAlertSortOrder(string alertSortOrder)
        {
            return string.Equals(alertSortOrder, AlertSortOrder.DateDesc, StringComparison.OrdinalIgnoreCase) ? " SaveDateSort DESC" : " Name";
        }

        #endregion
    }
}