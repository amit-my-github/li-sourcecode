using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the company access repository.
    /// </summary>
    public interface ICompanyAccessRepository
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
        /// Gets the excluded access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns excluded access codes
        /// </returns>
        DataSet GetExcludedAccessCodes(int companyId, int? subSiteId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Add access code the specified company accesses.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        void AddAccessCode(ICollection<CompanyAccess> companyAccesses);

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        void DeleteAccessCode(CompanyAccess companyAccess);

        /// <summary>
        /// Deletes the specified company accesses.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        void DeleteAccessCode(ICollection<CompanyAccess> companyAccess);

        /// <summary>
        /// Updates the access code status.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        void UpdateAccessCode(CompanyAccess companyAccess);

        /// <summary>
        /// Updates the access code access.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        void UpdateAccessCode(ICollection<CompanyAccess> companyAccess);

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        /// <returns>
        /// Returns result set for non excluded access code 
        /// </returns>
        DataSet GetAccessCodes(int companyId, int subSiteId, ICollection<int> accessCodesIds);

        /// <summary>
        /// Gets the access right publication by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publication information for specific company
        /// </returns>
        DataSet GetCompanyAccessRightsDataByCompany(int id);

        /// <summary>
        /// Gets the mapped access codes count.
        /// </summary>
        /// <param name="id">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set that contain access code count which is mapped with publishers
        /// </returns>
        DataSet GetMappedAccessCodesCountByUser(int id, int companyId);

        /// <summary>
        /// Gets the mapped access codes count by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set that contain access code count which is mapped with publishers
        /// </returns>
        DataSet GetMappedAccessCodesCountByCompany(int id);

        /// <summary>
        /// Gets the access codes by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set contain access code details
        /// </returns>
        DataSet GetAccessCodesByCompany(int id);

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set contain access code details
        /// </returns>
        DataSet GetAccessCodesByUser(int id, int companyId);

        /// <summary>
        /// Gets the access codes deviation by site.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set contain user deviation values 
        /// </returns>
        DataSet GetAccessCodesDeviationBySubSite(int id, int companyId);

        /// <summary>
        /// Gets the access code details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access code details.
        /// </returns>
        ICollection<AccessCodesDTO> GetAccessCodeDetails(int companyId);

        /// <summary>
        /// Gets the company access data.
        /// </summary>
        /// <returns>
        /// Returns company access data.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyAccess> GetCompanyAccessData();

        /// <summary>
        /// Gets the company access details.
        /// </summary>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company access details.
        /// </returns>
        CompanyAccess GetCompanyAccessDetails(int accessCodeId, int companyId);

        /// <summary>
        /// Adds the specified company accesses.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        void Add(ICollection<CompanyAccess> companyAccesses);

        /// <summary>
        /// Deletes the specified company accesses.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        void Delete(ICollection<CompanyAccess> companyAccesses);

        /// <summary>
        /// Gets the access codes details for publisher contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        /// <returns>
        /// Returns access code details for publication contract
        /// </returns>
        DataSet GetAccessCodesDetailsForPublisherContract(int companyId, int subSiteId, ICollection<int> accessCodesIds);

        /// <summary>
        /// Updates the company access code.
        /// </summary>
        /// <param name="companyAccess">The company access.</param>
        void UpdateCompanyAccessCode(ICollection<CompanyAccess> companyAccess);

        /// <summary>
        /// Gets the recent active access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return access codes
        /// </returns>
        DataSet GetRecentActiveAccessCodes(int? companyId);

        /// <summary>
        /// Gets the digibieb access codes by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set contain digibieb access code details
        /// </returns>
        DataSet GetDigibiebAccessCodesByCompany(int id);

        /// <summary>
        /// Gets the digibieb access codes by sub site.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns assigned digibieb access codes based on subsiteId and companyId
        /// </returns>
        ICollection<AccessCodesDTO> GetAssignedDigibiebAccessCodesBySubSite(int id, int companyId);


        /// <summary>
        /// Gets all assigned digibieb access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns assigned digibieb access codes based on companyId 
        /// </returns>
        ICollection<Entity.AccessCode> GetAssignedDigibiebAccessCodesByCompany(int companyId);

        /// <summary>
        /// Removes the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        void RemoveAccessCodes(int companyId, int accessCodeId);

        /// <summary>
        /// removes the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        void RemoveAccessCodes(int companyId, int subSiteId, ICollection<int> accessCodeIds);

        /// <summary>
        /// Excludes the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        void ExcludeAccessCodes(int companyId, int accessCodeId);

        /// <summary>
        /// Gets all assigned library book access codes.
        /// </summary>
        /// <returns>
        /// Returns all assigned library access codes 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<AccessCodesDTO> GetAllAssignedLibraryBookAccessCodes();

        /// <summary>
        /// Gets the library book sub site access.
        /// </summary>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns of sub-sites access
        /// </returns>
        ICollection<int> GetLibraryBookSubSiteAccess(int accessCodeId, int companyId);

        /// <summary>
        /// Gets the library book accesses of company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns library book accesses
        /// </returns>
        ICollection<AccessCodesDTO> GetLibraryBookAccesses(int companyId);

        /// <summary>
        /// Gets the library book allotted companies.
        /// </summary>
        /// <returns>
        /// Returns all allotted companies Id.
        /// </returns>
        ICollection<int> GetLibraryBookAllottedCompanyIds();

        /// <summary>
        /// Gets the assigned library book access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return assigned library book access codes
        /// </returns>
        ICollection<string> GetAssignedLibraryBookAccessCodesByCompany(int companyId, int siteId);

        /// <summary>
        /// Gets the recently added access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="lastCheckDate">The last check date.</param>
        /// <returns>Returns recently added access codes</returns>
        ICollection<string> GetRecentlyAddedAccessCodesByCompany(int companyId, int subSiteId, DateTime lastCheckDate);

        /// <summary>
        /// Gets the company accesses.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns company accesses based on publisher and company.</returns>
        ICollection<CompanyAccessDTO> GetCompanyAccesses(ICollection<int> publisherIds, int companyId);

        /// <summary>
        /// Gets the company access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Return company access</returns>
        CompanyAccess GetCompanyAccess(int companyId, int accessCodeId, int siteId);

        /// <summary>
        /// Gets the access codes by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company access code
        /// </returns>
        ICollection<AccessCodesDTO> GetLibraryBookAccessCodesByCompany(int companyId);

        /// <summary>
        /// Gets the assign library book company ids.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <returns>
        ///  Returns all allotted companies Id.
        /// </returns>
        ICollection<CompanyAccessDTO> GetAssignLibraryBookCompanyIds(string accessCode);

        #endregion
    }
}
