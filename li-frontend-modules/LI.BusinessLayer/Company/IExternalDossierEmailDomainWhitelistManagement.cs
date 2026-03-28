using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the external dossier company white list management.
    /// </summary>
    public interface IExternalDossierEmailDomainWhitelistManagement : IBusinessBase
    {
        #region Methods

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
