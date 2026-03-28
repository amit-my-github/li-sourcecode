using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.ServiceProxy.AccessRights
{
    /// <summary>
    /// Interface for the access rights service proxy.
    /// </summary>
    public interface IAccessCodeRightsServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the publishers by company.
        /// </summary>
        /// <param name="id">The company identifier.</param>
        /// <returns>
        /// Returns all publishers based on company Id
        /// </returns>
        ICollection<AccessRightPublisher> GetPublishersByCompany(int id);

        /// <summary>
        /// Gets the publishers by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns all publishers based on user Id
        /// </returns>
        ICollection<AccessRightPublisher> GetPublishersByUser(int id, int companyId);

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The publisher identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code binding information of publisher based on publisher Id
        /// </returns>
        ICollection<AccessCode> GetAccessCodesByPublisher(int? id, int companyId, int? userId, string searchText);

        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publisher profile
        /// </returns>
        ICollection<AccessRightProfile> GetProfilesByPublisher(int? id);

        /// <summary>
        /// Saves the access codes for company.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Save company access right response
        /// </returns>
        SaveCompanyAccessRightResponse SaveAccessCodesForCompany(SaveCompanyAccessRightRequest requestData);

        /// <summary>
        /// Saves the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveAccessCodesForUser(SaveUserAccessRightRequest requestData);

        /// <summary>
        /// Saves the access right details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveAccessRightDetails(SaveAccessRightsDetailRequest  requestData);

        /// <summary>
        /// Saves the deviated access code.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveDeviatedAccessCode(SaveAccessCodeDeviationRequest requestData);

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        ICollection<string> UserDeviationAccessCodes(ICollection<int> accessCodeIds);

        /// <summary>
        /// Gets the company access rights data by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns those access code which assigned to particular company 
        /// </returns>
        ICollection<CompanyAccessCode> GetCompanyAccessRightsDataByCompany(int id);

        /// <summary>
        /// Gets the access right profile details.
        /// </summary>
        /// <param name="profileIds">The identifier.</param>
        /// <returns>
        /// Returns profile details
        /// </returns>
        ICollection<AccessRightProfileDetail> AccessRightProfiles(ICollection<int> profileIds);

        /// <summary>
        /// Generates the wolters kluwer access rights deviation report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns success if report generated successfully.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        string GenerateWoltersKluwerAccessRightsDeviationReport(WoltersKluwerAccessRightsDeviationRequest request);

        /// <summary>
        /// Gets the contact email address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns contact email address
        /// </returns>
        string GetContactEmailAddress(int companyId);

        #endregion
    }
}