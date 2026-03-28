using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Newsletter recipient dept repository
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="INewsletterRecipientDeptRepository" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
    public class NewsletterRecipientDeptRepository : RepositoryBase, INewsletterRecipientDeptRepository
    {
        #region Methods

        /// <summary>
        /// Gets the newsletter recipient departments.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns newsletter recipient departments.
        /// </returns>
        public ICollection<string> GetNewsletterRecipientDepartments(long newsletterId)
        {
            var query = new StringBuilder();
            DataSet departmentData;
            query.Append("SELECT DISTINCT DepartmentName FROM NewsletterRecipientDept, AppUser WHERE DossierID=@DossierId AND (CASE WHEN ISNULL(AppUser.Department,'')='' THEN '" + DepartmentType.NoDepartmentv2 + "' ELSE AppUser.Department END) = NewsletterRecipientDept.DepartmentName ");
            query.Append("AND AppUser.MarkDeleted <> 'Y' ");
            query.Append("AND AppUser.UserID NOT IN( SELECT UserID FROM AppUser WHERE (CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME) OR CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME))) ");
            query.Append("ORDER BY DepartmentName");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@DossierId", newsletterId);
                departmentData = db.ExecuteDataSet(query.ToString());
            }

            var departments = new List<string>();
            if (departmentData.HasData())
            {
                departments.AddRange(departmentData.Tables[0].AsEnumerable().Select(x => x.Field<string>("DepartmentName")));
            }
            return departments;
        }

        /// <summary>
        /// Removes the newsletter recipient department data.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        public void RemoveNewsletterRecipientDepartmentData(long newsletterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var newsletterRecipients = ctx.NewsletterRecipientDepts.Where(x => x.DossierID == newsletterId).ToList();
                if (newsletterRecipients.HasItem())
                {
                    ctx.NewsletterRecipientDepts.RemoveRange(newsletterRecipients);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the shared department user ids.
        /// </summary>
        /// <param name="sharedDepartments">The shared departments.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user ids.
        /// </returns>
        public ICollection<int> GetSharedDepartmentUserIds(ICollection<string> sharedDepartments, long newsletterId, int userId, int companyId)
        {
            var isGeenDepartment = false;
            var departments = string.Join("','", sharedDepartments.Select(x => x.Replace("'", "''")).ToList());
            if (sharedDepartments.Any(x => string.Equals(x, DepartmentType.NoDepartmentv2.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                isGeenDepartment = true;
            }
            var filterDepartment = isGeenDepartment ? " Department IN ('" + departments + "') OR (Department IS NULL OR Department = '') " : " Department IN ('" + departments.Trim() + "') ";
            DataSet userData;
            var query = new StringBuilder();
            query.Append("SELECT UserID FROM (SELECT UserID, Status FROM AppUser WHERE ");
            query.Append(filterDepartment + " AND UserID <> @UserID AND MarkDeleted = 'N' AND CompId = @CompanyId ");
            query.Append("AND UserID NOT IN ((SELECT UserID FROM AppUser WHERE CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME) OR ");
            query.Append("CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME)))) AS T ");
            query.Append("WHERE Status <> '" + UserStatusCode.Deactivated + "' AND Status <> '" + UserStatusCode.Unconfirmed + "' ");
            using (var db = new DatabaseHelper(ConnectionString))
            {
                db.AddParameter("@CompanyId", companyId);
                db.AddParameter("@UserID", userId);
                db.AddParameter("@DossierId", newsletterId);
                userData = db.ExecuteDataSet(query.ToString());
            }
            var userIds = new List<int>();
            if (userData != null && userData.HasData())
            {
                userIds.AddRange(userData.Tables[0].AsEnumerable().Select(x => x.Field<int>("UserID")).ToList());
            }
            return userIds;
        }

        /// <summary>
        /// Saves the department newsletter recipients.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        public void SaveDepartmentNewsletterRecipients(ICollection<string> departments, long newsletterId)
        {
            if (departments != null && departments.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var department in departments)
                    {
                        var recipient = new NewsletterRecipientDept
                        {
                            DossierID = newsletterId,
                            DepartmentName = department
                        };
                        ctx.NewsletterRecipientDepts.Add(recipient);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
