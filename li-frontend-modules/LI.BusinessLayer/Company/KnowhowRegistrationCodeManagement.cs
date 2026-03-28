using LI.Data.Repository.Company;
using LI.Data.Entity;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Knowhow registration code management class
    /// </summary>
    public class KnowhowRegistrationCodeManagement : BusinessBase, IKnowhowRegistrationCodeManagement
    {
        #region Member variables

        /// <summary>
        /// The sync program registration code repository
        /// </summary>
        private readonly ISyncProgramRegistrationCodeRepository _syncProgramRegistrationCodeRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowRegistrationCodeManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="syncProgramRegistrationCodeRepository">The synchronize program registration code repository.</param>
        public KnowhowRegistrationCodeManagement(string subSiteCode, ISyncProgramRegistrationCodeRepository syncProgramRegistrationCodeRepository)
        {
            _syncProgramRegistrationCodeRepository = syncProgramRegistrationCodeRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the available registration codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of registration details
        /// </returns>
        public ICollection<SyncProgramRegistrationData> GetAvailableRegistrationCodes(int companyId)
        {
            var registrationData = new List<SyncProgramRegistrationData>();
            var syncProgramRegistrationData = _syncProgramRegistrationCodeRepository.GetRegistrationCodes(companyId);
            if (syncProgramRegistrationData != null)
            {
                registrationData =  syncProgramRegistrationData.Select(data => new SyncProgramRegistrationData { Id = data.Id, RegistrationCode = data.RegistrationCode, RegistrationName = data.RegistrationName }).ToList();
            }
            return registrationData;
        }

        /// <summary>
        /// Assigns the registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="syncRegistrationCodeId">The synchronize registration code identifier.</param>
        public void AssignRegistrationCode(int companyId, int syncRegistrationCodeId)
        {
            _syncProgramRegistrationCodeRepository.AssignRegistrationCode(companyId, syncRegistrationCodeId);
        }

        /// <summary>
        /// Gets the available registration code count.
        /// </summary>
        /// <returns>
        /// Returns number of available registration code
        /// </returns>
        public int GetAvailableRegistrationCodeCount()
        {
            return _syncProgramRegistrationCodeRepository.GetAvailableRegistrationCodeCount();
        }

        /// <summary>
        /// Deallocates the registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void DeallocateRegistrationCode(int companyId)
        {
            _syncProgramRegistrationCodeRepository.DeallocateRegistrationCode(new List<int> { companyId });
        }

        /// <summary>
        /// Gets the synchronize program registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns synchronize program registration code
        /// </returns>
        public SyncProgramRegistrationCode GetSyncProgramRegistrationCodeByCompanyId(int companyId)
        {
            return _syncProgramRegistrationCodeRepository.GetSyncProgramRegistrationCodeByCompanyId(companyId);
        }

        #endregion
    }
}