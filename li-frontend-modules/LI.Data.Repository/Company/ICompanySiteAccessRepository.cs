using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface of company site access repository class.
    /// </summary>
    public interface ICompanySiteAccessRepository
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
        /// Gets the list of company site access information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of company site access information based on company identifier.
        /// </returns>
        ICollection<CompanySiteAccessDTO> GetCompanySiteAccessByCompanyId(int companyId);

        /// <summary>
        /// Gets the accessible sites for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of accessible sites
        /// </returns>
        ICollection<SiteInformationDTO> GetAccessibleSitesForUser(int userId);

        /// <summary>
        /// Gets the sub site access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sub site access
        /// </returns>
        ICollection<string> GetSubSiteAccess(int companyId);
        
        /// <summary>
        /// Gets the company site access data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns Company site access</returns>
        ICollection<CompanySiteAccess> GetCompanySiteAccessData(int companyId);

        /// <summary>
        /// Adds the specified company site accesses.
        /// </summary>
        /// <param name="companySiteAccesses">The company site accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        void Add(ICollection<CompanySiteAccess> companySiteAccesses, int companyId);

        /// <summary>
        /// Updates the specified company site accesses.
        /// </summary>
        /// <param name="companySiteAccesses">The company site accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        void Update(ICollection<CompanySiteAccess> companySiteAccesses, int companyId);

        /// <summary>
        /// Deletes the specified company site accesses.
        /// </summary>
        /// <param name="companySiteAccesses">The company site accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        void Delete(ICollection<CompanySiteAccess> companySiteAccesses, int companyId);

        /// <summary>
        /// Gets the sub site access by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set contain sub site details for specific company
        /// </returns>
        DataSet GetSubSiteAccessByCompany(int id);

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <returns>
        /// Returns company ids.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<int> GetCompanyIds();

        /// <summary>
        /// Determines whether has company site access the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        ///   <c>true</c> if has company site access the specified company identifier; otherwise, <c>false</c>.
        /// </returns>
        bool HasCompanySiteAccess(int companyId, int siteId);

        /// <summary>
        /// Determines whether company have multiple sub site access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// true instance indicate that company have multiple sub site access otherwise false 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
        bool IsMultiSubSiteAccess(int id);


        /// <summary>
        /// Gets the sub site access count.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns sub site access count
        /// </returns>
        int GetSubSiteAccessCount(int id);

        /// <summary>
        /// Gets the company site access by sub site code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns Company site access
        /// </returns>
        CompanySiteAccessDTO GetCompanySiteAccessBySubSiteCode(int companyId, string subSiteCode);

        /// <summary>
        /// Gets the company sub site access identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns company sub site ids</returns>
        ICollection<int> GetCompanySubSiteAccessId(int companyId);

        #endregion
    }
}