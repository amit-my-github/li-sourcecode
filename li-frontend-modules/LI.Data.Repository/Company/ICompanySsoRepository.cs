using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the company sso repository.
    /// </summary>
    public interface ICompanySsoRepository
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
        /// Gets the session JWT request variables.
        /// </summary>
        /// <returns>Returns values of session request variable</returns>
        ICollection<string> GetSessionJwtRequestVariables();

        /// <summary>
        /// Deletes the CompanySso.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        void Delete(long ssoId);

        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sso details
        /// </returns>
        DataSet GetSso(int companyId);


        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns sso details
        /// </returns>
        DataSet GetSessionRequestVariableByCompanyId(int companyId);


        /// <summary>
        /// Adds the specified publisher sso.
        /// </summary>
        /// <param name="publisherSso">The publisher sso.</param>
        /// <param name="companyId">The company identifier.</param>
        void Add(ICollection<CompanySSO> publisherSso, int companyId);

        /// <summary>
        /// Deletes the CompanySso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void DeleteByCompanyId(int companyId);

        /// <summary>
        /// Gets the session request variable.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns session request variable.
        /// </returns> 
        string GetSessionRequestVariable(int companyId, long ssoId);
        /// <summary>
        /// Gets or sets the GetJwtSso.
        /// </summary>
        /// <value>
        /// The GetJwtSso.
        /// </value>
        DataSet GetJwtSso(int companyId, long ssoId);

        /// <summary>
        /// Gets the sso detail.
        /// </summary>
        /// <param name="ssoIds">The sso ids.</param>
        /// <returns>Returns values of session request variable</returns>
        ICollection<long> GetJwtSsoDetail(ICollection<long> ssoIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Gets the sso details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId"></param>
        /// <returns>Return sso details</returns>
        CompanySSO GetSsoDetails(int companyId, long ssoId);

        #endregion
    }
}
