using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the library access rights manager.
    /// </summary>
    public interface ILibraryAccessRightsManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the digibieb access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveDigibiebAccessCodes(SaveCompanyAccessRightRequest requestData);


        /// <summary>
        /// Saves the access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveAccessCodes(SaveCompanyAccessRightRequest requestData);

        /// <summary>
        /// Removes the library book access.
        /// </summary>
        /// <param name="companyAccessCodes">The company access codes.</param>
        /// <param name="saveCompanyAccessRightRequest">The save company access right request.</param>
        /// <param name="subSite">The sub site.</param>
        /// <returns>
        /// Returns status of removing library book access
        /// </returns>
        string RemoveLibraryBookAccess(ICollection<CompanyAccessCode> companyAccessCodes, SaveCompanyAccessRightRequest saveCompanyAccessRightRequest, CompanySiteAccessDTO subSite);

        #endregion
    }
}