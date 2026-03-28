using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Share homepage template department repository class
    /// </summary>
    public class ShareHomepageTemplateDepartmentRepository : RepositoryBase, IShareHomepageTemplateDepartmentRepository
    {
        #region Methods

        /// <summary>
        /// Add share homepage template department.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="departmentName">Name of the department.</param>
        public void AddShareHomepageTemplateDepartment(int homepageTemplateId, string departmentName)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var homepageTemplateDepartment = new ShareHomepageTemplateDepartment
                    {
                        HomepageTemplateId = homepageTemplateId,
                        DepartmentName = departmentName
                    };
                ctx.ShareHomepageTemplateDepartments.Add(homepageTemplateDepartment);
            }
        }

        /// <summary>
        /// Edits the share homepage template department.
        /// </summary>
        /// <param name="shareHomepageTemplateDepartmentId">The share homepage template department identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="departmentName">Name of the department.</param>
        public void EditShareHomepageTemplateDepartment(int shareHomepageTemplateDepartmentId, int homepageTemplateId, string departmentName)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var result = ctx.ShareHomepageTemplateDepartments.SingleOrDefault(s => s.Id == shareHomepageTemplateDepartmentId);
                if (result == null) return;
                result.HomepageTemplateId = homepageTemplateId;
                result.DepartmentName = departmentName;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the share homepage template department.
        /// </summary>
        /// <param name="shareHomepageTemplateDepartmentId">The share homepage template department identifier.</param>
        public void DeleteShareHomepageTemplateDepartment(int shareHomepageTemplateDepartmentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var result = ctx.ShareHomepageTemplateDepartments.SingleOrDefault(s => s.Id == shareHomepageTemplateDepartmentId);
                if (result == null) return;
                ctx.ShareHomepageTemplateDepartments.Remove(result);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the share homepage template department list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return department list
        /// </returns>
        public ICollection<string> GetShareHomepageTemplateDepartmentList(int homepageTemplateId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ShareHomepageTemplateDepartments.Where(d => d.HomepageTemplateId == homepageTemplateId).Select(d => d.DepartmentName).ToList();
            }
        }

        /// <summary>
        /// Gets the department wise user identifier list.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="isGeenDepartmentSelected">true if geen department selected, else false</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns userid list
        /// </returns>
        public ICollection<int> GetDepartmentWiseUserIdList(ICollection<string> departments, bool isGeenDepartmentSelected, int companyId)
        {
            var userIdList = new List<int>();
            DataSet dsDepartmentUsers;
            var sqlQuery = "SELECT AppUser.UserID FROM AppUser ";
            sqlQuery += "WHERE MarkDeleted <> 'Y' AND CompID=@CompanyId ";
            if (isGeenDepartmentSelected)
            {
                sqlQuery += "AND (appuser.department in({0}) OR (appuser.department is null OR appuser.department='')) ";
            }
            else
            {
                sqlQuery += "AND AppUser.Department IN({0}) ";
            }
            sqlQuery += "AND AppUser.UserID NOT IN (SELECT UserID FROM AppUser WHERE CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME) OR CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME)) ";
            sqlQuery += "AND Email <> '' AND Status<>'D' AND Status<>'S' ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                var param = objDb.AddParameters("d", departments.ToList());
                dsDepartmentUsers = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
            if (dsDepartmentUsers != null && dsDepartmentUsers.Tables[0].Rows.Count > 0)
            {
                userIdList.AddRange(from DataRow dr in dsDepartmentUsers.Tables[0].Rows select Convert.ToInt32(dr["UserID"], CultureInfo.InvariantCulture));
            }
            return userIdList;
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM ShareHomepageTemplateDepartment WHERE HomepageTemplateId IN (SELECT ID FROM HomepageTemplate WHERE CompanyId IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        #endregion
    }
}
