using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// User field repository class
    /// </summary>
    public class UserFieldRepository : RepositoryBase, IUserFieldRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified fields.
        /// </summary>
        /// <param name="fields">The fields.</param>
        public void Add(ICollection<UserField> fields)
        {
            if (fields != null && fields.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var field in fields)
                    {
                        var fieldDetail = ctx.UserFields.FirstOrDefault(x => x.UserId == field.UserId && x.Field == field.Field);
                        if (fieldDetail == null)
                        {
                            ctx.UserFields.Add(field);
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the user fields by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM UserField WHERE UserId IN (select UserID from AppUser where CompID IN ({0}))";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", companyIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        /// <summary>
        /// Deletes the user fields by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserIds(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM UserField WHERE UserId IN ({0})";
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
