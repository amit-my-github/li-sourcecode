using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Access rights details repository class
    /// </summary>
    public class AccessRightsDetailsRepository : RepositoryBase, IAccessRightsDetailsRepository
    {
        /// <summary>
        /// Deletes the access right details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteAccessRightDetailsByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userAccessrightDetails = ctx.AccessRightsDetails.Where(x => x.UserID == userId);
                if (userAccessrightDetails.Any())
                {
                    foreach (var userAccessrightDetail in userAccessrightDetails)
                    {
                        ctx.AccessRightsDetails.Remove(userAccessrightDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var accessRightsDetails = ctx.AccessRightsDetails.Where(x => companyIds.Contains(x.CompID));
                if (accessRightsDetails.Any())
                {
                    foreach (var accessRightsDetail in accessRightsDetails)
                    {
                        ctx.AccessRightsDetails.Remove(accessRightsDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

    }
}
