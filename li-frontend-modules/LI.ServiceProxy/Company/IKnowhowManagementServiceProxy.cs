using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Interface for the knowhow management service proxy.
    /// </summary>
    public interface IKnowhowManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the registration data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of registration data
        /// </returns>
        List<SyncProgramRegistrationData> GetRegistrationData(int companyId);

        /// <summary>
        /// Deletes the knowhow by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteKnowhowByCompanyId(int companyId);

        /// <summary>
        /// Saves the knowhow details.
        /// </summary>
        /// <param name="knowhowData">The knowhow data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string Save(KnowhowRequest knowhowData);

        /// <summary>
        /// Gets the knowhow details based on companyId.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow details
        /// </returns>
        KnowhowResponse GetKnowhowDetailsByCompanyId(int companyId);

        /// <summary>
        /// Sends the knowhow mail.
        /// </summary>
        /// <param name="mailDetails">The mail details.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SendKnowhowMail(KnowhowMailDetails mailDetails);

        #endregion
    }
}