using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// User role professional repository class
    /// </summary>
    public class UserProfessionalRoleRepository : RepositoryBase, IUserProfessionalRoleRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified roles.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <param name="userId">The user identifier.</param>
        public void Add(ICollection<string> roles, int userId)
        {
            if (roles != null && roles.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var role in roles)
                    {
                        var roleDetail = ctx.UserProfessionalRoles.FirstOrDefault(x => x.UserId == userId && string.Equals(x.Role, role));
                        if (roleDetail == null)
                        {
                            var userRole = new UserProfessionalRole { Role = role, UserId = userId };
                            ctx.UserProfessionalRoles.Add(userRole);
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the users roles by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM UserProfessionalRole WHERE UserId IN (select UserID from AppUser where CompID IN ({0}))";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", companyIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        /// <summary>
        /// Deletes the user roles by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserIds(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM UserProfessionalRole WHERE UserId IN ({0})";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", userIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        #endregion
    }
}
