using AutoMapper;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;


namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User detail provider class
    /// </summary>
    public class UserDetailProvider : BusinessBase, IUserDetailProvider
    {
        #region Member variables

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private readonly IUserManagementUnitOfWork _userManagementUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDetailProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="userManagementUnitOfWork">The user management unit of work.</param>
        public UserDetailProvider(string subSiteCode, ISubSiteInformation subSiteInformation, IUserManagementUnitOfWork userManagementUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _userManagementUnitOfWork = userManagementUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the accessible sites for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of accessible sites
        /// </returns>
        public ICollection<SiteInformationDTO> GetAccessibleSitesForUser(int userId)
        {
            return _userManagementUnitOfWork.CompanySiteAccessesRepository.GetAccessibleSitesForUser(userId);
        }

        /// <summary>
        /// Gets email contacts which was used by user recently.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email contacts which was used by user recently.
        /// </returns>
        public ICollection<string> GetEmailContacts(int userId)
        {
            return _userManagementUnitOfWork.SearchResultEmailHistoryRepository.GetEmailContacts(userId);
        }

        /// <summary>
        /// Gets the user identifier by user email.
        /// </summary>
        /// <param name="email">The user email.</param>
        /// <returns>Returns identifier for specific user</returns>
        public int GetUserIdByEmail(string email)
        {
            var userId = _userManagementUnitOfWork.AppUserRepository.GetUserIdByEmail(email);
            return userId;
        }

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns language
        /// </returns>
        public string GetLanguage(int userId)
        {
            var cultureCode = _userManagementUnitOfWork.UserPreferencesRepository.GetUserLanguagePreference(userId);
            return !string.IsNullOrWhiteSpace(cultureCode) ? cultureCode : _userManagementUnitOfWork.CompanyRepository.GetCompanyLanguagePreferenceByUserId(userId);
        }

        /// <summary>
        /// Validate the bulk users list
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Library catalog admin user detail
        /// </returns>
        public AppUserDTO GetLibraryCatalogAdminUser(int companyId)
        {
            return _userManagementUnitOfWork.AppUserRepository.GetLibraryCatalogAdminUser(companyId);
        }


        /// <summary>
        /// Gets the accessible sites by user.
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <returns>
        /// Returns list of accessible sites
        /// </returns>
        public ICollection<Model.BusinessModel.SubSite.SubSiteInformation> GetAccessibleSitesByUser(int userId)
        {
            var subSiteList = GetAccessibleSitesForUser(userId);
            var subSites = Mapper.Map<ICollection<SiteInformationDTO>, ICollection<Model.BusinessModel.SubSite.SubSiteInformation>>(subSiteList);
            return subSites;
        }

        /// <summary>
        /// Gets the email verification status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email verification status.
        /// </returns>
        public bool GetEmailVerificationStatus(int userId)
        {
            var emailVerificationStatus = _userManagementUnitOfWork.AppUserRepository.GetEmailVerificationStatus(userId);
            return emailVerificationStatus ?? false;
        }

        /// <summary>
        /// Gets the user session detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        public UserSessionDetail GetUserSessionDetail(UserSessionDetailRequest request)
        {
            UserSessionDetail userSessionDetail = null;
            if (request != null && request.UserId > 0)
            {
                SetLastVisitedSiteUserPreference(request.UserId);
                var companyData = _userManagementUnitOfWork.CompanyRepository.GetCompanyDetailsByUserId(request.UserId);
                if (companyData != null)
                {
                    userSessionDetail = new UserSessionDetail
                    {
                        CompanyId = companyData.CompID,
                        CompanyName = companyData.Name,
                        CompanyType = companyData.CompanyType,
                        IgnoreSso = companyData.IsIgnoreSso ?? false,
                        IsSsoPasswordGenerated = companyData.IsSsoPasswordGenerated ?? false,
                        AlternativeUserId = !string.IsNullOrWhiteSpace(companyData.AlternativeUserId) ? companyData.AlternativeUserId : null,
                        IsPublisher = companyData.IsPublisher ?? false,
                        KluwerEipEnabled = companyData.IsUseKluwerEIP,
                        AllowInternalContent = companyData.IsAllowInternalContent,
                        IsAllowToBorrowLibraryCatalog = companyData.IsAllowToBorrowLibraryCatalog,
                        IsAllowCheckInForUser = companyData.IsAllowCheckInForUser,
                        EnableHelpdeskChat = (companyData.EnableHelpDeskChat ?? false) && (companyData.EnableHelpDeskChatAtCompanyLevel ?? false),
                        ModifiedOn = companyData.ModifiedOn,
                        LogVisitedDocumentAndSource = companyData.LogVisitedDocumentAndSource ?? false,
                        IsAllowAccessToLibraryCatalog = companyData.IsAllowAccessToLibraryCatalog,
                        IsAllowNpsDashboardToCompanyAdmin = companyData.EnableNpsDashboard,
                        AllowAccessOfSourceUsageReportToPublisherAdmin = companyData.AllowAccessOfSourceUsageReportToPublisherAdmin,
                        IsInternalCompany = companyData.IsInternalCompany ?? false,
                        RestrictMultipleLogOnSessions = companyData.RestrictMultipleLoginSessions,
                        AllowAllUsersAccessToLibraryShop = companyData.AllowAllUsersAccessToLibraryShop,
                    };
                    SetUserRole(userSessionDetail, request.UserId);
                    SetCustomerSegmentDetail(userSessionDetail, companyData.CustomerSegmentId);
                    SetCompanyDetailsForSubSite(userSessionDetail, companyData.CompID);
                    SetSsoDetail(userSessionDetail, companyData);
                    SetUserPreferenceDetail(userSessionDetail, request.UserId);
                }
            }
            return userSessionDetail;
        }

        /// <summary>
        /// Gets the user session detail after site selection.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        public UserSessionDetail GetUserSessionDetailAfterSiteSelection(int userId, int companyId)
        {
            UserSessionDetail userSessionDetail = null;
            if (userId > 0 && companyId > 0)
            {
                SetLastVisitedSiteUserPreference(userId);
                userSessionDetail = new UserSessionDetail();
                SetCompanyDetailsForSubSite(userSessionDetail, companyId);
            }
            return userSessionDetail;
        }

        /// <summary>
        /// Determines whether the specified user identifier is teacher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is teacher; otherwise, <c>false</c>.
        /// </returns>
        public bool IsTeacher(int userId)
        {
            return _userManagementUnitOfWork.AppUserRepository.IsTeacher(userId);
        }

        /// <summary>
        /// Determines whether is wetten document open preference set for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if wetten document open preference is set for the specified user identifier; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public bool IsWettenDocumentOpenPreferenceSet(int userId)
        {
            return userId > 0 && _userManagementUnitOfWork.UserPreferencesRepository.IsWettenDocumentOpenPreferenceSet(userId);
        }

        /// <summary>
        /// Gets the wetten document open preference of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns wetten document open preference of user.
        /// </returns>
        public string GetWettenDocumentOpenPreference(int userId)
        {
            return userId > 0 ? _userManagementUnitOfWork.UserPreferencesRepository.GetWettenDocumentOpenPreference(userId) : null;
        }

        /// <summary>
        /// Sets the user preference detail.
        /// </summary>
        /// <param name="userSessionDetail">The user session detail.</param>
        /// <param name="userId">The user identifier.</param>
        private void SetUserPreferenceDetail(UserSessionDetail userSessionDetail, int userId)
        {
            var userPreference = _userManagementUnitOfWork.UserPreferencesRepository.GetUserPreference(userId);
            if (userPreference != null)
            {
                userSessionDetail.SortingPreference = !string.IsNullOrWhiteSpace(userPreference.SortingPreference) ? userPreference.SortingPreference : null;
                userSessionDetail.SourcePageSortingPreference = !string.IsNullOrWhiteSpace(userPreference.SortingBronnen) ? userPreference.SortingBronnen : null;
                userSessionDetail.SortingDossier = !string.IsNullOrWhiteSpace(userPreference.SortingDossier) ? userPreference.SortingDossier : null;
                userSessionDetail.SortingAlert = !string.IsNullOrWhiteSpace(userPreference.SortingAlert) ? userPreference.SortingAlert : null;
                userSessionDetail.IsShowResultNumber = userPreference.IsShowResultNumber;
                userSessionDetail.MultiviewOptionPreference = !string.IsNullOrWhiteSpace(userPreference.MultiviewPreference) ? userPreference.MultiviewPreference : null;
                userSessionDetail.DefaultLanguage = !string.IsNullOrWhiteSpace(userPreference.DefaultLanguage) ? userPreference.DefaultLanguage : null;
            }
        }

        /// <summary>
        /// Sets the sso detail.
        /// </summary>
        /// <param name="userSessionDetail">The user session detail.</param>
        /// <param name="companyData">The company data.</param>
        private void SetSsoDetail(UserSessionDetail userSessionDetail, CompanyDTO companyData)
        {
            var customerSsoDetail = _userManagementUnitOfWork.CustomerSsoDetailsRepository.GetCustomerSsoDetails(companyData.CompID);
            if (customerSsoDetail != null)
            {
                userSessionDetail.UseAlternativeUserIdentification = customerSsoDetail.UseAlternativeUserIdentification ?? false;
                userSessionDetail.IsSsoCompany = string.Equals(customerSsoDetail.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase);
                userSessionDetail.AllowPasswordGeneration = string.Equals(customerSsoDetail.SSOPasswordGeneration, SsoPasswordGenerationOptions.Company, StringComparison.OrdinalIgnoreCase) || (string.Equals(customerSsoDetail.SSOPasswordGeneration, SsoPasswordGenerationOptions.User, StringComparison.OrdinalIgnoreCase) && companyData.IsAllowUserLevelPasswordGeneration.HasValue && companyData.IsAllowUserLevelPasswordGeneration.Value);
            }
        }

        /// <summary>
        /// Sets the company details for sub site.
        /// </summary>
        /// <param name="userSessionDetail">The user session detail.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SetCompanyDetailsForSubSite(UserSessionDetail userSessionDetail, int companyId)
        {
            var companySiteAccess = _userManagementUnitOfWork.CompanySiteAccessesRepository.GetCompanySiteAccessBySubSiteCode(companyId, SubSiteCode);
            if (companySiteAccess != null)
            {
                userSessionDetail.PrimaryThemeColor = companySiteAccess.ThemeColor;
                userSessionDetail.SecondaryThemeColor = companySiteAccess.SecondaryThemeColor;
                userSessionDetail.SecondaryThemeForeColor = companySiteAccess.SecondaryThemeForeColor;
            }
        }

        /// <summary>
        /// Sets the customer segment detail.
        /// </summary>
        /// <param name="userSessionDetail">The user session detail.</param>
        /// <param name="customerSegmentId">The customer segment identifier.</param>
        private void SetCustomerSegmentDetail(UserSessionDetail userSessionDetail, long? customerSegmentId)
        {
            if (customerSegmentId.HasValue && customerSegmentId.Value > 0)
            {
                var customerSegment = _userManagementUnitOfWork.CustomerSegmentRepository.GetCustomerSegment(customerSegmentId.Value);
                if (customerSegment != null)
                {
                    userSessionDetail.CustomerSegment = customerSegment.Name;
                    userSessionDetail.CustomerSegmentUnit = customerSegment.CustomerSegmentUnitName;
                }
            }
        }

        /// <summary>
        /// Sets the user role.
        /// </summary>
        /// <param name="userSessionDetail">The user session detail.</param>
        /// <param name="userId">The user identifier.</param>
        private void SetUserRole(UserSessionDetail userSessionDetail, int userId)
        {
            var roles = _userManagementUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
            if (roles != null)
            {
                userSessionDetail.UserRoles.AddRange(roles);
            }
            if (!userSessionDetail.UserRoles.ContainsWithoutCase(UserRole.CompanyEmployee))
            {
                userSessionDetail.UserRoles.Add(UserRole.CompanyEmployee);
            }
        }

        /// <summary>
        /// Sets the last visited site user preference.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void SetLastVisitedSiteUserPreference(int userId)
        {
            var subSite = _subSiteInformation.GetSiteByCode(SubSiteCode);
            if (subSite != null)
            {
                _userManagementUnitOfWork.UserPreferencesRepository.SaveLastVisitedSiteIdPreference(userId, subSite.ID);
            }
        }

        #endregion
    }
}
