using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the external dossier email domain white list repository.
    /// </summary>
    public interface IExternalDossierEmailDomainWhitelistRepository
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
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the external dossier email domain whitelist.</returns>
        ICollection<Entity.ExternalDossierEmailDomainWhitelist> GetExternalDossierEmailDomainWhitelist(int companyId);


        /// <summary>
        /// Saves the specified external dossier email domain whitelists.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelists">The external dossier email domain whitelists.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool Save(ICollection<Entity.ExternalDossierEmailDomainWhitelist> externalDossierEmailDomainWhitelists);

        /// <summary>
        /// Gets the external shared dossier data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the list of external shared dossier data.</returns>
        ICollection<DossierDTO> GetExternalSharedDossierData(int companyId);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="sharedDossierId">The shared dossier identifier.</param>
        ///<returns>
        /// Returns user email.
        /// </returns>
        string DeleteExternalSharedDossier(int id, long sharedDossierId);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        bool Delete(int id);

        /// <summary>
        /// Gets the white listed domains for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of whitelisted domains
        /// </returns>
        ICollection<string> GetWhitelistedDomainsForCompany(int companyId);

        #endregion
    }
}
