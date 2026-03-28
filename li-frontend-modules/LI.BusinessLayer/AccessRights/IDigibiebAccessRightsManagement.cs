using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the digibieb access rights management.
    /// </summary>
    public interface IDigibiebAccessRightsManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Expires the access code by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void ExpireAccessCodeByCompany(int companyId);

        /// <summary>
        /// Removes the digibieb access codes.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns access code change
        /// </returns>
        string RemoveDigibiebAccessCodes(ICollection<CompanyAccessCode> accessCodes);
        
        /// <summary>
        /// Imports the access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return status with Non-license and non-Isbn data
        /// </returns>
        ImportDigibiebAccessResponse ImportAccess(ImportDigibiebAccessRequest request);

        #endregion
    }
}