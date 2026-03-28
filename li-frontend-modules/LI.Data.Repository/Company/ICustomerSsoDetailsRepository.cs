using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer SSO detail repository interface.
    /// </summary>
    public interface ICustomerSsoDetailsRepository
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
        /// Gets the customer sso details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param> 
        /// <returns>
        /// Return user SSO details data.
        /// </returns>
        CustomerSSODetailDTO GetCustomerSsoDetails(int companyId);

        /// <summary>
        /// Edits the specified request data.
        /// </summary>
        /// <param name="customerSso">The request data.</param>
        void Edit(CustomerSSODetail customerSso);

        /// <summary>
        /// Adds the specified request data.
        /// </summary>
        /// <param name="customerSso">The request data.</param>
        void Add(CustomerSSODetail customerSso);

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <returns>
        /// Returns maximum ipaddress Id 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int GetMaximumId();

        /// <summary>
        /// Gets the sso identifier by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Int32
        /// </returns>
        int GetSsoIdByCompanyId(int companyId);

        /// <summary>
        /// Deletes the publisher SSOURLPrefix data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeletePublisherSsoUrlPrefixByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the SSOSAML data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteSsoDataPrefixByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the publisher SSOURLPrefix data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanySsoDataByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes by company sso details identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void Delete(ICollection<int> companyIds);

        /// <summary>
        /// Gets the alternative user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alternative userId
        /// </returns>
        DataSet GetAlternativeUserId(int userId);

        /// <summary>
        /// Gets the sso data by email suffix.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetSsoDataByEmailSuffix(ICollection<string> emailSuffix, string companyCode);

        /// <summary>
        /// Gets the sso data by code.
        /// </summary>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetSsoDataByCode(string companyCode);

        /// <summary>
        /// Gets the sso data by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetSsoDataByIpAddresses(ICollection<string> ipAddresses, string companyCode);

        /// <summary>
        /// Gets the subnet mask.
        /// </summary>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns subnet masks
        /// </returns>
        DataSet GetSubnetMask(string companyCode);

        /// <summary>
        /// Determines whether URL code exists or not.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  Returns true if URL code exists otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        bool IsUrlCodeExists(string urlCode, int companyId);

        /// <summary>
        /// Gets the sso data by URL code.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        DataSet GetSsoDataByUrlCode(string urlCode);

        #endregion

    }
}
