using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepage
{
    /// <summary>
    /// Interface for the homepage library catalog repository.
    /// </summary>
    public interface IHomepageLibraryCatalogRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the added catalog on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns catalog count which are added to personal home page
        /// </returns>
        int GetAddedCatalogOnHomepageCount(int userId);

        /// <summary>
        /// Adds the catalog on homepage.
        /// </summary>
        /// <param name="catalogData">The catalog data.</param>
        void AddCatalogOnHomepage(HomepageLibraryCatalog catalogData);

        /// <summary>
        /// Gets the homepage catalog document ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection of documentIds.
        /// </returns>
        ICollection<string> GetHomepageCatalogDocumentIds(int userId);

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="homepageLibraryCatalog">The homepage library catalog.</param>
        void ChangePinnedCatalogStatusOfPersonalHomepage(HomepageLibraryCatalog homepageLibraryCatalog);

        /// <summary>
        /// Gets the homepage pinned catalog identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns the id of homepage pinned catalog identifier
        /// </returns>
        long GetHomepagePinnedCatalogId(int userId, string documentId);

        /// <summary>
        /// Gets the homepage catalogs.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns collection of homepage catalogs.
        /// </returns>
        ICollection<HomepageLibraryCatalogDTO> GetHomepageCatalogs(int userId);

        #endregion

    }
}
