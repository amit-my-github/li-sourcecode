using AutoMapper;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Class for the external dossier email domain white list provider.
    /// </summary>
    public class ExternalDossierEmailDomainWhitelistProvider : BusinessBase, IExternalDossierEmailDomainWhitelistProvider
    {
        #region Member variables

        /// <summary>
        /// The external dossier email domain white list repository
        /// </summary>
        private readonly IExternalDossierEmailDomainWhitelistRepository _externalDossierEmailDomainWhitelistRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalDossierEmailDomainWhitelistProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="externalDossierEmailDomainWhitelistRepository">The external dossier email domain whitelist repository.</param>
        public ExternalDossierEmailDomainWhitelistProvider(string subSiteCode, IExternalDossierEmailDomainWhitelistRepository externalDossierEmailDomainWhitelistRepository)
        {
            _externalDossierEmailDomainWhitelistRepository = externalDossierEmailDomainWhitelistRepository;
            SubSiteCode = subSiteCode;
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
            var externalDossierEmailDomainWhitelistData = _externalDossierEmailDomainWhitelistRepository.GetExternalDossierEmailDomainWhitelist(companyId);
            if (externalDossierEmailDomainWhitelistData != null)
            {
                return Mapper.Map<ICollection<Data.Entity.ExternalDossierEmailDomainWhitelist>, ICollection<ExternalDossierEmailDomainWhitelist>>(externalDossierEmailDomainWhitelistData);
            }
            return Enumerable.Empty<ExternalDossierEmailDomainWhitelist>().ToList(); 
        }

        #endregion
    }
}
