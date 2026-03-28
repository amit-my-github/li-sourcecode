using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the external dossier company white list provider.
    /// </summary>
    public interface IExternalDossierEmailDomainWhitelistProvider : IBusinessBase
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

        #endregion
    }
}
