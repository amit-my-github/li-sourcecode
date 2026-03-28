using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;


namespace LI.ServiceProxy.Library
{
    /// <summary>
    /// Library Book Collection Service Proxy Interface.
    /// </summary>
    public interface ILibraryBookCollectionServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection access details for specified company
        /// </returns>
        ICollection<LibraryBookCollectionAccessDetail> GetLibraryBookCollectionAccess(int companyId, string publisher);

        /// <summary>
        /// Saves the library book collection access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveLibraryBookCollectionAccess(LibraryBookCollectionAccessSaveRequest request);

        #endregion
    }
}
