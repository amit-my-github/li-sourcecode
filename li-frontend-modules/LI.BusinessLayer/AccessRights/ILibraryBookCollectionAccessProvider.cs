using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Library Book Collection Access Provider Interface.
    /// </summary>
    public interface ILibraryBookCollectionAccessProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns library book collection access details for specified company.
        /// </returns>
        ICollection<LibraryBookCollectionAccessDetail> GetLibraryBookCollectionAccess(int companyId, string publisher);

        #endregion
    }
}