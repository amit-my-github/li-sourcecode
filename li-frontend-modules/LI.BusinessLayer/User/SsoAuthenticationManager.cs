using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Sso authentication manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISsoAuthenticationManager" />
    public class SsoAuthenticationManager : BusinessBase, ISsoAuthenticationManager
    {
        #region Member variables

        /// <summary>
        /// The authentication unit of work
        /// </summary>
        private readonly IAuthenticationUnitOfWork _authenticationUnitOfWork;

        /// <summary>
        /// The authentication manager
        /// </summary>
        private readonly IAuthenticationManager _authenticationManager;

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
        /// The user management
        /// </summary>
        private readonly IUserManagement _userManagement;

        /// <summary>
        /// The status mapping
        /// </summary>
        private readonly Dictionary<string, string> _statusMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {ResponseStatus.Failure, ResponseStatus.SsoUserNewAccountFailure},
            {ResponseStatus.Duplicate, ResponseStatus.SsoUserExists},
            {ResponseStatus.InvalidDate, ResponseStatus.SsoContractDateCheckFail},
            {ResponseStatus.InvalidStartDate, ResponseStatus.SsoContractDateCheckFail},
            {ResponseStatus.InvalidEndDate, ResponseStatus.SsoContractDateCheckFail}
        };

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SsoAuthenticationManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="authenticationManager">The authentication manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="userManagement">The user management.</param>
        /// <param name="authenticationUnitOfWork">The authentication unit of work.</param>
        public SsoAuthenticationManager(string subSiteCode, IAuthenticationManager authenticationManager, ILogger logger, ISubSiteInformation subSiteInformation, IMailManager mailManager, IUserManagement userManagement, IAuthenticationUnitOfWork authenticationUnitOfWork)
        {
            _authenticationManager = authenticationManager;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _mailManager = mailManager;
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
            _authenticationManager.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _userManagement.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _authenticationManager.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _userManagement.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Authenticates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns authentication response
        /// </returns>
        public SsoAuthenticationResponse Authenticate(SsoAuthenticationRequest request)
        {
            var response = new SsoAuthenticationResponse();
            if (request != null && !string.IsNullOrWhiteSpace(request.CompanyCode) && !string.IsNullOrWhiteSpace(request.Subject))
            {
                var ssoData = GetSsoData(request, out bool isIpRecognized);
                if (ssoData == null || !ssoData.IsSsoCompany || !ssoData.CompanyId.HasValue || ssoData.CompanyId.Value == 0)
                {
                    response.IsValid = false;
                    response.Status = ResponseStatus.SsoUnknownCompany;
                    return response;
                }
                response.IsIpRecognition = isIpRecognized;
                response.IsUniversityCompany = ssoData.IsUniversity;
                var alternativeUserId = string.Empty;
                if (ssoData.UseAlternativeUserIdentification)
                {
                    alternativeUserId = $"{request.Subject.Trim()}@{request.CompanyCode.Trim()}";
                    response.UseAlternativeUserId = true;
                    response.AlternativeUserId = alternativeUserId;
                }
                else if (!IsValidSsoFields(request, response))
                {
                    return response;
                }

                if (IsUserExist(request.Email, ssoData.UseAlternativeUserIdentification, alternativeUserId))
                {
                    response.IsUserExist = true;
                    response.IsValid = true;
                    response.Email = request.Email;
                    response.UseAlternativeUserId = ssoData.UseAlternativeUserIdentification;
                    response.AlternativeUserId = alternativeUserId;
                    return response;
                }
                return ProcessNewSsoUser(request, ssoData, alternativeUserId, isIpRecognized, response);
            }
            response.IsValid = false;
            response.Status = ResponseStatus.SsoMandatoryFieldsMissing;
            return response;
        }

        /// <summary>
        /// Processes the new sso user.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="ssoData">The sso data.</param>
        /// <param name="alternativeUserId">The alternative user identifier.</param>
        /// <param name="isIpRecognized">if set to <c>true</c> then ip recognized.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns Sso authentication response
        /// </returns>
        private SsoAuthenticationResponse ProcessNewSsoUser(SsoAuthenticationRequest request, SsoData ssoData, string alternativeUserId, bool isIpRecognized, SsoAuthenticationResponse response)
        {
            var companyId = ssoData.CompanyId ?? 0;
            var customerSsoDetail = _authenticationUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyId);
            if (customerSsoDetail != null)
            {
                var companyName = _authenticationUnitOfWork.CompanyRepository.GetCompanyNameById(companyId);
                if (!HasValidSsoSettings(request, ssoData, alternativeUserId, response, customerSsoDetail, companyName, companyId))
                {
                    return response;
                }

                if ((ssoData.IsUniversity || ssoData.UseAlternativeUserIdentification) && !request.TermsAccepted)
                {
                    response.IsRedirect = true;
                    response.Status = ResponseStatus.Redirect;
                    response.IsValid = true;
                    return response;
                }

                var status = CreateNewAccount(companyId, ssoData, request, alternativeUserId, isIpRecognized);
                if (!string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    response.IsValid = false;
                    response.Status = status;
                }
                else
                {
                    response.IsValid = true;
                    response.IsUserExist = false;
                    response.Email = (ssoData.IsUniversity || ssoData.UseAlternativeUserIdentification) && !string.IsNullOrWhiteSpace(request.UniversityUserEmail) ? request.UniversityUserEmail.Trim() : request.Email;
                    response.UseAlternativeUserId = ssoData.UseAlternativeUserIdentification;
                    response.AlternativeUserId = alternativeUserId;
                }
                return response;
            }
            response.IsValid = false;
            response.Status = ResponseStatus.SsoUnknownCompany;
            return response;
        }

        /// <summary>
        /// Determines whether the specified request has valid sso settings.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="ssoData">The sso data.</param>
        /// <param name="alternativeUserId">The alternative user identifier.</param>
        /// <param name="response">The response.</param>
        /// <param name="customerSsoDetail">The customer sso detail.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified request has valid sso settings; otherwise, <c>false</c>.
        /// </returns>
        private bool HasValidSsoSettings(SsoAuthenticationRequest request, SsoData ssoData, string alternativeUserId, SsoAuthenticationResponse response, CustomerSSODetailDTO customerSsoDetail, string companyName, int companyId)
        {
            if (!customerSsoDetail.AllowAutoAccCreation)
            {
                //Auto account creation is disabled for this company
                LogSecurityEvent(new SecurityLog { EventId = EventType.SsoAutoCreateNotAllowed, Remark = $"Auto creation of account is failed for company - {companyName}" });
                SendNotificationEmail(Core.Common.Constants.Template.SsOAutoAccountCreationNotAllowed, companyName, companyId, request);
                response.Status = ResponseStatus.SsoAutoAccountCreationNotAllowed;
                response.IsValid = false;
                return false;
            }

            if (!request.AllowAccountCreate)
            {
                //Auto account creation is not allowed to this user
                LogSecurityEvent(new SecurityLog { EventId = EventType.SsoAutoCreateNotAllowedToUser, Remark = $"Auto creation of account is failed for company - {companyName},  User - {(!string.IsNullOrWhiteSpace(request.Email) ? request.Email : alternativeUserId)}" });
                SendNotificationEmail(Core.Common.Constants.Template.SsOAutoAccountCreationNotAllowed, companyName, companyId, request);
                response.Status = ResponseStatus.SsoAutoAccountCreationNotAllowedToUser;
                response.IsValid = false;
                return false;
            }

            if (customerSsoDetail.CheckUserLimit && !CheckUserCountWithLimit(companyId))
            {
                LogSecurityEvent(new SecurityLog { EventId = EventType.SsoUserLimitExceeded, Remark = $"Maximum user limit is exceeded for company - {companyName}" });
                SendNotificationEmail(Core.Common.Constants.Template.SsoMaxUserLimitReached, companyName, companyId, request);
                response.Status = ResponseStatus.SsoMaxUserExceeded;
                response.IsValid = false;
                return false;
            }

            if (ssoData.UseAlternativeUserIdentification && ssoData.ValidateEmailDomain)
            {
                var emailAddress = !string.IsNullOrWhiteSpace(request.UniversityUserEmail) ? request.UniversityUserEmail.Trim() : request.Email;
                if (!string.IsNullOrWhiteSpace(emailAddress))
                {
                    var emailRegex = new Regex(EmailAddressRegex.Default, RegexOptions.None, TimeSpan.FromSeconds(60));
                    if (!emailRegex.IsMatch(emailAddress))
                    {
                        response.Status = ResponseStatus.SsoEmailInvalid;
                        response.IsValid = false;
                        return false;
                    }

                    var mailAddress = new MailAddress(emailAddress.Trim());
                    var customerEmailSuffixes = _authenticationUnitOfWork.CustomerEmailSuffixRepository.GetCustomerEmailSuffixes(companyId);
                    if (customerEmailSuffixes != null && customerEmailSuffixes.Count > 0 && !customerEmailSuffixes.Any(x => !string.IsNullOrWhiteSpace(x.EmailSuffix) && string.Equals(x.EmailSuffix.Trim(), mailAddress.Host, StringComparison.OrdinalIgnoreCase)))
                    {
                        response.Status = ResponseStatus.SsoEmailDomainInvalid;
                        response.IsValid = false;
                        return false;
                    }
                }
            }
            if (ssoData.IsUniversity && IsPreventAlumniUserToCreateAccount(companyId, request.Subject, !string.IsNullOrWhiteSpace(request.UniversityUserEmail) ? request.UniversityUserEmail.Trim() : request.Email.Trim()))
            {
                //Auto creation of account is not allowed to already moved alumni company user's
                LogSecurityEvent(new SecurityLog { EventId = EventType.SsoAutoCreateNotAllowedToAlumniCompanyUser, Remark = $"Auto creation of account is failed for company - {companyName},  User - {(!string.IsNullOrWhiteSpace(request.UniversityUserEmail) ? request.UniversityUserEmail.Trim() : request.Email.Trim())} , Subject - {request.Subject}" });
                response.Status = ResponseStatus.SsoAutoCreateNotAllowedToAlumniCompanyUser;
                response.IsValid = false;
                return false;
            }
            return true;
        }

        /// <summary>
        /// Checks the user count with limit.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if within limit; otherwise false.
        /// </returns>
        private bool CheckUserCountWithLimit(int companyId)
        {
            var userCountDetails = _authenticationUnitOfWork.AppUserRepository.GetUserCountWithLimit(companyId);
            return userCountDetails != null && (userCountDetails.MaxUsers > userCountDetails.UserCount || string.Equals(userCountDetails.CompanyType, CompanyType.Government, StringComparison.Ordinal));
        }


        /// <summary>
        /// Determines whether to prevent alumni user to create an account or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="samlSubject">The saml subject.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        ///  Returns true when prevent account creation; otherwise false
        /// </returns>
        private bool IsPreventAlumniUserToCreateAccount(int companyId, string samlSubject, string email)
        {
            return _authenticationUnitOfWork.AppUserRepository.IsPreventAlumniUserToCreateAccount(companyId, samlSubject, email);
        }

        /// <summary>
        /// Sends the notification email.
        /// </summary>
        /// <param name="template">The template.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="request">The request.</param>
        private void SendNotificationEmail(string template, string companyName, int companyId, SsoAuthenticationRequest request)
        {
            var templatePlaceHolders = new Dictionary<string, string>
            {
                { Core.Common.Constants.Placeholder.CompanyName, companyName },
                { Core.Common.Constants.Placeholder.UserEmail, request.Email ?? string.Empty }
            };
            _mailManager.TemplateKey = template;
            _mailManager.TemplatePlaceholders = templatePlaceHolders;
            _mailManager.GlobalPlaceholders = request.EmailTemplateData?.GlobalPlaceholders;
            _mailManager.SetTemplate();
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                IsHtmlBody = true
            };
            List<string> adminEmailAddresses = null;
            if (_authenticationUnitOfWork.CompanyRepository.IsMailToCompanyAdminsEnabled(companyId))
            {
                var adminUsers = _authenticationUnitOfWork.AppUserRepository.GetCompanyAdminEmailDetailsById(companyId);
                if (adminUsers != null && adminUsers.Count > 0)
                {
                    adminEmailAddresses = adminUsers.Where(x => ((x.IsEmailVerified.HasValue && x.IsEmailVerified.Value) || !x.UseAlternativeUserIdentification) && !string.IsNullOrWhiteSpace(x.Email)).Select(x => x.Email).ToList();
                }
            }
            if (adminEmailAddresses != null && adminEmailAddresses.Count > 0)
            {
                mailData.ToEmail = string.Join(",", adminEmailAddresses);
                mailData.Cc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode);
            }
            else
            {
                mailData.ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode);
            }
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Determines whether the specified email address or alternativeUserId is user exist.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="useAlternativeUserIdentification">if set to <c>true</c> use alternative user identification.</param>
        /// <param name="alternativeUserId">The alternative user identifier.</param>
        /// <returns>
        ///   <c>true</c> if specified email address or alternativeUserId is user exist; otherwise, <c>false</c>.
        /// </returns>
        private bool IsUserExist(string emailAddress, bool useAlternativeUserIdentification, string alternativeUserId)
        {
            _authenticationUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return ((useAlternativeUserIdentification && !string.IsNullOrWhiteSpace(alternativeUserId)) || !string.IsNullOrWhiteSpace(emailAddress))
                   && _authenticationUnitOfWork.AppUserRepository.IsUserExist(new LI.Data.Entity.AppUser { Email = emailAddress, AlternativeUserID = alternativeUserId }, useAlternativeUserIdentification);
        }

        /// <summary>
        /// Determines whether the specified request has valid sso fields.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        ///   <c>true</c> if the specified request has valid sso fields; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidSsoFields(SsoAuthenticationRequest request, SsoAuthenticationResponse response)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.FullName))
            {
                response.IsValid = false;
                response.Status = ResponseStatus.SsoMandatoryFieldsMissing;
                return false;
            }
            var emailRegex = new Regex(EmailAddressRegex.Default, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (!emailRegex.IsMatch(request.Email.Trim()))
            {
                response.IsValid = false;
                response.Status = ResponseStatus.SsoEmailInvalid;
                return false;
            }
            return true;
        }

        /// <summary>
        /// Gets the sso data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="isIpRecognized">if set to <c>true</c> then ip recognized.</param>
        /// <returns>
        /// Returns Sso data
        /// </returns>
        private SsoData GetSsoData(SsoAuthenticationRequest request, out bool isIpRecognized)
        {
            isIpRecognized = false;
            var ssoData = _authenticationManager.DetectSsoByIpAddresses(request.IpAddresses, request.CompanyCode);
            if (ssoData == null || !ssoData.IsSsoCompany)
            {
                ssoData = _authenticationManager.DetectSsoByEmailAddress(request.Email, request.CompanyCode);
            }
            else
            {
                isIpRecognized = true;
            }
            return ssoData;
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
        /// Creates the new account.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoData">The sso data.</param>
        /// <param name="request">The request.</param>
        /// <param name="alternativeUserId">The alternative user identifier.</param>
        /// <param name="isIpRecognized">if set to <c>true</c> then ip recognized.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string CreateNewAccount(int companyId, SsoData ssoData, SsoAuthenticationRequest request, string alternativeUserId, bool isIpRecognized)
        {
            var userDetails = GetUserDetail(companyId, ssoData, request, isIpRecognized);
            if (ssoData.UseAlternativeUserIdentification && !string.IsNullOrWhiteSpace(alternativeUserId))
            {
                userDetails.AlternativeUserId = alternativeUserId;
                userDetails.UseAlternativeUserIdentification = true;
                if (string.IsNullOrWhiteSpace(userDetails.FullName))
                {
                    userDetails.FullName = alternativeUserId;
                }
            }
            if (ssoData.IsUniversity || ssoData.UseAlternativeUserIdentification)
            {
                //User may have changed email address from university detail page
                //Also, to check for duplication of email address, email address need to be passed in Add method
                //Note that, Add method checks email duplication just to prevent malicious efforts or unattended code flow 
                //Email duplication is already checked by university detail page itself as well
                if (!string.IsNullOrWhiteSpace(request.UniversityUserEmail))
                {
                    userDetails.Email = request.UniversityUserEmail.Trim();
                }
                if (!string.IsNullOrWhiteSpace(request.UniversityUserFullName))
                {
                    userDetails.FullName = request.UniversityUserFullName.Trim();
                }
            }

            var result = _userManagement.Add(userDetails);
            if (result?.UserId != null && result.UserId > 0 && string.Equals(result.ResponseStatus, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                if ((ssoData.IsUniversity || ssoData.UseAlternativeUserIdentification) && (!string.IsNullOrWhiteSpace(request.UniversityUserEmail) || !string.IsNullOrWhiteSpace(request.UniversityUserFullName)))
                {
                    SaveUniversityDetailForUser(result.UserId.Value, request.UniversityUserEmail, request.UniversityUserFullName);
                    if (ssoData.UseAlternativeUserIdentification && !string.IsNullOrWhiteSpace(alternativeUserId) && !string.IsNullOrWhiteSpace(request.UniversityUserEmail))
                    {
                        SendEmailVerificationMail(request, result.UserId.Value);
                    }
                }
                return ResponseStatus.Success;
            }
            return MapStatus(result?.ResponseStatus);
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoData">The sso data.</param>
        /// <param name="request">The request.</param>
        /// <param name="isIpRecognized">if set to <c>true</c> then ip recognized.</param>
        /// <returns>
        /// Returns User details
        /// </returns>
        private static UserDetails GetUserDetail(int companyId, SsoData ssoData, SsoAuthenticationRequest request, bool isIpRecognized)
        {
            var userDetails = new UserDetails
            {
                IsSso = true,
                CompanyId = companyId,
                FullName = !string.IsNullOrWhiteSpace(request.FullName) ? request.FullName.Trim() : request.Email,
                SamlSubject = request.Subject,
                Email = !string.IsNullOrWhiteSpace(request.Email) ? request.Email.Trim() : string.Empty,
                Status = UserStatusCode.Valid,
                MarkDeleted = DeleteStatus.No,
                ActiveStatus = isIpRecognized ? UserActiveStatusCode.ActiveSsoOffice : UserActiveStatusCode.ActiveSsoOutside,
                Department = !string.IsNullOrWhiteSpace(request.Department) ? request.Department.Trim() : string.Empty,
                FunctionArea = !string.IsNullOrWhiteSpace(request.FunctionArea) ? request.FunctionArea.Trim() : string.Empty,
                EducationPersonAffiliation = !string.IsNullOrWhiteSpace(request.EducationPersonAffiliation) ? request.EducationPersonAffiliation.Trim() : string.Empty,
                Telephone = request.Telephone,
                StartDate = DateTime.Now.Date,
                IsUniversityUser = ssoData.IsUniversity,
                IsAllowUserLevelPasswordGeneration = false
            };
            return userDetails;
        }

        /// <summary>
        /// Sends the email verification mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="userId">The user identifier.</param>
        private void SendEmailVerificationMail(SsoAuthenticationRequest request, int userId)
        {
            var token = CryptoServiceProvider.EncryptAES(userId.ToString(CultureInfo.InvariantCulture)).ToUrlEncode();
            var email = CryptoServiceProvider.EncryptAES(request.UniversityUserEmail).ToUrlEncode();
            var url = $"{request.BaseUrlForEmailVerification}?token={token}&email={email}";
            var templatePlaceholder = new Dictionary<string, string>
            {
                {Core.Common.Constants.Placeholder.EmailVerificationLink, url}
            };
            _mailManager.GlobalPlaceholders = request.EmailTemplateData?.GlobalPlaceholders;
            _mailManager.TemplatePlaceholders = templatePlaceholder;
            _mailManager.TemplateKey = Core.Common.Constants.Template.SsoEmailVerificationAlternateUserId;
            _mailManager.SetTemplate();
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                ToEmail = request.UniversityUserEmail,
                IsHtmlBody = true
            };
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Saves the university detail for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="universityUserEmail">The university user email.</param>
        /// <param name="universityUserFullName">Full name of the university user.</param>
        private void SaveUniversityDetailForUser(int userId, string universityUserEmail, string universityUserFullName)
        {
            _authenticationUnitOfWork.AppUserRepository.UpdateUniversityUserDetails(userId, !string.IsNullOrWhiteSpace(universityUserEmail) ? universityUserEmail.Trim() : string.Empty, !string.IsNullOrWhiteSpace(universityUserFullName) ? universityUserFullName.Trim() : string.Empty);
        }

        /// <summary>
        /// Maps the status.
        /// </summary>
        /// <param name="responseStatus">The response status.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string MapStatus(string responseStatus)
        {
            return !string.IsNullOrWhiteSpace(responseStatus) && _statusMapping.ContainsKey(responseStatus) ? _statusMapping[responseStatus] : ResponseStatus.SsoUserNewAccountFailure;
        }

        #endregion
    }
}
