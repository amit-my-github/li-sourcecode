using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AppUser = LI.Data.Entity.AppUser;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User management class
    /// </summary>
    public class UserManagement : BusinessBase, IUserManagement
    {
        #region Member variables

        /// <summary>
        /// The user detail parser
        /// </summary>
        private readonly IUserManagementParser _userManagementParser;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The user preferences manager
        /// </summary>
        private readonly IUserPreferencesManager _userPreferencesManager;

        /// <summary>
        /// The homepage template processor
        /// </summary>
        private readonly IHomepageTemplateProcessor _homepageTemplateProcessor;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private readonly IUserManagementUnitOfWork _userManagementUnitOfWork;

        /// <summary>
        /// The dependency adjustment for dossier, alert and custom-filter.
        /// </summary>
        private readonly IDependencyAdjustment _dependencyAdjustment;

        /// <summary>
        /// The authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The import user validator
        /// </summary>
        private readonly IImportUserValidator _importUserValidator;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private readonly IUserDetailProvider _userDetailProvider;

        /// <summary>
        /// The distributed cache client
        /// </summary>
        private readonly IDistributedCacheClient _distributedCacheClient;

        /// <summary>
        /// The session token cache key
        /// </summary>
        private const string SessionTokenCacheKey = "SessionToken_User_{0}";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="userManagementParser">The user management parser.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="userPreferencesManager">The user preferences manager.</param>
        /// <param name="homepageTemplateProcessor">The homepage template processor.</param>
        /// <param name="userManagementUnitOfWork">The user management unit of work.</param>
        /// <param name="dependencyAdjustment">The dependency adjustment.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="importUserValidator">The import user validator.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="userDetailProvider">The user detail provider.</param>
        /// <param name="distributedCacheClient">The distributed cache client.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public UserManagement(string subSiteCode, IUserManagementParser userManagementParser, ILogger logger, ISubSiteInformation subSiteInformation, IMailManager mailManager, IUserPreferencesManager userPreferencesManager, IHomepageTemplateProcessor homepageTemplateProcessor, IUserManagementUnitOfWork userManagementUnitOfWork, IDependencyAdjustment dependencyAdjustment, IAuthorizer authorizer, IImportUserValidator importUserValidator, ISolrSearcher solrSearcher, IUserDetailProvider userDetailProvider, IDistributedCacheClient distributedCacheClient)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _userManagementParser = userManagementParser;
            _subSiteInformation = subSiteInformation;
            _mailManager = mailManager;
            _logger = logger;
            _userPreferencesManager = userPreferencesManager;
            _homepageTemplateProcessor = homepageTemplateProcessor;
            _userManagementUnitOfWork = userManagementUnitOfWork;
            _dependencyAdjustment = dependencyAdjustment;
            _authorizer = authorizer;
            _importUserValidator = importUserValidator;
            _solrSearcher = solrSearcher;
            _userDetailProvider = userDetailProvider;
            _distributedCacheClient = distributedCacheClient;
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
            _userManagementParser.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _userPreferencesManager.SubSiteCode = subSiteCode;
            _homepageTemplateProcessor.SubSiteCode = subSiteCode;
            _dependencyAdjustment.SubSiteCode = subSiteCode;
            _importUserValidator.SubSiteCode = subSiteCode;
            _authorizer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _userManagementParser.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _userPreferencesManager.UiCultureCode = uiCultureCode;
            _homepageTemplateProcessor.UiCultureCode = uiCultureCode;
            _dependencyAdjustment.UiCultureCode = uiCultureCode;
            _importUserValidator.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Checks the users belong to selected company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIds">The user identifiers.</param>
        /// <returns>
        /// Returns true if users belong to selected company
        /// </returns>
        public bool CheckUsersBelongToSelectedCompany(int companyId, string userIds)
        {
            var userIdList = new List<int>();
            if (!string.IsNullOrWhiteSpace(userIds))
            {
                userIdList = userIds.Split(',').Select(int.Parse).ToList();
            }
            return userIdList.Any() && _userManagementUnitOfWork.AppUserRepository.CheckUsersBelongToSelectedCompany(companyId, userIdList);
        }

        /// <summary>
        /// Gets the user name and company name by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user name and company name
        /// </returns>
        public UserData GetNameAndCompanyNameById(int userId)
        {
            var data = _userManagementUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(userId);
            return new UserData { Name = data.FullName, CompanyName = data.CompanyName };
        }

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="activateUserRequest">The activate user request.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string ActivateUsers(ActivateUserRequest activateUserRequest)
        {
            if (activateUserRequest != null)
            {
                string status;
                if (!_authorizer.AuthorizeEditUserAccess(activateUserRequest.LoggedInUserId, activateUserRequest.UserIds))
                {
                    status = ResponseStatus.NoAccess;
                }
                else
                {
                    _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    if (activateUserRequest.UserIds != null && activateUserRequest.UserIds.Any())
                    {
                        _userManagementUnitOfWork.AppUserRepository.ActivateUsers(activateUserRequest.UserIds, UserStatusCode.Valid);
                        status = ResponseStatus.Success;
                    }
                    else
                    {
                        status = ResponseStatus.Failure;
                    }
                }

                return status;
            }

            return null;
        }

        /// <summary>
        /// Deletes the user guid for given user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns status as success if user guid successfully deleted otherwise not found.
        /// </returns>
        public string DeleteUserGuid(ICollection<int> userIds)
        {
            string response;
            if (userIds != null)
            {
                _userManagementUnitOfWork.AppUserRepository.DeleteUserGuid(userIds);
                response = ResponseStatus.Success;
            }
            else
            {
                response = ResponseStatus.NotFound;
            }

            return response;
        }

        /// <summary>
        /// Users the details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return user details data.
        /// </returns>
        public UserDetails UserDetails(int userId)
        {
            _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userDetailData = _userManagementUnitOfWork.AppUserRepository.UserDetails(userId);
            UserDetails userDetails = null;
            if (userDetailData != null && userDetailData.Tables.Count > 0 && userDetailData.Tables[0].Rows.Count > 0)
            {
                var companyDetails = _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(Convert.ToInt32(userDetailData.Tables[0].Rows[0]["CompanyID"], CultureInfo.InvariantCulture));
                var companyId = Convert.ToInt32(userDetailData.Tables[0].Rows[0]["CompanyID"], CultureInfo.InvariantCulture);
                var isIgnoreSso = Convert.ToBoolean(userDetailData.Tables[0].Rows[0]["IsIgnoreSso"], CultureInfo.InvariantCulture);
                userDetails = GetUserDetails(userDetailData);
                if (!HasRole(userId, new List<string>(new[] { UserRole.LegalIntelligenceAdministrator })))
                {
                    userDetails.IsEnableEmailAddress = true;
                }
                var customerSsoDetails = Mapper.Map<CustomerSSODetailDTO, CompanySsoDetail>(_userManagementUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyId));
                if (customerSsoDetails != null)
                {
                    userDetails.SsoExist = !ShouldShowPasswordFunctions(customerSsoDetails, companyDetails.CompanyType, isIgnoreSso);
                    userDetails.AllowPasswordGeneration = !string.IsNullOrWhiteSpace(customerSsoDetails.SsoPasswordGeneration);
                    userDetails.UseUserLevelPasswordGeneration = string.Equals(customerSsoDetails.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && string.Equals(customerSsoDetails.SsoPasswordGeneration, SsoPasswordGenerationOptions.User, StringComparison.OrdinalIgnoreCase);
                }
                userDetails.AllowToLoginViaAutoLoginToken = companyDetails.AllowToLoginViaAutoLoginToken;
                userDetails.AllowToCreateAccountViaApi = Convert.ToBoolean(userDetailData.Tables[0].Rows[0]["AllowToCreateAccountViaAPI"], CultureInfo.InvariantCulture);
                userDetails.AllowToGenerateAutoLoginToken = Convert.ToBoolean(userDetailData.Tables[0].Rows[0]["AllowToGenerateAutoLoginToken"], CultureInfo.InvariantCulture);
                userDetails.IsAllowSaveAndNew = !CheckForImport(companyDetails);
                userDetails.SubscriptionType = companyDetails.SubscriptionType;
            }
            return userDetails;
        }

        /// <summary>
        /// Updates the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>
        /// Return response status and userid.
        /// </returns>
        public UserEditResponse Update(UserDetails userDetails)
        {
#pragma warning disable IDE0046 // Convert to conditional expression
            if (userDetails != null)
            {
                return userDetails.LoggedInUserId.HasValue && !_authorizer.AuthorizeEditUserAccess(userDetails.LoggedInUserId.Value, new List<int> { userDetails.UserId })
                    ? new UserEditResponse { ResponseStatus = ResponseStatus.NoAccess }
                    : UpdateUserDetail(userDetails);
            }
#pragma warning restore IDE0046 // Convert to conditional expression
            return null;
        }

        /// <summary>
        /// Adds the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>
        /// Return response status and userid.
        /// </returns>
        public UserEditResponse Add(UserDetails userDetails)
        {
            if (userDetails == null)
            {
                return new UserEditResponse { ResponseStatus = ResponseStatus.Failure, UserId = 0 };
            }

            if (userDetails.LoggedInUserId.HasValue && !userDetails.IsSso && !userDetails.IsAutoLoginUserCreateRequest && !_authorizer.AuthorizeAdminAccess(userDetails.LoggedInUserId.Value, userDetails.CompanyId))
            {
                return new UserEditResponse { ResponseStatus = ResponseStatus.NoAccess };
            }

            var companyDetail = _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(userDetails.CompanyId);
            userDetails.IsFree = CheckIsFreeUserIndictor(userDetails.LoggedInUserId, userDetails.IsFree);
            if (!userDetails.IsAutoLoginUserCreateRequest && !userDetails.IsSso)
            {
                var userLegalIntelligenceAdministrator = IsUserLegalIntelligenceAdministrator(userDetails.LoggedInUserId);
                userDetails.IsAllowApiAccessToDeactivatedUser = userLegalIntelligenceAdministrator && userDetails.IsAllowApiAccessToDeactivatedUser;
                userDetails.IsExcludeUserFromDeactivation = userLegalIntelligenceAdministrator && userDetails.IsExcludeUserFromDeactivation;
            }

            var responseStatus = IsValidate(userDetails, userDetails.IsFree, companyDetail, true);
            if (string.IsNullOrWhiteSpace(responseStatus))
            {
                userDetails.LogOnCount = 0;
                userDetails.MarkDeleted = "N";
                var newPassword = string.Empty;
                var appUser = Mapper.Map<UserDetails, AppUser>(userDetails);
                appUser.CreateDate = DateTime.Now;
                InsertUser(userDetails, appUser, companyDetail, ref newPassword, ref responseStatus);
                var userId = appUser.UserID;
                if (userId <= 0) return new UserEditResponse { ResponseStatus = !string.IsNullOrWhiteSpace(responseStatus) ? responseStatus : ResponseStatus.Failure, UserId = 0 };
                if (string.IsNullOrWhiteSpace(responseStatus))
                {
                    if (!userDetails.IsImportUser)
                    {
                        //Add entry in the user preferences table in case of new users created through SSO
                        _userPreferencesManager.SaveUserPreferences(userId);
                        //Add entry into personal homepage tables as per template
                        var userList = new List<int> { userId };
                        ApplyHomepageTemplate(userDetails.CompanyId, userList);
                    }
                    userDetails.CompanyName = string.IsNullOrWhiteSpace(userDetails.CompanyName) ? companyDetail.Name : userDetails.CompanyName;
                    if (LogAndSendMail(userDetails, userId, appUser, newPassword, companyDetail, out var response))
                    {
                        return response;
                    }

                    //Adjust dossier and alerts rights 
                    var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
                    {
                        IsNew = true,
                        UserId = appUser.UserID,
                        CompanyId = userDetails.CompanyId,
                        DepartmentName = string.IsNullOrWhiteSpace(userDetails.Department) ? "- Geen -" : userDetails.Department,
                        OldDepartmentName = string.Empty,
                        IsEditWithMove = false
                    };
                    if (!AdjustDossierAndAlert(dependencyAdjustmentInfo))
                    {
                        return new UserEditResponse { ResponseStatus = ResponseStatus.Failure, UserId = userDetails.UserId };
                    }

                    if (!userDetails.IsImportUser) userDetails.IsAllowSaveAndNew = !CheckForImport(companyDetail);
                    return new UserEditResponse { ResponseStatus = ResponseStatus.Success, UserId = userId };
                }
            }

            return new UserEditResponse { ResponseStatus = responseStatus };
        }

        /// <summary>
        /// Registers the user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns User edit response
        /// </returns>
        public UserEditResponse RegisterUser(RegistrationRequest requestData)
        {
            if (requestData == null)
            {
                return new UserEditResponse { ResponseStatus = ResponseStatus.Invalid };
            }
            var domainName = requestData.Email.Substring(requestData.Email.IndexOf("@", StringComparison.Ordinal) + 1);
            var companyDetail = _userManagementUnitOfWork.SelfServiceEmailSuffixRepository.DomainNameExist(domainName);
            if (companyDetail != null)
            {
                if (companyDetail.Contract_Start > DateTime.Now.Date)
                {
                    return new UserEditResponse { ResponseStatus = ResponseStatus.InvalidContractDate };
                }

                if (companyDetail.Contract_End.HasValue && companyDetail.Contract_End.Value < DateTime.Now.Date)
                {
                    return new UserEditResponse { ResponseStatus = ResponseStatus.InvalidContractDate };
                }
            }
            else
            {
                SendMailForSelfRegisterInvalidEmail(requestData.Email);
                return new UserEditResponse { ResponseStatus = ResponseStatus.Invalid };
            }

            var userDetails = new UserDetails()
            {
                Email = requestData.Email,
                FullName = requestData.FullName,
                IsIgnoreSso = false,
                IsSelfRegister = true,
                Url = requestData.Url,
                Status = UserStatusCode.Unconfirmed,
                LogOnCount = 0,
                MarkDeleted = "N",
                CompanyId = companyDetail.CompID,
                StartDate = DateTime.Now.Date,
                Telephone = string.Empty,
                Department = string.Empty,
                FunctionArea = string.Empty,
                IncludeInMailings = false,
                IsFree = false,
                IsAllowUserLevelPasswordGeneration = false
            };
            var responseStatus = string.Empty;
            string newPassword = string.Empty;
            var appUser = Mapper.Map<UserDetails, AppUser>(userDetails);
            appUser.CreateDate = DateTime.Now;
            InsertUser(userDetails, appUser, companyDetail, ref newPassword, ref responseStatus);
            if (appUser.UserID > 0)
            {
                responseStatus = ResponseStatus.Success;
                SendMailForSelfRegisterSuccessEmail(userDetails, appUser);
            }
            else if (responseStatus.Equals(ResponseStatus.Duplicate))
            {
                responseStatus = ResponseStatus.EmailAlreadyExist;
                SendMailForExistSelfRegisterUserEmail(userDetails, appUser);
            }
            return new UserEditResponse { ResponseStatus = responseStatus };
        }

        /// <summary>
        /// Gets the default detail for new user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Get basic details of user when create new user.
        /// </returns>
        public UserDetails GetDefaultDetailForNewUser(int companyId)
        {
            _userManagementUnitOfWork.CompanyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var companyData = _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(companyId);
            var userDetails = new UserDetails();
            if (companyData != null)
            {
                userDetails.CompanyName = companyData.Name;
                userDetails.SubscriptionType = companyData.SubscriptionType;
                userDetails.CompanyId = companyId;
                userDetails.AllowToLoginViaAutoLoginToken = companyData.AllowToLoginViaAutoLoginToken;
                if ((companyData.Contract_Start - DateTime.Now.Date).TotalDays <= 0)
                {
                    userDetails.StartDate = DateTime.Now.Date;
                }
            }
            userDetails.IsEnableEmailAddress = true;
            userDetails.IsAllowSaveAndNew = !CheckForImport(companyData);
            var customerSsoDetails = _userManagementUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyId);
            if (customerSsoDetails != null)
            {
                if (!string.IsNullOrWhiteSpace(customerSsoDetails.SubscriptionType) && string.Equals(customerSsoDetails.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && customerSsoDetails.SSOStatus && customerSsoDetails.AllowAutoAccCreation)
                {
                    userDetails.SsoExist = true;
                }

                userDetails.AllowPasswordGeneration = !string.IsNullOrWhiteSpace(customerSsoDetails.SSOPasswordGeneration);
                userDetails.UseUserLevelPasswordGeneration = string.Equals(customerSsoDetails.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && customerSsoDetails.SSOPasswordGeneration == SsoPasswordGenerationOptions.User;
            }
            return userDetails;
        }

        /// <summary>
        /// Determines whether is valid edit the specified logged in user identifier.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return true if logged-in user's company id and edit user company id are same else return false
        /// </returns>
        public bool IsAccessibleUser(int? loggedInUserId, int userId)
        {
            if (loggedInUserId != null)
            {
                var loggedInCompanyId = _userManagementUnitOfWork.AppUserRepository.GetCompanyId(loggedInUserId.Value);
                var userCompanyId = _userManagementUnitOfWork.AppUserRepository.GetCompanyId(userId);
                if (loggedInCompanyId == userCompanyId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the departments by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of departments of specified company
        /// </returns>
        public ICollection<string> GetDepartmentsByCompanyId(int companyId)
        {
            return _userManagementUnitOfWork.AppUserRepository.GetDepartmentsByCompanyId(companyId) as List<string>;
        }

        /// <summary>
        /// Checks the user import.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>
        /// Returns import users
        /// </returns>
        public ImportUserResponse CheckUserImport(ImportUserRequest importUserRequest)
        {
            if (importUserRequest == null)
            {
                return new ImportUserResponse
                {
                    ImportUsersStatus = ResponseStatus.InvalidUserImportNoData,
                    UserDetails = null
                };
            }

            var importUserResponse = Mapper.Map<ImportUserRequest, ImportUserResponse>(importUserRequest);
            if (importUserResponse.UserDetails.HasItem())
            {
                _userManagementUnitOfWork.CompanyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var companyDetailsForImport = _userManagementUnitOfWork.CompanyRepository.GetCompanyDetailsForImport(importUserRequest.CompanyId);
                if (companyDetailsForImport != null && companyDetailsForImport.Tables.Count > 0 && companyDetailsForImport.Tables[0].Rows.Count > 0)
                {
                    int totalPaidUsers = importUserResponse.UserDetails.Count(u => !string.Equals(u.IsFree, "Yes", StringComparison.OrdinalIgnoreCase));
                    if (companyDetailsForImport.Tables[0].Rows[0].Field<int>("ActualUsers") + totalPaidUsers <= companyDetailsForImport.Tables[0].Rows[0].Field<int>("MaxUsers"))
                    {
                        if (CheckUserImport(importUserRequest, importUserResponse, companyDetailsForImport))
                        {
                            return importUserResponse;
                        }
                    }
                    else
                    {
                        importUserResponse.ImportUsersStatus = ResponseStatus.MaxLimitReached;
                        importUserResponse.UserDetails = null;
                    }
                }
            }
            else
            {
                importUserResponse.ImportUsersStatus = ResponseStatus.UserImportNoData;
                importUserResponse.UserDetails = null;
            }

            return importUserResponse;
        }

        /// <summary>
        /// Adds the users.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string AddUsers(ImportUserRequest importUserRequest)
        {
            if (importUserRequest == null)
            {
                return ResponseStatus.InvalidUserImportNoData;
            }

            var importUserResponse = Mapper.Map<ImportUserRequest, ImportUserResponse>(importUserRequest);
            string status = string.Empty;
            if (importUserResponse != null && importUserResponse.UserDetails.HasItem())
            {
                importUserRequest.IsConfirm = true;
                var importUser = CheckUserImport(importUserRequest);
                if (string.Equals(importUser.ImportUsersStatus, ResponseStatus.InvalidUserImportNoData, StringComparison.OrdinalIgnoreCase))
                {
                    status = ResponseStatus.InvalidUserImportNoData;
                }
                else
                {
                    foreach (var importUserDetail in importUserResponse.UserDetails)
                    {
                        var userDetail = Mapper.Map<ImportUserDetails, UserDetails>(importUserDetail);
                        userDetail.CompanyId = importUserRequest.CompanyId;
                        userDetail.IsFree = string.Equals(importUserDetail.IsFree, "Yes", StringComparison.OrdinalIgnoreCase);
                        userDetail.LoggedInUserId = importUserRequest.LoggedInUserId;
                        userDetail.IsImportUser = true;
                        userDetail.StartDate = userDetail.StartDate == DateTime.MinValue ? null : userDetail.StartDate;
                        status = Add(userDetail).ResponseStatus;
                    }
                }
            }

            return status;
        }

        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <param name="request">The request data.</param>
        public void UpdateLastActivity(UpdateUserStatusRequest request)
        {
            if (request != null)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _userManagementUnitOfWork.AppUserRepository.UpdateLastActivity(request.UserId, request.Status);
            }
        }

        /// <summary>
        /// Gets the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns last activity date
        /// </returns>
        public DateTime? GetLastActivity(int userId)
        {
            return _userManagementUnitOfWork.AppUserRepository.GetLastActivity(userId);
        }

        /// <summary>
        /// Gets the alternate user identifier.
        /// </summary>
        /// <param name="samlSubject">The saml subject.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns alternate user identifier
        /// </returns>
        public string GetAlternateUserId(string samlSubject, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(samlSubject))
            {

                _userManagementUnitOfWork.CompanyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var companyCode = _userManagementUnitOfWork.CompanyRepository.GetCompanyCode(companyId);
                if (!string.IsNullOrWhiteSpace(companyCode))
                {
                    return samlSubject + "@" + companyCode;
                }
            }
            return string.Empty;
        }

        /// <summary>
        /// Adjusts the dossier and alert.
        /// </summary>
        /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
        /// <returns>Return true if adjust success else return false.</returns>
        public bool AdjustDossierAndAlert(DependencyAdjustmentInfo dependencyAdjustmentInfo)
        {
#pragma warning disable IDE0075 // Simplify conditional expression
#pragma warning disable S1125 // Boolean literals should not be redundant
            return !string.Equals(_dependencyAdjustment.AdjustDossierAccess(dependencyAdjustmentInfo), ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                ? false
                : string.Equals(_dependencyAdjustment.AdjustAlertAccess(dependencyAdjustmentInfo), ResponseStatus.Success, StringComparison.OrdinalIgnoreCase);
#pragma warning restore S1125 // Boolean literals should not be redundant
#pragma warning restore IDE0075 // Simplify conditional expression
        }

        /// <summary>
        /// Adds the multi session prevention token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string AddMultipleSessionsPreventionToken(MultipleSessionsPreventionTokenRequest request)
        {
            _distributedCacheClient.Remove(GetKey(request.UserId));
            var appuser = new AppUser { UserID = request.UserId, LogOnSession = request.Hash };
            _userManagementUnitOfWork.AppUserRepository.AddMultipleSessionPreventionToken(appuser);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Adds the default roles.
        /// </summary>
        /// <param name="userRoles">The user roles.</param>
        public static void AddDefaultRoles(ICollection<string> userRoles)
        {
            if (userRoles != null && !userRoles.ContainsWithoutCase(UserRole.CompanyEmployee))
            {
                userRoles.Add(UserRole.CompanyEmployee);
            }
        }

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="changePasswordRequest">The change password request.</param>
        /// <returns>Returns the status weather password changed successfully or not</returns>
        public string ChangePassword(ChangePasswordRequest changePasswordRequest)
        {
            if (changePasswordRequest == null)
            {
                return ResponseStatus.OldPasswordNotMatch;
            }

            if (!IsValidPassword(changePasswordRequest))
            {
                return ResponseStatus.OldPasswordNotMatch;
            }

            _userManagementUnitOfWork.AppUserRepository.ChangePassword(changePasswordRequest.UserId, CryptoServiceProvider.CreatePbkdf2Hash(changePasswordRequest.NewPassword));
            var logData = new ApplicationUsageLog
            {
                UserId = changePasswordRequest.UserId,
                EventId = EventType.PasswordChanged,
                ChangesMade = "Password is changed from UserProfile",
                Timestamp = DateTime.Now,
                ChangesMadeByUserId = changePasswordRequest.UserId,
                CompanyId = changePasswordRequest.CompId,
                Department = changePasswordRequest.Department,
                FunctionArea = changePasswordRequest.FunctionArea,
                IsUserDataSet = true,
                SubSiteId = GetSubSiteId()
            };
            _logger.LogApplicationUsage(logData);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Determines whether is valid user to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// True, if is valid user to the specified user identifier; otherwise, false.
        /// </returns>
        public bool IsValidUser(int userId, string identity)
        {
            return userId > 0 && !string.IsNullOrWhiteSpace(identity) && _userManagementUnitOfWork.AppUserRepository.IsValidUserForAutoLogOn(userId, identity);
        }

        /// <summary>
        /// Determines whether the specified user identifier has valid automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier has valid automatic log on token; otherwise, <c>false</c>.
        /// </returns>
        public bool IsValidAutoLogOnToken(int userId, string autoLogOnKey)
        {
            return userId > 0 && _userManagementUnitOfWork.AppUserRepository.IsValidAutoLogOnToken(userId, autoLogOnKey);
        }

        /// <summary>
        /// Gets the alternative user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alternative userId
        /// </returns>
        public string GetAlternativeUserId(int userId)
        {
            var alternativeUserId = string.Empty;
            _userManagementUnitOfWork.CustomerSsoDetailsRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var customerSsoDetails = _userManagementUnitOfWork.CustomerSsoDetailsRepository.GetAlternativeUserId(userId);
            if (customerSsoDetails != null && customerSsoDetails.HasData())
            {
                alternativeUserId = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", customerSsoDetails.Tables[0].Rows[0].Field<string>("SAMLSubject").Trim(), customerSsoDetails.Tables[0].Rows[0].Field<string>("Code").Trim());
            }

            return alternativeUserId;
        }

        /// <summary>
        /// Gets the user terms and conditions status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Change password response
        /// </returns>
        public ChangePasswordResponse GetUserTermsAndConditionsStatus(int userId)
        {
            var response = new ChangePasswordResponse { Status = ResponseStatus.Success };
            if (!IsUnblockedUser(userId))
            {
                response.Status = ResponseStatus.NoAccess;
                return response;
            }

            var isPilot = _userManagementUnitOfWork.CompanyRepository.IsPilotCompany(userId);
            if (isPilot)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSecurityLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = new List<ISolrQuery> { new SolrFieldQuery(SecurityLogIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(SecurityLogIndex.EventId, EventType.AcceptTermsAndConditions.ToString(CultureInfo.InvariantCulture)) };
                var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(query, QueryOperator.And))
                {
                    Rows = 0
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                response.IsTermConditionAccepted = result.NumberFound <= 0;
            }
            else
            {
                response.IsTermConditionAccepted = false;
            }

            return response;
        }

        /// <summary>
        /// Resets the password.
        /// </summary>
        /// <param name="resetPasswordRequest">The reset password request.</param>
        /// <returns>
        /// Returns true if the password is reset.
        /// </returns>
        public bool ResetPassword(ResetPasswordRequest resetPasswordRequest)
        {
            if (resetPasswordRequest != null && IsUnblockedUser(resetPasswordRequest.UserId))
            {
                _userManagementUnitOfWork.AppUserRepository.ResetPasswordAndStatus(resetPasswordRequest.UserId, CryptoServiceProvider.CreatePbkdf2Hash(resetPasswordRequest.Password));
                var subSiteId = GetSubSiteId();
                var logRequest = new ApplicationUsageLog
                {
                    UserId = resetPasswordRequest.UserId,
                    ChangesMadeByUserId = resetPasswordRequest.UserId,
                    Timestamp = DateTime.Now,
                    EventId = EventType.PasswordChanged,
                    ChangesMade = "Password is changed during first time login",
                    SubSiteId = subSiteId,
                    CompanyId = resetPasswordRequest.CompId,
                    Department = resetPasswordRequest.Department,
                    FunctionArea = resetPasswordRequest.FunctionArea,
                    IsUserDataSet = true
                };
                _logger.LogApplicationUsage(logRequest);

                LogEventOfAcceptedTermsAndConditions(resetPasswordRequest.UserId, subSiteId);
                if (resetPasswordRequest.SendWelcomeEmail && !string.IsNullOrWhiteSpace(resetPasswordRequest.UserEmail))
                {
                    SendWelcomeMail(resetPasswordRequest.UserId, resetPasswordRequest.UserEmail, resetPasswordRequest.EmailTemplateData?.GlobalPlaceholders);
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified user details is validate.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="isFree">if set to <c>true</c> is free.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="isNewUser">if set to <c>true</c> is new user.</param>
        /// <returns>Return true if validate else false.</returns>
        private string IsValidate(UserDetails userDetails, bool isFree, LI.Data.Entity.Company companyDetail, bool isNewUser)
        {
            if (userDetails.StartDate != null && userDetails.EndDate != null)
            {
                var numberOfDays = (userDetails.EndDate - userDetails.StartDate).Value.TotalDays;
                if (numberOfDays < 0)
                {
                    return ResponseStatus.InvalidDate;
                }
            }

            if (userDetails.StartDate.HasValue && userDetails.StartDate != DateTime.MinValue && companyDetail.Contract_End.HasValue)
            {
                var calculateDaysWithStartDate = (userDetails.StartDate.Value - companyDetail.Contract_Start).TotalDays;
                var calculateDaysWithEndDate = (userDetails.StartDate.Value - companyDetail.Contract_End.Value).TotalDays;
                if (calculateDaysWithStartDate < 0 || calculateDaysWithEndDate > 0)
                {
                    return ResponseStatus.InvalidStartDate;
                }
            }

            if (userDetails.EndDate.HasValue && userDetails.EndDate != DateTime.MinValue && companyDetail.Contract_End.HasValue)
            {
                var calculateDaysWithEndDate = (userDetails.EndDate.Value - companyDetail.Contract_End.Value).TotalDays;
                var calculateDaysWithStartDate = (userDetails.EndDate.Value - companyDetail.Contract_Start).TotalDays;
                if (calculateDaysWithEndDate > 0 || calculateDaysWithStartDate < 0)
                {
                    return ResponseStatus.InvalidEndDate;
                }
            }

#pragma warning disable S3358 // Ternary operators should not be nested
            return !userDetails.IsFree && !userDetails.IsSso && !CheckUserCountWithLimit(companyDetail.MaxUsers, _userManagementUnitOfWork.AppUserRepository.GetUserCountByCompany(userDetails.CompanyId), companyDetail.CompanyType, !isNewUser ? !isFree : userDetails.IsFree)
                ? ResponseStatus.MaxLimitReached
                : string.Empty;
#pragma warning restore S3358 // Ternary operators should not be nested
        }

        /// <summary>
        /// Determines whether is user exist the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="appUser">The application user.</param>
        /// <param name="companyDetails">The company details.</param>
        /// <param name="newPassword">The new password.</param>
        /// <returns>
        /// Return true if user exist else return false.
        /// </returns>
        private bool IsUserExist(UserDetails userDetails, AppUser appUser, LI.Data.Entity.Company companyDetails, out string newPassword)
        {
            if (!_userManagementUnitOfWork.AppUserRepository.IsUserExist(appUser, userDetails.UseAlternativeUserIdentification))
            {
                newPassword = Core.Text.PasswordGenerator.GeneratePassword();
                appUser.Password = CryptoServiceProvider.CreatePbkdf2Hash(newPassword);
                string status = appUser.Status;
                appUser.Status = GetStatus(status);
                bool isUpdateSsoUserLastActivateDate = companyDetails.AllowSelfService != null && companyDetails.AllowSelfService.Value && string.Equals(status, UserStatusCode.Deactivated, StringComparison.OrdinalIgnoreCase);
                _userManagementUnitOfWork.AppUserRepository.SavePassword(appUser, companyDetails.AllowSelfService, isUpdateSsoUserLastActivateDate);
            }
            else
            {
                newPassword = string.Empty;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Logs the and send mail.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="appUser">The application user.</param>
        /// <param name="newPassword">The new password.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns true when validation is fail and response is available; otherwise false.
        /// </returns>
        private bool LogAndSendMail(UserDetails userDetails, int userId, AppUser appUser, string newPassword, CompanyDTO companyDetail, out UserEditResponse response)
        {
            response = null;
            if (userDetails.LoggedInUserId.HasValue)
            {
                var loggedInUserDetail = _userManagementUnitOfWork.AppUserRepository.UserDetailsByUserId(userDetails.LoggedInUserId.Value);
                LogForAddUpdateUser(true, userDetails, appUser, loggedInUserDetail);

                if (!string.Equals(appUser.Status, UserStatusCode.NotYetActive, StringComparison.OrdinalIgnoreCase))
                {
                    var emailRegex = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
                    if (!emailRegex.IsMatch(appUser.Email))
                    {
                        response = new UserEditResponse { ResponseStatus = ResponseStatus.InvalidEmail, UserId = userId };
                        return true;
                    }

                    if (userDetails.IsAutoLoginUserCreateRequest)
                    {
                        LogEventOfAcceptedTermsAndConditions(appUser.UserID, GetSubSiteId());
                        SendWelcomeMail(userId, userDetails.Email, null);
                    }
                    else
                    {
                        SendMailForAddUser(userDetails, newPassword, loggedInUserDetail.Email, appUser, companyDetail.IsMailtoAdmins, companyDetail.DefaultLanguage);
                    }
                }
            }
            else if (userDetails.IsSso)
            {
                LogForAddUpdateUser(true, userDetails, appUser, null);
                if (!(userDetails.UseAlternativeUserIdentification && !string.IsNullOrWhiteSpace(userDetails.AlternativeUserId) && (userDetails.IsUniversityUser || string.IsNullOrWhiteSpace(userDetails.Email))))
                {
                    SendWelcomeMail(userId, userDetails.Email, null);
                }
            }
            return false;
        }

        /// <summary>
        /// Should show password functions.
        /// </summary>
        /// <param name="customerSsoDetail">The customer sso detail.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="isIgnoreSso">if set to <c>true</c> is ignore sso.</param>
        /// <returns>Return true if show; otherwise false.</returns>
        private static bool ShouldShowPasswordFunctions(CompanySsoDetail customerSsoDetail, string companyType, bool isIgnoreSso)
        {
            return !(!string.IsNullOrWhiteSpace(customerSsoDetail.SubscriptionType) && string.Equals(customerSsoDetail.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && customerSsoDetail.SsoStatus) || (!string.Equals(companyType, CompanyType.University, StringComparison.OrdinalIgnoreCase) && (!string.IsNullOrWhiteSpace(customerSsoDetail.SsoPasswordGeneration) || customerSsoDetail.AllowSelfService || isIgnoreSso));
        }

        /// <summary>
        /// Gets the user detail response.
        /// </summary>
        /// <param name="userDetailData">The user detail data.</param>
        /// <returns>
        /// Returns user detail data.
        /// </returns>
        private UserDetails GetUserDetails(DataSet userDetailData)
        {
            UserDetails userDetail = null;
            if (userDetailData != null && userDetailData.Tables[0] != null && userDetailData.Tables[0].Rows.Count > 0)
            {
                userDetail = _userManagementParser.ParseUserDetail(userDetailData.Tables[0]);
            }

            return userDetail;
        }

        /// <summary>
        /// Checks the future user.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="contractStartDate">The contract start date.</param>
        /// <returns>Return true if future user else false.</returns>
        private static bool CheckFutureUser(DateTime? startDate, DateTime? contractStartDate)
        {
            bool isFutureUser = false;
            if (startDate != null)
            {
                double nrOfDays = (startDate.Value.Date - DateTime.Now.Date).TotalDays;
                if (nrOfDays > 0)
                {
                    isFutureUser = true;
                }
            }
            else
            {
                if (contractStartDate != null)
                {
                    DateTime dtCompStartDate = contractStartDate.Value.Date;
                    double nrOfDays = (dtCompStartDate - DateTime.Now.Date).TotalDays;
                    if (nrOfDays > 0)
                    {
                        isFutureUser = true;
                    }
                }
            }

            return isFutureUser;
        }

        /// <summary>
        /// Logs for add update user.
        /// </summary>
        /// <param name="isNewUser">if set to <c>true</c> is new user.</param>
        /// <param name="userDetails">The user details.</param>
        /// <param name="appUser">The application user.</param>
        /// <param name="loggedInUserDetails">The logged in user details.</param>
        private void LogForAddUpdateUser(bool isNewUser, UserDetails userDetails, AppUser appUser, AppUser loggedInUserDetails)
        {
            if (!isNewUser && ValidateUserDetails(userDetails, appUser))
            {
                var logData = new ApplicationUsageLog
                {
                    EventId = EventType.UserEdited,
                    UserId = userDetails.UserId,
                    ChangesMadeByUserId = userDetails.LoggedInUserId,
                    ChangesMade = AddUpdateUserDetails(userDetails, EventType.UserEdited),
                    Timestamp = DateTime.Now,
                    SubSiteId = GetSubSiteId(),
                    AdministratorName = loggedInUserDetails != null ? loggedInUserDetails.FullName : string.Empty,
                    AdministratorCompanyName = loggedInUserDetails != null ? _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(loggedInUserDetails.CompID).Name : string.Empty,
                    CustomerCompanyName = userDetails.CompanyName,
                    CustomerCompanyId = userDetails.CompanyId

                };
                _logger.LogApplicationUsage(logData);
            }
            else if (isNewUser)
            {
                var eventId = userDetails.IsSso ? EventType.SsoUserAccountCreated : EventType.UserCreated;
                var logData = new ApplicationUsageLog
                {
                    EventId = eventId,
                    UserId = appUser.UserID,
                    ChangesMadeByUserId = userDetails.LoggedInUserId,
                    ChangesMade = AddUpdateUserDetails(userDetails, eventId),
                    Timestamp = DateTime.Now,
                    SubSiteId = GetSubSiteId(),
                    AdministratorName = userDetails.IsSso ? "SSO" : loggedInUserDetails?.FullName ?? string.Empty,
                    AdministratorCompanyName = loggedInUserDetails != null ? _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(loggedInUserDetails.CompID).Name : string.Empty,
                    CustomerCompanyName = userDetails.CompanyName,
                    CustomerCompanyId = userDetails.CompanyId

                };
                _logger.LogApplicationUsage(logData);
            }
        }

        /// <summary>
        /// Adds the update user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="loggingEventType">Type of the logging event.</param>
        /// <returns>Return add/update user detail string.</returns>
        private string AddUpdateUserDetails(UserDetails userDetails, int loggingEventType)
        {
            var changeString = new StringBuilder();
            if (EventType.UserCreated == loggingEventType)
            {
                //Add User
                changeString.Append(AuditTrail.AddUser + UsageLoggingControlCharacters.Linefeed);
            }
            else if (EventType.SsoUserAccountCreated == loggingEventType)
            {
                //Add User
                changeString.Append(AuditTrail.SsoAddUser + UsageLoggingControlCharacters.Linefeed);
            }
            else
            {
                //Update User
                changeString.Append(AuditTrail.ChangeUserAccount + UsageLoggingControlCharacters.Linefeed);
            }

            if (!string.IsNullOrWhiteSpace(userDetails.FullName))
            {
                changeString.Append(UserLoggingInfo.UserName + userDetails.FullName);
            }

            if (!string.IsNullOrWhiteSpace(userDetails.Email))
            {
                changeString.Append(", " + UserLoggingInfo.EmailAddress + userDetails.Email);
            }

            if (userDetails.StartDate != null && userDetails.StartDate != DateTime.MinValue)
            {
                changeString.Append(", " + CompanyLoggingInfo.StartDate + userDetails.StartDate.Value.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture));
            }
            else
            {
                changeString.Append(", " + CompanyLoggingInfo.StartDate + CompanyLoggingInfo.NotSet);
            }

            if (userDetails.EndDate != null && userDetails.EndDate != DateTime.MinValue)
            {
                changeString.Append(", " + CompanyLoggingInfo.EndDate + userDetails.EndDate.Value.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture));
            }
            else
            {
                changeString.Append(", " + CompanyLoggingInfo.EndDate + CompanyLoggingInfo.NotSet);
            }

            changeString.Append(UsageLoggingControlCharacters.Linefeed);
            //Company administrator options 
            changeString.Append(AuditTrail.CompanyAdministratorOptions);
            if (!userDetails.IsFree && !userDetails.IncludeInMailings)
            {
                changeString.Append("None" + ", ");

            }
            else
            {
                if (userDetails.IncludeInMailings)
                {
                    changeString.Append("mailings" + ", ");
                }
            }

            if (changeString.Length > 2)
            {
                changeString = changeString.Remove(changeString.Length - 2, 2);
            }

            //Free Users
            if (userDetails.IsFree)
            {
                if (changeString.Length > 0)
                {
                    changeString.Append(UsageLoggingControlCharacters.Linefeed);
                }

                changeString.Append(AuditTrail.FreeAccountIndicator + "Free");
            }

            changeString.Append(UsageLoggingControlCharacters.Linefeed);
            changeString.Append(UserLoggingInfo.SourceAccessRightChangeReportSend + (userDetails.IsSourceAccessRightChangeReportSend ? CompanyLoggingInfo.AccessOn : CompanyLoggingInfo.AccessOff));
            if (userDetails.IsAutoLoginUserCreateRequest)
            {
                changeString.Append(UsageLoggingControlCharacters.Linefeed);
                changeString.Append(string.Concat(UserLoggingInfo.IsUserCreatedFromAutoLoginTokenApiEndpoint, "Y"));
            }
            changeString.Append(UsageLoggingControlCharacters.Linefeed + UserLoggingInfo.TotalPaidAccounts + _userManagementUnitOfWork.AppUserRepository.GetUserCountByCompany(userDetails.CompanyId).ToString(CultureInfo.InvariantCulture));
            changeString.Append(UsageLoggingControlCharacters.Linefeed + UserLoggingInfo.TotalFreeAccounts + _userManagementUnitOfWork.AppUserRepository.GetFreeUserCountByCompany(userDetails.CompanyId).ToString(CultureInfo.InvariantCulture));
            return changeString.ToString();
        }

        /// <summary>
        /// Validates the user details.
        /// </summary>
        /// <param name="newUserDetails">The new user details.</param>
        /// <param name="oldUserDetail">The old user detail.</param>
        /// <returns>Return true if some of user detail field are changed.</returns>
        private static bool ValidateUserDetails(UserDetails newUserDetails, AppUser oldUserDetail)
        {
            bool status = false;
            if (newUserDetails != null && oldUserDetail != null)
            {
                if (newUserDetails.StartDate != oldUserDetail.StartDate)
                {
                    status = true;
                }

                if (newUserDetails.EndDate != oldUserDetail.EndDate)
                {
                    status = true;
                }

                if (newUserDetails.IsFree != oldUserDetail.IsFree)
                {
                    status = true;
                }

                if (oldUserDetail.IncludeInMailings != null && newUserDetails.IncludeInMailings != oldUserDetail.IncludeInMailings.Value)
                {
                    status = true;
                }

                if (newUserDetails.IsSourceAccessRightChangeReportSend != oldUserDetail.SendSourceAccessRightsChangeReport)
                {
                    status = true;
                }
            }

            return status;
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <param name="isMailToAdmins">if set to <c>true</c> is mail to admins.</param>
        /// <param name="userRoles">The user roles.</param>
        /// <param name="templateKey">The template key.</param>
        /// <param name="templatePlaceholders">The template placeholders.</param>
        /// <param name="loggedInEmail">The logged in email.</param>
        /// <param name="isNewUser">if set to <c>true</c> is new user.</param>
        /// <param name="cultureCode">The culture code.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        private void SendMail(AppUser appUser, bool isMailToAdmins, List<string> userRoles, string templateKey, Dictionary<string, string> templatePlaceholders, string loggedInEmail, bool isNewUser, string cultureCode)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            var emailRegex = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (emailRegex.IsMatch(appUser.Email))
            {
                _mailManager.TemplateKey = templateKey;
                _mailManager.TemplatePlaceholders = templatePlaceholders;
                if (!string.IsNullOrWhiteSpace(cultureCode))
                {
                    _mailManager.UiCultureCode = cultureCode;
                }
                _mailManager.SetTemplate();

                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = appUser.Email
                };

                string adminId = null;
                //Getting the Company Admin Email Id to send a copy of mail to them also.
                if (isMailToAdmins)
                {
                    adminId = GetCommaSeparatedAdminEmailAddress(appUser.Email);
                }

                if (isNewUser)
                {
                    if (!string.IsNullOrWhiteSpace(mailData.FromEmail))
                    {
                        mailData.Bcc = userRoles.Contains(UserRole.LegalIntelligenceAdministrator) ? loggedInEmail : mailData.FromEmail;
                    }

                    if (!string.IsNullOrWhiteSpace(adminId))
                    {
                        mailData.Cc = adminId;
                    }
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(adminId))
                    {
                        mailData.Bcc = adminId;
                    }

                    if (userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator))
                    {
                        mailData.Cc = loggedInEmail;
                    }
                }

                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="mailData">The mail data.</param>
        /// <param name="users">The users.</param>
        /// <param name="loggedInUserEmail">The logged in user email.</param>
        private void SendMail(MailData mailData, DataSet users, string loggedInUserEmail)
        {
            var bccAddresses = users.Tables[0].AsEnumerable().Where(dr => !string.IsNullOrWhiteSpace(dr.Field<string>("Email")) && !string.Equals(dr.Field<string>("Email"), loggedInUserEmail, StringComparison.OrdinalIgnoreCase)).Select(dr => dr.Field<string>("Email")).ToList();
            var emailBatches = EmailHelper.SeparateEmailBatches(bccAddresses, ConfigurationParameter.MaximumEmailRecipientLimit);
            if (emailBatches != null)
            {
                foreach (var emailBatch in emailBatches)
                {
                    mailData.Bcc = emailBatch;
                    _mailManager.SendMail(mailData);
                }
            }
        }

        /// <summary>
        /// Gets the comma separated admin email address.
        /// </summary>
        /// <param name="userEmailAddress">The user email address.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetCommaSeparatedAdminEmailAddress(string userEmailAddress)
        {
            var allAdminEmailAddresses = string.Empty;
            var emailRegex = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            var adminEmailAddresses = _userManagementUnitOfWork.AppUserRepository.GetAdminEmailAddress(userEmailAddress);
            if (adminEmailAddresses.HasData())
            {
                var adminEmailIds = adminEmailAddresses.Tables[0].Rows.Cast<DataRow>().Where(dr => emailRegex.IsMatch(dr.Field<string>("Email"))).Select(dr => dr.Field<string>("Email")).ToList();
                allAdminEmailAddresses = string.Join(",", adminEmailIds);
            }
            return allAdminEmailAddresses;
        }

        /// <summary>
        /// Sets the updated user log.
        /// </summary>
        /// <param name="isAddUserUsingUpdate">if set to <c>true</c> is add user using update.</param>
        /// <param name="userDetails">The user details.</param>
        /// <param name="dsOldUserDetail">The ds old user detail.</param>
        /// <param name="loggedInUserDetail">The logged in user detail.</param>
        private void SetUpdatedUserLog(bool isAddUserUsingUpdate, UserDetails userDetails, AppUser dsOldUserDetail, AppUser loggedInUserDetail)
        {
            string changesMade = string.Empty;
            if (isAddUserUsingUpdate)
            {
                changesMade = AuditTrail.AddUserUsingUpdate + UsageLoggingControlCharacters.Linefeed + UserLoggingInfo.UserName + userDetails.FullName + ", " + UserLoggingInfo.EmailAddress + userDetails.Email;
            }
            else
            {
                if (dsOldUserDetail != null)
                {
                    changesMade = AuditTrail.RemoveUserUsingUpdate + UsageLoggingControlCharacters.Linefeed + UserLoggingInfo.UserName + dsOldUserDetail.FullName + ", " + UserLoggingInfo.EmailAddress + dsOldUserDetail.Email;
                }
            }

            var logData = new ApplicationUsageLog
            {
                EventId = EventType.UserEdited,
                UserId = userDetails.LoggedInUserId,
                ChangesMadeByUserId = userDetails.LoggedInUserId,
                ChangesMade = changesMade,
                Timestamp = DateTime.Now,
                SubSiteId = GetSubSiteId(),
                AdministratorName = loggedInUserDetail != null ? loggedInUserDetail.FullName : string.Empty,
                AdministratorCompanyName = loggedInUserDetail != null ? _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(loggedInUserDetail.CompID).Name : string.Empty,
                CustomerCompanyName = userDetails.CompanyName,
                CustomerCompanyId = userDetails.CompanyId
            };
            _logger.LogApplicationUsage(logData);
        }

        /// <summary>
        /// Applies the homepage template.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIdList">The user identifier list.</param>
        private void ApplyHomepageTemplate(int companyId, List<int> userIdList)
        {
            if (companyId > 0 && userIdList != null && userIdList.Count > 0)
            {
                _homepageTemplateProcessor.ApplyHomepageTemplateChanges(companyId, userIdList, HomepageTemplateScope.LayoutAndItem);
            }
        }

        /// <summary>
        /// Checks the user count with limit.
        /// </summary>
        /// <param name="maxUser">The maximum user.</param>
        /// <param name="count">The count.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="isEdit">if set to <c>true</c> is edit.</param>
        /// <returns>Return true if max user count is reached.</returns>
        private static bool CheckUserCountWithLimit(int maxUser, int count, string companyType, bool isEdit)
        {
            var isMaxUserCountReached = false;
            if (isEdit)
            {
                if (maxUser >= count || string.Equals(companyType, CompanyType.Government, StringComparison.Ordinal))
                {
                    isMaxUserCountReached = true;
                }
            }
            else
            {
                if (maxUser > count || string.Equals(companyType, CompanyType.Government, StringComparison.Ordinal))
                {
                    isMaxUserCountReached = true;
                }
            }

            return isMaxUserCountReached;
        }

        /// <summary>
        /// Sends the mail for update user.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="appUser">The application user.</param>
        /// <param name="userDetailData">The user detail data.</param>
        /// <param name="companyDetails">The company details.</param>
        /// <param name="isFutureUser">if set to <c>true</c> is future user.</param>
        /// <param name="newPassword">The new password.</param>
        /// <param name="loggedInUserDetail">The logged in user detail.</param>
        private void SendMailForUpdateUser(UserDetails userDetails, AppUser appUser, AppUser userDetailData, LI.Data.Entity.Company companyDetails, bool isFutureUser, string newPassword, AppUser loggedInUserDetail)
        {
            if (!string.IsNullOrWhiteSpace(appUser.Password) && userDetailData != null && !isFutureUser)
            {
                var cultureCode = _userDetailProvider.GetLanguage(userDetails.UserId);
                var templatePlaceHolders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.OldEmail, userDetailData.Email }, { Core.Common.Constants.Placeholder.NewEmail, appUser.Email }, { Core.Common.Constants.Placeholder.Password, newPassword } };
                if (loggedInUserDetail != null && userDetails.LoggedInUserId.HasValue)
                {
                    SendMail(appUser, companyDetails.IsMailtoAdmins, GetLoggedInUserRoles(userDetails.LoggedInUserId.Value) as List<string>, Core.Common.Constants.Template.UserEmailAddressChanged, templatePlaceHolders, loggedInUserDetail.Email, false, cultureCode);
                }
            }
        }

        /// <summary>
        /// Gets the status value.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>Return status.</returns>
        private static string GetStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status) || !string.Equals(status, UserStatusCode.NotYetActive, StringComparison.OrdinalIgnoreCase) || !string.Equals(status, UserStatusCode.Unconfirmed, StringComparison.OrdinalIgnoreCase))
            {
                status = UserStatusCode.Released;
            }

            return status;
        }

        /// <summary>
        /// Set updated user logs.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="userDetailData">The user detail data.</param>
        /// <param name="loggedInUserDetail">The logged in user detail.</param>
        private void UpdatedUserLog(UserDetails userDetails, AppUser userDetailData, AppUser loggedInUserDetail)
        {
            if ((userDetailData.Email != null && !string.Equals(userDetailData.Email, userDetails.Email, StringComparison.Ordinal)) || (userDetailData.FullName != null && !string.Equals(userDetailData.FullName, userDetails.FullName, StringComparison.Ordinal)))
            {
                SetUpdatedUserLog(true, userDetails, userDetailData, loggedInUserDetail);
                SetUpdatedUserLog(false, userDetails, userDetailData, loggedInUserDetail);
            }
        }

        /// <summary>
        /// Send the mail for add user.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="newPassword">The new password.</param>
        /// <param name="loggedInEmail">The logged in email.</param>
        /// <param name="appUser">The application user.</param>
        /// <param name="isMailtoAdmin">if set to <c>true</c> is mailto admin.</param>
        /// <param name="cultureCode">The culture code.</param>
        private void SendMailForAddUser(UserDetails userDetails, string newPassword, string loggedInEmail, AppUser appUser, bool isMailtoAdmin, string cultureCode)
        {
            var templatePlaceHolders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.UserEmail, userDetails.Email } };
            string templateKey;
            if (userDetails.SsoExist)
            {
                if (!userDetails.IsIgnoreSso)
                {
                    templateKey = Core.Common.Constants.Template.SsoNewAccountCreated;
                }
                else
                {
                    templatePlaceHolders.Add(Core.Common.Constants.Placeholder.Password, newPassword);
                    templateKey = Core.Common.Constants.Template.NewUserGeneratePassword;
                }
            }
            else
            {
                templatePlaceHolders.Add(Core.Common.Constants.Placeholder.Password, newPassword);
                templateKey = Core.Common.Constants.Template.NewUserGeneratePassword;
            }

            if (userDetails.LoggedInUserId != null)
            {
                SendMail(appUser, isMailtoAdmin, GetLoggedInUserRoles(userDetails.LoggedInUserId.Value) as List<string>, templateKey, templatePlaceHolders, loggedInEmail, true, cultureCode);
            }
        }

        /// <summary>
        /// Determines whether the specified user identifier has role.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="roles">The roles.</param>
        /// <returns>Returns true if roles are matched else false.</returns>
        private bool HasRole(int userId, IEnumerable<string> roles)
        {
            bool allowRole = false;
            if (roles != null)
            {
                var userRoles = GetUserRolesByUserId(userId);
                if (userRoles != null)
                {
                    allowRole = roles.Any(userRoles.ContainsWithoutCase);
                }
            }

            return allowRole;
        }

        /// <summary>
        /// Gets the user roles by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return lis of roles.</returns>
        private ICollection<string> GetUserRolesByUserId(int userId)
        {
            var userRoles = _userManagementUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
            AddDefaultRoles(userRoles);
            return userRoles;
        }

        /// <summary>
        /// Checks for import.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>Boolean to indicate status of check.</returns>
        private static bool CheckForImport(LI.Data.Entity.Company companyData)
        {
            //Do not allow to add or import users in the expired companies
            if (companyData != null)
            {
                DateTime contractEndDate = DateTime.MinValue;
                if (companyData.Contract_End != null)
                {
                    contractEndDate = companyData.Contract_End.Value;
                }

                if ((contractEndDate - DateTime.Now.Date).TotalDays < 0 && contractEndDate != DateTime.MinValue)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets the logged in user roles.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns logged-in user roles.</returns>
        private ICollection<string> GetLoggedInUserRoles(int loggedInUserId)
        {
            return _userManagementUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
        }

        /// <summary>
        /// Sends the welcome mail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userEmailAddress">The user email address.</param>
        /// <param name="globalPlaceHolders">The global place holders.</param>
        private void SendWelcomeMail(int userId, string userEmailAddress, Dictionary<string, string> globalPlaceHolders)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                ToEmail = userEmailAddress,
                IsHtmlBody = true
            };
            var cultureCode = _userManagementUnitOfWork.CompanyRepository.GetCompanyLanguagePreferenceByUserId(userId);
            if (!string.IsNullOrWhiteSpace(cultureCode))
            {
                _mailManager.UiCultureCode = cultureCode;
            }
            _mailManager.GlobalPlaceholders = globalPlaceHolders;
            _mailManager.TemplateKey = Core.Common.Constants.Template.UserWelcomeToLi;
            _mailManager.SetTemplate();
            _mailManager.SendMail(mailData);
        }

        /// <summary>
        /// Logs the event of accepted terms and conditions.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        private void LogEventOfAcceptedTermsAndConditions(int? userId, int? subSiteId)
        {
            var log = new SecurityLog
            {
                Timestamp = DateTime.Now,
                UserId = userId,
                EventId = EventType.AcceptTermsAndConditions,
                SubSiteId = subSiteId
            };
            _logger.LogSecurity(log);
        }

        /// <summary>
        /// Determines whether it is unblocked user for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns <c>true</c> if the user for the specified user identifier is unblocked ; otherwise <c>false</c>.
        /// </returns>
        private bool IsUnblockedUser(int userId)
        {
            string status = _userManagementUnitOfWork.AppUserRepository.GetUserStatusById(userId);
            return !string.IsNullOrWhiteSpace(status) && string.Equals(status, UserStatusCode.Released, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Dependencies the adjustment information.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="appUser">The application user.</param>
        /// <param name="userDetailData">The user detail data.</param>
        /// <returns>Return dependency info data.</returns>
        private static DependencyAdjustmentInfo DependencyAdjustmentInfo(UserDetails userDetails, AppUser appUser, AppUser userDetailData)
        {
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = false,
                UserId = appUser.UserID,
                CompanyId = userDetails.CompanyId,
                DepartmentName = string.IsNullOrWhiteSpace(userDetails.Department) ? "- Geen -" : userDetails.Department,
                OldDepartmentName = string.IsNullOrWhiteSpace(userDetailData.Department) ? "- Geen -" : userDetailData.Department,
                IsEditWithMove = false
            };
            return dependencyAdjustmentInfo;
        }

        /// <summary>
        /// Gets the status value.
        /// </summary>
        /// <param name="importUserDetail">The import user detail.</param>
        /// <param name="companyDetailsForImport">The company details for import.</param>
        /// <returns>Returns status.</returns>
        private static string GetStatusValue(ImportUserDetails importUserDetail, DataSet companyDetailsForImport)
        {
            var status = string.Empty;
            if (importUserDetail.FinalStartDate != DateTime.MinValue)
            {
                if (importUserDetail.FinalStartDate.HasValue && (importUserDetail.FinalStartDate.Value - DateTime.Now).TotalDays > 0)
                {
                    status = UserStatusCode.NotYetActive;
                }
            }
            else if (companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_Start") != DateTime.MinValue && (companyDetailsForImport.Tables[0].Rows[0].Field<DateTime>("Contract_Start") - DateTime.Now).TotalDays > 0)
            {
                status = UserStatusCode.NotYetActive;
            }

            return status;
        }

        /// <summary>
        /// Imports the user response.
        /// </summary>
        /// <param name="isConfirm">if set to <c>true</c> if confirm.</param>
        /// <param name="importUserResonse">The import user response.</param>
        /// <returns></returns>
        private static bool ConfirmValidation(bool isConfirm, ImportUserResponse importUserResonse)
        {
            if (isConfirm)
            {
                importUserResonse.ImportUsersStatus = ResponseStatus.InvalidUserImportNoData;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks the is free user indictor.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="isFree">if set to <c>true</c> [is free].</param>
        /// <returns>Return isfree boolean value.</returns>
        private bool CheckIsFreeUserIndictor(int? loggedInUserId, bool isFree)
        {
            if (loggedInUserId.HasValue)
            {
                var userRoles = GetLoggedInUserRoles(loggedInUserId.Value);
                if (userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator))
                {
                    isFree = false;
                }
            }

            return isFree;
        }

        /// <summary>
        /// Determines whether is logged in user company admin the specified logged in user identifier.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns true if logged-in user is company admin else return false.</returns>
        private bool IsLoggedInUserCompanyAdmin(int? loggedInUserId)
        {
            if (loggedInUserId.HasValue)
            {
                var userRoles = GetLoggedInUserRoles(loggedInUserId.Value);
                if (userRoles != null && userRoles.Contains(UserRole.CompanyAdministrator))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Updates the sso password generated.
        /// </summary>
        /// <param name="isAllowUserLevelPasswordGeneration">The is allow user level password generation.</param>
        /// <param name="userId">The user identifier.</param>
        private void UpdateSsoPasswordGenerated(bool? isAllowUserLevelPasswordGeneration, int userId)
        {
            if (isAllowUserLevelPasswordGeneration.HasValue && isAllowUserLevelPasswordGeneration.Value && userId > 0)
            {
                _userManagementUnitOfWork.AppUserRepository.UpdateSsoPasswordGeneratedByUser(userId);
            }
        }

        /// <summary>
        /// Updates the application user information by user.
        /// </summary>
        /// <param name="ssoPasswordGeneration">The sso password generation.</param>
        /// <param name="isAllowUserLevelPasswordGeneration">if set to <c>true</c> then allow user level password generation.</param>
        /// <param name="subscriptionType">Type of the subscription.</param>
        private static bool IsAddSsoProperties(string ssoPasswordGeneration, bool? isAllowUserLevelPasswordGeneration, string subscriptionType)
        {
            return string.Equals(subscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.Company, StringComparison.OrdinalIgnoreCase) || (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.User, StringComparison.OrdinalIgnoreCase) && isAllowUserLevelPasswordGeneration.HasValue && isAllowUserLevelPasswordGeneration.Value));

        }

        /// <summary>
        /// Determines whether given password is valid with specified user identifier
        /// </summary>
        /// <param name="changePasswordRequest">The change password request.</param>
        /// <returns>
        /// Returns true if old password match else false
        /// </returns>
        private bool IsValidPassword(ChangePasswordRequest changePasswordRequest)
        {
            var isValidPassword = false;
            if (changePasswordRequest.UserId > 0 && !string.IsNullOrWhiteSpace(changePasswordRequest.Password))
            {
                var existingPassword = _userManagementUnitOfWork.AppUserRepository.GetOldPasswordByUserId(changePasswordRequest.UserId);
                if (!string.IsNullOrWhiteSpace(existingPassword))
                {

                    isValidPassword = CryptoServiceProvider.VerifyPbkdf2Hash(changePasswordRequest.Password, existingPassword);
                }
            }
            return isValidPassword;
        }

        /// <summary>
        /// Sends the mail for self register user emailexist.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="appUser">The application user.</param>
        private void SendMailForExistSelfRegisterUserEmail(UserDetails userDetails, AppUser appUser)
        {
            var cultureCode = _userManagementUnitOfWork.CompanyRepository.GetCompanyLanguagePreferenceByUserId(userDetails.UserId);
            var templatePlaceHolders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.EmailAddress, userDetails.Email } };
            string templateKey = Core.Common.Constants.Template.SelfServiceUserEmailExist;
            SendMail(appUser, false, null, templateKey, templatePlaceHolders, "", false, cultureCode);
        }

        /// <summary>
        /// Sends the mail for self register invalid email.
        /// </summary>
        /// <param name="email">The email.</param>
        private void SendMailForSelfRegisterInvalidEmail(string email)
        {
            var appUser = new AppUser() { Email = email };
            var templatePlaceHolders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.UserEmail, appUser.Email } };
            SendMail(appUser, false, null, Core.Common.Constants.Template.SelfServiceUnknownUser, templatePlaceHolders, "", false, UiCultureCode);
        }

        /// <summary>
        /// Sends the mail for self register success  email.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="appUser">The application user.</param>
        private void SendMailForSelfRegisterSuccessEmail(UserDetails userDetails, AppUser appUser)
        {
            var userId = CryptoServiceProvider.EncryptAES(appUser.UserID.ToString(CultureInfo.InvariantCulture)).ToUrlEncode();
            var token = Guid.NewGuid().ToString().ToUrlEncode();
            var queryParameter = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(userId))
            {
                queryParameter.Add("id", userId);
            }

            if (!string.IsNullOrWhiteSpace(token))
            {
                queryParameter.Add("token", token);
            }
            var cultureCode = _userDetailProvider.GetLanguage(userDetails.UserId);
            var url = string.Format(CultureInfo.InvariantCulture, userDetails.Url, QueryStringValidator.GetQueryStringWithChecksum(queryParameter));
            var templatePlaceHolders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.SelfServiceConfirmationLink, url } };
            SendMail(appUser, false, new List<string>(), Core.Common.Constants.Template.SelfServiceRegistration, templatePlaceHolders, string.Empty, true, cultureCode);
        }

        /// <summary>
        /// Inserts the user.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <param name="appUser">The application user.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="newPassword">The new password.</param>
        /// <param name="responseStatus">The response status.</param>
        private void InsertUser(UserDetails userDetails, AppUser appUser, CompanyDTO companyDetail, ref string newPassword, ref string responseStatus)
        {
            _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (!_userManagementUnitOfWork.AppUserRepository.IsUserExist(appUser, userDetails.UseAlternativeUserIdentification))
            {
                if (!userDetails.IsSso && !userDetails.IsAutoLoginUserCreateRequest)
                {
                    newPassword = Core.Text.PasswordGenerator.GeneratePassword();
                    appUser.Password = CryptoServiceProvider.CreatePbkdf2Hash(newPassword);
                    appUser.Status = GetStatus(appUser.Status);
                }
                else
                {
                    appUser.Password = "";
                }

                bool isFutureUser = CheckFutureUser(userDetails.StartDate, companyDetail.Contract_Start);
                if (isFutureUser)
                {
                    appUser.Status = UserStatusCode.NotYetActive;
                }

                if (userDetails.IsSelfRegister)
                {
                    appUser.Status = UserStatusCode.Unconfirmed;
                }

                if (userDetails.IsSso)
                {
                    appUser.ActiveStatus = userDetails.ActiveStatus;
                    appUser.CurrentLogIn = DateTime.Now;
                    appUser.SSOStatus = CompanySsoStatusCode.AutomaticSso;
                    appUser.SAMLSubject = userDetails.SamlSubject;
                    if (userDetails.UseAlternativeUserIdentification)
                    {
                        appUser.IsEmailVerified = false;
                        appUser.AlternativeUserID = userDetails.AlternativeUserId;
                    }
                    else if (userDetails.IsUniversityUser)
                    {
                        appUser.IsEmailVerified = true;
                        var alternateUserId = GetAlternateUserId(userDetails.SamlSubject, userDetails.CompanyId);
                        if (!string.IsNullOrWhiteSpace(alternateUserId))
                        {
                            var dsUser = _userManagementUnitOfWork.AppUserRepository.GetUserId(alternateUserId);
                            if (dsUser == null)
                            {
                                appUser.AlternativeUserID = alternateUserId;
                            }
                        }
                    }
                    else
                    {
                        appUser.IsEmailVerified = true;
                    }
                }
                else
                {
                    appUser.ActiveStatus = userDetails.IsAutoLoginUserCreateRequest ? UserActiveStatusCode.ActiveRegular : UserStatusCode.Deactivated;
                    if (userDetails.IsIgnoreSso)
                    {
                        appUser.SSOStatus = CompanySsoStatusCode.Regular;
                        appUser.IsEmailVerified = true;
                    }
                    else
                    {
                        appUser.SSOStatus = string.Equals(userDetails.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) ? CompanySsoStatusCode.MigratedSso : CompanySsoStatusCode.Regular;
                        appUser.IsEmailVerified = true;
                    }
                }

                if (!userDetails.IsIgnoreSso && !userDetails.IsSso && IsAddSsoProperties(companyDetail.SsoPasswordGeneration, userDetails.IsAllowUserLevelPasswordGeneration, companyDetail.SubscriptionType))
                {
                    appUser.IsSsoPasswordGenerated = true;
                }

                var userId = _userManagementUnitOfWork.AppUserRepository.Add(appUser);
                appUser.UserID = userId;
            }
            else
            {
                responseStatus = ResponseStatus.Duplicate;
            }
        }

        /// <summary>
        /// Updates the user detail.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>Return response status and userid.</returns>
        private UserEditResponse UpdateUserDetail(UserDetails userDetails)
        {
            var userDetailData = _userManagementUnitOfWork.AppUserRepository.UserDetailsByUserId(userDetails.UserId);
            var companyDetails = _userManagementUnitOfWork.CompanyRepository.CompanyDetailsByCompanyId(userDetails.CompanyId);
            var userLegalIntelligenceAdministrator = IsUserLegalIntelligenceAdministrator(userDetails.LoggedInUserId);
            userDetails.IsAllowApiAccessToDeactivatedUser = userLegalIntelligenceAdministrator ? userDetails.IsAllowApiAccessToDeactivatedUser : userDetailData.IsAllowApiAccessToDeactivatedUser;
            userDetails.IsExcludeUserFromDeactivation = userLegalIntelligenceAdministrator ? userDetails.IsExcludeUserFromDeactivation : userDetailData.IsExcludeUserFromDeactivation;
            userDetails.IsFree = IsLoggedInUserCompanyAdmin(userDetails.LoggedInUserId) ? userDetailData.IsFree : userDetails.IsFree;
            string responseStatus = IsValidate(userDetails, userDetailData.IsFree, companyDetails, false);
            if (string.IsNullOrWhiteSpace(responseStatus))
            {
                var newPassword = string.Empty;
                var appUser = Mapper.Map<UserDetails, AppUser>(userDetails);
                var isFutureUser = CheckFutureUser(userDetails.StartDate, companyDetails.Contract_Start);
                if (!string.IsNullOrWhiteSpace(appUser.Email) && !string.Equals(userDetailData.Email, userDetails.Email, StringComparison.OrdinalIgnoreCase))
                {
                    _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    if (IsUserExist(userDetails, appUser, companyDetails, out newPassword))
                    {
                        return new UserEditResponse { ResponseStatus = ResponseStatus.Duplicate, UserId = userDetails.UserId };
                    }
                }

                appUser.Status = isFutureUser && userDetails.Status != null && string.Equals(userDetails.Status, UserStatusCode.NotYetActive, StringComparison.OrdinalIgnoreCase) && !string.Equals(userDetailData.Password, appUser.Password, StringComparison.OrdinalIgnoreCase) ? UserStatusCode.NotYetActive : appUser.Status;
#pragma warning disable S3358 // Ternary operators should not be nested
                appUser.SSOStatus = userDetails.IsIgnoreSso
                    ? CompanySsoStatusCode.Regular
                    : string.Equals(companyDetails.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) ? CompanySsoStatusCode.MigratedSso : CompanySsoStatusCode.Regular;
#pragma warning restore S3358 // Ternary operators should not be nested

                //Update user details
                if (_userManagementUnitOfWork.AppUserRepository.Update(appUser))
                {
                    UpdateSsoPasswordGenerated(userDetails.IsAllowUserLevelPasswordGeneration, userDetails.UserId);

                    if (userDetails.LoggedInUserId.HasValue)
                    {
                        var loggedInUserDetail = _userManagementUnitOfWork.AppUserRepository.UserDetailsByUserId(userDetails.LoggedInUserId.Value);
                        UpdatedUserLog(userDetails, userDetailData, loggedInUserDetail);
                        //log for update user
                        LogForAddUpdateUser(false, userDetails, userDetailData, loggedInUserDetail);
                        //Send mail
                        if (!string.IsNullOrWhiteSpace(appUser.Email))
                        {
                            var emailRegex = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
                            if (!emailRegex.IsMatch(appUser.Email))
                            {
                                return new UserEditResponse { ResponseStatus = ResponseStatus.InvalidEmail, UserId = userDetails.UserId };
                            }

                            SendMailForUpdateUser(userDetails, appUser, userDetailData, companyDetails, isFutureUser, newPassword, loggedInUserDetail);
                        }
                    }

                    //Adjust dossier and alerts rights 
                    if (!string.Equals(appUser.Department, userDetailData.Department, StringComparison.OrdinalIgnoreCase) && !AdjustDossierAndAlert(DependencyAdjustmentInfo(userDetails, appUser, userDetailData)))
                    {
                        return new UserEditResponse { ResponseStatus = ResponseStatus.Failure, UserId = userDetails.UserId };
                    }
                }
                else
                {
                    return new UserEditResponse { ResponseStatus = ResponseStatus.Failure, UserId = appUser.UserID };
                }

                userDetails.IsAllowSaveAndNew = !CheckForImport(companyDetails);
                return new UserEditResponse { ResponseStatus = ResponseStatus.Success, UserId = userDetails.UserId };
            }

            return new UserEditResponse { ResponseStatus = responseStatus, UserId = userDetails.UserId };
        }

        /// <summary>
        /// Gets the user unique identifier by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user uniqueId.
        /// </returns>
        public string GetUserUniqueIdById(int userId)
        {
            var uniqueId = "";
            if (userId > 0)
            {
                uniqueId = _userManagementUnitOfWork.AppUserRepository.GetUserUniqueIdById(userId);
                if (string.IsNullOrWhiteSpace(uniqueId))
                {
                    uniqueId = Guid.NewGuid().ToString();
                    _userManagementUnitOfWork.AppUserRepository.UpdateUniqueId(userId, uniqueId);
                }
            }

            return uniqueId;
        }

        /// <summary>
        /// Determines whether it is user of legal intelligence administrator for the specified logged in user identifier].
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// <c>true</c> if it is user of legal intelligence administrator for the specified logged in user identifier; otherwise, <c>false</c>.
        /// </returns>
        private bool IsUserLegalIntelligenceAdministrator(int? loggedInUserId)
        {
            return loggedInUserId != null && HasRole(loggedInUserId.Value, new List<string>(new[] { UserRole.LegalIntelligenceAdministrator }));
        }

        /// <summary>
        /// Determines whether is valid automatic log on key the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        /// True if is valid automatic log on key the specified user identifier; otherwise, false.
        /// </returns>
        public bool IsValidAutoLogOnKey(int userId, string autoLogOnKey)
        {
            return userId > 0 && !string.IsNullOrWhiteSpace(autoLogOnKey) && _userManagementUnitOfWork.AppUserRepository.IsValidAutoLogOnKey(userId, autoLogOnKey);
        }

        /// <summary>
        /// Gets the user automatic log on key by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user automatic log on key
        /// </returns>
        public string GetUserAutoLogOnKeyById(int userId)
        {
            var autoLogOnKey = _userManagementUnitOfWork.AppUserRepository.GetUserAutoLogOnKeyById(userId);
            if (string.IsNullOrWhiteSpace(autoLogOnKey))
            {
                autoLogOnKey = Guid.NewGuid().ToString();
                _userManagementUnitOfWork.AppUserRepository.UpdateAutoLogOnKey(userId, autoLogOnKey);
            }

            return autoLogOnKey;
        }

        /// <summary>
        /// Checks the user import.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <param name="importUserResponse">The import user response.</param>
        /// <param name="companyDetailsForImport">The company details for import.</param>
        /// <returns>
        /// Returns tue if valid data import else false.
        /// </returns>
        private bool CheckUserImport(ImportUserRequest importUserRequest, ImportUserResponse importUserResponse, DataSet companyDetailsForImport)
        {
            foreach (var importUserDetail in importUserResponse.UserDetails)
            {
                if (!_importUserValidator.IsUserDataValid(importUserDetail))
                {
                    if (!ConfirmValidation(importUserRequest.IsConfirm, importUserResponse))
                    {
                        return true;
                    }

                    continue;
                }

                if (!_importUserValidator.IsUserDateValid(importUserDetail, companyDetailsForImport))
                {
                    if (!ConfirmValidation(importUserRequest.IsConfirm, importUserResponse))
                    {
                        return true;
                    }

                    continue;
                }

                string status = GetStatusValue(importUserDetail, companyDetailsForImport);
                if (!string.IsNullOrWhiteSpace(importUserDetail.Email))
                {
                    if (importUserResponse.UserDetails.Count(x => x.Email == importUserDetail.Email) > 1)
                    {
                        importUserDetail.ImportUserDetailStatus = ResponseStatus.EmailExist;
                        if (!ConfirmValidation(importUserRequest.IsConfirm, importUserResponse))
                        {
                            return true;
                        }

                        continue;
                    }

                    var appUser = Mapper.Map<ImportUserDetails, AppUser>(importUserDetail);
                    _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    if (_userManagementUnitOfWork.AppUserRepository.IsUserExist(appUser, false))
                    {
                        importUserDetail.ImportUserDetailStatus = ResponseStatus.EmailAlreadyExist;
                        if (!ConfirmValidation(importUserRequest.IsConfirm, importUserResponse))
                        {
                            return true;
                        }

                        continue;
                    }
                }

                importUserDetail.ImportUserDetailStatus = string.Equals(status, UserStatusCode.NotYetActive, StringComparison.OrdinalIgnoreCase) ? ResponseStatus.SuccessImportFutureUser : ResponseStatus.SuccessImportUser;
                importUserDetail.IsImportValid = true;
            }

            return false;
        }

        /// <summary>
        /// Verifies the email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns email verification response.
        /// </returns>
        public EmailVerificationResponse VerifyEmailAddress(int userId, string emailAddress)
        {
            EmailVerificationResponse emailVerificationResponse = null;
            var userDetail = _userManagementUnitOfWork.AppUserRepository.GetUserDetailByUserIdAndEmail(userId, emailAddress);
            if (userDetail != null)
            {
                emailVerificationResponse = new EmailVerificationResponse
                {
                    Email = userDetail.Email,
                    IsEmailAlreadyVerified = userDetail.IsEmailVerified ?? false
                };
                _userManagementUnitOfWork.AppUserRepository.SetEmailVerified(userId);
            }

            return emailVerificationResponse;
        }

        /// <summary>
        /// Updates the user information.
        /// </summary>
        /// <param name="userInformationData">The user information data.</param>
        /// <returns>
        /// Return status
        /// </returns>
        public string UpdateUserInformation(UpdateUserInformationRequest userInformationData)
        {
            if (userInformationData != null && userInformationData.IsCreateMode)
            {
                if (!string.IsNullOrWhiteSpace(userInformationData.Email))
                {
                    var userDetails = _userManagementUnitOfWork.AppUserRepository.GetUserByEmailAddress(userInformationData.Email);
                    if (userDetails != null)
                    {
                        return ResponseStatus.EmailAlreadyExist;
                    }
                }

                return ResponseStatus.Success;
            }

            if (userInformationData != null)
            {
                _userManagementUnitOfWork.AppUserRepository.UpdateUserStatusByUserId(userInformationData.UserId, userInformationData.UserStatus);
                _userManagementUnitOfWork.AppUserRepository.UpdateUniversityUserDetails(userInformationData.UserId, userInformationData.Email, userInformationData.FullName);
                if (userInformationData.UseAlternativeUserId && !string.IsNullOrWhiteSpace(userInformationData.Email))
                {
                    var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.EmailVerificationLink, userInformationData.Url } };
                    string fromEmailAddress = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode);
                    string fromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode);

                    _mailManager.GlobalPlaceholders = userInformationData.EmailTemplateData?.GlobalPlaceholders;
                    _mailManager.TemplatePlaceholders = templatePlaceholder;
                    _mailManager.TemplateKey = Core.Common.Constants.Template.SsoEmailVerificationAlternateUserId;
                    _mailManager.SetTemplate();
                    var mailData = new MailData
                    {
                        FromEmail = fromEmailAddress,
                        FromName = fromName,
                        ToEmail = userInformationData.Email,
                        IsHtmlBody = true
                    };
                    _mailManager.SendMail(mailData);
                }
            }

            return ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <param name="forgotPasswordRequest">The forgot password request.</param>
        /// <returns>
        /// Returns Forgot password response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public ForgotPasswordResponse GetPassword(ForgotPasswordRequest forgotPasswordRequest)
        {
            var forgotPasswordResponse = new ForgotPasswordResponse();
            var subSiteId = GetSubSiteId();
            var isAllowPasswordGeneration = false;
            var ssoCompanyDetail = new CompanyDTO();
            if (forgotPasswordRequest != null)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                forgotPasswordResponse = CheckEmailForChangePassword(forgotPasswordRequest.Email);
                if (forgotPasswordResponse.UserId.HasValue)
                {
                    var isAllowSelfService = _userManagementUnitOfWork.AppUserRepository.GetAllowSelfServiceByUserId(forgotPasswordResponse.UserId.Value);
                    if (!isAllowSelfService)
                    {
                        ssoCompanyDetail = _userManagementUnitOfWork.CompanyRepository.GetCompanySsoDetails(forgotPasswordRequest.Email);
                        if (ssoCompanyDetail != null)
                        {
                            isAllowPasswordGeneration = _userManagementUnitOfWork.AppUserRepository.IsAllowPasswordGeneration(ssoCompanyDetail.CompID, forgotPasswordResponse.UserId.Value);
                            if (string.Equals(ssoCompanyDetail.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase))
                            {
                                var log = new SecurityLog
                                {
                                    Timestamp = DateTime.Now,
                                    Remark = "Password generation failed for user " + forgotPasswordRequest.Email,
                                    EventId = EventType.ForgotPasswordRequestFail,
                                    SubSiteId = subSiteId
                                };
                                _logger.LogSecurity(log);
                                return forgotPasswordResponse;
                            }
                        }
                    }

                    var templatePlaceholder = new Dictionary<string, string>();
                    if (ssoCompanyDetail != null && string.Equals(ssoCompanyDetail.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && !isAllowPasswordGeneration && !(ssoCompanyDetail.IsIgnoreSso.HasValue && ssoCompanyDetail.IsIgnoreSso.Value))
                    {
                        _mailManager.TemplateKey = Core.Common.Constants.Template.SsoUserForgotPasswordRequestDenied;
                    }
                    else
                    {
                        var queryParameter = new Dictionary<string, string> { { "src", CryptoServiceProvider.GetSHA512Hash(forgotPasswordRequest.Email.Trim().ToLowerInvariant()) }, { "tk", CryptoServiceProvider.EncryptAES(forgotPasswordResponse.UserId.Value.ToString(CultureInfo.InvariantCulture)) }, { "u", CryptoServiceProvider.EncryptAES(Guid.NewGuid().ToString()) } };
                        var newUrl = string.Format(CultureInfo.InvariantCulture, forgotPasswordRequest.BaseUrl + "?{0}", QueryStringValidator.GetQueryStringWithChecksum(queryParameter));
                        templatePlaceholder.Add(Core.Common.Constants.Placeholder.GenerateNewPasswordUrl, newUrl);
                        _mailManager.TemplateKey = Core.Common.Constants.Template.UserForgotPassword;
                    }
                    var cultureCode = _userDetailProvider.GetLanguage(forgotPasswordResponse.UserId.Value);
                    _mailManager.TemplatePlaceholders = templatePlaceholder;
                    _mailManager.GlobalPlaceholders = forgotPasswordRequest.EmailTemplateData?.GlobalPlaceholders;
                    _mailManager.UiCultureCode = cultureCode;
                    _mailManager.SetTemplate();
                    var mailData = new MailData
                    {
                        FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                        FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                        ToEmail = forgotPasswordRequest.Email,
                        IsHtmlBody = true
                    };
                    var isSent = _mailManager.SendMail(mailData);

                    if (isAllowSelfService)
                    {
                        _userManagementUnitOfWork.AppUserRepository.UpdateSelfServiceUserLastActivatedOnDate(forgotPasswordResponse.UserId.Value);
                    }

                    if (ssoCompanyDetail != null && string.Equals(ssoCompanyDetail.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && isAllowPasswordGeneration && !(ssoCompanyDetail.IsSsoPasswordGenerated.HasValue && ssoCompanyDetail.IsSsoPasswordGenerated.Value) && isSent)
                    {
                        _userManagementUnitOfWork.AppUserRepository.UpdateSsoPasswordGenerated(forgotPasswordResponse.UserId.Value);
                    }

                    var logData = new SecurityLog
                    {
                        Timestamp = DateTime.Now,
                        UserId = forgotPasswordResponse.UserId,
                        EventId = EventType.ForgotPassword,
                        SubSiteId = subSiteId
                    };
                    _logger.LogSecurity(logData);
                }
            }

            return forgotPasswordResponse;
        }

        /// <summary>
        /// Checks the email for change password.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns Forgot password response
        /// </returns>
        private ForgotPasswordResponse CheckEmailForChangePassword(string email)
        {
            var forgotPasswordResponse = new ForgotPasswordResponse();
            var userDetails = _userManagementUnitOfWork.AppUserRepository.GetUserDetailsByEmailId(email);
            if (userDetails != null)
            {
                var startDate = userDetails.StartDate ?? userDetails.CompanyContractStart;
                var endDate = userDetails.EndDate ?? userDetails.CompanyContractEnd;
                if ((DateTime.Now - startDate).TotalMinutes >= 0 && endDate.HasValue && (endDate.Value - DateTime.Now).TotalDays >= 0)
                {
                    var status = userDetails.Status;
                    if (string.Equals(status, UserStatusCode.Deactivated) || string.Equals(status, UserStatusCode.Released) || string.Equals(status, UserStatusCode.Valid) || string.Equals(status, UserStatusCode.Blocked))
                    {
                        forgotPasswordResponse.UserId = userDetails.UserID;
                        forgotPasswordResponse.Status = ResponseStatus.Valid;
                        forgotPasswordResponse.IsValid = true;
                    }
                }
                else
                {
                    forgotPasswordResponse.IsValid = false;
                    forgotPasswordResponse.Status = ResponseStatus.AccountDeactivated;
                }
            }
            else
            {
                forgotPasswordResponse.IsValid = true;
            }

            return forgotPasswordResponse;
        }

        ///<summary>
        /// Confirms the registration.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string ConfirmRegistration(ConfirmRegistrationRequest requestData)
        {
            if (requestData != null)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userData = _userManagementUnitOfWork.AppUserRepository.GetUserDetailById(requestData.UserId);
                if (userData.HasData())
                {
                    var dataRow = userData.Tables[0].Rows[0];
                    if (!requestData.IsReactivate)
                    {
                        if (!string.IsNullOrWhiteSpace(dataRow.Field<string>("Status")) && string.Equals(dataRow.Field<string>("Status"), UserStatusCode.Unconfirmed, StringComparison.OrdinalIgnoreCase))
                        {
                            var newPassword = Core.Text.PasswordGenerator.GeneratePassword();
                            var userDetails = new AppUser
                            {
                                UserID = dataRow.Field<int>("UserID"),
                                CompID = dataRow.Field<int>("CompID"),
                                Email = dataRow.Field<string>("Email"),
                                Department = dataRow.Field<string>("Department"),
                                Status = dataRow.Field<string>("Status"),
                                Password = CryptoServiceProvider.CreatePbkdf2Hash(newPassword),
                                IsIgnoreSSO = dataRow.Field<bool?>("IsIgnoreSSO")
                            };
                            var isUpdateSsoUserLastActivateDate = !dataRow.IsNull("AllowSelfService") && dataRow.Field<bool>("AllowSelfService") && !string.IsNullOrWhiteSpace(dataRow.Field<string>("Status")) && string.Equals(dataRow.Field<string>("Status"), UserStatusCode.Deactivated, StringComparison.OrdinalIgnoreCase);
                            _userManagementUnitOfWork.AppUserRepository.SavePassword(userDetails, null, isUpdateSsoUserLastActivateDate);
                            UpdateAccountValidationDate(dataRow.Field<string>("SubscriptionType"), userDetails.UserID);
                            var reEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
                            if (!string.IsNullOrWhiteSpace(dataRow.Field<string>("VerifiedEmail")))
                            {
                                var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.UserEmail, userDetails.Email }, { Core.Common.Constants.Placeholder.Password, newPassword } };
                                var adminMailId = "";
                                _mailManager.TemplateKey = Core.Common.Constants.Template.UserGeneratePassword;
                                if (_userManagementUnitOfWork.CompanyRepository.IsMailToCompanyAdminsEnabled(userDetails.CompID))
                                {
                                    var adminEmailAddress = _userManagementUnitOfWork.AppUserRepository.GetAdminEmailAddress(userDetails.Email);
                                    if (adminEmailAddress.HasData())
                                    {
                                        adminMailId = adminEmailAddress.Tables[0].Rows[0].Field<string>("Email");
                                    }
                                }

                                if (reEmail.IsMatch(userDetails.Email))
                                {
                                    _mailManager.GlobalPlaceholders = requestData.EmailTemplateData.GlobalPlaceholders;
                                    _mailManager.TemplatePlaceholders = templatePlaceholder;
                                    _mailManager.SetTemplate();
                                    var mailData = new MailData
                                    {
                                        FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                                        FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                                        Bcc = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InquiryEmailSendTo, SubSiteCode),
                                        ToEmail = userDetails.Email,
                                        Cc = adminMailId,
                                        IsHtmlBody = true
                                    };
                                    _mailManager.SendMail(mailData);
                                    _userManagementUnitOfWork.AppUserRepository.UpdateUserStatusWithLastActivatedOnDate(userDetails.UserID, UserStatusCode.Released);
                                    _userManagementUnitOfWork.AppUserRepository.SetEmailVerified(userDetails.UserID);
                                }

                                var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
                                {
                                    UserId = userDetails.UserID,
                                    CompanyId = userDetails.CompID,
                                    DepartmentName = userDetails.Department,
                                    IsEditWithMove = false,
                                    IsNew = false,
                                    OldDepartmentName = userDetails.Department
                                };
                                _dependencyAdjustment.AdjustAlertAccess(dependencyAdjustmentInfo);
                                _dependencyAdjustment.AdjustDossierAccess(dependencyAdjustmentInfo);
                            }

                            return ResponseStatus.Confirm;
                        }

                        return ResponseStatus.AlreadyRegistered;
                    }

                    if (!string.IsNullOrWhiteSpace(dataRow.Field<string>("Status")) && string.Equals(dataRow.Field<string>("Status"), UserStatusCode.Deactivated))
                    {
                        _userManagementUnitOfWork.AppUserRepository.UpdateUserStatusWithLastActivatedOnDate(requestData.UserId, UserStatusCode.Valid);
                        var templatePlaceholder = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.UserEmail, dataRow.Field<string>("Email") } };
                        _mailManager.TemplatePlaceholders = templatePlaceholder;
                        _mailManager.GlobalPlaceholders = requestData.EmailTemplateData.GlobalPlaceholders;
                        _mailManager.TemplateKey = Core.Common.Constants.Template.SelfServiceReactivated;
                        _mailManager.SetTemplate();
                        var mailData = new MailData
                        {
                            FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                            FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                            ToEmail = dataRow.Field<string>("Email"),
                            IsHtmlBody = true
                        };
                        _mailManager.SendMail(mailData);
                        return ResponseStatus.Reactivate;
                    }

                    return ResponseStatus.AlreadyActivated;
                }

                return ResponseStatus.UserNotFound;
            }

            return ResponseStatus.Success;
        }

        /// <summary>
        /// Updates the account validation date.
        /// </summary>
        /// <param name="subscriptionType">Type of the subscription.</param>
        /// <param name="userId">The user identifier.</param>
        private void UpdateAccountValidationDate(string subscriptionType, int userId)
        {
            if (string.Equals(subscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase))
            {
                var ssoUserDetails = _userManagementUnitOfWork.AppUserRepository.GetUserSsoDetails(userId);
                if (!(ssoUserDetails.IsIgnoreSSO.HasValue && ssoUserDetails.IsIgnoreSSO.Value) && ssoUserDetails.IsSsoPasswordGenerated.HasValue && ssoUserDetails.IsSsoPasswordGenerated.Value && (string.Equals(ssoUserDetails.SsoPasswordGeneration, SsoPasswordGenerationOptions.Company, StringComparison.OrdinalIgnoreCase) || (string.Equals(ssoUserDetails.SsoPasswordGeneration, SsoPasswordGenerationOptions.User, StringComparison.OrdinalIgnoreCase) && ssoUserDetails.IsAllowUserLevelPasswordGeneration.HasValue && ssoUserDetails.IsAllowUserLevelPasswordGeneration.Value)))
                {
                    _userManagementUnitOfWork.AppUserRepository.UpdateAccountValidationDate(userId);
                }
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="emailToUsersRequest">The email to users request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        public string SendMail(EmailToUsersRequest emailToUsersRequest)
        {
            if (emailToUsersRequest != null && emailToUsersRequest.CompanyId.HasValue && emailToUsersRequest.CompanyId.Value > 0 && emailToUsersRequest.LoggedInUserId != null)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userActiveStatusToleranceMinutes = DateTime.Now.AddMinutes(-1 * ConfigurationParameter.UserActiveStatusToleranceMinutes);
                var userName = _userManagementUnitOfWork.AppUserRepository.GetUserName(emailToUsersRequest.LoggedInUserId ?? 0);
                var loggedInUserEmail = _userManagementUnitOfWork.AppUserRepository.GetEmailByUserId(emailToUsersRequest.LoggedInUserId.Value);
                var users = _userManagementUnitOfWork.AppUserRepository.GetAllUsers(emailToUsersRequest.CompanyId, emailToUsersRequest.SelectedUserGroups, userActiveStatusToleranceMinutes);
                if (users.HasData())
                {
                    var templatePlaceHolders = new Dictionary<string, string> { { Core.Common.Constants.Placeholder.UserMailSubject, emailToUsersRequest.EmailSubject }, { Core.Common.Constants.Placeholder.UserMailContent, emailToUsersRequest.EmailText }, { Core.Common.Constants.Placeholder.UserName, userName } };
                    var mailData = new MailData
                    {
                        FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                        IsHtmlBody = true,
                        FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                        ToEmail = loggedInUserEmail
                    };
                    var cultureCode = _userManagementUnitOfWork.CompanyRepository.GetCompanyLanguagePreferenceByUserId(users.Tables[0].Rows[0].Field<int>("UserID"));
                    _mailManager.TemplateText = emailToUsersRequest.EmailText;
                    _mailManager.Subject = emailToUsersRequest.EmailSubject;
                    _mailManager.TemplatePlaceholders = templatePlaceHolders;
                    _mailManager.GlobalPlaceholders = emailToUsersRequest.EmailTemplateData?.GlobalPlaceholders;
                    _mailManager.TemplateKey = Core.Common.Constants.Template.AdminEmailToUsers;
                    _mailManager.UiCultureCode = cultureCode;
                    _mailManager.SetTemplate();
                    SendMail(mailData, users, loggedInUserEmail);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.UserNotFound;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Gets the email by active user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns emailId for specific user</returns>
        public string GetEmailByActiveUserId(int userId)
        {
            return _userManagementUnitOfWork.AppUserRepository.GetEmailByActiveUserId(userId);
        }

        /// <summary>
        /// Generates the password.
        /// </summary>
        /// <param name="generatePasswordRequest">The generate password request.</param>
        /// <returns>Returns the status</returns>
        public string GeneratePassword(GeneratePasswordRequest generatePasswordRequest)
        {
            var emailId = _userManagementUnitOfWork.AppUserRepository.GetEmailByActiveUserId(generatePasswordRequest.UserId);
            if (!string.IsNullOrWhiteSpace(emailId))
            {
#pragma warning disable IDE0046 // Convert to conditional expression
                if (!ValidateEmail(emailId, generatePasswordRequest.EncryptEmail))
                {
                    return ResponseStatus.InvalidEmail;
                }
#pragma warning restore IDE0046 // Convert to conditional expression
                return SendPassword(emailId, generatePasswordRequest.EmailTemplateData.GlobalPlaceholders, generatePasswordRequest.UniqueId) ? ResponseStatus.Success : ResponseStatus.Invalid;
            }
            return ResponseStatus.UserNotFound;
        }

        /// <summary>
        /// Gets the multiple session prevention token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns multi session prevention token</returns>
        public string GetMultipleSessionsPreventionToken(int userId)
        {
            var token = _distributedCacheClient.GetItem<string>(GetKey(userId));
            if (string.IsNullOrWhiteSpace(token))
            {
                token = _userManagementUnitOfWork.AppUserRepository.GetMultipleSessionPreventionToken(userId);
                if (!string.IsNullOrWhiteSpace(token))
                {
                    _distributedCacheClient.Store(GetKey(userId), token, DateTime.Now.AddMinutes(720));
                }
            }
            return token;
        }

        /// <summary>
        /// Removes the multiple sessions token cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void RemoveMultipleSessionsTokenCache(int userId)
        {
            if (userId <= 0) return;
            _distributedCacheClient.Remove(GetKey(userId));
        }

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string RegisterAsTeacher(RegisterAsTeacherRequest request)
        {
            if (request != null && request.UserId > 0)
            {
                var user = new AppUserDTO
                {
                    UserID = request.UserId,
                    FullName = request.FullName,
                    Telephone = request.PhoneNo,
                    UserDisciplineId = request.DisciplineId
                };
                var status = _userManagementUnitOfWork.AppUserRepository.RegisterAsTeacher(user);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    if(request.Fields != null)
                    {
                        _userManagementUnitOfWork.UserFieldRepository.Add(request.Fields.Select(x => new UserField { Field = x, UserId = request.UserId }).ToList());
                    }
                    _userManagementUnitOfWork.UserProfessionalRoleRepository.Add(request.ProfessionalRoles, request.UserId);
                }
                return status;
            }
            return ResponseStatus.NoDataFound;
        }

        /// <summary>
        /// Validates the email.
        /// </summary>
        /// <param name="emailId">The email identifier.</param>
        /// <param name="encryptedEmailInRequest">The encrypted email in request.</param>
        /// <returns>Returns true when email validation is successful otherwise return false</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        private static bool ValidateEmail(string emailId, string encryptedEmailInRequest)
        {
            var isValid = true;
            var encryptedEmailInLowerCase = CryptoServiceProvider.GetSHA512Hash(emailId.Trim().ToLowerInvariant());
            if (!string.Equals(encryptedEmailInLowerCase, encryptedEmailInRequest, StringComparison.OrdinalIgnoreCase))
            {
                var encryptedEmail = CryptoServiceProvider.GetSHA512Hash(emailId.Trim());
                if (!string.Equals(encryptedEmail, encryptedEmailInRequest, StringComparison.OrdinalIgnoreCase))
                {
                    isValid = false;
                }
            }
            return isValid;
        }

        /// <summary>
        /// Sends the password.
        /// </summary>
        /// <param name="userEmailAddress">The user email address.</param>
        /// <param name="placeHolder">The place holder.</param>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>Returns true if mail send; otherwise false</returns>
        private bool SendPassword(string userEmailAddress, Dictionary<string, string> placeHolder, string uniqueId)
        {
            _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userId = _userManagementUnitOfWork.AppUserRepository.GetUserIdByEmail(userEmailAddress);
            var userData = new AppUser
            {
                Email = userEmailAddress,
                Status = UserStatusCode.Released,
                UserID = userId > 0 ? userId : 0
            };
            var isValid = GenerateNewPassword(userData);
            if (isValid)
            {
                var templatePlaceholder = new Dictionary<string, string>
                {
                    { Core.Common.Constants.Placeholder.UserEmail, userData.Email },
                    { Core.Common.Constants.Placeholder.Password, userData.Password },
                };
                _mailManager.GlobalPlaceholders = placeHolder.HasItem() ? placeHolder : null;
                _mailManager.TemplateKey = Core.Common.Constants.Template.UserGeneratePassword;
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.SetTemplate();
                var mailData = new MailData
                {
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                    Bcc = null,
                    ToEmail = userEmailAddress,
                    Cc = null,
                    IsHtmlBody = true,
                };
                _mailManager.SendMail(mailData);
                var logData = new SecurityLog
                {
                    Timestamp = DateTime.Now,
                    UserId = userId,
                    EventId = EventType.UserAccountNewPasswordGenerated,
                    SubSiteId = GetSubSiteId(),
                    Token = uniqueId
                };
                _logger.LogSecurity(logData);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Generates the new password.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <returns>Returns true if successfully generate new password otherwise false</returns>
        private bool GenerateNewPassword(AppUser appUser)
        {
            if (appUser.UserID > 0)
            {
                string newPassword = Core.Text.PasswordGenerator.GeneratePassword();
                appUser.Password = CryptoServiceProvider.CreatePbkdf2Hash(newPassword);
                if (string.IsNullOrWhiteSpace(appUser.Status) || !string.Equals(appUser.Status, UserStatusCode.NotYetActive, StringComparison.OrdinalIgnoreCase) || !string.Equals(appUser.Status, UserStatusCode.Unconfirmed, StringComparison.OrdinalIgnoreCase))
                {
                    appUser.Status = UserStatusCode.Released;
                }
                var isUpdateSsoUserLastActivateDate = false;
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userData = _userManagementUnitOfWork.AppUserRepository.GetUserStatusAndSelfServiceById(appUser.UserID);
                if (userData != null && userData.AllowSelfService && !string.IsNullOrWhiteSpace(userData.Status) && string.Equals(userData.Status, UserStatusCode.Deactivated, StringComparison.OrdinalIgnoreCase))
                {
                    isUpdateSsoUserLastActivateDate = true;
                }
                _userManagementUnitOfWork.AppUserRepository.SavePassword(appUser, null, isUpdateSsoUserLastActivateDate);
                appUser.Password = newPassword;
                UpdateAccountValidationDate(userData?.SubscriptionType, appUser.UserID);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Gets the sub site identifier.
        /// </summary>
        /// <returns>
        /// Returns sub site identifier
        /// </returns>
        private int GetSubSiteId()
        {
            return _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns cache key </returns>
        private static string GetKey(int userId)
        {
            return string.Format(CultureInfo.InvariantCulture, SessionTokenCacheKey, userId);
        }

        #endregion
    }
}