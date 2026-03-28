using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Share pre Selection profiles department repository class
    /// </summary>
    public class SharePreSelectionProfileDepartmentRepository : RepositoryBase, ISharePreSelectionProfileDepartmentRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void Delete(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE FROM SharePreselectionProfileDept WHERE PreselectionProfileID IN (SELECT ID FROM PreSelectionProfiles WHERE UserID=@UserID)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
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
                var shareCustomFilterDepartment = ctx.SharePreSelectionProfileDepts.Where(c => c.PreSelectionProfileID == customFilterId).ToList();
                if (shareCustomFilterDepartment.Count > 0)
                {
                    ctx.SharePreSelectionProfileDepts.RemoveRange(shareCustomFilterDepartment);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns departments.
        /// </returns>
        public DataSet GetDepartments(long customFilterId, int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT DISTINCT PreselectionProfileId,DepartmentName FROM SharePreSelectionProfileDept,AppUser ");
            query.Append("WHERE PreselectionProfileID=@CustomFilterId and Appuser.department=SharePreSelectionProfileDept.DepartmentName ");
            query.Append("AND Appuser.MarkDeleted <> 'Y' and compid=@CompanyId AND appuser.userid not in( SELECT userId FROM appUser WHERE ");
            query.Append("(CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) >  CAST(CONVERT(VARCHAR,appuser.EndDate,101) AS DATETIME) OR ");
            query.Append("CAST(CONVERT(VARCHAR,appuser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME))) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CustomFilterId", customFilterId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the share pre selection profile department data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns shared preselection profile department data.
        /// </returns>
        public DataSet GetSharePreSelectionProfileDepartmentData(int userId, int profileId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT Count(*) AS CT FROM SharePreSelectionProfileDept WHERE DepartmentName IN (SELECT Case When IsNULL(Department,'')='' Then '" + DepartmentType.NoDepartmentv2 + "' Else Department End  FROM AppUser WHERE UserID=@UserID) AND PreselectionProfileID=@PreselectionProfileID; ");
            sqlQuery.Append("SELECT SharingType FROM PreselectionProfiles WHERE ID=@PreselectionProfileID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@PreselectionProfileID", profileId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the department list.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns department list.
        /// </returns>
        public DataSet GetDepartmentList(long profileId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT DISTINCT PreselectionProfileId,DepartmentName,AccessRights FROM SharePreSelectionProfileDept,AppUser ");
            sqlQuery.Append(" WHERE PreselectionProfileID=@PreSelectionProfileID AND (Case When IsNULL(Appuser.Department,'')='' Then '" + DepartmentType.NoDepartmentv2 + "' Else Appuser.Department End)=SharePreSelectionProfileDept.DepartmentName ");
            sqlQuery.Append(" AND Appuser.MarkDeleted <> 'Y' AND compid=@CompanyId ");
            sqlQuery.Append(" AND Appuser.UserID NOT IN( SELECT UserID FROM Appuser WHERE ");
            sqlQuery.Append(" (CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) >  CAST(CONVERT(VARCHAR,Appuser.EndDate,101) AS DATETIME) OR ");
            sqlQuery.Append(" CAST(CONVERT(VARCHAR, Appuser.StartDate, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME))) ");
            sqlQuery.Append(" ORDER BY DepartmentName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@PreSelectionProfileID", profileId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }

        }

        /// <summary>
        /// Gets the sharing information for pre selection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetSharingInformationForPreSelectionProfile(int profileId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT DepartmentName as Name,'Dept' As ShareType ");
            sqlQuery.Append("From SharePreselectionProfileDept ");
            sqlQuery.Append("Where SharePreselectionProfileDept.PreselectionProfileId=@profileId And SharePreselectionProfileDept.DepartmentName In(SELECT DISTINCT (case When isnull(department,'')='' then '" + DepartmentType.NoDepartmentv2 + "' Else Department End) as Department FROM AppUser WHERE MarkDeleted <> 'Y') ");
            sqlQuery.Append(" UNION ");
            sqlQuery.Append(" Select AppUser.FullName As Name,'User' As ShareType ");
            sqlQuery.Append("From SharePreselectionProfiles ");
            sqlQuery.Append("INNER JOIN AppUser ON SharePreselectionProfiles.UserID = AppUser.UserID ");
            sqlQuery.Append("WHERE AppUser.MarkDeleted <> 'Y' AND SharePreselectionProfiles.PreselectionProfileID=@ProfileId AND SharePreselectionProfiles.IsAccess=1 ");
            sqlQuery.Append("ORDER By ShareType,Name ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@ProfileId", profileId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the shared department.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>Return department names</returns>
        public ICollection<string> GetSharedDepartment(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharePreSelectionProfileDepts.Where(c => c.PreSelectionProfileID == customFilterId).Select(x => x.DepartmentName).ToList();
            }
        }

        /// <summary>
        /// Saves the specified share pre selection profile department.
        /// </summary>
        /// <param name="sharePreSelectionProfileDepartment">The share pre selection profile department.</param>
        public void Save(ICollection<SharePreSelectionProfileDept> sharePreSelectionProfileDepartment)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (sharePreSelectionProfileDepartment != null && sharePreSelectionProfileDepartment.Count > 0)
                {
                    ctx.SharePreSelectionProfileDepts.AddRange(sharePreSelectionProfileDepartment);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the pre selection profile department.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        public void DeletePreSelectionProfileDepartment(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharePreSelectionDepartmentProfile = ctx.SharePreSelectionProfileDepts.Where(c => c.PreSelectionProfileID == profileId).ToList();
                if (sharePreSelectionDepartmentProfile.Count > 0)
                {
                    ctx.SharePreSelectionProfileDepts.RemoveRange(sharePreSelectionDepartmentProfile);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}