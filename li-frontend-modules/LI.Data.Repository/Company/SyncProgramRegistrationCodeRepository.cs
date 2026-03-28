using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Synchronize program registration code repository class
    /// </summary>
    public class SyncProgramRegistrationCodeRepository : RepositoryBase, ISyncProgramRegistrationCodeRepository
    {
        #region Methods

        /// <summary>
        /// Gets the registration codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of sync program registration code
        /// </returns>
        public ICollection<SyncProgramRegistrationCodeDTO> GetRegistrationCodes(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SyncProgramRegistrationCodes.Where(item => item.CompanyId == null || item.CompanyId == companyId).Select(data => new SyncProgramRegistrationCodeDTO { Id = data.Id, CompanyId = data.CompanyId, RegistrationName = data.RegistrationName, RegistrationCode = data.RegistrationCode }).ToList();
            }
        }

        /// <summary>
        /// Assigns the registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="syncRegistrationCodeId">The synchronize registration code identifier.</param>
        public void AssignRegistrationCode(int companyId, int syncRegistrationCodeId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var registrationCode = ctx.SyncProgramRegistrationCodes.FirstOrDefault(item => item.Id == syncRegistrationCodeId);
                if (registrationCode != null)
                {
                    registrationCode.CompanyId = companyId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deallocates the registration code.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeallocateRegistrationCode(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var companyId in companyIds)
                    {
                        var registrationCode = ctx.SyncProgramRegistrationCodes.FirstOrDefault(item => item.CompanyId == companyId);
                        if (registrationCode != null && registrationCode.CompanyId > 0)
                        {
                            registrationCode.CompanyId = null;                            
                        }
                    }
                    ctx.SaveChanges();
                }
            }
            
        }

        /// <summary>
        /// Gets the available registration code count.
        /// </summary>
        /// <returns>
        /// Returns get the available registration code count
        /// </returns>
        public int GetAvailableRegistrationCodeCount()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SyncProgramRegistrationCodes.Count(item => item.CompanyId == null);
            }
        }

        /// <summary>
        /// Gets the synchronize program registration code by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns synchronize program registration code details
        /// </returns>
        public SyncProgramRegistrationCode GetSyncProgramRegistrationCodeByCompanyId(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SyncProgramRegistrationCodes.FirstOrDefault(item => item.CompanyId == companyId);
            }
        }        

        #endregion
    }
}