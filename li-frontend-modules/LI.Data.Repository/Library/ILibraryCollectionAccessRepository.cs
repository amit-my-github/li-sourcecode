using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Library
{
    /// <summary>
    /// Library Collection Access Repository Interface 
    /// </summary>
    public interface ILibraryCollectionAccessRepository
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
        /// Saves the specified book.
        /// </summary>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        void Save(ICollection<LibraryCollectionAccess> libraryCollectionAccess);

        /// <summary>
        /// Saves the specified library collection access.
        /// </summary>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        void Save(LibraryCollectionAccess libraryCollectionAccess);

        /// <summary>
        /// Remove all library book collection access for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="publicationTitleIds">The publication title ids.</param>
        void Remove(int companyId, int siteId, ICollection<int> publicationTitleIds);

        /// <summary>
        /// Updates the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="publicationTitleId">The publication title identifier.</param>
        /// <param name="license">The license.</param>
        void Update(int companyId, int siteId, int publicationTitleId, int license);

        /// <summary>
        /// Updates the sub site license.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publicationTitleId">The publication title identifier.</param>
        void UpdateSubSiteLicense(int companyId, int publicationTitleId);

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection access details for specified company.
        /// </returns>
        ICollection<LibraryCollectionAccessDTO> GetLibraryBookCollectionAccess(int companyId, string publisher);

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection access
        /// </returns>
        ICollection<LibraryCollectionAccessDTO> GetLibraryBookCollectionAccess(int companyId, int subSiteId, string publisher);

        /// <summary>
        /// Gets the library book collection publication title ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library collection associated publication title identifiers
        /// </returns>
        ICollection<int> GetLibraryBookCollectionPublicationTitleIds(int companyId, int subSiteId, string publisher);

        /// <summary>
        /// Cleans the collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteAccess">The sub site access.</param>
        void CleanCollectionAccess(int companyId, ICollection<int> subSiteAccess);


        /// <summary>
        /// Gets the active library collection.
        /// </summary>
        /// <returns>
        /// Return library collections which associated publication title is active
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<LibraryCollectionAccessDTO> GetActiveLibraryCollection();


        /// <summary>
        /// Determines whether is access to collection  or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="collectionAccessCode">The collection access codes.</param>
        /// <returns>
        ///   <c>true</c> if access to collection otherwise, <c>false</c>.
        /// </returns>
        ICollection<string> AccessToCollection(int companyId, ICollection<string> collectionAccessCode);

        #endregion

    }
}