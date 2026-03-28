using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Sso saml management service proxy class
    /// </summary>
    public class SsoSamlManagementServiceProxy : ServiceProxyBase, ISsoSamlManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SsoSamlManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Company/SsoSamlManagement";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sso saml.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml data
        /// </returns>
        public ICollection<CompanySsoSamlData> GetSsoSaml(int companyId, long ssoId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"ssoId", ssoId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<CompanySsoSamlData>>("GetSsoSaml", queryParam);
        }

        /// <summary>
        /// Saves the specified save sso saml request.
        /// </summary>
        /// <param name="saveSsoSamlRequest">The save sso saml request.</param>
        /// <returns>
        /// Returns status as success if saml data inserted in db successfully otherwise invalid.
        /// </returns>
        public string Save(SaveSsoSamlRequest saveSsoSamlRequest)
        {
            return MakeRequest<string, SaveSsoSamlRequest>("Save", ServiceRequestType.Post, saveSsoSamlRequest);
        }
        
        /// <summary>
        /// Gets the sso saml by sso identifier.
        /// </summary>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso saml details
        /// </returns>
        public ICollection<SsoSamlData> GetSsoSamlBySsoId(long ssoId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"ssoId", ssoId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<SsoSamlData>>("GetSsoSamlDefault", queryParam);
        }

        /// <summary>
        /// Validates the saml value.
        /// </summary>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="propertyName">Name of the property.</param>
        /// <returns>
        /// Returns true if saml value is valid otherwise return false.
        /// </returns>
        public bool ValidateSamlValue(string tableName, string propertyName)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"tableName", tableName },
                    {"propertyName", propertyName}
                };
            return GetRequest<bool>("ValidateSamlValue", queryParam);
        }

        #endregion

    }
}
