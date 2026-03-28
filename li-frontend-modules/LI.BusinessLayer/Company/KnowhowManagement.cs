using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Knowhow management class
    /// </summary>
    public class KnowhowManagement : BusinessBase, IKnowhowManagement
    {
        #region Member variables

        /// <summary>
        /// The knowhow registration code management
        /// </summary>
        private readonly IKnowhowRegistrationCodeManagement _knowhowRegistrationCodeManagement;

        /// <summary>
        /// The knowhow library system repository
        /// </summary>
        private readonly IKnowhowLibrarySystemRepository _knowhowLibrarySystemRepository;

        /// <summary>
        /// The knowhow customer integration management
        /// </summary>
        private readonly IKnowhowCustomerIntegrationManagement _knowhowCustomerIntegrationManagement;

        /// <summary>
        /// The knowhow customer management
        /// </summary>
        private readonly IKnowhowCustomerManagement _knowhowCustomerManagement;

        /// <summary>
        /// The knowhow mail sender
        /// </summary>
        private readonly IKnowhowMailSender _knowhowMailSender;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="knowhowRegistrationCodeManagement">The knowhow registration code management.</param>
        /// <param name="knowhowLibrarySystemRepository">The knowhow library system repository.</param>
        /// <param name="knowhowCustomerIntegrationManagement">The knowhow customer integration management.</param>
        /// <param name="knowhowCustomerManagement">The knowhow customer management.</param>
        /// <param name="knowhowMailSender">The knowhow mail sender.</param>
        public KnowhowManagement(string subSiteCode, IKnowhowRegistrationCodeManagement knowhowRegistrationCodeManagement, IKnowhowLibrarySystemRepository knowhowLibrarySystemRepository, IKnowhowCustomerIntegrationManagement knowhowCustomerIntegrationManagement, IKnowhowCustomerManagement knowhowCustomerManagement, IKnowhowMailSender knowhowMailSender)
        {
            _knowhowRegistrationCodeManagement = knowhowRegistrationCodeManagement;
            _knowhowLibrarySystemRepository = knowhowLibrarySystemRepository;
            _knowhowCustomerIntegrationManagement = knowhowCustomerIntegrationManagement;
            _knowhowCustomerManagement = knowhowCustomerManagement;
            _knowhowMailSender = knowhowMailSender;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _knowhowRegistrationCodeManagement.SubSiteCode = subSiteCode;
            _knowhowCustomerIntegrationManagement.SubSiteCode = subSiteCode;
            _knowhowCustomerManagement.SubSiteCode = subSiteCode;
            _knowhowMailSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _knowhowRegistrationCodeManagement.UiCultureCode = uiCultureCode;
            _knowhowCustomerIntegrationManagement.UiCultureCode = uiCultureCode;
            _knowhowCustomerManagement.UiCultureCode = uiCultureCode;
            _knowhowMailSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified knowhow data.
        /// </summary>
        /// <param name="knowhowData">The knowhow data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string Save(KnowhowRequest knowhowData)
        {
            string status;
            if (knowhowData == null)
            {
                return ResponseStatus.Invalid;
            }
            if (!_knowhowCustomerManagement.IsCompanyExist(knowhowData.CompanyId))
            {
                status = ResponseStatus.Invalid;
            }
            else
            {
                if (knowhowData.CompanyId > 0)
                {
                    SaveSyncProgramRegistrationCode(knowhowData.CompanyId, knowhowData.SyncProgramRegistrationCodeId);
                    var knowhowCustomerId = _knowhowCustomerManagement.Save(knowhowData.KnowhowCustomerDetails, knowhowData.CompanyId);
                    _knowhowCustomerIntegrationManagement.Save(knowhowData.KnowhowCustomerIntegrationData, knowhowCustomerId);
                }
                if (_knowhowRegistrationCodeManagement.GetAvailableRegistrationCodeCount() <= ConfigurationParameter.SyncProgramRegistrationThreshold)
                {
                    _knowhowMailSender.RegistrationCodeAvailableLimitMail();
                }
                status = ResponseStatus.Success;
            }
            return status;
        }

        /// <summary>
        /// Deletes the knowhow by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteKnowhowByCompanyId(int companyId)
        {
            if (!_knowhowCustomerManagement.IsCompanyExist(companyId))
            {
                return ResponseStatus.Invalid;
            }
            _knowhowCustomerManagement.Delete(companyId);
            _knowhowRegistrationCodeManagement.DeallocateRegistrationCode(companyId);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the knowhow details by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow response
        /// </returns>
        public KnowhowResponse GetKnowhowDetailsByCompanyId(int companyId)
        {
            if (!_knowhowCustomerManagement.IsCompanyExist(companyId))
            {
               return new KnowhowResponse{Status = ResponseStatus.Invalid};
            }
            var syncProgramRegistrationCode = _knowhowRegistrationCodeManagement.GetSyncProgramRegistrationCodeByCompanyId(companyId);
            var response = new KnowhowResponse
                {
                    KnowhowLibrarySystemList = _knowhowLibrarySystemRepository.GetLibrarySystems(),
                    SyncProgramRegistrationList = _knowhowRegistrationCodeManagement.GetAvailableRegistrationCodes(companyId),
                    KnowhowCustomerIntegrationList = _knowhowCustomerIntegrationManagement.GetDataByCompanyId(companyId),
                    KnowhowCustomerDetails = _knowhowCustomerManagement.GetKnowhowCustomerByCompanyId(companyId),
                    SyncProgramRegistrationCodeId = syncProgramRegistrationCode != null ? syncProgramRegistrationCode.Id : (int?)null,
                    Status = ResponseStatus.Success
                };
            return response;
        }
        
        /// <summary>
        /// Saves the synchronize program registration code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="syncProgramRegistrationCodeId">The synchronize program registration code identifier.</param>
        private void SaveSyncProgramRegistrationCode(int companyId, int? syncProgramRegistrationCodeId)
        {
            var syncProgramRegistrationCode = _knowhowRegistrationCodeManagement.GetSyncProgramRegistrationCodeByCompanyId(companyId);
            if (syncProgramRegistrationCode == null && syncProgramRegistrationCodeId.HasValue)
            {
                _knowhowRegistrationCodeManagement.AssignRegistrationCode(companyId, syncProgramRegistrationCodeId.Value);
            }
            else if (syncProgramRegistrationCode != null && syncProgramRegistrationCodeId.HasValue && syncProgramRegistrationCode.Id != syncProgramRegistrationCodeId.Value)
            {
                _knowhowRegistrationCodeManagement.DeallocateRegistrationCode(companyId);
                _knowhowRegistrationCodeManagement.AssignRegistrationCode(companyId, syncProgramRegistrationCodeId.Value);
            }
            else if (syncProgramRegistrationCode != null && !syncProgramRegistrationCodeId.HasValue)
            {
                _knowhowRegistrationCodeManagement.DeallocateRegistrationCode(companyId);
            }
        }

        #endregion
    }
}