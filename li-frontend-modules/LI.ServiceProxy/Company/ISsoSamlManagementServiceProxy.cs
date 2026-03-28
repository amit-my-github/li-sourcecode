using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Interface for the sso saml management service proxy.
    /// </summary>
    public interface ISsoSamlManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the sso saml.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml data
        /// </returns>
        ICollection<CompanySsoSamlData> GetSsoSaml(int companyId, long ssoId);

        /// <summary>
        /// Saves the specified save sso saml request.
        /// </summary>
        /// <param name="saveSsoSamlRequest">The save sso saml request.</param>
        /// <returns>
        /// Returns success if saml data inserted in db successfully.
        /// </returns>
        string Save(SaveSsoSamlRequest saveSsoSamlRequest);

        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details.
        /// </returns>
        ICollection<SsoSamlData> GetSsoSamlBySsoId(long ssoId);

        /// <summary>
        /// Validates the saml value.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns>
        /// Returns whether saml value is valid or not.
        /// </returns>
        bool ValidateSamlValue(string tableName, string propertyName);

        #endregion
    }
}
