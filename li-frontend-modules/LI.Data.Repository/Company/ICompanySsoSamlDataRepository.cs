using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the company sso saml data repository.
    /// </summary>
    public interface ICompanySsoSamlDataRepository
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
        /// Deletes company sso saml details by given ssoid.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        void Delete(long ssoId);

        /// <summary>
        /// Deletes the company sso saml details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoIdsToDelete">sso ids to delete.</param>
        void Delete(int companyId, ICollection<long> ssoIdsToDelete);

        /// <summary>
        /// Deletes the specified ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void Delete(ICollection<int> ids);

        /// <summary>
        /// Gets the affected companies.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        ///  Returns Affected companies.
        /// </returns>
        ICollection<string> GetAffectedCompaniesList(long ssoId);

        /// <summary>
        /// Deletes company sso saml by given company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the saml details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns Saml details
        /// </returns>
        ICollection<CompanySSOSAMLData> GetSamlDetails(int companyId, long ssoId);

        /// <summary>
        /// Adds the specified sso saml data list.
        /// </summary>
        /// <param name="ssoSamlData">The sso saml data list.</param>
        void Add(CompanySSOSAMLData ssoSamlData);

        /// <summary>
        /// Updates the specified sso saml data list.
        /// </summary>
        /// <param name="ssoSamlData">The sso saml data list.</param>
        /// <returns>
        /// update the sso saml data
        /// </returns>
        void Update(CompanySSOSAMLData ssoSamlData);

        /// <summary>
        ///  Determines whether sso saml exists or not.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns true if sso saml is exists otherwise false
        /// </returns>
        bool IsSsoSamlExists(int id);

        /// <summary>
        /// Gets the saml data.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company sso saml data
        /// </returns>
        DataSet GetSamlData(long ssoId, int userId);

        #endregion
    }
}
