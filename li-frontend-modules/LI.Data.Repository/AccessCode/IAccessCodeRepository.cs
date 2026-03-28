using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.AccessCode
{
    /// <summary>
    /// Interface for access code repository.
    /// </summary>
    public interface IAccessCodeRepository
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
        /// Gets the access codes.
        /// </summary>
        /// <returns>Returns list of access codes.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<AccessCodesDTO> GetAccessCodes();

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns access codes.
        /// </returns>
        ICollection<AccessCodesDTO> GetAccessCodes(ICollection<string> accessCodes);

        /// <summary>
        /// Gets the company access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        ICollection<string> GetCompanyAccessCodes(int companyId);

        /// <summary>
        /// Gets the free access code with sub site.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns free access code with sub site
        /// </returns>
        DataSet GetFreeAccessCodeWithSubSite(int companyId);

        /// <summary>
        /// Gets all access code.
        /// </summary>
        /// <returns>
        /// Returns all access code.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetAllAccessCode();

        /// <summary>
        /// Gets the free access codes.
        /// </summary>
        /// <returns>
        /// Returns free access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetFreeAccessCodes();

        /// <summary>
        /// Gets the company access code data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company access code data
        /// </returns>
        ICollection<AccessCodesDTO> GetCompanyAccessCodeData(int companyId);

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code information based on publisher id
        /// </returns>
        DataSet GetAccessCodesByPublisher(int? id, int companyId, string searchText);

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="accessCodes">The access code ids.</param>
        /// <returns>
        /// Returns access code information based on publisher id
        /// </returns>
        DataSet GetAccessCodesByPublisher(int? id, int companyId, string searchText, ICollection<int> accessCodes);

        /// <summary>
        /// Gets the access codes count.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns result set that contain access code count
        /// </returns>
        DataSet GetAccessCodesCount(int companyId);

        /// <summary>
        /// Gets all access code.
        /// </summary>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns result set contain access code 
        /// </returns>
        DataSet GetAccessCode(ICollection<int> accessCodeIds);

        /// <summary>
        /// Gets the access code.
        /// </summary>
        /// <param name="accessCode">The access code.</param>
        /// <returns></returns>
        /// Returns accessCode based on isbn number.
        string GetAccessCode(string accessCode);

        /// <summary>
        /// Gets the access code ids.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns result set contain access code
        /// </returns>
        DataSet GetAccessCodeIds(ICollection<string> accessCodes);

        /// <summary>
        /// Gets the access code details.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns access code details
        /// </returns>
        DataSet GetAccessCodeDetails(string filterOption, string filterText);

        /// <summary>
        /// Gets the access code sub site mapping data.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns access code sub-site mapping data.
        /// </returns>
        DataSet GetAccessCodeSubSiteMappingData(string filterOption, string filterText);

        /// <summary>
        /// Gets the access code for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns access code list.
        /// </returns>
        ICollection<string> GetAccessCodeForAutoComplete(string prefix);

        /// <summary>
        /// Gets all digibieb access code.
        /// </summary>
        /// <returns>
        /// Returns all digibieb access codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<AccessCodesDTO> GetDigibiebAccessCodes();

        /// <summary>
        /// Gets the digibieb access codes.
        /// </summary>
        /// <param name="libraryBookAccessCodes">The library book access codes.</param>
        /// <returns>
        /// Returns library book access codes
        /// </returns>
        ICollection<Entity.AccessCode> GetDigibiebAccessCodes(IList<string> libraryBookAccessCodes);

        /// <summary>
        /// Gets the access codes by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the access codes.
        /// </returns>
        DataSet GetAccessCodesByCompanyId(int companyId);

        /// <summary>
        /// Gets all library access codes.
        /// </summary>
        /// <returns>
        /// Returns all library access codes.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetAllLibraryAccessCodes();

        /// <summary>
        /// Gets the access codes details.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>Return access codes associated publication information</returns>
        DataSet GetAccessCodesDetails(ICollection<string> accessCodes);

        /// <summary>
        /// Gets the access codes details.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetAccessCodesDetails(ICollection<int> accessCodes);

        #endregion
    }
}
