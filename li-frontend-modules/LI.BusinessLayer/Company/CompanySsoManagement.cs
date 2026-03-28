using AutoMapper;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Text;
using CustomerEmailSuffix = LI.Model.BusinessModel.Company.CompanyEmailSuffix;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company sso management class
    /// </summary>
    public class CompanySsoManagement : BusinessBase, ICompanySsoManagement
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The company sso unit of work
        /// </summary>
        private readonly ICompanySsoUnitOfWork _companySsoUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private readonly IUserManagementUnitOfWork _userManagementUnitOfWork;

        /// <summary>
        /// The customer sso setting updated
        /// </summary>
        private const string CustomerSsoSettingUpdated = "Customer SSO settings updated";

        /// <summary>
        /// The set
        /// </summary>
        private const string Set = "Set";

        /// <summary>
        /// The not set
        /// </summary>
        private const string NotSet = "Not set";

        /// <summary>
        /// The allowed
        /// </summary>
        private const string Allowed = "Allowed";

        /// <summary>
        /// The not allowed 
        /// </summary>
        private const string NotAllowed = "Not allowed";

        /// <summary>
        /// The live
        /// </summary>
        private const string Live = "Live";

        /// <summary>
        /// The test
        /// </summary>
        private const string Test = "Test";

        /// <summary>
        /// The subscription type sso
        /// </summary>
        private const string SubscriptionTypeSso = "SSO";

        /// <summary>
        /// The subscription type standard
        /// </summary>
        private const string SubscriptionTypeStd = "Standard";
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanySsoManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="companySsoUnitOfWork">The customer sso unit of work.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="userManagementUnitOfWork">The user management unit of work.</param>
        public CompanySsoManagement(string subSiteCode, IAppUserRepository appUserRepository, ICompanyRepository companyRepository, ICompanySsoUnitOfWork companySsoUnitOfWork, ISubSiteInformation subSiteInformation, ILogger logger, IUserManagementUnitOfWork userManagementUnitOfWork)
        {
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _companySsoUnitOfWork = companySsoUnitOfWork;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
            _userManagementUnitOfWork = userManagementUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// return status as success if data save in db.
        /// </returns>
        public string Save(CompanySso requestData)
        {
            var status = ResponseStatus.Success;
            if (requestData != null)
            {
                var companySso = Mapper.Map<CompanySso, CustomerSSODetail>(requestData);
                var customerSsoDetail = _companySsoUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companySso.CompID);
                if (requestData.SubscriptionType.Equals(CompanySsoStatusCode.Regular))
                {
                    _companyRepository.UpdateCompanySubscriptionType(requestData.CompanyId, requestData.SubscriptionType);
                    _appUserRepository.UpdateSsoStatusForRegularUsers(requestData.CompanyId);
                }
                else
                {
                    SetSsoConfigurationType(companySso);
                    if (customerSsoDetail == null && status.Equals(ResponseStatus.Success))
                    {
                        companySso.SSOID = _companySsoUnitOfWork.CustomerSsoDetailsRepository.GetMaximumId() + 1;
                        _companyRepository.UpdateCompanySubscriptionType(companySso.CompID, requestData.SubscriptionType);
                        _appUserRepository.UpdateSsoStatusForMigratedUsers(companySso.CompID);
                        status = CheckCodeExists(requestData);
                        if (status.Equals(ResponseStatus.Success))
                        {
                            _companySsoUnitOfWork.CustomerSsoDetailsRepository.Add(companySso);
                        }
                    }
                    else
                    {
                        companySso.SSOID = _companySsoUnitOfWork.CustomerSsoDetailsRepository.GetSsoIdByCompanyId(companySso.CompID);
                        status = CheckCodeExists(requestData);
                        if (status.Equals(ResponseStatus.Success))
                        {
                            if (requestData.CompanyId > 0) _companySsoUnitOfWork.CustomerIpRepository.DeleteByCompanyId(requestData.CompanyId);
                            if (requestData.CompanyId > 0) _companySsoUnitOfWork.CustomerEmailSuffixRepository.DeleteByCompanyId(requestData.CompanyId);
                            Update(companySso, requestData.SubscriptionType);
                        }
                    }
                    if (string.Equals(requestData.SsoPasswordGeneration, SsoPasswordGenerationOptions.Company, StringComparison.OrdinalIgnoreCase))
                    {
                        _appUserRepository.UpdateSsoPasswordGeneratedByCompany(companySso.CompID);
                    }
                    if (status.Equals(ResponseStatus.Success))
                    {
                        status = AddEmailSuffix(requestData);
                    }
                    if (status.Equals(ResponseStatus.Success))
                    {
                        status = AddIpAddress(requestData);
                    }
                }
                LogForCustomerSsoSetting(requestData, customerSsoDetail);
                if (requestData.CustomerSsoConfiguration != null)
                {
                    requestData.CustomerSsoConfiguration.CompanyId = requestData.CompanyId;
                    UpdateCustomerSsoConfiguration(requestData.CustomerSsoConfiguration);
                }
            }
            return status;
        }

        /// <summary>
        /// Checks the code exists.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string CheckCodeExists(CompanySso requestData)
        {
            var status = ResponseStatus.Success;
            if (_companyRepository.IsCompanyCodeExists(requestData.Code, requestData.CompanyId))
            {
                status = ResponseStatus.CompanyCodeAlreadyExists;
            }
            if (!string.IsNullOrWhiteSpace(requestData.UrlCode) && _companySsoUnitOfWork.CustomerSsoDetailsRepository.IsUrlCodeExists(requestData.UrlCode, requestData.CompanyId))
            {
                status = ResponseStatus.UrlCodeAlreadyExists;
            }
            return status;
        }

        /// <summary>
        /// Sets the type of the sso configuration.
        /// </summary>
        /// <param name="customerSso">The customer sso.</param>
        private static void SetSsoConfigurationType(CustomerSSODetail customerSso)
        {
            if (customerSso.ServerDetailType.Equals(CompanySsoServerDetailType.Standard))
            {
                customerSso.FullSSOURL = null;
            }
            else
            {
                customerSso.PartnerIdPID = null;
            }
        }

        /// <summary>
        /// Updates the customer sso.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="subscriptionType">subscriptionType</param> 
        private void Update(CustomerSSODetail requestData, string subscriptionType)
        {
            _companySsoUnitOfWork.CustomerSsoDetailsRepository.Edit(requestData);
            _appUserRepository.UpdateSsoStatusForMigratedUsers(requestData.CompID);
            _appUserRepository.UpdateUsersForIgnoreSsoStatus(requestData.CompID);
            _companyRepository.UpdateCompanySubscriptionType(requestData.CompID, subscriptionType);
        }

        /// <summary>
        /// Adds the email suffix.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string AddEmailSuffix(CompanySso requestData)
        {
            var status = ResponseStatus.Success;
            if (requestData.CompanyEmailSuffixes != null && requestData.CompanyEmailSuffixes.Count > 0)
            {
                var emailSuffixes = Mapper.Map<ICollection<CustomerEmailSuffix>, ICollection<Data.Entity.CustomerEmailSuffix>>(requestData.CompanyEmailSuffixes);
                foreach (var customerEmailSuffix in emailSuffixes)
                {
                    var count = _companySsoUnitOfWork.CustomerEmailSuffixRepository.EmailSuffixCount(customerEmailSuffix.EmailSuffix, customerEmailSuffix.CompID);
                    if (count > 0)
                    {
                        status = ResponseStatus.EmailSuffixAlreadyExists;
                    }
                }
                if (status.Equals(ResponseStatus.Success))
                {

                    var id = _companySsoUnitOfWork.CustomerEmailSuffixRepository.GetMaximumId() ?? 0;
                    foreach (var email in emailSuffixes)
                    {
                        email.ID = id + 1;
                        id = email.ID;
                    }
                    _companySsoUnitOfWork.CustomerEmailSuffixRepository.Add(emailSuffixes);
                }
            }
            return status;
        }

        /// <summary>
        /// Adds the ip address.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string AddIpAddress(CompanySso requestData)
        {
            var status = ResponseStatus.Success;
            if (requestData.CompanyIps != null && requestData.CompanyIps.Count > 0)
            {
                var customerIps = Mapper.Map<ICollection<CompanyIp>, List<CustomerIP>>(requestData.CompanyIps);
                foreach (var customerIp in customerIps)
                {
                    var count = _companySsoUnitOfWork.CustomerIpRepository.CustomerIpCount(customerIp.IPAddress, customerIp.CompID);
                    if (count > 0)
                    {
                        status = ResponseStatus.IpAlreadyExists;
                    }
                }
                if (status.Equals(ResponseStatus.Success))
                {
                    var id = _companySsoUnitOfWork.CustomerIpRepository.GetMaximumId() ?? 0;
                    foreach (var ip in customerIps)
                    {
                        ip.ID = id + 1;
                        id = ip.ID;
                    }
                    _companySsoUnitOfWork.CustomerIpRepository.Add(customerIps);
                }
            }
            return status;
        }

        /// <summary>
        /// Determines whether is ip address exists the specified company ip.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>true if email suffix exists else false</returns>
        public bool IsIpAddressExists(CompanyIp companyIp)
        {
            var isExists = false;
            if (companyIp == null)
            {
                return false;
            }
            var count = _companySsoUnitOfWork.CustomerIpRepository.CustomerIpCount(companyIp.IpAddress, companyIp.CompanyId);
            if (count > 0)
            {
                isExists = true;
            }
            return isExists;
        }

        /// <summary>
        /// Determines whether is email suffix exists the specified company email suffix.
        /// </summary>
        /// <param name="companyEmailSuffix">The company email suffix.</param>
        /// <returns>true if email suffix exists else false</returns>
        public bool IsEmailSuffixExists(CustomerEmailSuffix companyEmailSuffix)
        {
            var isExists = false;
            if (companyEmailSuffix == null)
            {
                return false;
            }
            var count = _companySsoUnitOfWork.CustomerEmailSuffixRepository.EmailSuffixCount(companyEmailSuffix.EmailSuffix, companyEmailSuffix.CompanyId);
            if (count > 0)
            {
                isExists = true;
            }
            return isExists;
        }

        /// <summary>
        /// Determines whether company code exists for the specified company identifier.
        /// </summary>
        /// <param name="companySsoDetails">The company sso details.</param>
        /// <returns>
        /// True, if company code exists for the specified company identifier; otherwise, <c>false</c>.
        /// </returns>
        public bool IsCompanyCodeExists(CompanySsoDetails companySsoDetails)
        {
            var isExists = false;
            if (companySsoDetails != null && companySsoDetails.CompanyId > 0 && !string.IsNullOrWhiteSpace(companySsoDetails.CompanyCode))
            {
                isExists = _companyRepository.IsCompanyCodeExists(companySsoDetails.CompanyCode, companySsoDetails.CompanyId);
            }
            return isExists;
        }

        /// <summary>
        /// Logs for customer sso setting.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="customerSsoDetail">The customer sso detail.</param>
        private void LogForCustomerSsoSetting(CompanySso requestData, CustomerSSODetailDTO customerSsoDetail)
        {
            if (ValidateCustomerSsoDetails(requestData, customerSsoDetail) && requestData.LoggedInUserId != null)
            {
                var loggedInUserDetail = _userManagementUnitOfWork.AppUserRepository.UserDetailsByUserId(requestData.LoggedInUserId.Value);
                var logData = new ApplicationUsageLog
                {
                    EventId = EventType.CustomerSsoSettingsUpdated,
                    UserId = requestData.LoggedInUserId,
                    CustomerCompanyId = requestData.CompanyId,
                    ChangesMadeByUserId = requestData.LoggedInUserId,
                    ChangesMade = AddUpdateCustomerSsoSetting(requestData),
                    Timestamp = DateTime.Now,
                    AdministratorName = loggedInUserDetail != null ? loggedInUserDetail.FullName : string.Empty,
                    AdministratorCompanyName = loggedInUserDetail != null ? _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(loggedInUserDetail.CompID).Name : string.Empty,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID

                };
                _logger.LogApplicationUsage(logData);
            }
        }

        /// <summary>
        /// Adds the update customer ssosetting.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add/update customer sso detail string.
        /// </returns>
        private static string AddUpdateCustomerSsoSetting(CompanySso requestData)
        {
            var changeString = new StringBuilder();
            changeString.Append(CustomerSsoSettingUpdated + UsageLoggingControlCharacters.Linefeed);
            if (!string.IsNullOrWhiteSpace(requestData.SubscriptionType))
            {
                changeString.Append(CompanyLoggingInfo.SubscriptionType + (requestData.SubscriptionType == "S" ? SubscriptionTypeSso : SubscriptionTypeStd) + ", ");
            }
            changeString.Append(CompanyLoggingInfo.SsoType + (requestData.SsoStatus ? Live : Test));
            changeString.Append(", " + CompanyLoggingInfo.AutomaticAccountCreation + (requestData.AllowAutoAccountCreation ? Allowed : NotAllowed));
            changeString.Append(", " + CompanyLoggingInfo.UserLimit + (requestData.CheckUserLimit ? Set : NotSet));
            changeString.Append(", " + CompanyLoggingInfo.AllowPasswordGeneration + (requestData.SsoPasswordGeneration ?? NotSet));
            changeString.Append(", " + CompanyLoggingInfo.UseAlternativeUserIdentification + ((requestData.UseAlternativeUserIdentification.HasValue && requestData.UseAlternativeUserIdentification.Value) ? Set : NotSet));
            changeString.Append(", " + CompanyLoggingInfo.ValidateEmailDomain + ((requestData.ValidateEmailDomain.HasValue && requestData.ValidateEmailDomain.Value) ? Set : NotSet));

            return changeString.ToString();
        }

        /// <summary>
        /// Validates the customer sso details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="customerSsoDetail">The customer sso detail.</param>
        /// <returns>
        /// Returns true if some of customer sso settings are changed.
        /// </returns>
        private static bool ValidateCustomerSsoDetails(CompanySso requestData, CustomerSSODetailDTO customerSsoDetail)
        {
            return customerSsoDetail == null || requestData.SubscriptionType != customerSsoDetail.SubscriptionType || requestData.SsoStatus != customerSsoDetail.SSOStatus || requestData.AllowAutoAccountCreation != customerSsoDetail.AllowAutoAccCreation
                || requestData.CheckUserLimit != customerSsoDetail.CheckUserLimit || requestData.SsoPasswordGeneration != customerSsoDetail.SSOPasswordGeneration
                || requestData.UseAlternativeUserIdentification != customerSsoDetail.UseAlternativeUserIdentification || requestData.ValidateEmailDomain != customerSsoDetail.ValidateEmailDomain;

        }
        private void UpdateCustomerSsoConfiguration(CustomerSsoConfiguration customerSsoConfiguration)
        {
            var customerSsoConfigurationData = Mapper.Map<CustomerSsoConfiguration, CustomerSSOConfiguration>(customerSsoConfiguration);
            var customersso = _companySsoUnitOfWork.CustomerSsoConfigurationRepository.GetCustomerSsoConfigurations(customerSsoConfigurationData.CompanyId);
            if (customersso != null)
            {
                _companySsoUnitOfWork.CustomerSsoConfigurationRepository.Edit(customerSsoConfigurationData);
            }
            else
            {
                _companySsoUnitOfWork.CustomerSsoConfigurationRepository.Add(customerSsoConfigurationData);
            }
        }
        #endregion
    }
}
