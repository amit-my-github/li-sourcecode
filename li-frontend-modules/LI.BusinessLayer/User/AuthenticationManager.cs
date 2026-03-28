using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.User;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using static System.FormattableString;
using AppUser = LI.Model.BusinessModel.User.AppUser;
using Placeholder = LI.Core.Common.Constants.Placeholder;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Authentication manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAuthenticationManager" />
    public class AuthenticationManager : BusinessBase, IAuthenticationManager
    {
        #region Member variables

        /// <summary>
        /// The authentication unit of work
        /// </summary>
        private readonly IAuthenticationUnitOfWork _authenticationUnitOfWork;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private readonly IUserDetailProvider _userDetailProvider;

        /// <summary>
        /// The user management
        /// </summary>
        private readonly IUserManagement _userManagement;

        /// <summary>
        /// The status mapping
        /// </summary>
        private readonly Dictionary<string, string> _statusMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {AuthenticationStatus.CompanyContractNotStarted, ResponseStatus.LogOnBeforeContract},
            {AuthenticationStatus.CompanyContractExpired, ResponseStatus.LogOnAfterContract},
            {AuthenticationStatus.UserContractNotStarted, ResponseStatus.LogOnBeforeUserContract},
            {AuthenticationStatus.UserContractExpired, ResponseStatus.LogOnAfterUserContract},
            {AuthenticationStatus.NewPasswordSent, ResponseStatus.NewPasswordSent},
            {AuthenticationStatus.UserAlreadyBlocked, ResponseStatus.AccountBlocked},
            {AuthenticationStatus.NotConfirmed, ResponseStatus.UserNotConfirm}
        };

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthenticationManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="userDetailProvider">The user detail provider.</param>
        /// <param name="userManagement">The user management.</param>
        /// <param name="authenticationUnitOfWork">The authentication unit of work.</param>
        public AuthenticationManager(string subSiteCode, ILogger logger, ISubSiteInformation subSiteInformation, IMailManager mailManager, IUserDetailProvider userDetailProvider, IUserManagement userManagement, IAuthenticationUnitOfWork authenticationUnitOfWork)
        {
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _mailManager = mailManager;
            _userDetailProvider = userDetailProvider;
            _userManagement = userManagement;
            _authenticationUnitOfWork = authenticationUnitOfWork;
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
            _logger.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _userDetailProvider.SubSiteCode = subSiteCode;
            _userManagement.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _userDetailProvider.UiCultureCode = uiCultureCode;
            _userManagement.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Authenticates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns authentication response
        /// </returns>
        public UserAuthenticationResponse Authenticate(AuthenticationRequest request)
        {
            var response = new UserAuthenticationResponse();
            if (request != null && !string.IsNullOrWhiteSpace(request.EmailAddress))
            {
                request.EmailAddress = request.EmailAddress.Trim();
                if (ValidateEmailAddress(request, out var result))
                {
                    return result;
                }
                var userData = ValidateUser(new UserVerificationRequest { EmailAddress = request.EmailAddress, Password = request.Password });
                var status = userData != null && !string.IsNullOrWhiteSpace(userData.Status) ? userData.Status : string.Empty;
                if (string.Equals(status, AuthenticationStatus.ValidUser, StringComparison.OrdinalIgnoreCase))
                {
                    ProcessValidUserStatus(userData, request, response);
                }
                else if (string.Equals(status, AuthenticationStatus.UserBlocked, StringComparison.OrdinalIgnoreCase))
                {
                    ProcessBlockedUserStatus(userData, request, response);
                }
                else if (string.Equals(status, AuthenticationStatus.SsoAccountValidationRequired, StringComparison.OrdinalIgnoreCase))
                {
                    LogSecurityEvent(new SecurityLog { EventId = EventType.SsoAccountValidationRequired, UserId = userData?.UserId, CompanyId = userData?.CompanyId, Remark = request.EmailAddress });
                    response.IsValid = false;
                    response.Status = ResponseStatus.SsoAccountValidationRequired;
                    response.IsBypassSso = userData != null && userData.IsBypassSso;
                }
                else if (string.Equals(status, AuthenticationStatus.UserDeactivated, StringComparison.OrdinalIgnoreCase))
                {
                    LogSecurityEvent(new SecurityLog { EventId = EventType.DeactivateAccount, UserId = userData?.UserId, CompanyId = userData?.CompanyId, Remark = request.EmailAddress });
                    response.IsValid = false;
                    response.Status = ResponseStatus.AccountDeactivated;
                    response.IsBypassSso = userData != null && userData.IsBypassSso;
                }
                else
                {
                    LogSecurityEvent(new SecurityLog { EventId = EventType.LogOnFailed, UserId = userData?.UserId, CompanyId = userData?.CompanyId, Remark = $"EmailAddress={request.EmailAddress} STATUS={status}" });
                    response.IsValid = false;
                    response.Status = _statusMapping.ContainsKey(status) ? _statusMapping[status] : ResponseStatus.InvalidUserNamePassword;
                }
            }
            else
            {
                LogSecurityEvent(new SecurityLog { EventId = EventType.LogOnFailed });
                response.IsValid = false;
                response.Status = ResponseStatus.InvalidUserNamePassword;
            }
            return response;
        }

        /// <summary>
        /// The Sso authentication by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        public SsoAuthenticationResult SsoAuthenticationByEmailAddress(string emailAddress)
        {
            SsoAuthenticationResult response = null;
            if (!string.IsNullOrWhiteSpace(emailAddress))
            {
                var ssoData = DetectSsoByEmailAddress(emailAddress, null);
                if (ssoData != null)
                {
                    response = new SsoAuthenticationResult();
                    if (ssoData.IsUniversity)
                    {
                        //Don't allow email address recognition login to university companies since they must click SURFNet link to login in this case
                        response.IsStartSso = false;
                        return response;
                    }

                    if (ssoData.IsSsoCompany && ssoData.OutOffice && ssoData.CompanyId.HasValue)
                    {
                        response.CompanyId = ssoData.CompanyId.Value;
                        var customerSsoDetail = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(ssoData.CompanyId.Value);
                        if (customerSsoDetail != null)
                        {
                            response.IsSsoStatusLive = customerSsoDetail.SSOStatus;
                            response.SubscriptionType = customerSsoDetail.SubscriptionType;
                            if (string.Equals(customerSsoDetail.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && customerSsoDetail.SSOStatus)
                            {
                                var user = _authenticationUnitOfWork.AppUserRepository.GetSsoDetailByEmailAddress(emailAddress);
                                if (user == null || !(user.IsIgnoreSSO.HasValue && user.IsIgnoreSSO.Value))
                                {
                                    SetSsoDetailInResponse(response, customerSsoDetail);
                                }
                            }
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// The Sso authentication by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        public SsoAuthenticationResult SsoAuthenticationByIpAddresses(ICollection<string> ipAddresses)
        {
            SsoAuthenticationResult response = null;
            if (ipAddresses != null && ipAddresses.Count > 0)
            {
                var ssoData = DetectSsoByIpAddresses(ipAddresses, null);
                if (ssoData != null && ssoData.IsSsoCompany && ssoData.InOffice && ssoData.CompanyId.HasValue)
                {
                    response = new SsoAuthenticationResult
                    {
                        CompanyId = ssoData.CompanyId.Value
                    };
                    var customerSsoDetail = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(ssoData.CompanyId.Value);
                    if (customerSsoDetail != null)
                    {
                        response.IsSsoStatusLive = customerSsoDetail.SSOStatus;
                        response.SubscriptionType = !string.IsNullOrWhiteSpace(customerSsoDetail.SubscriptionType) ? customerSsoDetail.SubscriptionType : SubscriptionTypeCode.Regular;
                        if (string.Equals(customerSsoDetail.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase))
                        {
                            SetSsoDetailInResponse(response, customerSsoDetail);
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Checks the sso configuration.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string CheckSsoConfiguration(SsoConfigurationCheckRequest request)
        {
            if (request != null && request.IpAddresses != null && request.IpAddresses.Count > 0)
            {
                var response = SsoAuthenticationByIpAddresses(request.IpAddresses);
                if (response != null && response.IsStartSso && response.CompanyId > 0 && (response.IsSsoStatusLive || request.IsSsoTest))
                {
                    var companyData = _authenticationUnitOfWork.CompanyRepository.GetSelfServiceSetting(response.CompanyId);
                    if (companyData != null && ((companyData.AllowSelfService.HasValue && companyData.AllowSelfService.Value) || string.Equals(companyData.CompanyType, CompanyType.Government, StringComparison.OrdinalIgnoreCase)))
                    {
                        return ResponseStatus.Success;
                    }
                }
            }
            return ResponseStatus.Failure;
        }

        /// <summary>
        /// Detects the sso by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Sso data
        /// </returns>
        public SsoData DetectSsoByEmailAddress(string emailAddress, string companyCode)
        {
            //Whatever company is found first with the specified email suffix OR IP, its considered for SSO process! 
            //This may be misleading sometimes, like, comp-1 has gatewaynintec.com configured for sso and comp-2 has also.. 
            //but, always comp-1 is preferred for sso (so, if comp-2 doesn't has SSO configured even though the system will ask for SSO!)
            SsoData data = null;
            _authenticationUnitOfWork.CustomerSsoDetailsRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (!string.IsNullOrWhiteSpace(companyCode))
            {
                data = GetSsoDataByCode(companyCode);
            }
            if (data == null && !string.IsNullOrWhiteSpace(emailAddress) && emailAddress.IndexOf("@", StringComparison.Ordinal) > -1)
            {
                var emailSuffix = emailAddress.Substring(emailAddress.IndexOf("@", StringComparison.Ordinal) + 1);
                var emailSuffixVariations = EmailAddressUtility.GetEmailSuffixVariations(emailSuffix);
                if (emailSuffixVariations != null && emailSuffixVariations.Count > 0)
                {
                    var ssoData = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetSsoDataByEmailSuffix(emailSuffixVariations, companyCode);
                    if (ssoData.HasData())
                    {
                        var dr = ssoData.Tables[0].Rows[0];
                        data = new SsoData
                        {
                            IsSsoCompany = true,
                            CompanyId = dr.Field<int>("CompID"),
                            OutOffice = true,
                            IsUniversity = string.Equals(dr.Field<string>("CompanyType"), CompanyType.University, StringComparison.OrdinalIgnoreCase),
                            UseAlternativeUserIdentification = dr.Field<bool>("UseAlternativeUserIdentification"),
                            ValidateEmailDomain = dr.Field<bool>("ValidateEmailDomain")
                        };
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Detects the sso by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Sso data
        /// </returns>
        public SsoData DetectSsoByIpAddresses(ICollection<string> ipAddresses, string companyCode)
        {
            SsoData data = null;
            _authenticationUnitOfWork.CustomerSsoDetailsRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (!string.IsNullOrWhiteSpace(companyCode))
            {
                data = GetSsoDataByCode(companyCode);
            }
            if (data == null && ipAddresses != null && ipAddresses.Count > 0)
            {
                var ssoData = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetSsoDataByIpAddresses(ipAddresses, companyCode);
                if (ssoData.HasData())
                {
                    var dr = ssoData.Tables[0].Rows[0];
                    data = new SsoData
                    {
                        IsSsoCompany = true,
                        CompanyId = dr.Field<int>("CompID"),
                        InOffice = true,
                        IsUniversity = string.Equals(dr.Field<string>("CompanyType"), CompanyType.University, StringComparison.OrdinalIgnoreCase),
                        UseAlternativeUserIdentification = dr.Field<bool>("UseAlternativeUserIdentification"),
                        ValidateEmailDomain = dr.Field<bool>("ValidateEmailDomain")
                    };
                }
                if (data == null)
                {
                    //Direct IP mapping is not found so, look up for subnet mask
                    ssoData = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetSubnetMask(companyCode);
                    if (ssoData.HasData())
                    {
                        var isDetected = false;
                        foreach (var ipAddress in ipAddresses)
                        {
                            if (!isDetected)
                            {
                                foreach (DataRow dr in ssoData.Tables[0].Rows)
                                {
                                    var parts = dr.Field<string>("IPAddress").Split(new[] { '/' }, StringSplitOptions.None);
                                    if (parts.Length > 1)
                                    {
                                        var networkPortion = parts[0].Trim();
                                        var subnetMask = parts[1].Trim();
                                        if (IpAddressUtility.IsValidIpAddress(ipAddress, subnetMask, networkPortion))
                                        {
                                            data = new SsoData
                                            {
                                                IsSsoCompany = true,
                                                CompanyId = dr.Field<int>("CompID"),
                                                InOffice = true,
                                                IsUniversity = string.Equals(dr.Field<string>("CompanyType"), CompanyType.University, StringComparison.OrdinalIgnoreCase),
                                                UseAlternativeUserIdentification = dr.Field<bool>("UseAlternativeUserIdentification"),
                                                ValidateEmailDomain = dr.Field<bool>("ValidateEmailDomain")
                                            };
                                            isDetected = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Processes the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User authentication response
        /// </returns>
        public UserAuthenticationResponse ProcessAutoLogOn(AutoLogOnRequest request)
        {
            var response = new UserAuthenticationResponse();
            if (request != null)
            {
                var result = GetUserDetails(request);
                if (result == null)
                {
                    response.IsValid = false;
                    response.Status = ResponseStatus.Invalid;
                    return response;
                }
                var activeStatusCode = UserActiveStatusCode.ActiveRegular;
                if (request.IsSsoLogOn)
                {
                    var status = ValidateSsoLogOn(request);
                    if (!string.IsNullOrWhiteSpace(status))
                    {
                        response.IsValid = false;
                        response.Status = status;
                        return response;
                    }
                    ChangeStatusToValid(result, request.IsUniversityCompany);
                    activeStatusCode = request.IsInOffice ? UserActiveStatusCode.ActiveSsoOffice : UserActiveStatusCode.ActiveSsoOutside;
                    SyncUserData(request, result);
                    SaveExtraSsoData(result.UserId, request.SamlExtraData);
                }
                UpdateUserDataOnLogOn(result.UserId, activeStatusCode, request.IsSsoLogOn, request.UpdateLogOnCount);
                response.IsValid = true;
                var subSiteSelectionResult = CheckSiteSelection(result.UserId);
                if (subSiteSelectionResult != null)
                {
                    response.HasAccessOnSubSite = subSiteSelectionResult.HasAccess;
                    response.SiteCode = subSiteSelectionResult.SiteCode;
                    response.IsSiteSelection = subSiteSelectionResult.ShowSiteSelectionOption;
                }
                response.SsoPasswordGeneration = result.SsoPasswordGeneration;
                response.IsAllowUserLevelPasswordGeneration = result.IsAllowUserLevelPasswordGeneration;
                response.AuthenticateUser = new AppUser
                {
                    CompanyId = result.CompanyId,
                    Department = result.Department,
                    Email = result.EmailAddress,
                    FullName = result.FullName,
                    FunctionArea = result.FunctionArea,
                    UserId = result.UserId,
                    UserStatus = result.UserStatus,
                    IsSsoPasswordGenerated = result.IsSsoPasswordGenerated
                };
                if (string.Equals(activeStatusCode, UserActiveStatusCode.ActiveRegular) && request.IsLogOnCookieBased)
                {
                    LogSecurityEvent(new SecurityLog { EventId = EventType.LogOnSuccess, UserId = result.UserId, CompanyId = result.CompanyId, Remark = "Auto login with Cookie" });
                }
            }
            else
            {
                response.IsValid = false;
                response.Status = ResponseStatus.Invalid;
            }
            return response;
        }

        /// <summary>
        /// Authenticates the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Sso authentication response
        /// </returns>
        public SsoAuthenticationResponse AuthenticateAutoLogOn(AutoLogOnAuthenticationRequest request)
        {
            var response = new SsoAuthenticationResponse();
            if (request != null && request.UserId > 0)
            {
                var user = _authenticationUnitOfWork.AppUserRepository.GetUserDetailForAutoLogOn(request.UserId);
                if (user != null)
                {
                    response.IsValid = true;
                    response.Email = user.Email;
                    if (request.IsSsoLogOn)
                    {
                        response.IsSsoLogOn = true;
                        var ssoData = DetectSsoByIpAddresses(request.IpAddresses, null);
                        if (ssoData != null)
                        {
                            response.IsInOffice = ssoData.IsSsoCompany;
                            response.IsUniversityCompany = ssoData.IsUniversity;
                        }
                    }
                    if (!string.Equals(user.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase))
                    {
                        response.IsSsoLogOn = false;
                    }
                    return response;
                }
            }
            response.IsValid = false;
            if (request != null && request.IsSsoLogOn)
            {
                response.IsRedirect = true;
                response.Status = ResponseStatus.Redirect;
            }
            return response;
        }

        /// <summary>
        /// Sso authentication by URL code.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <returns>
        /// Returns Sso authentication result
        /// </returns>
        public SsoAuthenticationResult SsoAuthenticationByUrlCode(string urlCode)
        {
            SsoAuthenticationResult response = null;
            if (!string.IsNullOrWhiteSpace(urlCode))
            {
                SsoData ssoData = null;
                _authenticationUnitOfWork.CustomerSsoDetailsRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var data = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetSsoDataByUrlCode(urlCode);
                if (data.HasData())
                {
                    var dr = data.Tables[0].Rows[0];
                    ssoData = new SsoData
                    {
                        IsSsoCompany = true,
                        CompanyId = dr.Field<int>("CompID"),
                        IsUniversity = string.Equals(dr.Field<string>("CompanyType"), CompanyType.University, StringComparison.OrdinalIgnoreCase)                        
                    };
                }
                if (ssoData != null)
                {
                    response = new SsoAuthenticationResult();
                    if (ssoData.IsUniversity)
                    {
                        //Don't allow URL code recognition login to university companies since they must click SURFNet link to login in this case
                        response.IsStartSso = false;
                        return response;
                    }
                    if (ssoData.IsSsoCompany && ssoData.CompanyId.HasValue)
                    {
                        response.CompanyId = ssoData.CompanyId.Value;
                        var customerSsoDetail = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(ssoData.CompanyId.Value);
                        if (customerSsoDetail != null)
                        {
                            response.IsSsoStatusLive = customerSsoDetail.SSOStatus;
                            response.SubscriptionType = customerSsoDetail.SubscriptionType;
                            if (string.Equals(customerSsoDetail.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && customerSsoDetail.SSOStatus)
                            {
                                SetSsoDetailInResponse(response, customerSsoDetail);
                            }
                        }
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Validates the email address.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns true is university user or email sso; otherwise false;
        /// </returns>
        private bool ValidateEmailAddress(AuthenticationRequest request, out UserAuthenticationResponse response)
        {
            response = new UserAuthenticationResponse();
            if (!IsAllowToLogin(request.EmailAddress, out var userId))
            {
                LogSecurityEvent(new SecurityLog { EventId = EventType.LogOnFailed, UserId = userId, Remark = Invariant($"EmailAddress={request.EmailAddress} IsUniversityUser={userId.HasValue}") });
                response.Status = ResponseStatus.InvalidUserNamePassword;
                response.IsValid = false;
                return true;
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                //Check Email SSO
                var ssoAuthenticationResponse = SsoAuthenticationByEmailAddress(request.EmailAddress);
                if (ssoAuthenticationResponse != null && ssoAuthenticationResponse.IsStartSso)
                {
                    response.SsoAuthenticationResult = ssoAuthenticationResponse;
                    response.IsValid = true;
                    response.IsSsoAuthorizationByEmail = true;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified email address is allow to login.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified email address is allow to login; otherwise, <c>false</c>.
        /// </returns>
        private bool IsAllowToLogin(string emailAddress, out int? userId)
        {
            var isAllow = true;
            userId = null;
            var user = _authenticationUnitOfWork.AppUserRepository.GetSsoDetailByEmailAddress(emailAddress);
            if (user != null && string.Equals(user.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase) && !(user.IsIgnoreSSO.HasValue && user.IsIgnoreSSO.Value))
            {
                //Don't allow university user to login by clicking LOGIN button since they must login through SURFNet
                isAllow = false;
                userId = user.UserID;
            }
            return isAllow;
        }

        /// <summary>
        /// Gets the sso data by code.
        /// </summary>
        /// <param name="companyCode">The company code.</param>
        /// <returns>
        /// Returns Sso data
        /// </returns>
        private SsoData GetSsoDataByCode(string companyCode)
        {
            SsoData data = null;
            var ssoData = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetSsoDataByCode(companyCode);
            if (ssoData.HasData())
            {
                var dr = ssoData.Tables[0].Rows[0];
                data = new SsoData
                {
                    IsSsoCompany = true,
                    CompanyId = dr.Field<int>("CompID"),
                    InOffice = true,
                    IsUniversity = string.Equals(dr.Field<string>("CompanyType"), CompanyType.University, StringComparison.OrdinalIgnoreCase),
                    UseAlternativeUserIdentification = dr.Field<bool>("UseAlternativeUserIdentification"),
                    ValidateEmailDomain = dr.Field<bool>("ValidateEmailDomain")
                };
            }
            return data;
        }

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="userVerificationRequest">The user verification request.</param>
        /// <returns>
        /// Returns User verification result
        /// </returns>
        private UserVerificationResult ValidateUser(UserVerificationRequest userVerificationRequest)
        {
            UserVerificationResult result = null;
            if (userVerificationRequest != null)
            {
                _authenticationUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var user = new LI.Data.Entity.AppUser
                {
                    Email = userVerificationRequest.EmailAddress,
                    Password = userVerificationRequest.Password,
                    AlternativeUserID = userVerificationRequest.AlternativeUserId
                };
                var data = _authenticationUnitOfWork.AppUserRepository.ValidateUser(user, userVerificationRequest.IsSso, userVerificationRequest.UseAlternativeUserIdentification);
                if (data.HasData())
                {
                    var dr = data.Tables[0].Rows[0];
                    result = new UserVerificationResult
                    {
                        UserId = dr.Field<int>("UserId"),
                        CompanyId = dr.Field<int>("CompID"),
                        EmailAddress = dr.Field<string>("Email"),
                        FullName = dr.Field<string>("FullName"),
                        Department = dr.Field<string>("Department"),
                        FunctionArea = dr.Field<string>("FunctionArea"),
                        UserStatus = dr.Field<string>("Status"),
                        IsAllowSelfService = dr.Field<bool?>("AllowSelfService") ?? false,
                        IsSsoPasswordGenerated = dr.Field<bool?>("IsSsoPasswordGenerated") ?? false,
                        LastLogOn = dr.Field<DateTime?>("LastLogIn"),
                        CurrentLogOn = dr.Field<DateTime?>("CurrentLogIn"),
                        SubscriptionType = dr.Field<string>("SubscriptionType"),
                        FirstLogOn = dr.Field<DateTime?>("FirstLogOn")
                    };
                    if (!CheckSsoAndStatusSettings(userVerificationRequest.IsSso, dr, result))
                    {
                        return result;
                    }
                    var contractStatus = ValidateContract(dr.Field<DateTime?>("StartDate"), dr.Field<DateTime?>("CompanyContractStart"), dr.Field<DateTime?>("EndDate"), dr.Field<DateTime?>("CompanyContractEnd"));
                    result.Status = !string.IsNullOrWhiteSpace(contractStatus) ? contractStatus : AuthenticationStatus.ValidUser;
                }
                else
                {
                    var userData = _authenticationUnitOfWork.AppUserRepository.GetUserByEmailOrAlternativeUserId(user, userVerificationRequest.UseAlternativeUserIdentification);
                    result = new UserVerificationResult();
                    if (userData.HasData())
                    {
                        var dr = userData.Tables[0].Rows[0];
                        result.UserId = dr.Field<int>("UserId");
                        result.EmailAddress = dr.Field<string>("Email");
                        result.CompanyId = dr.Field<int>("CompID");
                        if (string.Equals(dr.Field<string>("Status"), UserStatusCode.Unconfirmed, StringComparison.OrdinalIgnoreCase))
                        {
                            result.Status = AuthenticationStatus.NotConfirmed;
                            return result;
                        }
                        var contractStatus = ValidateContract(dr.Field<DateTime?>("StartDate"), dr.Field<DateTime?>("CompanyContractStart"), dr.Field<DateTime?>("EndDate"), dr.Field<DateTime?>("CompanyContractEnd"));
                        if (string.IsNullOrWhiteSpace(contractStatus))
                        {
                            UpdateInvalidLogOnCount(userVerificationRequest, dr, result);
                        }
                        else
                        {
                            result.Status = contractStatus;
                        }
                    }
                    else
                    {
                        result.Status = AuthenticationStatus.InvalidEmail;
                    }
                }
            }
            return result;
        }
        
        /// <summary>
        /// Checks the sso and status settings.
        /// </summary>
        /// <param name="isSso">if set to <c>true</c> then sso user.</param>
        /// <param name="dr">The dr.</param>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns true if valid user; otherwise false.
        /// </returns>
        private static bool CheckSsoAndStatusSettings(bool isSso, DataRow dr, UserVerificationResult result)
        {
            var userStatus = dr.Field<string>("Status");
            var isSsoPasswordGenerated = dr.Field<bool?>("IsSsoPasswordGenerated") ?? false;
            var allowSelfService = dr.Field<bool?>("AllowSelfService") ?? false;
            var ignoreSso = dr.Field<bool?>("IsIgnoreSSO") ?? false;
            if (string.Equals(userStatus, UserStatusCode.Unconfirmed, StringComparison.OrdinalIgnoreCase))
            {
                result.Status = AuthenticationStatus.NotConfirmed;
                return false;
            }
            if (!isSso && string.Equals(dr.Field<string>("SubscriptionType"), SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && !ignoreSso)
            {
                var ssoPasswordGeneration = dr.Field<string>("SSOPasswordGeneration");
                var isAllowUserLevelPasswordGeneration = dr.Field<bool?>("IsAllowUserLevelPasswordGeneration") ?? false;
                var companySsoStatus = dr.Field<bool?>("CompanySSOStatus") ?? false;
                if (isSsoPasswordGenerated && IsAllowPasswordGeneration(ssoPasswordGeneration, isAllowUserLevelPasswordGeneration))
                {
                    var lastLogOnBySso = dr.Field<DateTime?>("LastLogOnBySso");
                    var ssoAccountValidatedOn = dr.Field<DateTime?>("SsoAccountValidatedOn");
                    DateTime? validationDate = GetSsoAccountValidationDate(lastLogOnBySso, ssoAccountValidatedOn);

                    if (!dr.Field<bool>("IsExcludeUserFromDeactivation") && !(validationDate.HasValue && DateTime.UtcNow.Subtract(validationDate.Value.ToUniversalTime()).TotalDays <= ConfigurationParameter.SsoUserAccountValidationDays))
                    {
                        result.IsBypassSso = true;
                        result.Status = string.Equals(userStatus, UserStatusCode.Deactivated, StringComparison.OrdinalIgnoreCase) ? AuthenticationStatus.UserDeactivated : AuthenticationStatus.SsoAccountValidationRequired;
                        return false;
                    }
                }
                else if (companySsoStatus && !allowSelfService)
                {
                    result.Status = AuthenticationStatus.InvalidPassword;
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Gets the sso account validation date.
        /// </summary>
        /// <param name="lastLogOnBySso">The last log on by sso.</param>
        /// <param name="ssoAccountValidatedOn">The sso account validated on.</param>
        /// <returns>
        /// Returns validation date
        /// </returns>
        private static DateTime? GetSsoAccountValidationDate(DateTime? lastLogOnBySso, DateTime? ssoAccountValidatedOn)
        {
#pragma warning disable S3358 // Ternary operators should not be nested
            return lastLogOnBySso.HasValue && ssoAccountValidatedOn.HasValue
                                    ? lastLogOnBySso.Value > ssoAccountValidatedOn.Value ? lastLogOnBySso : ssoAccountValidatedOn
                                    : lastLogOnBySso.HasValue ? lastLogOnBySso : ssoAccountValidatedOn;
#pragma warning restore S3358 // Ternary operators should not be nested
        }

        /// <summary>
        /// Updates the invalid log on count.
        /// </summary>
        /// <param name="userVerificationRequest">The user verification request.</param>
        /// <param name="dr">The dr.</param>
        /// <param name="result">The result.</param>
        private void UpdateInvalidLogOnCount(UserVerificationRequest userVerificationRequest, DataRow dr, UserVerificationResult result)
        {
            var user = new LI.Data.Entity.AppUser
            {
                Email = userVerificationRequest.EmailAddress,
                AlternativeUserID = userVerificationRequest.AlternativeUserId
            };
            var userStatus = dr.Field<string>("Status");
            var isSsoPasswordGenerated = dr.Field<bool?>("IsSsoPasswordGenerated") ?? false;
            var allowSelfService = dr.Field<bool?>("AllowSelfService") ?? false;
            var ignoreSso = dr.Field<bool?>("IsIgnoreSSO") ?? false;
            var invalidLogOnCount = dr.Field<int?>("InvLogonCount") ?? 0;
            if (userVerificationRequest.IsSso || (string.Equals(dr.Field<string>("SubscriptionType"), SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && !ignoreSso && !isSsoPasswordGenerated && !allowSelfService))
            {
                //No need to block the sso user
                result.Status = AuthenticationStatus.InvalidPassword;
            }
            else
            {
                if (invalidLogOnCount == 2 || (invalidLogOnCount >= 3 && string.Equals(userStatus, UserStatusCode.Valid, StringComparison.OrdinalIgnoreCase)))
                {
                    user.InvLogOnCount = invalidLogOnCount + 1;
                    _authenticationUnitOfWork.AppUserRepository.BlockUser(user, userVerificationRequest.UseAlternativeUserIdentification);
                    result.Status = AuthenticationStatus.UserBlocked;
                }
                else
                {
                    user.InvLogOnCount = invalidLogOnCount + 1;
                    _authenticationUnitOfWork.AppUserRepository.UpdateInvalidLogOnCount(user, userVerificationRequest.UseAlternativeUserIdentification);
                    var blockedOnDate = dr.Field<DateTime?>("BlockedOnDate");
#pragma warning disable S3358 // Ternary operators should not be nested
                    result.Status = string.Equals(userStatus, UserStatusCode.Released, StringComparison.OrdinalIgnoreCase) && blockedOnDate.HasValue
                        ? AuthenticationStatus.NewPasswordSent
                        : string.Equals(userStatus, UserStatusCode.Blocked, StringComparison.OrdinalIgnoreCase)
                            ? AuthenticationStatus.UserAlreadyBlocked
                            : AuthenticationStatus.InvalidPassword;
#pragma warning restore S3358 // Ternary operators should not be nested
                }
            }
        }

        /// <summary>
        /// Validates the contract.
        /// </summary>
        /// <param name="userStartDate">The user start date.</param>
        /// <param name="companyStartDate">The company start date.</param>
        /// <param name="userEndDate">The user end date.</param>
        /// <param name="companyEndDate">The company end date.</param>
        /// <returns>
        /// Returns contract status
        /// </returns>
        private static string ValidateContract(DateTime? userStartDate, DateTime? companyStartDate, DateTime? userEndDate, DateTime? companyEndDate)
        {
            DateTime? finalStartDate;
            DateTime? finalEndDate;
            var isUserStartDate = false;
            var isUserEndDate = false;
            var status = string.Empty;
            if (!userStartDate.HasValue || (companyStartDate.HasValue && userStartDate.Value < companyStartDate.Value))
            {
                finalStartDate = companyStartDate;
            }
            else
            {
                finalStartDate = userStartDate;
                isUserStartDate = true;
            }
            if (!userEndDate.HasValue || (companyEndDate.HasValue && userEndDate.Value > companyEndDate.Value))
            {
                finalEndDate = companyEndDate;
            }
            else
            {
                finalEndDate = userEndDate;
                isUserEndDate = true;
            }
            if (finalStartDate.HasValue && DateTime.UtcNow.Subtract(finalStartDate.Value.ToUniversalTime()).TotalMinutes < 0)
            {
                status = isUserStartDate ? AuthenticationStatus.UserContractNotStarted : AuthenticationStatus.CompanyContractNotStarted;
            }
            else if (finalEndDate.HasValue && finalEndDate.Value.Subtract(DateTime.Now.Date).TotalDays < 0)
            {
                status = isUserEndDate ? AuthenticationStatus.UserContractExpired : AuthenticationStatus.CompanyContractExpired;
            }
            return status;
        }

        /// <summary>
        /// Determines whether the specified sso password generation is allow password generation.
        /// </summary>
        /// <param name="ssoPasswordGeneration">The sso password generation.</param>
        /// <param name="isAllowUserLevelPasswordGeneration">if set to <c>true</c> is allow user level password generation.</param>
        /// <returns>
        ///   <c>true</c> if the specified sso password generation is allow password generation; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsAllowPasswordGeneration(string ssoPasswordGeneration, bool isAllowUserLevelPasswordGeneration)
        {
            return string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.Company, StringComparison.OrdinalIgnoreCase) || (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.User, StringComparison.OrdinalIgnoreCase) && isAllowUserLevelPasswordGeneration);
        }

        /// <summary>
        /// Processes the valid user status.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void ProcessValidUserStatus(UserVerificationResult userData, AuthenticationRequest request, UserAuthenticationResponse response)
        {
            if (userData != null)
            {
                _authenticationUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                switch (userData.UserStatus)
                {
                    case UserStatusCode.Released:
                    case UserStatusCode.Valid:
                        _authenticationUnitOfWork.AppUserRepository.UpdateLogOnData(new LI.Data.Entity.AppUser { UserID = userData.UserId, ActiveStatus = UserActiveStatusCode.ActiveRegular }, request.UpdateLogOnCount.HasValue && request.UpdateLogOnCount.Value);
                        response.AuthenticateUser = new AppUser
                        {
                            UserId = userData.UserId,
                            CompanyId = userData.CompanyId,
                            Email = userData.EmailAddress,
                            FullName = userData.FullName,
                            Department = userData.Department,
                            FunctionArea = userData.FunctionArea,
                            UserStatus = userData.UserStatus
                        };
                        var subSiteSelectionResult = CheckSiteSelection(userData.UserId);
                        if (subSiteSelectionResult != null)
                        {
                            response.HasAccessOnSubSite = subSiteSelectionResult.HasAccess;
                            response.SiteCode = subSiteSelectionResult.SiteCode;
                            response.IsSiteSelection = subSiteSelectionResult.ShowSiteSelectionOption;
                        }
                        response.IsValid = true;
                        if (string.Equals(userData.UserStatus, UserStatusCode.Released, StringComparison.OrdinalIgnoreCase))
                        {
                            response.IsFirstTimeLogOn = !userData.LastLogOn.HasValue && !userData.CurrentLogOn.HasValue;
                            response.Status = ResponseStatus.Unblocked;
                        }
                        else
                        {
                            response.Status = ResponseStatus.Valid;
                        }
                        LogSecurityEvent(new SecurityLog { EventId = EventType.LogOnSuccess, UserId = userData.UserId, CompanyId = userData.CompanyId, Remark = request.EmailAddress });
                        if(userData.FirstLogOn == null)
                        {
                            _authenticationUnitOfWork.AppUserRepository.UpdateFirstLogOnDate(userData.UserId);
                        }
                        break;
                    case UserStatusCode.Blocked:
                        response.IsValid = false;
                        response.Status = ResponseStatus.AccountBlocked;
                        LogSecurityEvent(new SecurityLog { EventId = EventType.LogOnFailed, UserId = userData.UserId, CompanyId = userData.CompanyId, Remark = request.EmailAddress });
                        break;
                    case UserStatusCode.Deactivated:
                        response.IsValid = false;
                        if (userData.IsAllowSelfService)
                        {
                            SendSelfServiceReactivationMail(userData, request);
                            response.Status = ResponseStatus.ReactivationMailSent;
                        }
                        else
                        {
                            response.Status = ResponseStatus.AccountDeactivated;
                        }
                        LogSecurityEvent(new SecurityLog { EventId = EventType.LogOnFailed, UserId = userData.UserId, CompanyId = userData.CompanyId, Remark = request.EmailAddress });
                        break;
                }
            }
        }

        /// <summary>
        /// Processes the blocked user status.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void ProcessBlockedUserStatus(UserVerificationResult userData, AuthenticationRequest request, UserAuthenticationResponse response)
        {
            response.IsValid = false;
            response.Status = ResponseStatus.InvalidUserNamePassword;
            if (userData != null && userData.UserId > 0)
            {
                LogSecurityEvent(new SecurityLog { EventId = EventType.AccountBlocked, UserId = userData.UserId, CompanyId = userData.CompanyId, Remark = request.EmailAddress });
                if (!string.IsNullOrWhiteSpace(userData.EmailAddress))
                {
                    var cultureCode = _userDetailProvider.GetLanguage(userData.UserId);
                    var url = string.Format(CultureInfo.InvariantCulture, "{0}?src={1}&tk={2}&u={3}", request.UnblockUserLink, CryptoServiceProvider.GetSHA512Hash(userData.EmailAddress).ToUrlEncode(), CryptoServiceProvider.EncryptAES(userData.UserId.ToString(CultureInfo.InvariantCulture)).ToUrlEncode(), CryptoServiceProvider.EncryptAES(Guid.NewGuid().ToString()).ToUrlEncode());
                    var templatePlaceHolders = new Dictionary<string, string> { { Placeholder.GenerateNewPasswordUrl, url } };
                    _mailManager.UiCultureCode = !string.IsNullOrWhiteSpace(cultureCode) ? cultureCode : UiCultureCode;
                    _mailManager.TemplateKey = Template.UserBlockPassword;
                    _mailManager.TemplatePlaceholders = templatePlaceHolders;
                    _mailManager.GlobalPlaceholders = request.EmailTemplateData?.GlobalPlaceholders;
                    _mailManager.SetTemplate();
                    var mailData = new MailData
                    {
                        FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                        FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                        IsHtmlBody = true,
                        ToEmail = userData.EmailAddress
                    };
                    _mailManager.SendMail(mailData);
                    LogSecurityEvent(new SecurityLog { EventId = EventType.UserAccountBlockedAndNewPasswordGenerated, UserId = userData.UserId, CompanyId = userData.CompanyId, Remark = request.EmailAddress });
                    var notificationSetting = _authenticationUnitOfWork.AppUserRepository.GetBlockNotificationSetting(userData.UserId);
                    if (notificationSetting != null && notificationSetting.IsMailtoAdmins && notificationSetting.SendBlockNotification.HasValue && notificationSetting.SendBlockNotification.Value)
                    {
                        var adminUsers = _authenticationUnitOfWork.AppUserRepository.GetCompanyAdminEmailDetailsByUserEmail(userData.EmailAddress);
                        if (adminUsers != null && adminUsers.Count > 0)
                        {
                            var adminEmailAddresses = adminUsers.Where(x => ((x.IsEmailVerified.HasValue && x.IsEmailVerified.Value) || !x.UseAlternativeUserIdentification) && !string.IsNullOrWhiteSpace(x.Email)).Select(x => x.Email).ToList();
                            if (adminEmailAddresses.Count > 0)
                            {
                                templatePlaceHolders = new Dictionary<string, string> { { Placeholder.UserEmail, userData.EmailAddress } };
                                _mailManager.TemplateKey = Template.UserAccountBlockedAdminNotification;
                                _mailManager.TemplatePlaceholders = templatePlaceHolders;
                                _mailManager.GlobalPlaceholders = request.EmailTemplateData?.GlobalPlaceholders;
                                _mailManager.SetTemplate();
                                mailData = new MailData
                                {
                                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                                    IsHtmlBody = true,
                                    ToEmail = string.Join(",", adminEmailAddresses)
                                };
                                _mailManager.SendMail(mailData);
                            }
                        }
                    }
                }
                response.Status = ResponseStatus.AccountBlocked;
            }
        }

        /// <summary>
        /// Sends the self service reactivation mail.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="request">The request.</param>
        private void SendSelfServiceReactivationMail(UserVerificationResult userData, AuthenticationRequest request)
        {
            var queryStrings = new Dictionary<string, string>
            {
                {"id", CryptoServiceProvider.EncryptAES(userData.UserId.ToString(CultureInfo.InvariantCulture)).ToUrlEncode()},
                {"token", CryptoServiceProvider.EncryptAES(Guid.NewGuid().ToString()).ToUrlEncode()},
                {"from", "reactivate"},
                {"timestamp", CryptoServiceProvider.EncryptAES(DateTime.Now.ToString(CultureInfo.InvariantCulture)).ToUrlEncode()}
            };
            var url = string.Format(CultureInfo.InvariantCulture, "{0}?{1}", request.SelfServiceLink, QueryStringValidator.GetQueryStringWithChecksum(queryStrings));
            var cultureCode = _userDetailProvider.GetLanguage(userData.UserId);
            var templatePlaceHolders = new Dictionary<string, string> { { Placeholder.SelfServiceReactivationLink, url } };
            _mailManager.UiCultureCode = !string.IsNullOrWhiteSpace(cultureCode) ? cultureCode : UiCultureCode;
            _mailManager.TemplateKey = Template.SelfServiceReactivationLink;
            _mailManager.TemplatePlaceholders = templatePlaceHolders;
            _mailManager.GlobalPlaceholders = request.EmailTemplateData?.GlobalPlaceholders;
            _mailManager.SetTemplate();
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = userData.EmailAddress
            };
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Checks the site selection.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Sub site selection result
        /// </returns>
        private SubSiteSelectionResult CheckSiteSelection(int userId)
        {
            var result = new SubSiteSelectionResult
            {
                HasAccess = true
            };
            var lastSubSiteUsed = _authenticationUnitOfWork.UserPreferencesRepository.GetLastUsedSubSite(userId);
            var accessibleSubSites = _authenticationUnitOfWork.CompanySiteAccessRepository.GetAccessibleSitesForUser(userId);
            if (lastSubSiteUsed != null)
            {
                result.SiteCode = lastSubSiteUsed.Code;
                if (accessibleSubSites != null && accessibleSubSites.Count > 0)
                {
                    if (!accessibleSubSites.Any(x => string.Equals(x.Code, lastSubSiteUsed.Code, StringComparison.OrdinalIgnoreCase)))
                    {
                        if (accessibleSubSites.Count == 1)
                        {
                            result.SiteCode = accessibleSubSites.First().Code;
                        }
                        else
                        {
                            result.ShowSiteSelectionOption = true;
                            result.HasAccess = false;
                        }
                    }
                }
                else
                {
                    result.ShowSiteSelectionOption = true;
                    result.HasAccess = false;
                }
            }
            else
            {
                if (accessibleSubSites != null && accessibleSubSites.Count == 1)
                {
                    result.SiteCode = accessibleSubSites.First().Code;
                }
                else
                {
                    result.ShowSiteSelectionOption = true;
                }
            }
            return result;
        }
        
        /// <summary>
        /// Logs the security event.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void LogSecurityEvent(SecurityLog logData)
        {
            logData.Timestamp = DateTime.Now;
            logData.SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            _logger.LogSecurity(logData);
        }

        /// <summary>
        /// Sets the sso detail in response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="customerSsoDetail">The customer sso detail.</param>
        private static void SetSsoDetailInResponse(SsoAuthenticationResult response, CustomerSSODetailDTO customerSsoDetail)
        {
            response.IsStartSso = true;
            response.PartnerIdPid = customerSsoDetail.PartnerIdPID;
            response.ServerDetailType = customerSsoDetail.ServerDetailType;
            response.FullSsoUrl = customerSsoDetail.FullSSOURL;
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User verification result
        /// </returns>
        private UserVerificationResult GetUserDetails(AutoLogOnRequest request)
        {
            UserVerificationResult result = null;
            if (request != null)
            {
                _authenticationUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                DataSet data = null;
                if (request.IsLogOnCookieBased)
                {
                    if (request.UserId.HasValue && request.UserId.Value > 0)
                    {
                        data = _authenticationUnitOfWork.AppUserRepository.GetUserDetails(new LI.Data.Entity.AppUser { UserID = request.UserId.Value }, false);
                    }
                }
                else
                {
                    var user = new LI.Data.Entity.AppUser
                    {
                        Email = request.EmailAddress,
                        AlternativeUserID = request.AlternativeUserId
                    };
                    data = _authenticationUnitOfWork.AppUserRepository.GetUserDetails(user, request.UseAlternativeUserId);
                }
                if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
                {
                    var dr = data.Tables[0].Rows[0];
                    result = new UserVerificationResult
                    {
                        UserId = dr.Field<int>("UserId"),
                        CompanyId = dr.Field<int>("CompID"),
                        EmailAddress = dr.Field<string>("Email"),
                        FullName = dr.Field<string>("FullName"),
                        Department = dr.Field<string>("Department"),
                        FunctionArea = dr.Field<string>("FunctionArea"),
                        Telephone = dr.Field<string>("Telephone"),
                        SamlSubject = dr.Field<string>("SAMLSubject"),
                        UserStatus = dr.Field<string>("Status"),
                        IsSsoPasswordGenerated = dr.Field<bool?>("IsSsoPasswordGenerated") ?? false,
                        IsAllowUserLevelPasswordGeneration = dr.Field<bool?>("IsAllowUserLevelPasswordGeneration") ?? false,
                        SsoPasswordGeneration = dr.Field<string>("SSOPasswordGeneration"),
                        AlternativeUserId = dr.Field<string>("AlternativeUserID"),
                        AffiliationType = dr.Field<string>("AffiliationType")
                    };
                }
            }
            return result;
        }

        /// <summary>
        /// Validates the sso log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        private string ValidateSsoLogOn(AutoLogOnRequest request)
        {
            var responseStatus = string.Empty;
            var userVerificationRequest = new UserVerificationRequest { IsSso = true, EmailAddress = request.EmailAddress };
            if (request.UseAlternativeUserId && !string.IsNullOrWhiteSpace(request.AlternativeUserId))
            {
                userVerificationRequest.UseAlternativeUserIdentification = true;
                userVerificationRequest.AlternativeUserId = request.AlternativeUserId;
            }
            var userData = ValidateUser(userVerificationRequest);
            var status = userData != null && !string.IsNullOrWhiteSpace(userData.Status) ? userData.Status : string.Empty;
            var remark = !string.IsNullOrWhiteSpace(request.EmailAddress) ? $"EmailAddress={request.EmailAddress}" : $"AlternativeUserId={request.AlternativeUserId ?? string.Empty}";
            if (string.Equals(status, AuthenticationStatus.ValidUser, StringComparison.OrdinalIgnoreCase))
            {
                if (userData != null)
                {
                    if (string.Equals(userData.UserStatus, UserStatusCode.Blocked, StringComparison.OrdinalIgnoreCase))
                    {
                        responseStatus = ResponseStatus.AccountBlocked;
                        LogSecurityEvent(new SecurityLog { EventId = EventType.SsoUnsuccessLogOn, UserId = userData.UserId, CompanyId = userData.CompanyId, Remark = remark });
                    }
                    else if (!request.IsLogOnCookieBased)
                    {
                        if(userData.FirstLogOn == null)
                        {
                            _authenticationUnitOfWork.AppUserRepository.UpdateFirstLogOnDate(userData.UserId);
                        }
                        LogSecurityEvent(new SecurityLog { EventId = EventType.SsoSuccessLogOn, UserId = userData.UserId, CompanyId = userData.CompanyId, Remark = remark });
                    }
                }
            }
            else
            {

                LogSecurityEvent(new SecurityLog { EventId = EventType.SsoUnsuccessLogOn, UserId = userData?.UserId, CompanyId = userData?.CompanyId, Remark = $"{remark} STATUS={status}" });
                responseStatus = _statusMapping.ContainsKey(status) ? _statusMapping[status] : ResponseStatus.InvalidUserNamePassword;
            }
            return responseStatus;
        }

        /// <summary>
        /// Changes the status to valid.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="isUniversityCompany">if set to <c>true</c> company is university.</param>
        private void ChangeStatusToValid(UserVerificationResult result, bool isUniversityCompany)
        {
            if (string.Equals(result.UserStatus, UserStatusCode.Deactivated, StringComparison.OrdinalIgnoreCase))
            {
                //Re-activate deactivated account
                _authenticationUnitOfWork.AppUserRepository.ActivateUsers(new List<int> { result.UserId }, UserStatusCode.Valid);
                LogSecurityEvent(new SecurityLog { EventId = EventType.SsoUserAccountActivated, UserId = result.UserId, CompanyId = result.CompanyId });
            }

            if (string.Equals(result.UserStatus, UserStatusCode.Released, StringComparison.OrdinalIgnoreCase) && !(isUniversityCompany || (IsAllowPasswordGeneration(result.SsoPasswordGeneration, result.IsAllowUserLevelPasswordGeneration) && result.IsSsoPasswordGenerated)))
            {
                //For University, Status='U' matters (will invoke terms/conditions page)
                //For those user who never generated password, Update status to V otherwise it always remain U
                _authenticationUnitOfWork.AppUserRepository.UpdateUserStatusByUserId(result.UserId, UserStatusCode.Valid);
            }
        }

        /// <summary>
        /// Synchronizes the user data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="result">The result.</param>
        private void SyncUserData(AutoLogOnRequest request, UserVerificationResult result)
        {
            if (request.IsSyncRequired)
            {
                var updateData = false;
                var adjustRights = false;
                var updateAffiliationType = false;
                var oldDepartment = !string.IsNullOrWhiteSpace(result.Department) ? result.Department.Trim() : string.Empty;
                var user = new LI.Data.Entity.AppUser
                {
                    UserID = result.UserId
                };
                if (string.IsNullOrWhiteSpace(request.FullName))
                {
                    if (string.IsNullOrWhiteSpace(result.FullName) && !string.IsNullOrWhiteSpace(result.EmailAddress))
                    {
                        user.FullName = result.EmailAddress;
                        updateData = true;
                    }
                }
                else if (!string.Equals(request.FullName, result.FullName, StringComparison.Ordinal))
                {
                    user.FullName = request.FullName;
                    updateData = true;
                }

                if (!string.IsNullOrWhiteSpace(request.Department) && !string.Equals(request.Department.Trim(), oldDepartment, StringComparison.Ordinal))
                {
                    user.Department = request.Department.Trim();
                    result.Department = user.Department;
                    updateData = true;
                    adjustRights = true;
                }
                if (!string.IsNullOrWhiteSpace(request.Telephone) && !string.Equals(request.Telephone, result.Telephone, StringComparison.Ordinal))
                {
                    user.Telephone = request.Telephone.Trim();
                    result.Telephone = user.Telephone;
                    updateData = true;
                }
                if (!string.IsNullOrWhiteSpace(request.Subject) && !string.Equals(request.Subject, result.SamlSubject, StringComparison.Ordinal))
                {
                    user.SAMLSubject = request.Subject;
                    result.SamlSubject = user.SAMLSubject;
                    updateData = true;
                }
                if (!string.IsNullOrWhiteSpace(request.FunctionArea) && !string.Equals(request.FunctionArea, result.FunctionArea, StringComparison.Ordinal))
                {
                    user.FunctionArea = request.FunctionArea.Trim();
                    result.FunctionArea = user.FunctionArea;
                    updateData = true;
                }
                if (!string.IsNullOrWhiteSpace(request.Subject) && ((request.IsUniversityCompany && !request.UseAlternativeUserId) || (request.UseAlternativeUserId && string.IsNullOrWhiteSpace(result.AlternativeUserId))))
                {
                    //Set AlternativeUserId if it is empty and UseAlternativeUserId=ON
                    //Company is a university company but doesn't use alternative user
                    var alternativeUserId = _userManagement.GetAlternateUserId(request.Subject, result.CompanyId);
                    if (!string.IsNullOrWhiteSpace(alternativeUserId))
                    {
                        user.AlternativeUserID = alternativeUserId;
                        updateData = true;
                    }
                }
                if (!string.Equals(request.EducationPersonAffiliation, result.AffiliationType, StringComparison.Ordinal))
                {
                    user.AffiliationType = request.EducationPersonAffiliation.Trim();
                    result.AffiliationType = user.AffiliationType;
                    updateData = true;
                    updateAffiliationType = true;
                }
                if (updateData)
                {
                    _authenticationUnitOfWork.AppUserRepository.UpdateDetailForSso(user, updateAffiliationType);
                }
                AdjustDossierAndAlert(result, adjustRights, user, oldDepartment);
                if (!string.IsNullOrWhiteSpace(user.FullName))
                {
                    result.FullName = user.FullName;
                }
            }
        }

        /// <summary>
        /// Adjusts the dossier and alert.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="adjustRights">if set to <c>true</c> adjust rights.</param>
        /// <param name="user">The user.</param>
        /// <param name="oldDepartment">The old department.</param>
        private void AdjustDossierAndAlert(UserVerificationResult result, bool adjustRights, LI.Data.Entity.AppUser user, string oldDepartment)
        {
            if (adjustRights)
            {
                var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
                {
                    IsNew = false,
                    UserId = result.UserId,
                    CompanyId = result.CompanyId,
                    DepartmentName = string.IsNullOrWhiteSpace(user.Department) ? "- Geen -" : user.Department,
                    OldDepartmentName = string.IsNullOrWhiteSpace(oldDepartment) ? "- Geen -" : oldDepartment,
                    IsEditWithMove = false
                };
                _userManagement.AdjustDossierAndAlert(dependencyAdjustmentInfo);
            }
        }

        /// <summary>
        /// Saves the extra sso data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="samlExtraData">The saml extra data.</param>
        private void SaveExtraSsoData(int userId, IDictionary<string, string> samlExtraData)
        {
            _authenticationUnitOfWork.AppUserExtraDataRepository.DeleteByUserId(userId);

            if (samlExtraData != null && samlExtraData.Count > 0)
            {
                var data = new List<AppUser_ExtraData>();
                foreach (var item in samlExtraData)
                {
#pragma warning disable S4158 // Empty collections should not be accessed or iterated
                    if (!string.IsNullOrWhiteSpace(item.Key) && !string.IsNullOrWhiteSpace(item.Value) && !data.Exists(x => string.Equals(x.FieldName, item.Key, StringComparison.OrdinalIgnoreCase)))
                    {
                        data.Add(new AppUser_ExtraData
                        {
                            UserID = userId,
                            FieldName = item.Key,
                            FieldValue = item.Value
                        });
                    }
#pragma warning restore S4158 // Empty collections should not be accessed or iterated
                }
                _authenticationUnitOfWork.AppUserExtraDataRepository.AddRange(data);
            }
        }

        /// <summary>
        /// Updates the user data on log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="activeStatusCode">The active status code.</param>
        /// <param name="isSsoLogOn">if set to <c>true</c> if sso log on.</param>
        /// <param name="updateLogOnCount">if set to <c>true</c> if update logOn count.</param>
        private void UpdateUserDataOnLogOn(int userId, string activeStatusCode, bool isSsoLogOn, bool updateLogOnCount)
        {
            _authenticationUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var user = new LI.Data.Entity.AppUser
            {
                UserID = userId,
                ActiveStatus = activeStatusCode
            };
            if (isSsoLogOn)
            {
                user.LastLogOnBySso = DateTime.Now;
            }
            _authenticationUnitOfWork.AppUserRepository.UpdateLogOnData(user, updateLogOnCount);
        }

        #endregion
    }
}
