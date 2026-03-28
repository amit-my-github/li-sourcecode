using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Application user extra data repository class
    /// </summary>
    public class AppUserExtraDataRepository : RepositoryBase, IAppUserExtraDataRepository
    {
        #region Methods

        /// <summary>
        /// Gets the user extra data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user extra data
        /// </returns>
        public List<AppUser_ExtraData> GetUserExtraData(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUser_ExtraData.Where(u => u.UserID == userId).Select(u => u).ToList();
            }
        }

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var data = ctx.AppUser_ExtraData.Where(u => u.UserID == userId).ToList();
                if (data.Count > 0)
                {
                    ctx.AppUser_ExtraData.RemoveRange(data);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the range.
        /// </summary>
        /// <param name="data">The data.</param>
        public void AddRange(ICollection<AppUser_ExtraData> data)
        {
            if (data != null && data.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.AppUser_ExtraData.AddRange(data);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
