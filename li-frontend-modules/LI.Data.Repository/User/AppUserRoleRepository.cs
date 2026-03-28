using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Application user role repository class
    /// </summary>
    public class AppUserRoleRepository : RepositoryBase, IAppUserRoleRepository
    {
        #region Methods

        /// <summary>
        /// Gets the user roles by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns roles
        /// </returns>
        public ICollection<string> GetUserRolesByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUserRoles.Where(a => a.UserID == userId).Select(a => a.Authority).ToList();
            }
        }

        /// <summary>
        /// Adds the user role.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authority">The authority.</param>
        public void AddUserRole(int userId, string authority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userRole = new AppUserRole
                {
                    UserID = userId,
                    Authority = authority
                };
                ctx.AppUserRoles.Add(userRole);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the user role.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="authority">The authority.</param>
        public void DeleteUserRole(int userId, string authority)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userRole = ctx.AppUserRoles.FirstOrDefault(x => x.UserID == userId && x.Authority == authority);
                if (userRole != null)
                {
                    ctx.AppUserRoles.Remove(userRole);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes all user roles by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteAllUserRolesByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userRoles = ctx.AppUserRoles.Where(x => x.UserID == userId).ToList();
                if(userRoles.Count > 0)
                {
                    ctx.AppUserRoles.RemoveRange(userRoles);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Counts the admin roles from user list.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns number of legal intelligence administrators.
        /// </returns>
        public int CountAdminRolesFromUserList(List<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUserRoles.Count(x => userIds.Contains(x.UserID) && x.Authority == UserRole.LegalIntelligenceAdministrator);
            }
        }

        /// <summary>
        /// Deletes the App UserRole.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteAppUserRoleByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM AppUserRole where userID in (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the App UserRole.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteAppUserRoleByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM AppUserRole where userID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the user role by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="authorities">The authorities.</param>
        public void DeleteUserRoleByCompanyId(int companyId, ICollection<string> authorities)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userRoleDetails = ctx.AppUserRoles
                    .Join(ctx.AppUsers, aur => aur.UserID, au => au.UserID, (aur, au) => new { AppUserRole = aur, AppUser = au })
                    .Join(ctx.Companies, aus => aus.AppUser.CompID, c => c.CompID, (aus, c) => new { CombinedAppUser = aus, Company = c })
                    .Where(item => item.Company.CompID == companyId && authorities.Contains(item.CombinedAppUser.AppUserRole.Authority))
                    .Select(item => item.CombinedAppUser.AppUserRole).ToList();
                foreach (var userRoleDetail in userRoleDetails)
                {
                    ctx.AppUserRoles.Remove(userRoleDetail);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the LI admin identifier.
        /// </summary>
        /// <returns>
        /// Returns LI admin user id.
        /// </returns>
        public int GetLiAdminUserId()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var user = ctx.AppUserRoles.FirstOrDefault(x => x.Authority == UserRole.LegalIntelligenceAdministrator);
                return user?.UserID ?? 0;
            }
        }

        #endregion
    }
}
