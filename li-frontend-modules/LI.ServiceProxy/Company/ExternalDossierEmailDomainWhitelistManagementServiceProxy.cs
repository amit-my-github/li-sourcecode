using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Globalization;
namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// External dossier emaildomain whitelist service management proxy class.
    /// </summary>
    public class ExternalDossierEmailDomainWhitelistManagementServiceProxy : ServiceProxyBase, IExternalDossierEmailDomainWhitelistManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalDossierEmailDomainWhitelistManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ExternalDossierEmailDomainWhitelistManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Company/ExternalDossierEmailDomainWhitelistManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the external dossier email domain whitelist.
        /// </returns>
        public ICollection<ExternalDossierEmailDomainWhitelist> GetExternalDossierEmailDomainWhitelist(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                    };
            return GetRequest<ICollection<ExternalDossierEmailDomainWhitelist>>("GetExternalDossierEmailDomainWhitelist", queryParam);
        }

        /// <summary>
        /// Saves the specified external dossier email domain whitelists.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelists">The external dossier email domain whitelists.</param>
        /// <returns> Returns response status.</returns>
        public string Save(ICollection<ExternalDossierEmailDomainWhitelist> externalDossierEmailDomainWhitelists)
        {
            return MakeRequest<string, ICollection<ExternalDossierEmailDomainWhitelist>>("Save", ServiceRequestType.Post, externalDossierEmailDomainWhitelists);
        }

        /// <summary>
        /// Deletes the specified external dossier email domain whitelist.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelist">The external dossier email domain whitelist.</param>
        /// <returns> Returns response status.</returns>
        public string Delete(ExternalDossierEmailDomainWhitelist externalDossierEmailDomainWhitelist)
        {
            return MakeRequest<string, ExternalDossierEmailDomainWhitelist>("Delete", ServiceRequestType.Post, externalDossierEmailDomainWhitelist);
        }

        #endregion
    }
}
