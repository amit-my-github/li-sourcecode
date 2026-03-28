using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Class for the external dossier email domain white list repository.
    /// </summary>
    public class ExternalDossierEmailDomainWhitelistRepository : RepositoryBase, IExternalDossierEmailDomainWhitelistRepository
    {
        #region Methods

        /// <summary>
        /// Gets the external dossier email domain whitelist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the external dossier email domain whitelist.</returns>
        public ICollection<Entity.ExternalDossierEmailDomainWhitelist> GetExternalDossierEmailDomainWhitelist(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ExternalDossierEmailDomainWhitelists.Where(item => item.CompanyId == companyId).Select(item => item).ToList();
            }
        }

        /// <summary>
        /// Saves the specified external dossier email domain whitelists.
        /// </summary>
        /// <param name="externalDossierEmailDomainWhitelists">The external dossier email domain whitelists.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Save(ICollection<Entity.ExternalDossierEmailDomainWhitelist> externalDossierEmailDomainWhitelists)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (externalDossierEmailDomainWhitelists.Any())
                {
                    foreach (var item in externalDossierEmailDomainWhitelists)
                    {
                        ctx.ExternalDossierEmailDomainWhitelists.Add(item);
                        ctx.SaveChanges();
                    }
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Deletes the external share dosier specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="sharedDossierId">The shared dossier identifier.</param>
        ///<returns>
        /// Returns user email.
        /// </returns>
        public string DeleteExternalSharedDossier(int id, long sharedDossierId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var externalDossierEmailDomainWhitelistData = ctx.ExternalDossierEmailDomainWhitelists.FirstOrDefault(e => e.Id == id);
                if (externalDossierEmailDomainWhitelistData != null)
                {
                    var sharedDossierData = ctx.AppUsers.Join(ctx.SharedDossiers, a => a.UserID, s => s.UserID, (a, s) => new { a, s }).FirstOrDefault(x => x.s.ID == sharedDossierId && x.s.AddedFrom == "E");
                    if (sharedDossierData != null)
                    {
                        var sharedDossierUserDomain = sharedDossierData.a.Email.EndsWith(externalDossierEmailDomainWhitelistData.EmailDomain, StringComparison.OrdinalIgnoreCase);
                        if (sharedDossierUserDomain)
                        {
                            ctx.SharedDossiers.Remove(sharedDossierData.s);
                            ctx.SaveChanges();
                            return sharedDossierData.a.Email;
                        }
                    }
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        ///<returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool Delete(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var externalDossierEmailDomainWhitelistData = ctx.ExternalDossierEmailDomainWhitelists.FirstOrDefault(e => e.Id == id);
                if (externalDossierEmailDomainWhitelistData != null)
                {
                    ctx.ExternalDossierEmailDomainWhitelists.Remove(externalDossierEmailDomainWhitelistData);
                    ctx.SaveChanges();
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the external shared dossier data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the list of external shared dossier data.</returns>
        public ICollection<DossierDTO> GetExternalSharedDossierData(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Dossiers.Join(ctx.AppUsers, d => d.UserID, a => a.UserID, (d, a) => new { d, a }).
                           Join(ctx.SharedDossiers, da => da.d.ID, s => s.DossierID, (da, s) => new { da, s }).
                           Where(x => !x.da.d.MarkDeleted && x.da.a.MarkDeleted == "N" && x.da.a.CompID == companyId && x.s.AddedFrom == "E").
                           Select(item => new DossierDTO { Name = item.da.d.Name, UserFullName = item.da.a.FullName, UserEmail = item.da.a.Email, ID = item.s.ID }).ToList();
            }
        }

        /// <summary>
        /// Gets the white listed domains for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of whitelisted domains
        /// </returns>
        public ICollection<string> GetWhitelistedDomainsForCompany(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ExternalDossierEmailDomainWhitelists.Where(item => item.CompanyId == companyId).Select(item => item.EmailDomain).ToList();
            }
        }

        #endregion
    }
}
