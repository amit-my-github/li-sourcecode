using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.User;
using System;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Automatic login token manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAutoLoginTokenManager" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public class AutoLoginTokenManager:BusinessBase, IAutoLoginTokenManager
    {

        #region Member variables

        /// <summary>
        /// The automatic login token provider
        /// </summary>
        private readonly IAutoLoginTokenProvider _autoLoginTokenProvider;

        /// <summary>
        /// The user management
        /// </summary>
        private readonly IUserManagement _userManagement;
        
        /// <summary>
        /// The access check unit of work
        /// </summary>
        private readonly IAccessCheckUnitOfWork _accessCheckUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLoginTokenManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="userManagement">The user management.</param>
        /// <param name="autoLoginTokenProvider">The automatic login token provider.</param>
        /// <param name="accessCheckUnitOfWork">The access check unit of work.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public AutoLoginTokenManager(string subSiteCode, IUserManagement userManagement, IAutoLoginTokenProvider autoLoginTokenProvider, IAccessCheckUnitOfWork accessCheckUnitOfWork)
        {
            _userManagement = userManagement;
            _autoLoginTokenProvider = autoLoginTokenProvider;
            _accessCheckUnitOfWork = accessCheckUnitOfWork;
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
            _userManagement.SubSiteCode = subSiteCode;
            _autoLoginTokenProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _userManagement.UiCultureCode = uiCultureCode;
            _autoLoginTokenProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic login token response
        /// </returns>
        public AutoLoginTokenResponse GenerateToken(AutoLoginTokenRequest request)
        {
            var response = new AutoLoginTokenResponse {Status = ResponseStatus.Invalid};
            if (request != null && request.ReferencedUserId > 0 && !string.IsNullOrWhiteSpace(request.EmailAddress))
            {
                var companyId = _accessCheckUnitOfWork.AppUserRepository.GetCompanyId(request.ReferencedUserId) ?? 0;
                if (companyId > 0)
                {                    
                    var existingUserInformation = _accessCheckUnitOfWork.AppUserRepository.GetUserDetailToGenerateAutoLoginToken(null, request.EmailAddress);
                    var userId = existingUserInformation != null ? GetExistingUserId(companyId, existingUserInformation, response) : CreateUser(companyId, request, response);
                    if (userId > 0)
                    {
                        response =  new AutoLoginTokenResponse
                        {
                            UserId = userId,
                            Status = ResponseStatus.Success
                        };
                    }
                }
            }
            return response;
        }
        
        /// <summary>
        /// Gets the existing user identifier.
        /// </summary>
        /// <param name="referenceUserCompanyId">The company identifier.</param>
        /// <param name="existingUserInformation">The existing user information.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns existing user identifier once validate.
        /// </returns>
        private int GetExistingUserId(int referenceUserCompanyId, AppUserDTO existingUserInformation, AutoLoginTokenResponse response)
        {
            var userId = 0;
            if (referenceUserCompanyId != existingUserInformation.CompID)
            {
                response.Status = ResponseStatus.NotAllowed;
            }
            else
            {
                var validateUserStatus = _autoLoginTokenProvider.ValidateUser(existingUserInformation, true);
                if (string.IsNullOrWhiteSpace(validateUserStatus))
                {
                    userId = existingUserInformation.UserID;
                }
                else
                {
                    response.Status = validateUserStatus;
                }
            }
            return userId;
        }

        /// <summary>
        /// Creates the user.
        /// </summary>
        /// <param name="referenceUserCompanyId">The reference user company identifier.</param>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns Automatic login token response
        /// </returns>
        private int CreateUser(int referenceUserCompanyId, AutoLoginTokenRequest request, AutoLoginTokenResponse response)
        {
            var userId = 0;
            var isAllowedToCreateUser = _accessCheckUnitOfWork.AppUserRepository.IsUserAllowedToCreateNewUserForAutoLogin(request.ReferencedUserId);
            if (isAllowedToCreateUser)
            {                
                var createUserResponse = AddUser(request, referenceUserCompanyId);
                if (createUserResponse != null)
                {
                    if (string.Equals(ResponseStatus.Success, createUserResponse.ResponseStatus, StringComparison.OrdinalIgnoreCase) && createUserResponse.UserId.HasValue)
                    {
                        userId = createUserResponse.UserId.Value;
                        SetDefaultSubSitePreference(referenceUserCompanyId, userId);
                    }
                    response.Status = createUserResponse.ResponseStatus;
                }
            }
            else
            {
                response.Status = ResponseStatus.NotAllowedToCreateNewUserForAutoLogin;
            }
            return userId;
        }
        
        /// <summary>
        /// Adds the user.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="referenceUserCompanyId">The reference user company identifier.</param>
        /// <returns>
        /// Returns add user response
        /// </returns>
        private UserEditResponse AddUser(AutoLoginTokenRequest request, int referenceUserCompanyId)
        {
            var userDetails = new UserDetails
            {
                Email = request.EmailAddress,
                FullName = request.EmailAddress.Substring(0, request.EmailAddress.IndexOf('@')),
                Status = UserStatusCode.Valid,
                MarkDeleted = "N",
                LoggedInUserId = request.ReferencedUserId,
                CompanyId = referenceUserCompanyId,
                StartDate = DateTime.Now.Date,
                IsExcludeUserFromDeactivation = true,
                IsAllowApiAccessToDeactivatedUser = true,
                IsAutoLoginUserCreateRequest = true,                
                SubscriptionType = _accessCheckUnitOfWork.CompanyRepository.GetCompanySubscriptionType(referenceUserCompanyId)
            };
            return  _userManagement.Add(userDetails);            
        }

        /// <summary>
        /// Sets the default sub site preference.
        /// </summary>
        /// <param name="referenceUserCompanyId">The reference user company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void SetDefaultSubSitePreference(int referenceUserCompanyId, int userId)
        {
            var defaultSubSiteId = GetDefaultSubSiteId(referenceUserCompanyId);
            if (defaultSubSiteId.HasValue)
            {
                _accessCheckUnitOfWork.UserPreferencesRepository.SaveLastVisitedSiteIdPreference(userId, defaultSubSiteId.Value);
            }
        }

        /// <summary>
        /// Get default sub site identifier of company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns default sub-site identifier of company.
        /// </returns>
        private int? GetDefaultSubSiteId(int companyId)
        {
            int? defaultSubSiteId = null;
            var companySubsiteIds = _accessCheckUnitOfWork.CompanySiteAccessRepository.GetCompanySubSiteAccessId(companyId);            
            if(companySubsiteIds != null && companySubsiteIds.Any())
            {
                defaultSubSiteId = companySubsiteIds.OrderBy(x => x).First();
            }      
            return defaultSubSiteId;
        }

        #endregion

    }
}
