using LI.Model.BusinessModel.AccessRights;
namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Library Book Collection Access Manager Interface.
    /// </summary>
    public interface ILibraryBookCollectionAccessManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the library book collection access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveLibraryBookCollectionAccess(LibraryBookCollectionAccessSaveRequest requestData);

        /// <summary>
        /// Saves the collection wise books.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companyAdminId">The company admin identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="libraryCollectionAccess">The library collection access.</param>
        /// <param name="mode">The mode.</param>
        /// <param name="constructCompanyAccessSaveRequest">The construct company access save request.</param>
        void SaveCollectionWiseBooks(int companyId, int companyAdminId, int siteId, string publisher, LibraryCollectionAccess libraryCollectionAccess, string mode, SaveCompanyAccessRightRequest constructCompanyAccessSaveRequest);

        #endregion
    }
}