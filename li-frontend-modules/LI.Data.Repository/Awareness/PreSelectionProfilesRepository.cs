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
    /// PreSelection profiles repository class
    /// </summary>
    public class PreSelectionProfilesRepository : RepositoryBase, IPreSelectionProfilesRepository
    {
        #region Methods

        /// <summary>
        /// Updates the type of the custom filter sharing.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="applyNewSharingType">Type of the apply new sharing.</param>
        /// <param name="privateSharingType">Type of the private sharing.</param>
        public void UpdateCustomFilterSharingType(int customFilterId, int applyNewSharingType, int privateSharingType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customFilterItem = (from customFilter in ctx.PreSelectionProfiles
                                        where customFilter.ID == customFilterId
                                        select customFilter).FirstOrDefault();
                if (customFilterItem == null || customFilterItem.SharingType != privateSharingType) return;
                customFilterItem.SharingType = applyNewSharingType;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void Update(int userId)
        {
            const string sqlQuery = "UPDATE PreSelectionProfiles SET SharingType= @SharingType WHERE UserId = @UserID";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@SharingType", SharingTypes.Private);
                objDb.ExecuteNonQuery(sqlQuery);
            }
        }

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="preSelectionProfileIds">The pre selection profile ids.</param>
        public void ChangeAlertOwnerOnDelete(int userId, int newOwnerId, ICollection<int> preSelectionProfileIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var preSelectionProfileDetails = ctx.PreSelectionProfiles.Where(x => x.UserID == userId && preSelectionProfileIds.Contains(x.ID));
                foreach (var preSelectionProfileDetail in preSelectionProfileDetails)
                {
                    preSelectionProfileDetail.UserID = newOwnerId;
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void UpdateByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "update PreSelectionProfiles set MarkDeleted=@MarkDeleted,DeletedOn=@DeletedOn Where UserId IN (Select UserId From appUser where CompId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@MarkDeleted", 1);
                objDb.AddParameter("@DeletedOn", DateTime.Now);
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Delete by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "Delete from PreSelectionProfiles Where UserId IN (Select UserId From appUser where CompId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Customs the filter authorization.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="authorizationMode">The authorization mode.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns 
        /// </returns>
        public DataSet CustomFilterAuthorization(int userId, int companyId, ICollection<int> customFilterIds, CustomFilterAuthorizationMode authorizationMode, int subSiteId)
        {
            DataSet data;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles WHERE PreSelectionProfiles.MarkDeleted <> 1 AND PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.ID IN ({0}) ");
            if (authorizationMode == CustomFilterAuthorizationMode.Access)
            {
                sqlQuery.Append(" UNION ");
                sqlQuery.Append("SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.MarkDeleted = 0 AND PreselectionProfileSiteMapping.SiteID=@SiteId AND PreSelectionProfiles.ID IN ({0})");
                sqlQuery.Append(" UNION ");
                sqlQuery.Append("SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID IN(SELECT UserId FROM AppUser Where CompID=@CompanyId) AND PreSelectionProfiles.UserID<>@UserId AND SharingType=@SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteID  AND PreSelectionProfiles.ID IN ({0})");
                sqlQuery.Append(" UNION ");
                sqlQuery.Append("SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserId) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompanyId) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId) AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID IN ({0}) ");
                sqlQuery.Append(" UNION ");
                sqlQuery.Append("SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserId AND SharePreSelectionProfiles.IsAccess=1 AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID IN ({0}) ");
            }
            else if (authorizationMode == CustomFilterAuthorizationMode.WriteAccess)
            {
                sqlQuery.Append(" UNION ");
                sqlQuery.Append(" SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.ID IN ({0}) AND PreSelectionProfiles.CompanyAccessRights=@AccessRights AND SharingType=@SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.UserID IN(SELECT UserId FROM AppUser Where CompID=@CompanyId)  AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.UserID<>@UserId ");
                sqlQuery.Append(" UNION ");
                sqlQuery.Append(" SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=@SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserId) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompanyId) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId) AND PreselectionProfileSiteMapping.SiteID=@SiteID AND SharePreSelectionProfileDept.AccessRights=@AccessRights AND PreSelectionProfiles.ID IN ({0}) ");
                sqlQuery.Append(" UNION ");
                sqlQuery.Append(" SELECT PreSelectionProfiles.ID AS CustomFilterId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserId AND SharePreSelectionProfiles.IsAccess=1 AND SharePreSelectionProfiles.AccessRights=@AccessRights AND PreselectionProfileSiteMapping.SiteID=@SiteID AND PreSelectionProfiles.ID IN ({0}) ");

            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SiteID", subSiteId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@SharingTypeCompany", SharingTypes.Company);
                objDb.AddParameter("@SharingTypeGroup", SharingTypes.Group);
                objDb.AddParameter("@AccessRights", SharingAccessType.Write, DbType.AnsiString);
                var param = objDb.AddParameters("c", (List<int>)customFilterIds);
                data = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
            return data;
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <returns>
        /// Returns collection of custom filters information
        /// </returns>
        public ICollection<PreSelectionProfile> GetCustomFilters(ICollection<int> ids)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Where(item => ids.Contains(item.ID)).Select(item => item).ToList();
            }
        }

        /// <summary>
        /// Updates the owner.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        public void UpdateOwner(int customFilterId, int newOwnerId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customFilter = ctx.PreSelectionProfiles.FirstOrDefault(item => item.ID.Equals(customFilterId));
                if (customFilter != null)
                {
                    customFilter.UserID = newOwnerId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the name of the custom filter.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns name of the custom filter
        /// </returns>
        public string GetCustomFilterName(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Where(item => item.ID.Equals(customFilterId)).Select(item => item.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the custom filters for navigation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns custom filters
        /// </returns>
        public DataSet GetCustomFiltersForNavigation(int userId, int companyId, int subSiteId)
        {
            DataSet data;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT PreSelectionProfiles.ID,Name,UserId,GroupID,SortingPrio FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID=@UserID AND PreSelectionProfiles.MarkDeleted = 0 AND PreselectionProfileSiteMapping.SiteID=@SiteID");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT PreSelectionProfiles.ID,Name,UserId,GroupID,SortingPrio FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID in(Select UserId From AppUser Where Compid=@CompanyID) AND PreSelectionProfiles.UserID <> @UserID AND SharingType = " + SharingTypes.Company.ToString(CultureInfo.InvariantCulture) + " AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserID AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteID");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT PreSelectionProfiles.ID,Name,UserId,PreSelectionProfiles.GroupID,SortingPrio FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=" + SharingTypes.Group.ToString(CultureInfo.InvariantCulture) + " AND DepartmentName IN (Select Department From AppUser Where UserID=@UserID) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompanyID) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserID) AND PreselectionProfileSiteMapping.SiteID=@SiteID");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append("SELECT PreSelectionProfiles.ID,Name,SharePreSelectionProfiles.UserId,PreSelectionProfiles.GroupID,SortingPrio FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType=" + SharingTypes.Group.ToString(CultureInfo.InvariantCulture) + " AND PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserID AND SharePreSelectionProfiles.IsAccess=1 AND PreselectionProfileSiteMapping.SiteID=@SiteID");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SiteID", subSiteId);
                data = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            return data;
        }

        /// <summary>
        /// Gets the user custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns custom filters
        /// </returns>
        public DataSet GetUserCustomFilters(int userId, ICollection<int> customFilterIds, int subSiteId)
        {
            DataSet dsProfiles;
            var sqlQuery = "SELECT PreSelectionProfiles.ID,Name,cast(ProfileData as nvarchar(max)) as ProfileData,TextFilterData FROM PreSelectionProfiles ";
            sqlQuery += " INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID ";
            sqlQuery += " WHERE PreSelectionProfiles.UserID=@UserID AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID in ({0}) ";
            sqlQuery += " AND PreselectionProfileSiteMapping.SiteID=@SiteID ";
            sqlQuery += " UNION "; //Company - of logged-in user
            sqlQuery += " SELECT PreSelectionProfiles.ID,Name,cast(ProfileData as nvarchar(max)) as ProfileData,TextFilterData FROM PreSelectionProfiles ";
            sqlQuery += " INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID ";
            sqlQuery += " WHERE PreSelectionProfiles.UserID in(Select UserId From AppUser Where Compid=(Select CompId From AppUser Where UserId=@UserID)) ";
            sqlQuery += " AND PreSelectionProfiles.UserID <> @UserID AND SharingType = @SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 ";
            sqlQuery += " AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserID AND IsAccess=0) AND PreSelectionProfiles.ID in ({0}) ";
            sqlQuery += " AND PreselectionProfileSiteMapping.SiteID=@SiteID ";
            sqlQuery += " UNION "; //Dept
            sqlQuery += " SELECT PreSelectionProfiles.ID,Name,cast(ProfileData as nvarchar(max)) as ProfileData,TextFilterData FROM PreSelectionProfiles ";
            sqlQuery += " INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID ";
            sqlQuery += " INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID ";
            sqlQuery += " WHERE SharingType=@SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserID) ";
            sqlQuery += " AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=(Select CompId From AppUser Where UserId=@UserID)) ";
            sqlQuery += " AND PreSelectionProfiles.MarkDeleted=0 ";
            sqlQuery += " AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserID) AND PreSelectionProfiles.ID in ({0}) ";
            sqlQuery += " AND PreselectionProfileSiteMapping.SiteID=@SiteID ";
            sqlQuery += " UNION "; //Individual
            sqlQuery += " SELECT PreSelectionProfiles.ID,Name,cast(ProfileData as nvarchar(max)) as ProfileData,TextFilterData FROM PreSelectionProfiles ";
            sqlQuery += " INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID ";
            sqlQuery += " INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID ";
            sqlQuery += " WHERE SharingType=@SharingTypeGroup ";
            sqlQuery += " AND PreSelectionProfiles.MarkDeleted=0 ";
            sqlQuery += " AND SharePreSelectionProfiles.UserID=@UserID AND SharePreSelectionProfiles.IsAccess=1 AND PreSelectionProfiles.ID in ({0}) ";
            sqlQuery += " AND PreselectionProfileSiteMapping.SiteID=@SiteID ";

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@SiteID", subSiteId);
                objDb.AddParameter("@SharingTypeCompany", SharingTypes.Company);
                objDb.AddParameter("@SharingTypeGroup", SharingTypes.Group);
                var param = objDb.AddParameters("c", (List<int>)customFilterIds);
                dsProfiles = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            return dsProfiles;
        }

        /// <summary>
        /// Gets the user custom filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// returns custom filter related to particular user
        /// </returns>
        public DataSet GetUserCustomFilters(CustomFilterOverviewCriteria request)
        {
            if (request != null)
            {
                var sqlQuery = new StringBuilder();
                sqlQuery.Append("WITH CUSTOMFILTER_CTE(ID,Name,UserId,SaveDateSort,TypeName,ItemId) AS(");
                sqlQuery.Append("SELECT PreSelectionProfiles.ID,Name,PreSelectionProfiles.UserId,ISNULL(PreSelectionProfiles.LastUpdateDate,PreSelectionProfiles.CreateDate) AS SaveDateSort,'' AS TypeName, PreSelectionProfiles.SharingType AS ItemId  FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.MarkDeleted = 0 AND PreselectionProfileSiteMapping.SiteID=@SiteId ");
                sqlQuery.Append("UNION SELECT PreSelectionProfiles.ID,Name,PreSelectionProfiles.UserId,ISNULL(PreSelectionProfiles.LastUpdateDate,PreSelectionProfiles.CreateDate) AS SaveDateSort,'' AS TypeName, PreSelectionProfiles.SharingType AS ItemId FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID = PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID in(Select UserId From AppUser Where Compid = @CompanyID)  AND PreSelectionProfiles.UserID<> @UserId AND SharingType = @SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN(Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID = @UserId AND IsAccess = 0) AND PreselectionProfileSiteMapping.SiteID = @SiteId ");
                sqlQuery.Append("UNION SELECT PreSelectionProfiles.ID,Name,PreSelectionProfiles.UserId,ISNULL(PreSelectionProfiles.LastUpdateDate,PreSelectionProfiles.CreateDate) AS SaveDateSort,'' AS TypeName, PreSelectionProfiles.SharingType AS ItemId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID = PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID = PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType = @SharingTypeGroup AND DepartmentName IN(Select Department From AppUser Where UserID = @UserId) AND PreSelectionProfiles.UserID IN(Select UserID From AppUser Where MarkDeleted = 'N' AND CompID = @CompanyID) AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN(Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID = @UserId) AND PreselectionProfileSiteMapping.SiteID = @SiteId ");
                sqlQuery.Append("UNION SELECT PreSelectionProfiles.ID,Name,PreSelectionProfiles.UserId,ISNULL(PreSelectionProfiles.LastUpdateDate,PreSelectionProfiles.CreateDate) AS SaveDateSort,'' AS TypeName, PreSelectionProfiles.SharingType AS ItemId FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID = PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID = PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType = @SharingTypeGroup AND PreSelectionProfiles.MarkDeleted = 0 AND SharePreSelectionProfiles.UserID = @UserId AND SharePreSelectionProfiles.IsAccess = 1 AND PreselectionProfileSiteMapping.SiteID = @SiteId ");
                sqlQuery.Append(") ");
                sqlQuery.Append("SELECT * FROM (SELECT COUNT(1) OVER() AS TotalAlert, ID,Name,UserId,SaveDateSort,TypeName,ItemId,ROW_NUMBER() OVER(ORDER BY " + ParseCustomFilterSortOrder(request.SortBy) + " ) AS RowNumber FROM CUSTOMFILTER_CTE) AS CFPg WHERE RowNumber BETWEEN @PageIndex AND @pageSize ORDER BY " + ParseCustomFilterSortOrder(request.SortBy) + " ");
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@UserId", request.UserId);
                    objDb.AddParameter("@CompanyID", request.CompanyId);
                    objDb.AddParameter("@SiteID", request.SubSiteId);
                    objDb.AddParameter("@SharingTypeCompany", SharingTypes.Company);
                    objDb.AddParameter("@SharingTypeGroup", SharingTypes.Group);
                    objDb.AddParameter("@PageIndex", request.PageNo);
                    objDb.AddParameter("@PageSize", request.PageSize);
                    return objDb.ExecuteDataSet(sqlQuery.ToString());
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the custom filter ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="ids">The ids.</param>
        /// <returns>
        /// Returns custom filter ids.
        /// </returns>
        public ICollection<int> GetCustomFilterIds(int userId, ICollection<int> ids)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ids.HasItem() ? ctx.PreSelectionProfiles.Where(item => ids.Contains(item.ID) && item.UserID == userId && !item.MarkDeleted).Select(item => item.ID).ToList() : ctx.PreSelectionProfiles.Where(item => item.UserID == userId && !item.MarkDeleted).Select(item => item.ID).ToList();
            }
        }

        /// <summary>
        /// Gets the custom filter by identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter data by custom filter identifier.
        /// </returns>
        public PreSelectionProfileDTO GetCustomFilterById(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {

                return ctx.PreSelectionProfiles.Join(ctx.AppUsers, a => a.UserID, c => c.UserID, (a, c) => new { PreSelectionProfilesTable = a, UserTable = c })
                          .Where(x => x.PreSelectionProfilesTable.ID == customFilterId)
                          .Select(x => new PreSelectionProfileDTO { CompanyId = x.UserTable.CompID, ProfileData = x.PreSelectionProfilesTable.ProfileData, TextFilterData = x.PreSelectionProfilesTable.TextFilterData, Name = x.PreSelectionProfilesTable.Name }).FirstOrDefault();

            }
        }

        /// <summary>
        /// Updates by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void UpdateByCustomFilterId(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var preSelectionProfile = ctx.PreSelectionProfiles.FirstOrDefault(x => x.ID == customFilterId);
                if (preSelectionProfile != null)
                {
                    preSelectionProfile.MarkDeleted = true;
                    preSelectionProfile.DeletedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }
        /// <summary>
        /// Gets the custom filter sharing information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter data by custom filter id.
        /// </returns>
        public PreSelectionProfileDTO GetSharingInformation(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Where(p => p.ID == customFilterId && !p.MarkDeleted).Select(p => new PreSelectionProfileDTO { SharingType = p.SharingType, UserID = p.UserID }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the custom filters to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns custom filters data
        /// </returns>
        public DataSet GetCustomFiltersToAddOnHomepage(int userId, int companyId, int subSiteId)
        {
            DataSet data;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT ID,Name,TextFilterData,ProfileData FROM (SELECT PreSelectionProfiles.ID,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData,PreSelectionProfiles.ProfileData FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.MarkDeleted = 0 AND PreselectionProfileSiteMapping.SiteID=@SiteId AND PreSelectionProfiles.ID NOT IN (SELECT AwarenessId FROM HomepageAwareness where AwarenessType=@FilterType AND HomepageAwareness.UserId =@UserId And ISNULL(HomepageAwareness.IsDeleted,'0')<>1 AND IsPinned=1)");
            sqlQuery.Append("UNION ALL SELECT PreSelectionProfiles.ID,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData,PreSelectionProfiles.ProfileData FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE PreSelectionProfiles.UserID in(Select UserId From AppUser Where Compid=@CompanyId) AND PreSelectionProfiles.UserID <> @UserId AND SharingType = @SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteId AND PreSelectionProfiles.ID NOT IN (SELECT AwarenessId FROM HomepageAwareness where AwarenessType=@FilterType AND HomepageAwareness.UserId =@UserId And ISNULL(HomepageAwareness.IsDeleted,'0')<>1 AND IsPinned=1) ");
            sqlQuery.Append("UNION ALL SELECT PreSelectionProfiles.ID,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData,PreSelectionProfiles.ProfileData FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType= @SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserId) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompanyId) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId) AND PreselectionProfileSiteMapping.SiteID=@SiteId AND PreSelectionProfiles.ID NOT IN (SELECT AwarenessId FROM HomepageAwareness where AwarenessType=@FilterType AND HomepageAwareness.UserId=@UserId And ISNULL(HomepageAwareness.IsDeleted,'0')<>1 AND IsPinned=1) ");
            sqlQuery.Append("UNION ALL SELECT PreSelectionProfiles.ID,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData,PreSelectionProfiles.ProfileData FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID WHERE SharingType= @SharingTypeGroup AND PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserId AND SharePreSelectionProfiles.IsAccess=1 AND PreselectionProfileSiteMapping.SiteID=@SiteId AND PreSelectionProfiles.ID NOT IN (SELECT AwarenessId FROM HomepageAwareness where AwarenessType=@FilterType AND HomepageAwareness.UserId=@UserId And ISNULL(HomepageAwareness.IsDeleted,'0')<>1 AND IsPinned=1) ");
            sqlQuery.Append(") AS A Order by A.Name ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SiteID", subSiteId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@SharingTypeCompany", SharingTypes.Company);
                objDb.AddParameter("@SharingTypeGroup", SharingTypes.Group);
                objDb.AddParameter("@FilterType", AwarenessFixFilterType.CustomFilter, DbType.AnsiString);
                data = objDb.ExecuteDataSet(sqlQuery.ToString());
            }
            return data;
        }

        /// <summary>
        /// Gets the custom filters for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns custom filter data for homepage.
        /// </returns>
        public DataSet GetCustomFiltersForHomepage(int userId, int companyId, int subSiteId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT HomepageAwarenessId,AwarenessId,Name,SearchQuery,FilterPath,SharingType,UserId,IsPinned,IsDeleted,ModifiedDate,Owner,Remarks FROM (SELECT HomepageAwareness.Id AS HomepageAwarenessId,PreSelectionProfiles.ID AS AwarenessId,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData AS SearchQuery,PreSelectionProfiles.ProfileData AS FilterPath,PreSelectionProfiles.SharingType,PreSelectionProfiles.UserID,(Select FullName From AppUser Where Userid=PreselectionProfiles.UserId) As Owner,HomepageAwareness.IsPinned,HomepageAwareness.IsDeleted,HomepageAwareness.ModifiedDate, PreSelectionProfiles.Remarks FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID INNER JOIN HomepageAwareness ON HomepageAwareness.AwarenessId = PreSelectionProfiles.ID WHERE PreSelectionProfiles.UserID=@UserId AND PreSelectionProfiles.MarkDeleted = 0 AND PreselectionProfileSiteMapping.SiteID=@SiteId AND HomepageAwareness.AwarenessType=@FilterType AND HomepageAwareness.UserId=@UserId ");
            sqlQuery.Append("UNION ALL SELECT HomepageAwareness.Id AS HomepageAwarenessId,PreSelectionProfiles.ID AS AwarenessId,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData AS SearchQuery,PreSelectionProfiles.ProfileData AS FilterPath,PreSelectionProfiles.SharingType,PreSelectionProfiles.UserID,(Select FullName From AppUser Where Userid=PreselectionProfiles.UserId) As Owner ,HomepageAwareness.IsPinned,HomepageAwareness.IsDeleted ,HomepageAwareness.ModifiedDate, PreSelectionProfiles.Remarks FROM PreSelectionProfiles INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID INNER JOIN HomepageAwareness ON HomepageAwareness.AwarenessId = PreSelectionProfiles.ID WHERE PreSelectionProfiles.UserID in(Select UserId From AppUser Where Compid=@CompanyId) AND PreSelectionProfiles.UserID <> @UserId AND SharingType = @SharingTypeCompany AND PreSelectionProfiles.MarkDeleted = 0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId AND IsAccess=0) AND PreselectionProfileSiteMapping.SiteID=@SiteId AND HomepageAwareness.AwarenessType=@FilterType AND HomepageAwareness.UserId=@UserId ");
            sqlQuery.Append("UNION ALL SELECT HomepageAwareness.Id AS HomepageAwarenessId,PreSelectionProfiles.ID AS AwarenessId,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData AS SearchQuery,PreSelectionProfiles.ProfileData AS FilterPath,PreSelectionProfiles.SharingType,PreSelectionProfiles.UserID,(Select FullName From AppUser Where Userid=PreselectionProfiles.UserId) As Owner ,HomepageAwareness.IsPinned,HomepageAwareness.IsDeleted ,HomepageAwareness.ModifiedDate, PreSelectionProfiles.Remarks FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfileDept ON SharePreSelectionProfileDept.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID INNER JOIN HomepageAwareness ON HomepageAwareness.AwarenessId = PreSelectionProfiles.ID WHERE SharingType= @SharingTypeGroup AND DepartmentName IN (Select Department From AppUser Where UserID=@UserId) AND PreSelectionProfiles.UserID IN (Select UserID From AppUser Where MarkDeleted='N' AND CompID=@CompanyId AND UserId<>@UserId) AND PreSelectionProfiles.MarkDeleted=0 AND PreSelectionProfiles.ID NOT IN (Select PreSelectionProfileID From SharePreSelectionProfiles Where UserID=@UserId) AND PreselectionProfileSiteMapping.SiteID=@SiteId AND HomepageAwareness.AwarenessType=@FilterType AND HomepageAwareness.UserId=@UserId ");
            sqlQuery.Append("UNION ALL SELECT HomepageAwareness.Id AS HomepageAwarenessId,PreSelectionProfiles.ID AS AwarenessId,PreSelectionProfiles.Name,PreSelectionProfiles.TextFilterData AS SearchQuery,PreSelectionProfiles.ProfileData AS FilterPath,PreSelectionProfiles.SharingType,PreSelectionProfiles.UserID,(Select FullName From AppUser Where Userid=PreselectionProfiles.UserId) As Owner ,HomepageAwareness.IsPinned,HomepageAwareness.IsDeleted ,HomepageAwareness.ModifiedDate, PreSelectionProfiles.Remarks FROM PreSelectionProfiles INNER JOIN SharePreSelectionProfiles ON SharePreSelectionProfiles.PreSelectionProfileID=PreSelectionProfiles.ID INNER JOIN PreselectionProfileSiteMapping ON PreSelectionProfiles.ID=PreselectionProfileSiteMapping.PreSelectionProfileID INNER JOIN HomepageAwareness ON HomepageAwareness.AwarenessId = PreSelectionProfiles.ID WHERE SharingType= @SharingTypeGroup AND PreSelectionProfiles.MarkDeleted=0 AND SharePreSelectionProfiles.UserID=@UserId AND SharePreSelectionProfiles.IsAccess=1 AND PreselectionProfileSiteMapping.SiteID=@SiteId AND HomepageAwareness.AwarenessType=@FilterType AND HomepageAwareness.UserId=@UserId ");
            sqlQuery.Append(") AS A Order by IsPinned desc,ModifiedDate desc,A.Name asc ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SiteId", subSiteId);
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@SharingTypeCompany", SharingTypes.Company);
                objDb.AddParameter("@SharingTypeGroup", SharingTypes.Group);
                objDb.AddParameter("@FilterType", AwarenessFixFilterType.CustomFilter, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the custom filters from ids.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <returns>
        /// Returns customfilters list
        /// </returns>
        public ICollection<PreSelectionProfileDTO> GetMultipleCustomFilters(ICollection<int> customFilterIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Where(a => customFilterIds.Contains(a.ID) && !a.MarkDeleted).Select(p => new PreSelectionProfileDTO() { ID = p.ID, Name = p.Name, UserID = p.UserID, CompanyAccessRights = p.CompanyAccessRights }).ToList();
            }
        }

        /// <summary>
        /// Gets the custom filter owner information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter owner details.
        /// </returns>
        public AppUser GetCustomFilterOwnerInformation(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Join(ctx.AppUsers, preSelectionProfiles => preSelectionProfiles.UserID, appUsers => appUsers.UserID, (preSelectionProfiles, appUsers) => new { PreSelectionProfiles = preSelectionProfiles, AppUser = appUsers }).Where(x => x.PreSelectionProfiles.ID == customFilterId).Select(x => x.AppUser).FirstOrDefault();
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
        /// Gets the custom filter option information.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns custom filter details.
        /// </returns>
        public DataSet GetCustomFilterOptionInformation(ICollection<int> customFilterIds, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT PreSelectionProfile.ID, PreSelectionProfile.Name, PreSelectionProfile.UserID, PreSelectionProfile.CompanyAccessRights as AccessRight,");
            sqlQuery.Append("(SELECT TOP 1 AccessRights FROM SharePreselectionProfiles WHERE SharePreselectionProfiles.PreSelectionProfileID = PreSelectionProfile.ID AND UserID=@LoginUserID)  AS ToMeSharedAsUser,");
            sqlQuery.Append("(SELECT TOP 1 AccessRights FROM SharePreSelectionProfileDept WHERE SharePreSelectionProfileDept.PreSelectionProfileID = PreSelectionProfile.ID AND DepartmentName IN (SELECT Department FROM AppUser WHERE UserID=@LoginUserID AND MarkDeleted <> 'Y')) AS ToMeSharedAsDept");
            sqlQuery.Append(",(SELECT COUNT(PreselectionProfiles.ID) FROM PreselectionProfiles WHERE PreselectionProfiles.ID = PreSelectionProfile.ID AND SharingType <> " + SharingTypes.Private.ToString(CultureInfo.InvariantCulture) + ")  AS TotalUserShared ");
            sqlQuery.Append(" FROM PreSelectionProfiles AS PreSelectionProfile ");
            sqlQuery.Append(" WHERE PreSelectionProfile.ID in ({0}) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@LoginUserID", userId);
                var customFilterIdParams = objDb.AddParameters("a", customFilterIds.Distinct().ToList());
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), customFilterIdParams));
            }
        }

        /// <summary>
        /// Gets the custom filter information.
        /// </summary>
        /// <param name="userId">The custom filter identifier.</param>
        /// <returns>
        /// Returns custom filter information
        /// </returns>
        public ICollection<PreSelectionProfileDTO> GetCustomFilterInformationByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Where(x => x.UserID == userId && !x.MarkDeleted).Select(item => new PreSelectionProfileDTO { ID = item.ID }).ToList();

            }
        }

        /// <summary>
        /// Deletes the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void DeletePermanent(long customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {

                var alertPreselectionMapping = ctx.AlertPreselectionProfileMappings.FirstOrDefault(x => x.PreselectionProfileID == customFilterId);
                if (alertPreselectionMapping != null)
                {
                    ctx.AlertPreselectionProfileMappings.Remove(alertPreselectionMapping);
                    ctx.SaveChanges();
                }
                var alertMapping = ctx.PreSelectionProfileSiteMappings.FirstOrDefault(x => x.PreSelectionProfileID == customFilterId);
                if (alertMapping != null)
                {
                    ctx.PreSelectionProfileSiteMappings.Remove(alertMapping);
                    ctx.SaveChanges();
                }
                var alertTag = ctx.SharePreSelectionProfileDepts.FirstOrDefault(x => x.PreSelectionProfileID == customFilterId);
                if (alertTag != null)
                {
                    ctx.SharePreSelectionProfileDepts.Remove(alertTag);
                    ctx.SaveChanges();
                }

                var shareAlert = ctx.SharePreSelectionProfiles.FirstOrDefault(x => x.PreSelectionProfileID == customFilterId);
                if (shareAlert != null)
                {
                    ctx.SharePreSelectionProfiles.Remove(shareAlert);
                    ctx.SaveChanges();
                }
                var customFilter = ctx.PreSelectionProfiles.FirstOrDefault(x => x.ID == customFilterId);
                if (customFilter != null)
                {
                    ctx.PreSelectionProfiles.Remove(customFilter);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        ///  Change custom filter owner information the specified filter identifier.
        /// </summary>
        /// <param name="newOwnerUserId">The custom filter identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void ChangeOwnerInformation(int newOwnerUserId, long customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customFilterDetail = ctx.PreSelectionProfiles.FirstOrDefault(x => x.ID == customFilterId);
                if (customFilterDetail != null)
                {
                    customFilterDetail.UserID = newOwnerUserId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the type of the custom filter.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="type">The custom filter identifier.</param>
        /// <param name="userId">The custom filter identifier.</param>
        /// <returns>
        /// Returns alert type.
        /// </returns>
        public int GetNewOwnerUserId(long customFilterId, int userId, string type)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharePreSelectionProfiles.Join(ctx.AppUsers, sharePreSelection => sharePreSelection.UserID, user => user.UserID, (sharePreSelection, user) => new { sharePreSelection, user }).Where(x => x.user.MarkDeleted != "Y" && x.sharePreSelection.PreSelectionProfileID == customFilterId && x.sharePreSelection.AccessRights == type && x.sharePreSelection.UserID != userId).Select(x => x.user.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Change  custom filter is shared.
        /// </summary>
        /// <param name="customFilterId">The  custom filter id.</param>
        public bool CheckAlertIsShared(long customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharePreSelectionProfiles.Count(x => x.PreSelectionProfileID == customFilterId) > 0;                
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCustomFilterByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryPreSelectionProfiles = "DELETE FROM PreSelectionProfiles where userID in (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryPreSelectionProfiles, param));
            }
        }

        /// <summary>
        /// Deletes the pre selection mapping.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteAlertCustomFilterProfileMappingByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryAlertPreselectionProfileMapping = "DELETE FROM AlertPreselectionProfileMapping where PreselectionProfileID in(select ID FROM PreSelectionProfiles where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryAlertPreselectionProfileMapping, param));
            }
        }

        /// <summary>
        /// Deletes the company site access.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteCompanySiteAccessByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM CompanySiteAccess WHERE CompID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the department pre selection profile.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteShareCustomFilterProfileDepartmentByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuerySharePreSelectionProfileDept = "DELETE FROM SharePreSelectionProfileDept where PreselectionProfileID in(select ID FROM PreSelectionProfiles where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuerySharePreSelectionProfileDept, param));
            }
        }

        /// <summary>
        /// Deletes the share pre selection profile.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteSharePreSelectionProfilesByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuerySharePreSelectionProfiles = "DELETE FROM SharePreSelectionProfiles where PreselectionProfileID in(select ID FROM PreSelectionProfiles where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuerySharePreSelectionProfiles, param));
            }
        }

        /// <summary>
        /// Deletes the pre selection site mapping.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeletePreSelectionProfileSiteMappingByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQueryPreSelectionProfileSiteMapping = "DELETE FROM PreSelectionProfileSiteMapping where PreselectionProfileID in(select ID FROM PreSelectionProfiles where userID in (select UserID from AppUser where CompID IN ({0})))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryPreSelectionProfileSiteMapping, param));
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        public void DeleteCustomFilterByUserId(ICollection<int> userIds)
        {
            const string sqlQueryPreSelectionProfiles = "DELETE FROM PreSelectionProfiles where userID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryPreSelectionProfiles, param));
            }
        }

        /// <summary>
        /// Deletes the pre selection site mapping.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        public void DeletePreSelectionProfileSiteMappingByUserId(ICollection<int> userIds)
        {
            const string sqlQueryPreSelectionProfileSiteMapping = "DELETE FROM PreSelectionProfileSiteMapping where PreselectionProfileID in(select ID FROM PreSelectionProfiles where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQueryPreSelectionProfileSiteMapping, param));
            }
        }

        /// <summary>
        /// Deletes the share pre selection mapping.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        public void DeleteShareCustomFilterProfileDepartmentByUserId(ICollection<int> userIds)
        {
            const string sqlQuerySharePreSelectionProfileDept = "DELETE FROM SharePreSelectionProfileDept where PreselectionProfileID in(select ID FROM PreSelectionProfiles where userID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuerySharePreSelectionProfileDept, param));
            }
        }

        /// <summary>
        /// Deletes the share profile.
        /// </summary>
        /// <param name="userIds">The company ids.</param>
        public void DeleteSharePreSelectionProfilesByUserId(ICollection<int> userIds)
        {
            const string sqlQuerySharePreSelectionProfiles = "DELETE FROM SharePreSelectionProfiles where UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuerySharePreSelectionProfiles, param));
            }
        }

        /// <summary>
        /// Deletes the Share PreSelectionProfiles by customfilterId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteSharePreSelectionProfilesUserByCustomFilterId(ICollection<int> userIds)
        {
            const string sqlQuerySharePreSelectionProfiles = "DELETE FROM  SharePreSelectionProfiles where PreSelectionProfileID in (select ID from PreSelectionProfiles where UserID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuerySharePreSelectionProfiles, param));
            }
        }

        /// <summary>
        /// Deletes the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void Delete(long customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var preSelectionProfiles = ctx.PreSelectionProfiles.FirstOrDefault(x => x.ID == customFilterId);
                if (preSelectionProfiles != null)
                {
                    preSelectionProfiles.MarkDeleted = true;
                    preSelectionProfiles.DeletedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the pre selection profile list.
        /// </summary>
        /// <param name="profileIds">The profile ids.</param>
        /// <returns>
        /// Returns preselection profile list.
        /// </returns>
        public ICollection<PreSelectionProfileDTO> GetPreSelectionProfileList(ICollection<int> profileIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Where(x => profileIds.Contains(x.ID) && !x.MarkDeleted)
                    .Select(x => new PreSelectionProfileDTO
                    {
                        ID = x.ID,
                        UserID = x.UserID
                    }).ToList();
            }
        }

        /// <summary>
        /// Gets the custom filter details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns custom filter details
        /// </returns>
        public PreSelectionProfileDTO GetCustomFilterDetail(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Join(ctx.AppUsers, preSelectionProfiles => preSelectionProfiles.UserID, appUsers => appUsers.UserID, (preSelectionProfiles, appUsers) => new { PreSelectionProfiles = preSelectionProfiles, AppUser = appUsers })
                    .Where(x => x.PreSelectionProfiles.ID == profileId)
                    .Select(x => new PreSelectionProfileDTO
                    {
                        ID = x.PreSelectionProfiles.ID,
                        UserID = x.PreSelectionProfiles.UserID,
                        Remarks = x.PreSelectionProfiles.Remarks,
                        ProfileData = x.PreSelectionProfiles.ProfileData,
                        TextFilterData = x.PreSelectionProfiles.TextFilterData,
                        SharingType = x.PreSelectionProfiles.SharingType,
                        UserFullName = x.AppUser.FullName
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the profile list.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns pre selection profile data.
        /// </returns>
        public PreSelectionProfileDTO GetPreSelectionProfileData(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Join(ctx.AppUsers, preSelectionProfiles => preSelectionProfiles.UserID, appUsers => appUsers.UserID, (preSelectionProfiles, appUsers) => new { PreSelectionProfiles = preSelectionProfiles, AppUser = appUsers })
                    .Where(x => x.PreSelectionProfiles.ID == profileId)
                    .Select(x => new PreSelectionProfileDTO
                    {
                        CompanyId = x.AppUser.CompID,
                        ProfileData = x.PreSelectionProfiles.ProfileData,
                        TextFilterData = x.PreSelectionProfiles.TextFilterData
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Parses the custom filter sort order.
        /// </summary>
        /// <param name="customFilterSortOrder">The custom filter sort order.</param>
        /// <returns>Return the custom filter sort order</returns>
        private static string ParseCustomFilterSortOrder(string customFilterSortOrder)
        {
            return string.Equals(customFilterSortOrder, AlertSortOrder.DateDesc, StringComparison.OrdinalIgnoreCase) ? "SaveDateSort DESC" : "Name";
        }

        /// <summary>
        /// Updates the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="profileData">The profile data.</param>
        /// <param name="textFilterData">The text filter data.</param>
        public void UpdateCustomFilterProfileData(int customFilterId, string profileData, string textFilterData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customFilterData = ctx.PreSelectionProfiles.FirstOrDefault(x => x.ID == customFilterId);
                if (customFilterData != null)
                {
                    customFilterData.ProfileData = profileData;
                    customFilterData.TextFilterData = textFilterData;
                    customFilterData.LastUpdateDate = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the custom filter count by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the count of pre selection profile</returns>
        public int GetCustomFilterCountByUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Count(p => p.UserID == userId && !p.MarkDeleted);
            }
        }

        /// <summary>
        /// Adds the custom filter.
        /// </summary>
        /// <param name="customFilterData">The custom filter data.</param>
        /// <returns>Return inserted Id</returns>
        public int AddCustomFilter(PreSelectionProfile customFilterData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customFilterId = 0;
                if (customFilterData != null)
                {
                    ctx.PreSelectionProfiles.Add(customFilterData);
                    ctx.SaveChanges();
                    customFilterId = customFilterData.ID;
                }
                return customFilterId;
            }
        }

        /// <summary>
        /// Updates the custom filter.
        /// </summary>
        /// <param name="customFilterData">The custom filter data.</param>
        /// <param name="isOverwrite">if set to ,true is overwrite.</param>
        public void UpdateCustomFilter(PreSelectionProfile customFilterData, bool isOverwrite)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (customFilterData != null)
                {
                    var data = ctx.PreSelectionProfiles.FirstOrDefault(x => x.ID == customFilterData.ID);
                    if (data != null)
                    {
                        if (isOverwrite)
                        {
                            data.ProfileData = customFilterData.ProfileData;
                            data.TextFilterData = customFilterData.TextFilterData;
                        }
                        else
                        {
                            data.Name = customFilterData.Name;
                        }

                        data.Remarks = customFilterData.Remarks;
                        data.LastUpdateDate = customFilterData.LastUpdateDate;
                        data.GroupID = customFilterData.GroupID;
                        data.SortingPrio = customFilterData.SortingPrio;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the custom filter sharing information.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return the custom filter sharing info</returns>
        public PreSelectionProfileDTO GetCustomFilterSharingInfo(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles.Join(ctx.AppUsers, preSelectionProfiles => preSelectionProfiles.UserID, appUsers => appUsers.UserID, (preSelectionProfiles, appUsers) => new { PreSelectionProfiles = preSelectionProfiles, AppUser = appUsers })
                    .Where(x => x.PreSelectionProfiles.ID == profileId && !x.PreSelectionProfiles.MarkDeleted)
                    .Select(x => new PreSelectionProfileDTO
                    {
                        ID = x.PreSelectionProfiles.ID,
                        UserID = x.PreSelectionProfiles.UserID,
                        Remarks = x.PreSelectionProfiles.Remarks,
                        ProfileData = x.PreSelectionProfiles.ProfileData,
                        TextFilterData = x.PreSelectionProfiles.TextFilterData,
                        SharingType = x.PreSelectionProfiles.SharingType,
                        MarkDeleted = x.PreSelectionProfiles.MarkDeleted,
                        SendNotification = x.PreSelectionProfiles.SendNotification,
                        Name = x.PreSelectionProfiles.Name,
                        UserFullName = x.AppUser.FullName,
                        CompanyAccessRights = x.PreSelectionProfiles.CompanyAccessRights
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the pre selection profile site mappings.
        /// </summary>
        /// <param name="siteIds">The site i ds.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return preSelection profile mapping collection data</returns>
        public ICollection<PreSelectionProfileSiteMapping> GetPreSelectionProfileSiteMappings(ICollection<int> siteIds, int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return siteIds != null ? ctx.PreSelectionProfileSiteMappings.Where(x => x.PreSelectionProfileID == profileId && !siteIds.Contains(x.SiteID)).ToList() : new List<PreSelectionProfileSiteMapping>();
            }
        }

        /// <summary>
        /// Gets the pre selection profile site mappings.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return the site ids</returns>
        public ICollection<int> GetPreSelectionProfileSiteMappings(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfileSiteMappings.Where(x => x.PreSelectionProfileID == profileId).Select(x => x.SiteID).ToList();
            }
        }

        /// <summary>
        /// Deletes the pre selection profile site mappings.
        /// </summary>
        /// <param name="preSelectionProfileSiteMappings">The pre selection profile site mappings.</param>
        public void DeletePreSelectionProfileSiteMappings(ICollection<PreSelectionProfileSiteMapping> preSelectionProfileSiteMappings)
        {
            const string sqlQuery = "DELETE FROM PreSelectionProfileSiteMapping WHERE ID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", preSelectionProfileSiteMappings.Select(x => x.ID).ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the department.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="compId">The comp identifier.</param>
        /// <returns> Return department list</returns>
        public DataSet GetDepartment(int profileId, int compId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT distinct PreselectionProfileId,DepartmentName,AccessRights FROM SharePreSelectionProfileDept,AppUser");
            sqlQuery.Append(" WHERE PreselectionProfileID=@PreSelectionProfileID and (case When isnull(Appuser.department,'')='' then '" + DepartmentType.NoDepartmentv2 + "' Else Appuser.Department End)=SharePreSelectionProfileDept.DepartmentName ");
            sqlQuery.Append(" AND Appuser.MarkDeleted <> 'Y' AND compid=@CompId");
            sqlQuery.Append(" AND appuser.userid not in( SELECT userid FROM appuser where");
            sqlQuery.Append(" (cast(convert(varchar,getdate(),101) as datetime) >  cast(convert(varchar,appuser.EndDate,101) as datetime)");
            sqlQuery.Append(" OR ");
            sqlQuery.Append(" cast(convert(varchar,appuser.StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)))");
            sqlQuery.Append(" ORDER BY DepartmentName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@PreSelectionProfileID", profileId);
                objDb.AddParameter("@CompId", compId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Adds the profile site mapping.
        /// </summary>
        /// <param name="preSelectionProfileSiteMapping">The pre selection profile site mapping.</param>
        public void AddProfileSiteMapping(PreSelectionProfileSiteMapping preSelectionProfileSiteMapping)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (preSelectionProfileSiteMapping != null)
                {
                    ctx.PreSelectionProfileSiteMappings.Add(preSelectionProfileSiteMapping);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the profile site mapping.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return site mapping information</returns>
        public PreSelectionProfileSiteMapping GetProfileSiteMapping(int siteId, int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfileSiteMappings.FirstOrDefault(x => x.SiteID == siteId && x.PreSelectionProfileID == profileId);
            }
        }

        /// <summary>
        /// Updates the preSelection profiles.
        /// </summary>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="isSendNotification">if set to <c>true</c> [is send notification].</param>
        /// <param name="companyAccessType">Type of the company access.</param>
        /// <param name="profileId">The profile identifier.</param>
        public void UpdatePreSelectionProfiles(int sharingType, bool isSendNotification, string companyAccessType, int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var customFilter = ctx.PreSelectionProfiles.FirstOrDefault(item => item.ID.Equals(profileId));
                if (customFilter != null)
                {
                    customFilter.CompanyAccessRights = !string.IsNullOrWhiteSpace(companyAccessType) ? companyAccessType : null;
                    customFilter.SharingType = sharingType;
                    customFilter.SendNotification = isSendNotification;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the preSelection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return the pre selection profile</returns>
        public PreSelectionProfileDTO GetPreSelectionProfile(long profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PreSelectionProfiles
                    .GroupJoin(ctx.PreselectionProfileGroups,
                        preSelectionProfiles => preSelectionProfiles.GroupID,
                        preSelectionProfileGroups => preSelectionProfileGroups.ID,
                        (x, y) => new { PreSelectionProfiles = x, PreselectionProfileGroups = y })
                    .SelectMany(
                        xy => xy.PreselectionProfileGroups.DefaultIfEmpty(),
                        (x, y) => new { preSelectionProfiles = x.PreSelectionProfiles, preSelectionProfileGroups = y })
                    .Where(x => x.preSelectionProfiles.ID == profileId)
                    .Select(x => new PreSelectionProfileDTO
                    {
                        ID = x.preSelectionProfiles.ID,
                        Name = x.preSelectionProfiles.Name ?? string.Empty,
                        UserID = x.preSelectionProfiles.UserID,
                        Remarks = x.preSelectionProfiles.Remarks ?? string.Empty,
                        SharingType = x.preSelectionProfiles.SharingType
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the pre selection profiles user wise.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Return the user wise pre selection data</returns>
        public DataSet GetPreSelectionProfilesUserWise(int userId, int profileId, int siteId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT PreSelectionProfiles.ID,PreSelectionProfiles.Name,Remarks,ProfileData,TextFilterData,GroupID,PreSelectionProfiles.SortingPrio as SortingPrio,PreselectionProfileGroup.SortingPrio as GroupSortingPrio FROM ");
            sqlQuery.Append("PreSelectionProfiles LEFT JOIN PreselectionProfileGroup on PreSelectionProfiles.GroupID=PreselectionProfileGroup.ID ");
            sqlQuery.Append("INNER JOIN PreSelectionProfileSiteMapping ON PreSelectionProfiles.ID = PreSelectionProfileSiteMapping.PreSelectionProfileID ");
            sqlQuery.Append("WHERE Isnull(MarkDeleted, 0) = 0 And userID=@UserID AND PreSelectionProfileSiteMapping.SiteID=@SiteID ");
            if (profileId > 0)
            {
                sqlQuery.Append(" AND PreSelectionProfiles.ID=@PreSelectionProfileID");
            }
            sqlQuery.Append(" ORDER BY SortingPrio,PreSelectionProfiles.Name");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                if (profileId > 0)
                {
                    objDb.AddParameter("@PreSelectionProfileID", profileId);
                }
                objDb.AddParameter("@SiteID", siteId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the pre selection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return pre selection profile</returns>
        public DataSet GetPreSelectionProfileDetail(long profileId)
        {
            var sqlQuery = "select PreSelectionProfiles.ID,PreSelectionProfiles.Name,PreSelectionProfiles.UserId,Remarks,GroupID,PreSelectionProfiles.SortingPrio as SortingPrio,PreselectionProfileGroup.SortingPrio as GroupSortingPrio from PreSelectionProfiles LEFT JOIN PreselectionProfileGroup on PreSelectionProfiles.GroupID=PreselectionProfileGroup.ID where PreselectionProfiles.ID = @ID";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@ID", profileId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Sets the pre-selection profile as private.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void SetPreSelectionProfileAsPrivate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var profiles = ctx.PreSelectionProfiles.Where(c => c.UserID == userId).Select(x => x).ToList();
                if (profiles.Count > 0)
                {
                    foreach (var profile in profiles)
                    {
                        profile.SharingType = SharingTypes.Private;
                        profile.CompanyAccessRights = null;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}