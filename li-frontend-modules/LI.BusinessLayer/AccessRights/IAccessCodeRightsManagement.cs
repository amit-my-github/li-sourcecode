using LI.Model.BusinessModel.AccessRights;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the  access rights access code management.
    /// </summary>
    public interface IAccessCodeRightsManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the access codes for company.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns save company access right response
        /// </returns>
        SaveCompanyAccessRightResponse SaveAccessCodesForCompany(SaveCompanyAccessRightRequest requestData);

        /// <summary>
        /// Saves the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveAccessCodesForUser(SaveUserAccessRightRequest requestData);

        /// <summary>
        /// Saves the access right details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveAccessRightDetails(SaveAccessRightsDetailRequest requestData);

        /// <summary>
        /// Saves the deviated access code.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveDeviatedAccessCode(SaveAccessCodeDeviationRequest requestData);

        #endregion
    }
}

