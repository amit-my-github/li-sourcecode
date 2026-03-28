using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    ///  Interface for the external dossier email domain whitelist management service proxy.
    /// </summary>
    public interface IExternalDossierEmailDomainWhitelistManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the external dossier email domain whitelist.
        /// </returns>
        ICollection<ExternalDossierEmailDomainWhitelist> GetExternalDossierEmailDomainWhitelist(int companyId);

        /// <summary>
        /// Saves the specified external dossier email domain whitelists.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelists">The external dossier email domain whitelists.</param>
        /// <returns> Returns response status.</returns>
        string Save(ICollection<ExternalDossierEmailDomainWhitelist> externalDossierEmailDomainWhitelists);
        
        /// <summary>
        /// Deletes the specified external dossier email domain whitelist.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelist">The external dossier email domain whitelist.</param>
        /// <returns> Returns response status.</returns>
        string Delete(ExternalDossierEmailDomainWhitelist externalDossierEmailDomainWhitelist);

        #endregion
    }
}
