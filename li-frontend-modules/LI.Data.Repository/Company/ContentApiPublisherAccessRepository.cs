using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Content Api Publisher Access Repository Class.
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IContentApiPublisherAccessRepository" />
    public class ContentApiPublisherAccessRepository : RepositoryBase, IContentApiPublisherAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return granted publishers collection for specific company.
        /// </returns>
        public ICollection<string> GetPublishers(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ContentApiPublisherAccesses.Where(x => x.CompanyId == companyId).Select(x => x.Publisher).ToList();
            }
        }

        /// <summary>
        /// Deletes the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void DeletePublishers(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var contentApiPublisherAccesses = ctx.ContentApiPublisherAccesses.Where(x => x.CompanyId == companyId).Select(x => x).ToList();
                if (contentApiPublisherAccesses.Any())
                {
                    ctx.ContentApiPublisherAccesses.RemoveRange(contentApiPublisherAccesses);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the publishers.
        /// </summary>
        /// <param name="contentApiPublishers">The content API publishers.</param>
        public void SavePublishers(ICollection<ContentApiPublisherAccess> contentApiPublishers)
        {
            if (contentApiPublishers.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.ContentApiPublisherAccesses.AddRange(contentApiPublishers);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the publisher access by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        public ICollection<string> GetPublisherAccessByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ContentApiPublisherAccesses.Join(ctx.Companies, ca => ca.CompanyId, c => c.CompID, (ca, c) => new { ca, c }).Join(ctx.AppUsers, x => x.c.CompID, u => u.CompID, (x, u) => new { x, u }).Where(y => y.u.UserID == userId).Select(y => y.x.ca.Publisher).ToList();
            }
        }

        /// <summary>
        /// Cleanups the content API publisher access.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void CleanupContentApiPublisherAccess(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var contentApiPublishersAccess = ctx.ContentApiPublisherAccesses.Where(x => companyIds.Contains(x.CompanyId)).Select(x => x).ToList();
                if (contentApiPublishersAccess.HasItem())
                {
                    ctx.ContentApiPublisherAccesses.RemoveRange(contentApiPublishersAccess);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
