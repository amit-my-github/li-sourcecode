using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Share alert dept repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IShareAlertDeptRepository" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dept")]
    public class ShareAlertDeptRepository : RepositoryBase, IShareAlertDeptRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void DeleteByAlertId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareAlerts = ctx.ShareAlertDepts.Where(c => c.AlertID == alertId).ToList();
                if (shareAlerts.Any())
                {
                    ctx.ShareAlertDepts.RemoveRange(shareAlerts);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the specified shared alert departments.
        /// </summary>
        /// <param name="sharedAlertDepartments">The shared alert departments.</param>
        public void Add(ICollection<ShareAlertDept> sharedAlertDepartments)
        {
            if (sharedAlertDepartments != null && sharedAlertDepartments.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.ShareAlertDepts.AddRange(sharedAlertDepartments);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the shared alert departments.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns shared alert department details
        /// </returns>
        public ICollection<ShareAlertDepartmentDTO> GetSharedAlertDepartments(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var distinctDepartments = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No).OrderBy(x => x.Department).Select(x => x.Department ?? DepartmentType.NoDepartmentv2).Distinct();
                var shareAlertDepartmentQuery = ctx.ShareAlertDepts
                    .Join(ctx.SharedAlerts, x => x.AlertID, y => y.AlertID, (x, y) => new { ShareAlertDept = x, SharedAlert = y })
                    .Join(ctx.AppUsers, x => x.SharedAlert.UserID, y => y.UserID, (x, y) => new { Shared = x, Appuser = y })
                    .Where(item => item.Shared.ShareAlertDept.AlertID == alertId && distinctDepartments.Contains(item.Shared.ShareAlertDept.DepartmentName))
                    .Select(item => new ShareAlertDepartmentDTO
                    {
                        DepartmentName = item.Shared.ShareAlertDept.DepartmentName,
                        CompanyId = item.Appuser.CompID,
                        SharingType = AlertSharingType.Departments
                    });
                var sharedAlertQuery = ctx.SharedAlerts
                    .Join(ctx.AppUsers, x => x.UserID, y => y.UserID, (x, y) => new { Shared = x, Appuser = y })
                    .Where(item => item.Appuser.MarkDeleted == DeleteStatus.No && item.Shared.AlertID == alertId && item.Shared.AddedFrom == AlertSharingAddedFromType.Individual)
                    .Select(item => new ShareAlertDepartmentDTO
                    {
                        DepartmentName = item.Appuser.FullName,
                        CompanyId = item.Appuser.CompID,
                        SharingType = AlertSharingType.Users
                    });
                var unionQuery = shareAlertDepartmentQuery.Union(sharedAlertQuery);
                return unionQuery.ToList();
            }
        }

        /// <summary>
        /// Deletes the department sharing.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteDepartmentSharing(ICollection<int> userIds)
        {
            const string sql = "DELETE FROM ShareAlertDept WHERE AlertID IN (SELECT ID FROM Alert where UserID IN ({0}))";
            using (var db = new DatabaseHelper(ConnectionString))
            {
                var param = db.AddParameters("u", userIds);
                db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sql, param));
            }
        }

        #endregion
    }
}
