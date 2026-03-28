using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Homepage library catalog repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IHomepageLibraryCatalogRepository" />
    public class HomepageLibraryCatalogRepository : RepositoryBase, IHomepageLibraryCatalogRepository
    {
        #region Methods

        /// <summary>
        /// Deletes by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageLibraryCatalog WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", userIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM HomepageLibraryCatalog WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the added catalog on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns catalog count which are added to personal home page
        /// </returns>
        public int GetAddedCatalogOnHomepageCount(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageLibraryCatalogs.Count(item => item.UserId == userId && item.IsPinned);
            }
        }

        /// <summary>
        /// Adds the catalog on homepage.
        /// </summary>
        /// <param name="catalogData">The catalog data.</param>
        public void AddCatalogOnHomepage(HomepageLibraryCatalog catalogData)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var catalogDetails = ctx.HomepageLibraryCatalogs.FirstOrDefault(item => item.UserId == catalogData.UserId && item.DocumentId == catalogData.DocumentId);
                if (catalogDetails != null)
                {
                    catalogDetails.IsPinned = catalogData.IsPinned;
                    catalogDetails.ModifiedDate = catalogData.ModifiedDate;
                    catalogDetails.IsDeleted = false;
                }
                else
                {
                    ctx.HomepageLibraryCatalogs.Add(catalogData);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the homepage catalog document ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection of documentIds.
        /// </returns>
        public ICollection<string> GetHomepageCatalogDocumentIds(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageLibraryCatalogs.Where(item => item.UserId == userId && !item.IsDeleted).Select(item => item.DocumentId).ToList();
            }
        }

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="homepageLibraryCatalog">The homepage library catalog.</param>
        public void ChangePinnedCatalogStatusOfPersonalHomepage(HomepageLibraryCatalog homepageLibraryCatalog)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var catalogData = ctx.HomepageLibraryCatalogs.FirstOrDefault(item => item.UserId == homepageLibraryCatalog.UserId && item.DocumentId == homepageLibraryCatalog.DocumentId);
                if (catalogData == null) return;
                catalogData.IsPinned = !homepageLibraryCatalog.IsPinned;
                catalogData.ModifiedDate = System.DateTime.Now;
                catalogData.IsDeleted = homepageLibraryCatalog.IsDeleted;
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the homepage pinned catalog identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns the id of homepage pinned catalog identifier
        /// </returns>
        public long GetHomepagePinnedCatalogId(int userId, string documentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageLibraryCatalogs.Where(x => x.IsPinned && !x.IsDeleted  && x.UserId == userId && x.DocumentId == documentId).Select(x => x.Id).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the homepage catalogs.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection of catalogs.
        /// </returns>
        public ICollection<HomepageLibraryCatalogDTO> GetHomepageCatalogs(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.HomepageLibraryCatalogs.Where(item => item.UserId == userId && !item.IsDeleted).Select(item => new HomepageLibraryCatalogDTO { DocumentId = item.DocumentId, IsPinned = item.IsPinned, ModifiedDate = item.ModifiedDate, IsDeleted = item.IsDeleted }).ToList();
            }
        }

        #endregion

    }
}
