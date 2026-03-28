using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the company access rights provider.
    /// </summary>
    public interface ICompanyAccessRightsProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns all publishers based on company Id
        /// </returns>
        ICollection<AccessRightPublisher> GetPublishers(int id);

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Access code binding information of publisher based on publisher Id
        /// </returns>
        ICollection<Model.BusinessModel.AccessRights.AccessCode> GetAccessCodes(int? id, int companyId, string searchText);

        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publisher profile
        /// </returns>
        ICollection<AccessRightProfile> GetProfilesByPublisher(int? id);

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns deviated access codes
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
        /// Gets the contact email address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns contact email address
        /// </returns>
        string GetContactEmailAddress(int companyId);
    }
}