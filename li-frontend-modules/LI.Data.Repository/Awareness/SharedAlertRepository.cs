using LI.Core.Common.Constants;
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
    /// Shared alert repository class
    /// </summary>
    public class SharedAlertRepository : RepositoryBase, ISharedAlertRepository
    {
        #region Methods

        /// <summary>
        /// Adds the awareness on shared alert.
        /// </summary>
        /// <param name="userIds">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="addedFrom">The added from.</param>
        /// <param name="accessRights">The access rights.</param>
        public void AddAwarenessOnSharedAlert(ICollection<int> userIds, int awarenessId, string addedFrom, string accessRights)
        {
            if (userIds != null && userIds.Count > 0)
            {
                var awarenessOwnerId = GetAwarenessOwnerId(awarenessId);
                if (userIds.Contains(awarenessOwnerId))
                {
                    userIds.Remove(awarenessOwnerId);
                }
                if (userIds.Count == 0) return;
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var sharedAlertItem = ctx.SharedAlerts.Where(item => item.AlertID == awarenessId).Select(item => item).ToList();
                    if (sharedAlertItem.Count > 0)
                    {
                        var assignUserIdList = sharedAlertItem.Select(sharedAlert => sharedAlert.UserID).ToList();
                        var unAssignUserIdList = userIds.Where(user => !assignUserIdList.Contains(user)).ToList();
                        // Add entry in shared alert table to which user not exist
                        if (unAssignUserIdList.Count > 0)
                        {
                            foreach (var sharedAlert in unAssignUserIdList.Select(user => new SharedAlert { AlertID = awarenessId, UserID = user, AddedFrom = addedFrom, AccessRights = accessRights, IsSubscribedForEmail = true }))
                            {
                                ctx.SharedAlerts.Add(sharedAlert);
                            }
                            ctx.SaveChanges();
                        }
                    }
                    else
                    {
                        foreach (var sharedAlert in userIds.Select(user => new SharedAlert { AlertID = awarenessId, UserID = user, AddedFrom = addedFrom, AccessRights = accessRights, IsSubscribedForEmail = true }))
                        {
                            ctx.SharedAlerts.Add(sharedAlert);
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Adds the custom filter on share pre-selection profiles.
        /// </summary>
        /// <param name="userIds">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void AddCustomFilterOnSharePreSelectionProfiles(ICollection<int> userIds, int customFilterId)
        {
            if (userIds != null && userIds.Count > 0)
            {
                var customFilterOwnerId = GetCustomFilterOwnerId(customFilterId);
                if (userIds.Contains(customFilterOwnerId))
                {
                    userIds.Remove(customFilterOwnerId);
                }
                if (userIds.Count == 0) return;
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var sharedCustomFilterItem = ctx.SharePreSelectionProfiles.Where(item => item.PreSelectionProfileID == customFilterId).Select(item => item).ToList();
                    if (sharedCustomFilterItem.Count > 0)
                    {
                        var assignUserIdList = sharedCustomFilterItem.Select(sharedAlert => sharedAlert.UserID).ToList();
                        var unAssignUserIdList = userIds.Where(user => !assignUserIdList.Contains(user)).ToList();
                        // Add entry in share pre-selection profiles table to which user not exist
                        if (unAssignUserIdList.Count > 0)
                        {
                            foreach (var sharedPreSelectionProfile in unAssignUserIdList.Select(user => new SharePreSelectionProfile { PreSelectionProfileID = customFilterId, UserID = user, IsAccess = true }))
                            {
                                ctx.SharePreSelectionProfiles.Add(sharedPreSelectionProfile);
                            }
                            ctx.SaveChanges();
                        }
                    }
                    else
                    {
                        foreach (var sharedPreSelectionProfile in userIds.Select(user => new SharePreSelectionProfile { PreSelectionProfileID = customFilterId, UserID = user, IsAccess = true }))
                        {
                            ctx.SharePreSelectionProfiles.Add(sharedPreSelectionProfile);
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the awareness owner identifier.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <returns>
        /// Returns awareness owner id
        /// </returns>
        private static int GetAwarenessOwnerId(int awarenessId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from awareness in ctx.Alerts where awareness.ID == awarenessId select awareness.UserID).SingleOrDefault();
            }
        }

        /// <summary>
        /// Gets the custom filter owner identifier.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <returns>
        /// Returns custom filter owner id
        /// </returns>
        private static int GetCustomFilterOwnerId(int awarenessId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from customFilter in ctx.PreSelectionProfiles where customFilter.ID == awarenessId select customFilter.UserID).SingleOrDefault();
            }
        }

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        public void ChangeAlertOwnerOnDelete(int newOwnerId, ICollection<int> alertIds)
        {
            if (alertIds != null && alertIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var alertDetails = ctx.SharedAlerts.Where(x => x.UserID == newOwnerId && alertIds.Contains(x.AlertID)).ToList();
                    if (alertDetails.Count > 0)
                    {
                        ctx.SharedAlerts.RemoveRange(alertDetails);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Adjusts the alert access new user.
        /// A new employee is created in a company
        /// Get all company/department alert of the company - to give access rights to new user
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void AdjustAlertAccessForNewUser(int companyId, int userId, string department)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("select d.ID,@UserID,isnull(d.CompanyAccessRights,'L') as Rights,'C' as AddedFrom from alert d,appuser a where d.MarkDeleted = @MarkDeleted and ");
            sqlQueryPart.Append(" d.userid=a.userid and a.compid=@CompID and d.ID not in (select AlertID from SharedAlerts where UserID=@UserID) and d.type = @CompanyType");
            sqlQueryPart.Append(" and d.userid <> @UserID");
            sqlQueryPart.Append(" union ");
            sqlQueryPart.Append(" select d.ID,@UserID,sdd.accessrights as Rights,'D' as AddedFrom from alert d,appuser a, ");
            sqlQueryPart.Append(" sharealertdept sdd where d.MarkDeleted = @MarkDeleted and ");
            sqlQueryPart.Append(" d.userid=a.userid and ");
            sqlQueryPart.Append(" d.id=sdd.alertid and a.compid=@CompID and d.type = @GroupType");
            sqlQueryPart.Append(" and sdd.departmentname=@DepartmentName and d.userid <> @UserID");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("insert into SharedAlerts(AlertId,UserID,AccessRights,AddedFrom) ");
            sqlQuery.Append(sqlQueryPart);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.AddParameter("@CompanyType", SharingTypes.Company);
                objDb.AddParameter("@GroupType", SharingTypes.Group);
                objDb.AddParameter("@MarkDeleted", 0);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adjusts the alert access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-alert of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void AdjustAlertAccessMoveToAnotherCompany(int companyId, int userId)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("select d.ID,@UserID,isnull(d.CompanyAccessRights,'L') as Rights,'C' as AddedFrom ");
            sqlQueryPart.Append(" from alert d,appuser a where d.MarkDeleted = @MarkDeleted and d.userid=a.userid and a.compid=@CompID and d.type= @CompanyType");
            sqlQueryPart.Append(" and d.userid <> @UserID");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("insert into SharedAlerts(AlertId,UserID,AccessRights,AddedFrom) ");
            sqlQuery.Append(sqlQueryPart);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@CompanyType", SharingTypes.Company);
                objDb.AddParameter("@MarkDeleted", 0);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adjusts the dossier access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-alert of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void AdjustAlertAccessMoveToAnotherDepartment(int companyId, int userId, string department)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("select d.ID,@UserID,sdd.AccessRights as Rights,'D' as AddedFrom from alert d,appuser a, ");
            sqlQueryPart.Append(" sharealertdept sdd where d.MarkDeleted = @MarkDeleted and ");
            sqlQueryPart.Append(" d.userid=a.userid and d.id=sdd.alertid and a.compid=@CompID and d.type = @GroupType");
            sqlQueryPart.Append(" and sdd.departmentname=@DepartmentName and d.userid <> @UserID");
            sqlQueryPart.Append(" and d.id not in(Select alertid from sharedalerts where userid=@UserID)");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("insert into SharedAlerts(AlertId,UserID,AccessRights,AddedFrom) ");
            sqlQuery.Append(sqlQueryPart);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.AddParameter("@GroupType", SharingTypes.Group);
                objDb.AddParameter("@MarkDeleted", 0);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the sharing.        
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if successfully deleted data else false.
        /// </returns>
        public bool Delete(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareAlerts = ctx.SharedAlerts.Where(c => c.UserID == userId);
                if (shareAlerts.Any())
                {
                    ctx.SharedAlerts.RemoveRange(shareAlerts);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Deletes the shared alert.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void Delete(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE from SharedAlerts WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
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
            sqlQuery.Append("Delete from SharedAlerts where userid=@UserID and alertid in ");
            sqlQuery.Append(" (select alertid from ShareAlertDept where departmentname=@DepartmentName) and AddedFrom = @AddedFrom");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department, DbType.AnsiString);
                objDb.AddParameter("@AddedFrom", "D");
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Removes the header mapping for deleted users.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void RemoveHeaderMappingForDeletedUsers(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                IQueryable<int> objSharedAlert = ctx.SharedAlerts.Where(f => f.UserID == userId).Select(f => f.AlertID);
                List<DossierHeaderAlertMapping> dossierHeaderAlertMappings = (from dham in ctx.DossierHeaderAlertMappings
                                                                              join alrt in ctx.Alerts on dham.AlertID equals alrt.ID
                                                                              where dham.MappedBy != alrt.UserID && dham.MappedBy == userId && !objSharedAlert.Contains(dham.AlertID)
                                                                              select dham).ToList();
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    foreach (DossierHeaderAlertMapping item in dossierHeaderAlertMappings)
                    {
                        ctx.DossierHeaderAlertMappings.Remove(item);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void UpdateLastSearchDate(int alertId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var alert = ctx.SharedAlerts.FirstOrDefault(x => x.AlertID == alertId && x.UserID == userId);
                if (alert != null)
                {
                    alert.LastSearchDate = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes from shared alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void DeleteFromSharedAlert(int alertId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareAlerts = ctx.SharedAlerts.Where(c => c.AlertID == alertId && c.UserID == userId);
                if (shareAlerts.Any())
                {
                    foreach (var shareAlert in shareAlerts)
                    {
                        ctx.SharedAlerts.Remove(shareAlert);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Removes the header mapping for unshared alerts.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void RemoveHeaderMappingForUnsharedAlerts(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var objSharedAlert = ctx.SharedAlerts.Where(f => f.AlertID == alertId).Select(f => f.UserID);
                var objDossierHeaderAlertMapping = (from head in ctx.DossierHeaderAlertMappings
                                                    join alert in ctx.Alerts on head.AlertID equals alert.ID
                                                    where head.AlertID == alertId && head.MappedBy != alert.UserID && !objSharedAlert.Contains(head.MappedBy)
                                                    select head).ToList();
                if (objDossierHeaderAlertMapping.Count > 0)
                {
                    foreach (var item in objDossierHeaderAlertMapping)
                    {
                        ctx.DossierHeaderAlertMappings.Remove(item);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether the specified user has individual write access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user has individual write access; otherwise, <c>false</c>.
        /// </returns>
        public bool HasIndividualWriteAccess(int userId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Count(x => x.UserID == userId && x.AlertID == alertId && (x.AddedFrom == AlertSharingAddedFromType.Individual || x.AddedFrom == AlertSharingAddedFromType.Department || x.AddedFrom == AlertSharingAddedFromType.Company) && x.AccessRights == SharingAccessType.Write) > 0;
            }
        }

        /// <summary>
        /// Gets the alert shared user emails.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns emails of shared alert users.
        /// </returns>
        public ICollection<string> GetAlertSharedUserEmails(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from sharedAlert in ctx.SharedAlerts
                        join appUser in ctx.AppUsers on sharedAlert.UserID equals appUser.UserID
                        where sharedAlert.AlertID == alertId && appUser.MarkDeleted == "N" && (!appUser.StartDate.HasValue || appUser.StartDate.Value <= DateTime.Now) && (!appUser.EndDate.HasValue || appUser.EndDate.Value >= DateTime.Now)
                        select appUser.Email).ToList();
            }
        }

        /// <summary>
        /// Gets the subscribed shared alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>It returns the email subscription status.</returns>
        public bool GetSubscribedSharedAlert(int alertId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Join(ctx.Alerts, sa => sa.AlertID, a => a.ID, (sa, a) => new { SharedAlert = sa, Alert = a }).Where(x => !x.Alert.MarkDeleted && x.SharedAlert.UserID == userId && x.SharedAlert.AlertID == alertId).Select(sa => sa.SharedAlert.IsSubscribedForEmail).SingleOrDefault();
            }
        }

        /// <summary>
        /// Gets the subscribed shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the subscribed shared users.
        /// </returns>
        public ICollection<int> GetSubscribedSharedUsers(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Join(ctx.AppUsers, sharedAlert => sharedAlert.UserID, user => user.UserID, (sharedAlert, user) => new { SharedAlert = sharedAlert, User = user }).Where(x => x.SharedAlert.AlertID == alertId && x.SharedAlert.IsSubscribedForEmail && x.User.MarkDeleted != "Y").Select(x => x.User.UserID).ToList();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryDossierHeaderAlertMapping = "DELETE FROM DossierHeaderAlertMapping where AlertId in(select ID from Alert where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryDossierHeaderAlertMapping, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuerySharedAlerts = "DELETE FROM SharedAlerts where AlertId in(select ID from Alert where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuerySharedAlerts, param));
            }
        }

        /// <summary>
        /// Updates the awareness document count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void UpdateAwarenessSentCount(int userId, int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareAlerts = ctx.SharedAlerts.Where(c => c.AlertID == alertId && c.UserID == userId);
                if (shareAlerts.Any())
                {
                    foreach (var shareAlert in shareAlerts)
                    {
                        shareAlert.AlertsSent = (shareAlert.AlertsSent ?? 0) + 1;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the shared alert users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the shared alert users.
        /// </returns>
        public ICollection<SharedAlertDTO> GetSharedAlertUsers(int alertId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Join(ctx.AppUsers, sharedAlert => sharedAlert.UserID, user => user.UserID, (sharedAlert, user) => new { SharedAlert = sharedAlert, User = user }).Where(x => x.SharedAlert.AddedFrom == AlertSharingAddedFromType.Individual && x.SharedAlert.AlertID == alertId && x.User.CompID == companyId && x.User.MarkDeleted != "Y" && x.SharedAlert.UserID == x.User.UserID).Select(x => new SharedAlertDTO { UserID = x.User.UserID, FullName = x.User.FullName, Email = x.User.Email, AccessRights = x.SharedAlert.AccessRights }).ToList();
            }
        }

        /// <summary>
        /// Gets the shared alert departments.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the shared alert departments.
        /// </returns>
        public DataSet GetSharedAlertDepartments(int alertId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DISTINCT DepartmentName, AccessRights FROM ShareAlertDept,AppUser WHERE alertid = @AlertId ");
            sqlQuery.Append("AND (CASE WHEN isnull(Appuser.department, '') = '' THEN '" + DepartmentType.NoDepartmentv2 + "' ELSE Appuser.Department END) = ShareAlertDept.DepartmentName ");
            sqlQuery.Append("AND Appuser.MarkDeleted <> 'Y' AND compid = @CompanyId AND appuser.userid NOT IN ");
            sqlQuery.Append("(SELECT userid FROM appuser WHERE(CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > CAST(CONVERT(VARCHAR, appuser.EndDate, 101) AS DATETIME) ");
            sqlQuery.Append("OR CAST(CONVERT(VARCHAR, appuser.StartDate, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME))) ORDER BY DepartmentName ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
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
                var shareAlerts = ctx.SharedAlerts.Where(c => c.AlertID == alertId).ToList();
                if (shareAlerts.Any())
                {
                    ctx.SharedAlerts.RemoveRange(shareAlerts);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the shared alert user ids.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the shared alert user ids.
        /// </returns>
        public ICollection<int> GetSharedAlertUserIds(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Where(x => x.AlertID == alertId).Select(x => x.UserID).ToList();
            }
        }

        /// <summary>
        /// Gets the shared alerts by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the shared alerts by alert identifier.
        /// </returns>
        public ICollection<SharedAlert> GetSharedAlertsByAlertId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Where(x => x.AlertID == alertId).ToList();
            }
        }

        /// <summary>
        /// Adds the specified shared alerts.
        /// </summary>
        /// <param name="sharedAlerts">The shared alerts.</param>
        public void Add(ICollection<SharedAlert> sharedAlerts)
        {
            if (sharedAlerts != null && sharedAlerts.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.SharedAlerts.AddRange(sharedAlerts);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the alert shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the alert shared users.
        /// </returns>
        public ICollection<SharedAlertDTO> GetAlertSharedUsers(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Join(ctx.AppUsers, sharedAlert => sharedAlert.UserID, user => user.UserID, (sharedAlert, user) => new { SharedAlert = sharedAlert, User = user }).Where(x => x.SharedAlert.AlertID == alertId && x.User.MarkDeleted != "Y" && x.SharedAlert.UserID == x.User.UserID && x.SharedAlert.AddedFrom == AlertSharingAddedFromType.Individual).Select(x => new SharedAlertDTO { UserID = x.User.UserID, FullName = x.User.FullName, Email = x.User.Email, AccessRights = x.SharedAlert.AccessRights, LastSearchDate = x.SharedAlert.LastSearchDate, IsSubscribedForEmail = x.SharedAlert.IsSubscribedForEmail }).ToList();
            }
        }

        /// <summary>
        /// Deletes the individual user sharing from alert.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void DeleteIndividualUserSharingFromAlert(ICollection<string> departments, int companyId, int alertId)
        {
            var isNoDeptSelected = false;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE FROM SharedAlerts WHERE AlertId=@AlertId ");
            if (departments.HasItem())
            {
                if (departments.Any(x => string.Equals(x, DepartmentType.NoDepartmentv2.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    isNoDeptSelected = true;
                }

                sqlQuery.Append(" AND UserId NOT IN (SELECT UserId FROM AppUser WHERE MarkDeleted <> 'Y' AND CompID=@CompanyId AND UserId NOT IN (SELECT UserId FROM AppUser WHERE CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME) OR CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME)) AND (");
                sqlQuery.Append(isNoDeptSelected ? "Department IN({0}) OR (Department IS NULL OR AppUser.Department = '') " : "AppUser.Department IN({0}) ");
                sqlQuery.Append(") AND [Status]<>'D')");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@CompanyId", companyId);
                var param = objDb.AddParameters("d", (List<string>)departments, DbType.AnsiString);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Checks the is shared user subscribed for email.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if IsSubscribedForEmail is set to True, else False
        /// </returns>
        public bool CheckIsSharedUserSubscribedForEmail(int alertId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Where(x => x.AlertID == alertId && x.UserID == userId).Select(x => x.IsSubscribedForEmail).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether user has rights to change owner.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns true when they have an access type other than "I"(Individual), otherwise false
        /// </returns>
        public bool HasRightToChangeOwnerAccess(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedAlerts.Join(ctx.AppUsers, sharedAlert => sharedAlert.UserID, user => user.UserID, (sharedAlert, user) => new { SharedAlert = sharedAlert, User = user }).Count(x => x.SharedAlert.AlertID == alertId && x.User.MarkDeleted == DeleteStatus.No && x.SharedAlert.AddedFrom != AlertSharingAddedFromType.Individual) > 0;
            }
        }

        #endregion
    }
}
