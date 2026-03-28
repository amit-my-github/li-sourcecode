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

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Shared dossier repository class
    /// </summary>
    public class SharedDossierRepository : RepositoryBase, ISharedDossierRepository
    {
        #region Methods

        /// <summary>
        /// Adds the shared dossier item.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="addedFrom">The added from.</param>
        /// <param name="accessRights">The access rights.</param>
        public void AddSharedDossierItem(ICollection<int> userId, long dossierId, string addedFrom, string accessRights)
        {
            var dossierOwnerId = GetDossierOwnerId(dossierId);
            if (userId.HasItem() && userId.Contains(dossierOwnerId))
            {
                userId.Remove(dossierOwnerId);
            }
            if (userId.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var sharedDossierItem = ctx.SharedDossiers.Where(item => item.DossierID == dossierId).Select(item => item).ToList();
                    if (sharedDossierItem.Count > 0)
                    {
                        var assignUserIdList = sharedDossierItem.Select(sharedDossier => sharedDossier.UserID).ToList();
                        var unAssignUserIdList = userId.Where(user => !assignUserIdList.Contains(user)).ToList();
                        // Add entry in shared dossiers table to which user not exist
                        if (unAssignUserIdList.Count > 0)
                        {
                            foreach (var sharedDossier in unAssignUserIdList.Select(user => new SharedDossier { DossierID = dossierId, UserID = user, AddedFrom = addedFrom, AccessRights = accessRights }))
                            {
                                ctx.SharedDossiers.Add(sharedDossier);
                            }
                            ctx.SaveChanges();
                        }
                    }
                    else
                    {
                        foreach (var sharedDossier in userId.Select(user => new SharedDossier { DossierID = dossierId, UserID = user, AddedFrom = addedFrom, AccessRights = accessRights }))
                        {
                            ctx.SharedDossiers.Add(sharedDossier);
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the external dossier sharing detail.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sharing detail
        /// </returns>
        public SharedDossier GetExternalDossierSharingDetail(long dossierId, int userId)
        {
            SharedDossier shareDossierData;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                shareDossierData = ctx.SharedDossiers.FirstOrDefault(item => item.DossierID == dossierId && item.UserID == userId && item.AddedFrom == DossierSharingAddedFromType.External);
            }
            return shareDossierData;
        }

        /// <summary>
        /// Gets the external dossier sharing detail for grant access.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns external dossier sharing detail
        /// </returns>
        public SharedDossierDTO GetExternalDossierSharingDetailForGrantAccess(long dossierId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = from sharedDossier in ctx.SharedDossiers
                            join appUser in ctx.AppUsers on sharedDossier.UserID equals appUser.UserID
                            join d in ctx.Dossiers on sharedDossier.DossierID equals d.ID
                            join owner in ctx.AppUsers on d.UserID equals owner.UserID
                            where sharedDossier.DossierID == dossierId && appUser.UserID == userId
                            select new SharedDossierDTO
                            {
                                ID = sharedDossier.ID,
                                DossierID = sharedDossier.DossierID,
                                UserID = sharedDossier.UserID,
                                AccessRights = sharedDossier.AccessRights,
                                AddedFrom = sharedDossier.AddedFrom,
                                ApprovalStatus = sharedDossier.ApprovalStatus,
                                IsInvitationAccepted = sharedDossier.IsInvitationAccepted,
                                ApprovalStatusChangedBy = sharedDossier.ApprovalStatusChangedBy,
                                EmailAddress = appUser.Email,
                                DossierName = d.Name,
                                OwnerEmailAddress = owner.Email,
                                OwnerFullName = owner.FullName
                            };
                return query.FirstOrDefault();
            }
        }

        /// <summary>
        /// Sets the external dossier sharing status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void SetExternalDossierSharingStatus(long dossierId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareDossierData = ctx.SharedDossiers.Where(item => item.DossierID == dossierId && item.UserID == userId && item.AddedFrom == DossierSharingAddedFromType.External).Select(item => item).FirstOrDefault();
                if (shareDossierData != null)
                {
                    shareDossierData.IsInvitationAccepted = true;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Sets the external dossier approve status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="approvalStatus">The approval status.</param>
        public void SetExternalDossierApproveStatus(long dossierId, int userId, int loggedInUserId, string approvalStatus)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareDossierData = ctx.SharedDossiers.Where(item => item.DossierID == dossierId && item.UserID == userId && item.AddedFrom == DossierSharingAddedFromType.External).Select(item => item).FirstOrDefault();
                if (shareDossierData == null) return;
                shareDossierData.ApprovalStatus = approvalStatus;
                shareDossierData.ApprovalStatusChangedBy = loggedInUserId;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether is dossier belongs to company.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>true if dossier belongs to this company else false </returns>
        public bool IsDossierBelongsToCompany(long dossierId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Join(ctx.AppUsers, dossier => dossier.UserID, user => user.UserID, (dossier, user) => new { dossier, User = user }).Count(x => x.dossier.ID == dossierId && x.User.CompID == companyId) > 0;
            }
        }

        /// <summary>
        /// Gets the dossier owner identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dossier owner id
        /// </returns>
        private static int GetDossierOwnerId(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from dossier in ctx.Dossiers where dossier.ID == dossierId select dossier.UserID).SingleOrDefault();
            }
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company-dossier access
        /// When user is moved to other company at that time all the shared dossiers will be deleted and dossiers will be assigned depenging upon the new company's dossiers
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if successfully deleted else false.
        /// </returns>
        public bool Delete(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossiers = ctx.SharedDossiers.Where(c => c.UserID == userId);
                if (dossiers.Any())
                {
                    ctx.SharedDossiers.RemoveRange(dossiers);                    
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void Delete(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharedDossier = ctx.SharedDossiers.FirstOrDefault(c => c.UserID == userId && c.DossierID == dossierId);
                if (sharedDossier != null)
                {
                    ctx.SharedDossiers.Remove(sharedDossier);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the shared dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        public bool DeleteSharedDossier(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossiers = ctx.SharedDossiers.Where(c => c.UserID == userId && c.DossierID == dossierId);
                if (dossiers.Any())
                {
                    ctx.SharedDossiers.RemoveRange(dossiers);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Deletes the shared dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteSharedDossier(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharedDossierList = ctx.SharedDossiers.Where(x => x.DossierID == dossierId && !x.AddedFrom.Equals(DossierSharingAddedFromType.External)).ToList();
                if (sharedDossierList.Count > 0)
                {
                    ctx.SharedDossiers.RemoveRange(sharedDossierList);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by department.
        /// Employee is moved to another department of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void DeleteByDepartment(int userId, string department)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Delete from SharedDossiers where userid=@UserID and dossierid in ");
            sqlQuery.Append(" (select dossierid from ShareDossierDept where departmentname=@DepartmentName)");
            sqlQuery.Append(" and AddedFrom=@AddedFrom");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department.Trim(), DbType.AnsiString);
                objDb.AddParameter("@AddedFrom", "D", DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the dossier shared user email list.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Dossier shared user email list
        /// </returns>
        public ICollection<string> GetDossierSharedUserEmailList(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (from sharedDossier in ctx.SharedDossiers
                        join appUser in ctx.AppUsers on sharedDossier.UserID equals appUser.UserID
                        where sharedDossier.DossierID == dossierId && appUser.MarkDeleted == "N" && (!appUser.StartDate.HasValue || appUser.StartDate.Value <= DateTime.Now) && (!appUser.EndDate.HasValue || appUser.EndDate.Value >= DateTime.Now)
                        select appUser.Email).ToList();
            }
        }

        /// <summary>
        /// Deletes the shared dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        public void DeleteSharedDossiers(int userId, ICollection<long> dossierIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE FROM SharedDossiers ");
            sqlQuery.Append("WHERE DossierID IN (SELECT ID FROM Dossier WHERE Dossier.UserID = @UserID) ");
            sqlQuery.Append("AND UserID NOT IN (SELECT UserID FROM AppUser ");
            sqlQuery.Append("WHERE CompID IN (SELECT CompID FROM AppUser WHERE UserID = @UserId)) ");
            if (dossierIds.HasItem())
            {
                sqlQuery.Append("AND DossierID NOT IN (" + dossierIds.ToSeparateString(",") + ")");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adjusts the dossier access for new user.
        /// A new employee is created in a company
        /// Get all company/department dossiers of the company - to give access rights to new user
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        public void AdjustDossierAccessForNewUser(int companyId, int userId, string department)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append(" select d.ID,@UserID,isnull(d.CompanyAccessRights,'L') as Rights,'C' as AddedFrom from dossier d,appuser a where d.MarkDeleted=@MarkDeleted and ");
            sqlQueryPart.Append(" d.userid=a.userid and a.compid=@CompID and d.ID not in (select DossierID from SharedDossiers where UserID=@UserID) and d.type = @CompanyType");
            sqlQueryPart.Append(" and d.userid <> @UserID");
            sqlQueryPart.Append(" union ");
            sqlQueryPart.Append(" select d.ID,@UserID,sdd.accessrights as Rights,'D' as AddedFrom from dossier d,appuser a, ");
            sqlQueryPart.Append(" sharedossierdept sdd where d.MarkDeleted=@MarkDeleted and ");
            sqlQueryPart.Append(" d.userid=a.userid and ");
            sqlQueryPart.Append(" d.id=sdd.dossierid and a.compid=@CompID and d.type = @GroupType");
            sqlQueryPart.Append(" and sdd.departmentname=@DepartmentName and d.userid <> @UserID ");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Insert into SharedDossiers(DossierID,UserID,AccessRights,AddedFrom) ");
            sqlQuery.Append(sqlQueryPart);

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@DepartmentName", department.Trim(), DbType.AnsiString);
                objDb.AddParameter("@CompanyType", SharingTypes.Company);
                objDb.AddParameter("@GroupType", SharingTypes.Group);
                objDb.AddParameter("@MarkDeleted", 0);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adjusts the dossier access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-dossiers of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if successfully inserted data else false.
        /// </returns>
        public void AdjustDossierAccessMoveToAnotherCompany(int companyId, int userId)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("select d.ID,@UserID,isnull(d.CompanyAccessRights,'L') as Rights,'C' as AddedFrom");
            sqlQueryPart.Append(" from dossier d,appuser a where d.MarkDeleted=@MarkDeleted and d.userid=a.userid and a.compid=@CompID and d.type=@CompanyType");
            sqlQueryPart.Append(" and d.userid<>@UserID");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Insert into SharedDossiers(DossierID,UserID,AccessRights,AddedFrom) ");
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
        /// Changes the dossier owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        public void ChangeDossierOwnerOnDelete(int newOwnerId, ICollection<long> dossierIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierDetails = ctx.SharedDossiers.Where(x => x.UserID == newOwnerId && dossierIds.Contains(x.DossierID));
                if (dossierDetails.Any())
                {
                    ctx.SharedDossiers.RemoveRange(dossierDetails);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adjusts the dossier access edit with move.
        /// Employee is moved to another department of the same company
        /// Add new access for all department dossiers of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        /// <returns>
        /// Returns true if successfully inserted data else false.
        /// </returns>
        public void AdjustDossierAccessMoveToAnotherDepartment(int companyId, int userId, string department)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("select d.ID, @UserID, sdd.AccessRights as Rights, 'D' as AddedFrom from dossier d,appuser a, ");
            sqlQueryPart.Append(" sharedossierdept sdd where d.MarkDeleted=@MarkDeleted and ");
            sqlQueryPart.Append(" d.userid=a.userid and ");
            sqlQueryPart.Append(" d.id=sdd.dossierid and a.compid=@CompID and d.type =@GroupType");
            sqlQueryPart.Append(" and sdd.departmentname=@DepartmentName and d.userid <> @UserID");
            sqlQueryPart.Append(" and d.id not in(Select dossierid from shareddossiers where userid=@UserID)");

            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Insert into SharedDossiers(DossierID,UserID,AccessRights,AddedFrom) ");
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
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Delete from SharedDossiers Where DossierID IN (");
            sqlQuery.Append(" Select ID From Dossier Inner Join AppUser ON Dossier.UserID=AppUser.UserID ");
            sqlQuery.Append(" Inner Join Company ON AppUser.CompID=Company.CompID Where Company.CompID IN ({0})");
            sqlQuery.Append(") AND UserID NOT IN (Select UserID From AppUser Where CompID IN ({0}))");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Updates the approval status.
        /// </summary>
        /// <param name="externalDossierCriteria">The external dossier criteria.</param>
        /// <returns>
        /// Returns changed Id
        /// </returns>
        public int UpdateApprovalStatus(ExternalDossierReportCriteria externalDossierCriteria)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharedDossier = ctx.SharedDossiers.FirstOrDefault(x => x.ID == externalDossierCriteria.SharedId);
                if (sharedDossier == null) return 0;
                sharedDossier.ApprovalStatus = externalDossierCriteria.ApprovalStatus;
                sharedDossier.ApprovalStatusChangedBy = externalDossierCriteria.ApprovalStatusChangedBy;
                return ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the approval notification detail.
        /// </summary>
        /// <param name="sharedId">The shared identifier.</param>
        /// <returns>
        /// Returns Shared dossier DTO
        /// </returns>
        public SharedDossierDTO GetApprovalNotificationDetail(long sharedId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = from sharedDossier in ctx.SharedDossiers
                            join appUser in ctx.AppUsers on sharedDossier.UserID equals appUser.UserID
                            join d in ctx.Dossiers on sharedDossier.DossierID equals d.ID
                            join owner in ctx.AppUsers on d.UserID equals owner.UserID
                            where sharedDossier.ID == sharedId
                            select new SharedDossierDTO
                            {
                                ID = sharedDossier.ID,
                                DossierID = sharedDossier.DossierID,
                                UserID = sharedDossier.UserID,
                                AccessRights = sharedDossier.AccessRights,
                                AddedFrom = sharedDossier.AddedFrom,
                                IsInvitationAccepted = sharedDossier.IsInvitationAccepted,
                                EmailAddress = appUser.Email,
                                DossierName = d.Name,
                                OwnerEmailAddress = owner.Email,
                                OwnerFullName = owner.FullName
                            };
                return query.FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether the specified user has individual write access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user has individual write access; otherwise, <c>false</c>.
        /// </returns>
        public bool HasIndividualWriteAccess(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Count(x => x.UserID == userId && x.DossierID == dossierId && (x.AddedFrom == DossierSharingAddedFromType.Individual || x.AddedFrom == DossierSharingAddedFromType.Department || x.AddedFrom == DossierSharingAddedFromType.Company) && x.AccessRights == SharingAccessType.Write) > 0;
            }
        }

        /// <summary>
        /// Gets the user shared by department.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns data set with shared (Department level) users of dossier details and logged in user department</returns>
        public DataSet GetUserSharedByDepartment(long dossierId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DepartmentName AS Name,0 AS IsUser,APPUSER.CompID AS CompanyId ");
            sqlQuery.Append(" FROM ShareDossierDept INNER JOIN SharedDossiers ON SharedDossiers.DossierID = ShareDossierDept.DossierID INNER JOIN AppUser ON AppUser.UserID = SharedDossiers.UserID");
            sqlQuery.Append(" WHERE ShareDossierDept.DossierID=@DossierId AND ShareDossierDept.DepartmentName IN ");
            sqlQuery.Append("(SELECT DISTINCT (CASE WHEN isnull(department,'')='' THEN '" + DepartmentType.NoDepartmentv2 + "' ELSE Department END) as Department FROM AppUser WHERE MarkDeleted <> 'Y')");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT AppUser.FullName AS Name,1 AS IsUser,AppUser.CompID AS CompanyId ");
            sqlQuery.Append(" FROM SharedDossiers");
            sqlQuery.Append(" INNER JOIN AppUser ON SharedDossiers.UserID=AppUser.UserID");
            sqlQuery.Append(" WHERE AppUser.MarkDeleted <> 'Y' AND SharedDossiers.DossierID=@DossierId and SharedDossiers.AddedFrom ='" + DossierSharingAddedFromType.Individual + "'");
            sqlQuery.Append(" ORDER BY IsUser,Name;");
            sqlQuery.Append(" SELECT DISTINCT (CASE WHEN isnull(department,'')='' THEN '" + DepartmentType.NoDepartmentv2 + "' ELSE Department END) as Department FROM AppUser WHERE CompID = @CompanyId");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the shared users count having write access.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns the total number of users having write access
        /// </returns>
        public int GetSharedUsersCountHavingWriteAccess(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Join(ctx.AppUsers, shareDossier => shareDossier.UserID, user => user.UserID, (shareDossier, user) => new { shareDossier, user }).Count(x => x.user.MarkDeleted == "N" && x.shareDossier.DossierID == dossierId && (x.shareDossier.AddedFrom == DossierSharingAddedFromType.Individual || x.shareDossier.AddedFrom == DossierSharingAddedFromType.Department || x.shareDossier.AddedFrom == DossierSharingAddedFromType.Company) && x.shareDossier.AccessRights != null && x.shareDossier.AccessRights == SharingAccessType.Write);
            }
        }
        
        /// <summary>
        /// Deletes the external dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteExternalDossierSharing(long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Delete from SharedDossiers Where DossierID=@DossierID AND UserID NOT IN (Select UserID From AppUser Where CompID IN (Select CompID From AppUser Where UserID IN (Select UserID From Dossier Where ID=@DossierID )))");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the by comp identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompId(ICollection<int> companyIds)
        {
            const string sqlSharedDossiers = "DELETE FROM SharedDossiers where DossierID in (select ID from Dossier where userID in(select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlSharedDossiers, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDossierByUserId(ICollection<int> userIds)
        {
            const string sqlSharedDossiers = "DELETE FROM SharedDossiers where DossierID in (select ID from Dossier where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlSharedDossiers, param));
            }
        }

        /// <summary>
        /// Deletes the department sharing.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDepartmentSharing(ICollection<int> userIds)
        {
            const string sqlSharedDossiers = "DELETE FROM ShareDossierDept where DossierID in (select ID from Dossier where userID IN ({0}))";
            using (var db = new DatabaseHelper(ConnectionString))
            {
                var param = db.AddParameters("u", userIds);
                db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlSharedDossiers, param));
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE from SharedDossiers WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the approval status changed by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByApprovalStatusChangedUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE from SharedDossiers WHERE ApprovalStatusChangedBy IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the external dossier shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns collection of external dossier shared users.
        /// </returns>
        public ICollection<SharedDossierDTO> GetExternalDossierSharedUsers(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Join(ctx.AppUsers, sharedDossier => sharedDossier.UserID, appUsers => appUsers.UserID, (dossier, user) => new { sharedDossier = dossier, User = user }).Where(x => x.sharedDossier.DossierID == dossierId && x.sharedDossier.AddedFrom == DossierSharingAddedFromType.External && x.User.MarkDeleted == "N").OrderBy(x => x.User.FullName).Select(x => new SharedDossierDTO { UserID = x.User.UserID, AccessRights = x.sharedDossier.AccessRights, OwnerFullName = x.User.FullName, AddedFrom = x.sharedDossier.AddedFrom, IsInvitationAccepted = x.sharedDossier.IsInvitationAccepted, EmailAddress = x.User.Email, ApprovalStatus = x.sharedDossier.ApprovalStatus, ApprovalStatusChangedBy = x.sharedDossier.ApprovalStatusChangedBy }).ToList();
            }
        }

        /// <summary>
        /// Gets the shared dossier users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of shared dossier users
        /// </returns>
        public ICollection<SharedDossierDTO> GetSharedDossierUsers(long dossierId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Join(ctx.AppUsers, sharedDossier => sharedDossier.UserID, appUsers => appUsers.UserID, (dossier, user) => new { sharedDossier = dossier, User = user }).Where(x => x.User.MarkDeleted == "N" && x.sharedDossier.DossierID == dossierId && ((x.User.CompID == companyId && (x.sharedDossier.AddedFrom == "C" || x.sharedDossier.AddedFrom == "D" || x.sharedDossier.AddedFrom == "I")) || x.sharedDossier.AddedFrom == "E")).OrderBy(x => x.User.FullName).Select(x => new SharedDossierDTO { UserID = x.User.UserID, AccessRights = x.sharedDossier.AccessRights, OwnerFullName = x.User.FullName, AddedFrom = x.sharedDossier.AddedFrom, IsInvitationAccepted = x.sharedDossier.IsInvitationAccepted, EmailAddress = x.User.Email, ApprovalStatus = x.sharedDossier.ApprovalStatus, ApprovalStatusChangedBy = x.sharedDossier.ApprovalStatusChangedBy }).ToList();
            }
        }

        /// <summary>
        /// Gets the users for change dossier owner.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns users for change dossier owner
        /// </returns>
        public ICollection<AppUserDTO> GetUsersForChangeDossierOwner(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var oldDate = DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0, 0));
                var expiredUsers = ctx.SharedDossiers
                    .Join(ctx.AppUsers, shareDossier => shareDossier.UserID, user => user.UserID, (shareDossier, user) => new { shareDossier, user })
                    .Where(x => x.user.MarkDeleted == "N" && x.shareDossier.DossierID == dossierId && x.user.EndDate != null && x.user.EndDate <= oldDate).Select(x => x.user.UserID).ToList();
                return ctx.SharedDossiers
                    .Join(ctx.AppUsers, shareDossier => shareDossier.UserID, user => user.UserID, (shareDossier, user) => new { shareDossier, user })
                    .Where(x => x.user.MarkDeleted == "N" && !expiredUsers.Contains(x.user.UserID) && x.shareDossier.DossierID == dossierId && (x.shareDossier.AddedFrom == DossierSharingAddedFromType.Individual || x.shareDossier.AddedFrom == DossierSharingAddedFromType.Department || x.shareDossier.AddedFrom == DossierSharingAddedFromType.Company) && x.shareDossier.AccessRights == SharingAccessType.Write)
                    .Select(x => new AppUserDTO()
                    {
                        UserID = x.user.UserID,
                        FullName = x.user.FullName
                    }).ToList();
            }
        }

        /// <summary>
        /// Adds the dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        public void AddSharedDossier(int userId, long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharedDossier = ctx.SharedDossiers.FirstOrDefault(x => x.UserID == userId && x.DossierID == dossierId);
                if (sharedDossier == null)
                {
                    ctx.SharedDossiers.Add(new SharedDossier { UserID = userId, DossierID = dossierId, AccessRights = SharingAccessType.Read, AddedFrom = DossierSharingAddedFromType.Individual });
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the shared users count.
        /// </summary>
        /// <param name="dossierId">The dossier id.</param>
        /// <returns>Return shred dossier count</returns>
        public int GetSharedUsersCount(long dossierId)
        {
            int sharedDossierCount;
            const string sqlQuery = " SELECT COUNT(*) FROM SharedDossiers WHERE SharedDossiers.DossierId = @DossierID AND SharedDossiers.UserId IN (SELECT UserID FROM AppUser U, Company C WHERE C.CompId = U.CompId AND U.MarkDeleted<> 'Y' AND C.MarkDeleted <> 'Y') ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierID", dossierId);
                sharedDossierCount = (int)objDb.ExecuteScalar(sqlQuery);
            }
            return sharedDossierCount;
        }

        /// <summary>
        /// Changes the type of the dossier share.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        public void ChangeDossierShareType(Entity.Dossier dossier)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var dossierData = ctx.Dossiers.FirstOrDefault(x => x.ID == dossier.ID);
                if (dossierData != null)
                {
                    dossierData.IsPublic = dossier.IsPublic;
                    dossierData.CompanyAccessRights = dossier.CompanyAccessRights;
                    dossierData.Type = dossier.Type;
                    dossierData.SendNotification = dossier.SendNotification;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Changes the share company to individual.
        /// </summary>
        /// <param name="userIdsWithPrivateNote">The user identifiers with private note.</param>
        /// <param name="dossier">The dossier.</param>
        public void ChangeDossierShareWithCompanyToIndividual(ICollection<int> userIdsWithPrivateNote, Entity.Dossier dossier)
        {
            DeleteSharedDossier(dossier.ID);
            DeleteSharedDepartment(dossier.ID);
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var userId in userIdsWithPrivateNote)
                {
                    var sharedDossier = new SharedDossier
                    {
                        DossierID = dossier.ID,
                        UserID = userId,
                        AddedFrom = DossierSharingAddedFromType.Individual,
                        AccessRights = dossier.CompanyAccessRights
                    };
                    ctx.SharedDossiers.Add(sharedDossier);
                }
                ctx.SaveChanges();
            }
            ChangeDossierShareType(dossier);
        }

        /// <summary>
        /// Deletes the external company sharing information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteExternalCompanySharingInfo(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharedDossierList = ctx.SharedDossiers.Where(x => x.DossierID == dossierId && x.AddedFrom.Equals(DossierSharingAddedFromType.External)).ToList();
                if (sharedDossierList.Count > 0)
                {
                    foreach (var sharedDossier in sharedDossierList)
                    {
                        ctx.SharedDossiers.Remove(sharedDossier);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the shared department.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void DeleteSharedDepartment(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharedDossierDepartmentList = ctx.ShareDossierDepts.Where(x => x.DossierID == dossierId).ToList();
                if (sharedDossierDepartmentList.Count > 0)
                {
                    ctx.ShareDossierDepts.RemoveRange(sharedDossierDepartmentList);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the company users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return shared dossier dto class
        /// </returns>
        public ICollection<SharedDossierDTO> GetCompanyUsers(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Join(ctx.AppUsers, sd => sd.UserID, ap => ap.UserID, (sd, ap) => new { SharedDossier = sd, AppUser = ap }).Where(x => x.SharedDossier.DossierID == dossierId).Select(x => new SharedDossierDTO { EmailAddress = x.AppUser.Email, AccessRights = x.SharedDossier.AccessRights, UserID = x.SharedDossier.UserID }).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the dossier shared user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return data set for share user by dossier id and company id
        /// </returns>
        public DataSet GetDossierSharedUser(int companyId, long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT AppUser.UserId,SharedDossiers.AccessRights AS AccessRights,FullName AS OriginalName ,SharedDossiers.AddedFrom AS AddedFrom,SharedDossiers.IsInvitationAccepted AS IsInvitationAccepted, AppUser.Email, SharedDossiers.ApprovalStatus FROM SharedDossiers, AppUser WHERE AppUser.MarkDeleted = '" + DeleteStatus.No + "' AND SharedDossiers.UserId = AppUser.UserID AND SharedDossiers.DossierID = @DossierId AND ( (SharedDossiers.AddedFrom IN (  '" + DossierSharingAddedFromType.Department + "' , '" + DossierSharingAddedFromType.Individual + "'  )  AND AppUser.CompID = @CompanyId) OR  SharedDossiers.AddedFrom = '" + DossierSharingAddedFromType.External + "') ORDER BY AppUser.FullName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the external company user information.
        /// </summary>
        /// <param name="userEmails">The user emails.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns external company user details
        /// </returns>
        public DataSet GetExternalCompanyUserInfo(ICollection<string> userEmails, long dossierId)
        {
            var sqlQuery = new StringBuilder();
            var whereClause = string.Join(",", userEmails.Select(x => "'" + x.ToString().Replace("'", "''") + "'"));
            sqlQuery.Append("SELECT AppUser.CompID,AppUser.UserID,SharedDossiers.DossierID, SharedDossiers.IsInvitationAccepted,AppUser.Email,SharedDossiers.AccessRights,SharedDossiers.ApprovalStatus,shareddossiers.ApprovalStatusChangedBy  FROM AppUser LEFT OUTER JOIN SharedDossiers ON  SharedDossiers.UserID = AppUser.UserID AND SharedDossiers.AddedFrom = '" + DossierSharingAddedFromType.External + "' AND SharedDossiers.DossierID = @DossierId ");
            sqlQuery.Append("  WHERE AppUser.MarkDeleted <> '" + DeleteStatus.Yes + "'  AND ((AppUser.StartDate Is null Or AppUser.StartDate <= GETDATE()) AND (AppUser.EndDate IS NULL OR AppUser.EndDate >= GETDATE()))  AND ((AppUser.Email IN  (" + whereClause + ")) OR SharedDossiers.DossierID = @DossierId );");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the external shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns result set of external shared users
        /// </returns>
        public DataSet GetExternalSharedUsers(long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Appuser.UserId,SharedDossiers.AccessRights AS AccessRights,FullName AS OriginalName FROM SharedDossiers,Appuser WHERE AppUser.MarkDeleted = '" + DeleteStatus.No + "' AND SharedDossiers.IsInvitationAccepted = 1 AND SharedDossiers.ApprovalStatus = '" + ExternalDossierSharingApprovalStatus.Accepted + "' AND SharedDossiers.UserId = Appuser.UserID AND dossierid = @DossierId and AddedFrom = '" + DossierSharingAddedFromType.External + "' ORDER BY Appuser.FullName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the shared dossier user email identifier list.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return userid list who added as department or company sharing
        /// </returns>
        public ICollection<int> GetSharedDossierUserEmailIdList(long dossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharedDossiers.Where(x => x.DossierID == dossierId && !x.AddedFrom.Equals(DossierSharingAddedFromType.Individual)).Select(x => x.UserID).ToList();
            }
        }

        /// <summary>
        /// Gets the shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns shared user data set
        /// </returns>
        public DataSet GetSharedUsers(long dossierId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Appuser.UserId,SharedDossiers.AccessRights AS AccessRights,FullName AS OriginalName FROM SharedDossiers,Appuser WHERE AppUser.MarkDeleted = '" + DeleteStatus.No + "' and SharedDossiers.UserId = Appuser.UserID and DossierId = @DossierId AND AddedFrom = '" + DossierSharingAddedFromType.Individual + "' ORDER BY Appuser.FullName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@DossierId", dossierId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Removes the dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        public void RemoveDossierSharing(long dossierId)
        {
            DeleteSharedDossier(dossierId);
            DeleteSharedDepartment(dossierId);
        }

        /// <summary>
        /// Updates the and delete in shared dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        public void UpdateAndDeleteInSharedDossier(long dossierId, ICollection<SharedDossier> sharedDossierUserInformation)
        {
            DeleteSharedDossier(dossierId);
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                //Do we display any msg regarding newsletter editor role access that user not saved.
                //Also do we send mail for selected users or all users send mail???
                foreach (var sharedDossierInformation in sharedDossierUserInformation)
                {
                    var sharedDossier = new SharedDossier
                    {
                        DossierID = dossierId,
                        UserID = sharedDossierInformation.UserID,
                        AddedFrom = sharedDossierInformation.AddedFrom,
                        AccessRights = sharedDossierInformation.AccessRights,
                        ApprovalStatus = sharedDossierInformation.ApprovalStatus,
                        ApprovalStatusChangedBy = sharedDossierInformation.ApprovalStatusChangedBy,
                        IsInvitationAccepted = sharedDossierInformation.IsInvitationAccepted
                    };
                    ctx.SharedDossiers.Add(sharedDossier);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the dossier department access rights.
        /// </summary>
        /// <param name="sharedDossierData">The shared dossier data.</param>
        public void UpdateDossierDepartmentAccessRights(ICollection<ShareDossierDept> sharedDossierData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var shareDossier in sharedDossierData)
                {
                    var sharedDossierDept = new ShareDossierDept
                    {
                        DossierID = shareDossier.DossierID,
                        DepartmentName = shareDossier.DepartmentName,
                        AccessRights = shareDossier.AccessRights
                    };
                    ctx.ShareDossierDepts.Add(sharedDossierDept);
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the dossier information for company.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <param name="companyUserData">The company user data.</param>
        public void UpdateDossierInformationForCompany(Entity.Dossier dossier, DataSet companyUserData)
        {
            DeleteSharedDossier(dossier.ID);
            DeleteSharedDepartment(dossier.ID);
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (companyUserData.HasData())
                {
                    foreach (DataRow companyUser in companyUserData.Tables[0].Rows)
                    {
                        var sharedDossier = new SharedDossier
                        {
                            DossierID = dossier.ID,
                            UserID = companyUser.Field<int>("UserID"),
                            AddedFrom = DossierSharingAddedFromType.Company,
                            AccessRights = dossier.CompanyAccessRights
                        };
                        ctx.SharedDossiers.Add(sharedDossier);
                    }

                    ctx.SaveChanges();
                }
            }

            ChangeDossierShareType(dossier);
        }

        /// <summary>
        /// Updates the external company sharing information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        public void UpdateExternalCompanySharingInfo(long dossierId, ICollection<SharedDossier> sharedDossierUserInformation)
        {
            DeleteExternalCompanySharingInfo(dossierId);
            ICollection<SharedDossier> sharedDossiers = new List<SharedDossier>();
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                foreach (var sharedDossierInformation in sharedDossierUserInformation)
                {
                    var sharedDossier = new SharedDossier
                    {
                        DossierID = dossierId,
                        UserID = sharedDossierInformation.UserID,
                        AddedFrom = sharedDossierInformation.AddedFrom,
                        AccessRights = sharedDossierInformation.AccessRights,
                        ApprovalStatus = sharedDossierInformation.ApprovalStatus,
                        ApprovalStatusChangedBy = sharedDossierInformation.ApprovalStatusChangedBy,
                        IsInvitationAccepted = sharedDossierInformation.IsInvitationAccepted
                    };
                    sharedDossiers.Add(sharedDossier);
                }
                ctx.SharedDossiers.AddRange(sharedDossiers);
                ctx.SaveChanges();
            }
        }

        #endregion
    }
}