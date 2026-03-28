using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library book repository class
    /// </summary>
    public class LibraryCollectionAccessRepository : RepositoryBase, ILibraryCollectionAccessRepository
    {
        #region Methods

        /// <summary>
        /// Saves the specified book.
        /// </summary>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        public void Save(ICollection<LibraryCollectionAccess> libraryCollectionAccess)
        {
            if (libraryCollectionAccess != null && libraryCollectionAccess.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCollectionAccesses.AddRange(libraryCollectionAccess);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the specified library collection access.
        /// </summary>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        public void Save(LibraryCollectionAccess libraryCollectionAccess)
        {
            if (libraryCollectionAccess != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.LibraryCollectionAccesses.Add(libraryCollectionAccess);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Remove all library book collection access for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="publicationTitleIds">The publication title ids.</param>
        public void Remove(int companyId, int siteId, ICollection<int> publicationTitleIds)
        {
            if (publicationTitleIds == null || publicationTitleIds.Count == 0) return;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var libraryCollectionAccesses = ctx.LibraryCollectionAccesses.Where(x => x.CompanyId == companyId && publicationTitleIds.Contains(x.PublicationTitleId) && x.SiteId == siteId).ToList();
                if (libraryCollectionAccesses.Count > 0)
                {
                    ctx.LibraryCollectionAccesses.RemoveRange(libraryCollectionAccesses);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="publicationTitleId">The publication title identifier.</param>
        /// <param name="license">The license.</param>
        public void Update(int companyId, int siteId, int publicationTitleId, int license)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var libraryCollectionAccesses = ctx.LibraryCollectionAccesses.FirstOrDefault(x => x.CompanyId == companyId && x.PublicationTitleId == publicationTitleId && x.SiteId == siteId);
                if (libraryCollectionAccesses == null) return;
                libraryCollectionAccesses.License = libraryCollectionAccesses.License + license;
                libraryCollectionAccesses.DateModified = DateTime.Now;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the sub site license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publicationTitleId">The publication title identifier.</param>
        public void UpdateSubSiteLicense(int companyId, int publicationTitleId)
        {
            var sqlQueryPart = new StringBuilder();
            sqlQueryPart.Append("UPDATE LibraryCollectionAccess SET License = (SELECT MAX(License) FROM LibraryCollectionAccess WHERE CompanyId = @CompanyId AND PublicationTitleId = @PublicationTitleId) WHERE CompanyId = @CompanyId AND PublicationTitleId = @PublicationTitleId;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@PublicationTitleId", publicationTitleId);
                objDb.ExecuteNonQuery(sqlQueryPart.ToString());
            }
        }

        /// <summary>
        /// Gets the library book collection access list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library collection access list
        /// </returns>
        public ICollection<LibraryCollectionAccessDTO> GetLibraryBookCollectionAccess(int companyId, string publisher)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (
                            from lc in ctx.LibraryCollectionAccesses
                            join pt in ctx.PublicationTitles on lc.PublicationTitleId equals pt.ID
                            join p in ctx.Publishers on pt.PublisherID equals p.ID
                            where lc.CompanyId == companyId && p.Name.Equals(publisher)
                            select new LibraryCollectionAccessDTO { PublicationTitleId = pt.ID, SiteId = lc.SiteId, License = lc.License }
                        ).ToList();
            }
        }

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection access
        /// </returns>
        public ICollection<LibraryCollectionAccessDTO> GetLibraryBookCollectionAccess(int companyId, int subSiteId, string publisher)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (
                            from lca in ctx.LibraryCollectionAccesses
                            join pt in ctx.PublicationTitles on lca.PublicationTitleId equals pt.ID
                            join p in ctx.Publishers on pt.PublisherID equals p.ID
                            where lca.CompanyId == companyId && p.Name.Equals(publisher) && lca.SiteId == subSiteId
                            select new LibraryCollectionAccessDTO { PublicationTitleId = pt.ID, SiteId = lca.SiteId, License = lca.License }
                        ).ToList();
            }
        }

        /// <summary>
        /// Gets the library book collection publication title ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library collection associated publication title identifiers
        /// </returns>
        public ICollection<int> GetLibraryBookCollectionPublicationTitleIds(int companyId, int subSiteId, string publisher)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (
                            from lca in ctx.LibraryCollectionAccesses
                            join pt in ctx.PublicationTitles on lca.PublicationTitleId equals pt.ID
                            join p in ctx.Publishers on pt.PublisherID equals p.ID
                            where lca.CompanyId == companyId && p.Name.Equals(publisher) && lca.SiteId == subSiteId
                            select pt.ID
                        ).ToList();
            }
        }

        /// <summary>
        /// Cleans the collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteAccess">The sub site access.</param>
        public void CleanCollectionAccess(int companyId, ICollection<int> subSiteAccess)
        {
            if (subSiteAccess == null || subSiteAccess.Count == 0) return;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var libraryCollectionAccesses = ctx.LibraryCollectionAccesses.Where(x => x.CompanyId == companyId && !subSiteAccess.Contains(x.SiteId)).ToList();
                if (libraryCollectionAccesses.Count > 0)
                {
                    ctx.LibraryCollectionAccesses.RemoveRange(libraryCollectionAccesses);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets all library book collection access.
        /// </summary>
        /// <returns>
        /// /// Returns all library book collection access details
        /// </returns>
        public ICollection<LibraryCollectionAccessDTO> GetActiveLibraryCollection()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (
                            from lca in ctx.LibraryCollectionAccesses
                            join pt in ctx.PublicationTitles on lca.PublicationTitleId equals pt.ID
                            join p in ctx.Publishers on pt.PublisherID equals p.ID
                            where pt.Status.Equals(ActiveStatus.Yes)
                            orderby lca.CompanyId
                            select new LibraryCollectionAccessDTO
                            {
                                PublicationTitleId = pt.ID,
                                SiteId = lca.SiteId,
                                License = lca.License,
                                CompanyId = lca.CompanyId,
                                Publisher = p.Name
                            }
                        ).ToList();
            }
        }

        /// <summary>
        /// Determines whether is access to collection  or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="collectionAccessCode">The collection access codes.</param>
        /// <returns>
        ///   <c>true</c> if access to collection otherwise, <c>false</c>.
        /// </returns>
        public ICollection<string> AccessToCollection(int companyId, ICollection<string> collectionAccessCode)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.PublicationTitles
                   .Join(ctx.AccessCodes, x => x.AccessCodeID, y => y.AccessCodeID, (x, y) => new { PublicationTitles = x, AccessCodes = y })
                   .Join(ctx.LibraryCollectionAccesses, x => x.PublicationTitles.ID, y => y.PublicationTitleId, (x, y) => new { Shared = x, LibraryCollectionAccesses = y })
                   .Where(item => item.LibraryCollectionAccesses.CompanyId == companyId && collectionAccessCode.Contains(item.Shared.AccessCodes.AccessCode1))
                   .Select(x => x.Shared.AccessCodes.AccessCode1).Distinct().ToList();
            }
        }

        #endregion
    }
}
