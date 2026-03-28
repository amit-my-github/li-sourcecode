using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Content Api White listed Ip Address Repository Class.
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IContentApiWhitelistedIpAddressRepository" />
    public class ContentApiWhitelistedIpAddressRepository : RepositoryBase, IContentApiWhitelistedIpAddressRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        public ICollection<string> GetIpAddress(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ContentApiWhitelistedIpAddresses.Where(x => x.CompanyId == companyId).Select(x => x.IpAddress).ToList();
            }
        }

        /// <summary>
        /// Determines, duplicate ip address in database.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <returns>
        /// Returns true if ip address exist for other company.
        /// </returns>
        public bool DuplicateApiIpAccessCheck(int companyId, string ipAddress)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ContentApiWhitelistedIpAddresses.Count(x => x.CompanyId == companyId && x.IpAddress == ipAddress) > 0;
            }
        }

        /// <summary>
        /// Deletes the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void DeleteIpAddress(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var contentApiIpAccess = ctx.ContentApiWhitelistedIpAddresses.Where(x => x.CompanyId == companyId).Select(x => x).ToList();
                if (contentApiIpAccess.Any())
                {
                    ctx.ContentApiWhitelistedIpAddresses.RemoveRange(contentApiIpAccess);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the ip address.
        /// </summary>
        /// <param name="contentApiIpAccess">The content API ip access.</param>
        public void SaveIpAddress(ICollection<ContentApiWhitelistedIpAddress> contentApiIpAccess)
        {
            if (contentApiIpAccess.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.ContentApiWhitelistedIpAddresses.AddRange(contentApiIpAccess);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether the specified ip address for user identifier is whitelisted.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <returns>
        ///   <c>true</c> if the specified ip address for user identifier is whitelisted; otherwise, <c>false</c>.
        /// </returns>
        public bool IsWhitelisted(int userId, string ipAddress)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ContentApiWhitelistedIpAddresses.Join(ctx.Companies, ca => ca.CompanyId, c => c.CompID, (ca, c) => new { ca, c }).Join(ctx.AppUsers, x => x.c.CompID, u => u.CompID, (x, u) => new { x, u }).Count(y => y.u.UserID == userId && y.x.ca.IpAddress == ipAddress) > 0;
            }
        }

        /// <summary>
        /// Cleanups the content API ip access.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void CleanupContentApiIpAccess(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var contentApiIpAccess = ctx.ContentApiWhitelistedIpAddresses.Where(x => companyIds.Contains(x.CompanyId)).Select(x => x).ToList();
                if (contentApiIpAccess.HasItem())
                {
                    ctx.ContentApiWhitelistedIpAddresses.RemoveRange(contentApiIpAccess);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion

    }
}
