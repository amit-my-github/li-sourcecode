using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Solr.Data;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Services;
using LI.Web.Model;
using LI.Web.Services.DocumentOpen;
using LI.Web.ViewModel;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using AlertSearchInformation = LI.Core.Common.Constants.AlertSearchInformation;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;
using HealthInfo = LI.Model.BusinessModel.HealthCheck.HealthInfo;
using HealthStatus = LI.Model.BusinessModel.HealthCheck.HealthStatus;
using ResponseStatus = LI.Core.Common.Constants.ResponseStatus;

namespace LI.Web.Test.Common
{
    /// <summary>
    /// Test data class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public static class TestData
    {
        #region Properties

        /// <summary>
        /// Gets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public static List<SubSiteInformation> SubSites
        {
            get
            {
                var subSites = new List<SubSiteInformation>
                {
                    new SubSiteInformation
                    {
                        Code = "LI",
                        DefaultTheme = "Red",
                        Id = 1,
                        IsDefault = true,
                        Name = "Legal Intelligence"
                    },
                    new SubSiteInformation
                    {
                        Code = "TI",
                        DefaultTheme = "TaxIntelligence",
                        Id = 2,
                        IsDefault = false,
                        Name = "Tax Intelligence"
                    },
                    new SubSiteInformation
                    {
                        Code = "PI",
                        DefaultTheme = "PublicIntelligence",
                        Id = 3,
                        IsDefault = false,
                        Name = "Public Intelligence"
                    }
                };
                return subSites;
            }
        }

        /// <summary>
        /// Gets the feedback view model.
        /// </summary>
        /// <value>
        /// The feedback view model.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.FeedbackViewModel.set_Message(System.String)")]
        public static ViewModel.FeedbackViewModel FeedbackViewModel
        {
            get
            {
                var feedbackView = new ViewModel.FeedbackViewModel
                {
                    //Content =
                    //"Hebt u opmerkingen of suggesties over Legal Intelligence, of wilt u een vraag stellen",
                    Name = TestUserData.FullName,
                    Email = TestUserData.Email,
                    FeedbackType = "Overig",
                    Subject = "Website Support",
                    Message = "Website Support Maintenance",
                };

                return feedbackView;
            }
        }

        /// <summary>
        /// Gets the feedback view model with invalid data.
        /// </summary>
        /// <value>
        /// The feedback view model with invalid data.
        /// </value>
        [SuppressMessage("Microsoft.Naming",
            "CA2204:Literals should be spelled correctly", MessageId = "iframe")]
        public static ViewModel.FeedbackViewModel FeedbackViewModelWithInvalidData
        {
            get
            {
                var feedbackView = new ViewModel.FeedbackViewModel
                {
                    Name = "",
                    Email = "invalid.email",
                    FeedbackType = "Overig",
                    Subject = "<a>",
                    Message = "<iframe>",
                };

                return feedbackView;
            }
        }

        /// <summary>
        /// Forgot password view model test data
        /// </summary>
        public static ForgotPasswordViewModel ForgotPasswordViewModelTestData
        {
            get
            {
                var forgotPasswordViewModel = new ForgotPasswordViewModel
                {
                    Email = TestUserData.Email,
                    Captcha = ForgotPasswordCaptchaModelData
                };

                return forgotPasswordViewModel;
            }
        }

        /// <summary>
        /// Gets the forgot password view model sso test data.
        /// </summary>
        /// <value>
        /// The forgot password view model sso test data.
        /// </value>
        public static ForgotPasswordViewModel ForgotPasswordViewModelSsoTestData
        {
            get
            {
                var forgotPasswordViewModel = new ForgotPasswordViewModel
                {
                    Email = TestUserData.Email
                };

                return forgotPasswordViewModel;
            }
        }

        /// <summary>
        /// forgot password test Post Method with Invalid data
        /// </summary>
        public static ForgotPasswordViewModel ForgotPasswordViewModelWithInvalidTestData
        {
            get
            {
                var forgotPasswordViewModel = new ForgotPasswordViewModel
                {
                    Email = "",
                    //ForgotPasswordContent = "",
                };
                return forgotPasswordViewModel;
            }
        }

        /// <summary>
        /// Gets the feedback.
        /// </summary>
        /// <value>
        /// The feedback.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Content.Feedback.set_Message(System.String)")]
        public static Feedback Feedback
        {
            get
            {
                var feedback = new Feedback
                {
                    Name = TestUserData.FullName,
                    Email = TestUserData.Email,
                    FeedbackType = "Overig",
                    Subject = "regarding company",
                    Message = "company feedback message",
                    CompanyId = TestUserData.CompanyId,
                    EmailTemplateData = EmailTemplate
                };

                return feedback;
            }
        }

        /// <summary>
        ///  Forgot Password Contents message
        /// </summary>
        public static string ForgotPasswordContentMessage
        {
            get { return "You have indicated that you have forgotten your password. Enter your e-mail address."; }
        }

        /// <summary>
        /// Gets the feedback contents.
        /// </summary>
        /// <value>
        /// The feedback contents.
        /// </value>
        public static string FeedbackContents
        {
            get { return "You have indicated that you have Feedback contents. Enter your e-mail address."; }
        }

        /// <summary>
        ///  Forgot Password Contents
        /// </summary>
        public static string GeneratePasswordContents
        {
            get { return "You have indicated that you have Generate your password. You will receive a confirmation."; }
        }

        /// <summary>
        /// Changes the password view invalid post data.
        /// </summary>
        /// <returns>Return : change Password View Model</returns>
        public static ChangePasswordViewModel ChangePasswordViewInvalidPostData
        {
            get
            {
                var changePasswordViewModel = new ChangePasswordViewModel
                {
                    NewPassword = "testuser", // This should be same as user'e email address main id
                    IsTermConditionCheckBoxVisible = true,
                    IsTermAndConditionAccepted = false
                };

                return changePasswordViewModel;
            }
        }

        /// <summary>
        /// Changes the password view model with valid post data.
        /// </summary>
        /// <returns></returns>
        public static ChangePasswordViewModel ChangePasswordViewModelWithValidPostData
        {
            get
            {
                var
                    changePasswordRequest =
                        new ChangePasswordViewModel
                        {
                            NewPassword = "welcome",
                            IsTermConditionCheckBoxVisible = false,
                            IsTermAndConditionAccepted = false
                        };

                return changePasswordRequest;
            }
        }

        /// <summary>
        /// Changes the password view model with valid post data.
        /// </summary>
        /// <returns></returns>
        public static ChangePasswordViewModel ChangePasswordViewModelInvalid
        {
            get
            {
                var resetPasswordRequest = new ChangePasswordViewModel
                {
                    NewPassword = "11321321321321",
                    ConfirmPassword = "1123",
                    IsTermAndConditionAccepted = false,
                    IsTermConditionCheckBoxVisible = false
                };

                return resetPasswordRequest;
            }
        }

        /// <summary>
        /// Gets the change password top text.
        /// </summary>
        /// <value>
        /// The change password top text.
        /// </value>
        public static Dictionary<string, string> ChangePasswordTopText
        {
            get
            {
                var changePasswordContents = new Dictionary<string, string>
                {
                    {ContentKey.ChangePasswordTextTop, "ChangePasswordContainsTextTop"}
                };
                return changePasswordContents;
            }
        }

        /// <summary>
        /// Gets the change password top text.
        /// </summary>
        /// <value>
        /// The change password top text.
        /// </value>
        public static Dictionary<string, string> ChangePasswordTermAndConditionText
        {
            get
            {
                var changePasswordContents = new Dictionary<string, string>
                {
                    {ContentKey.ChangePasswordTermsConditionsText, "ChangePasswordTermsConditionsText"}
                };

                return changePasswordContents;
            }
        }

        /// <summary>
        /// Gets the authenticate publisher sso request.
        /// </summary>
        /// <value>
        /// The authenticate publisher sso request.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static AuthenticatePublisherSsoRequest AuthenticatePublisherSsoRequest
        {
            get
            {
                var authenticatePublisherSsoRequest = new AuthenticatePublisherSsoRequest
                {

                    UserId = TestUserData.UserId,
                    SsoId = 125
                };
                return authenticatePublisherSsoRequest;
            }
        }

        /// <summary>
        /// Gets the authenticate publisher sso response.
        /// </summary>
        /// <value>
        /// The authenticate publisher sso response.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static AuthenticatePublisherSsoResponse AuthenticatePublisherSsoResponse
        {
            get
            {
                var authenticatePublisherSsoResponse = new AuthenticatePublisherSsoResponse
                {
                    AgentConfigFilePath = @"D:\Projects\LI\SourceCode\li-frontend-modules\LI_Web\agent-config_IdP.txt"
                };
                authenticatePublisherSsoResponse.UserInfo.AddRange(UserInformation);
                return authenticatePublisherSsoResponse;
            }
        }

        /// <summary>
        /// Gets the user information.
        /// </summary>
        /// <value>
        /// The user information.
        /// </value>
        public static Dictionary<string, string> UserInformation
        {
            get
            {
                var userInfo = new Dictionary<string, string>
                {
                    {"Comp_ExternalID", ""},
                    {"subject", "63ff22bf-45ad-4edf-af2c-d7a2660d52b5@New comer"},
                    {"User_Email", "test1@li.com"},
                    {"User_UUID", "63ff22bf-45ad-4edf-af2c-d7a2660d52b5"}
                };
                return userInfo;
            }
        }

        /// <summary>
        /// Gets the sso authentication result.
        /// </summary>
        /// <value>
        /// The sso authentication result.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResult SsoAuthenticationResult
        {
            get
            {
                var authenticatePublisherSsoResponse = new SsoAuthenticationResult
                {
                    CompanyId = 6,
                    FullSsoUrl = "https://localhost/LI_Web/",
                    IsSsoStatusLive = true,
                    IsStartSso = true,
                    PartnerIdPid = "1235",
                    ServerDetailType = "testDetails",
                    SubscriptionType = "S"
                };
                return authenticatePublisherSsoResponse;
            }
        }

        /// <summary>
        /// Gets the sso authentication result with false is sso status live.
        /// </summary>
        /// <value>
        /// The sso authentication result with false is sso status live.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResult SsoAuthenticationResultWithFalseIsSsoStatusLive
        {
            get
            {
                var authenticatePublisherSsoResponse = new SsoAuthenticationResult
                {
                    CompanyId = 6,
                    FullSsoUrl = "https://localhost/LI_Web/",
                    IsSsoStatusLive = false,
                    IsStartSso = true,
                    PartnerIdPid = "1235",
                    ServerDetailType = "testDetails",
                    SubscriptionType = "S"
                };
                return authenticatePublisherSsoResponse;
            }
        }

        /// <summary>
        /// Gets the automatic log on request data.
        /// </summary>
        /// <value>
        /// The automatic log on request data.
        /// </value>
        public static AutoLogOnRequest AutoLogOnRequestData
        {
            get
            {
                var userAuthenticationRequest = new AutoLogOnRequest
                {
                    EmailAddress = TestUserData.Email
                };
                return userAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the user password view model test data.
        /// </summary>
        /// <value>
        /// The user password view model test data.
        /// </value>
        public static UserPasswordViewModel UserPasswordViewModelTestData
        {
            get
            {
                var userPasswordViewModel = new UserPasswordViewModel
                {
                    NewPassword = "Welcome1",
                    ConfirmPassword = "Welcome1",
                    OldPassword = "welcomeOld"

                };
                return userPasswordViewModel;
            }
        }

        /// <summary>
        /// Gets the user password view model with same password like email.
        /// </summary>
        /// <value>
        /// The user password view model with same password like email.
        /// </value>
        public static UserPasswordViewModel UserPasswordViewModelWithSamePasswordLikeEmail
        {
            get
            {
                var userPasswordViewModel = new UserPasswordViewModel
                {
                    NewPassword = "testuser",
                    ConfirmPassword = "testuser",
                    OldPassword = "welcomeOld"

                };
                return userPasswordViewModel;
            }
        }

        /// <summary>
        /// Gets the dossier preview response.
        /// </summary>
        /// <value>
        /// The dossier preview response.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponse
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = TestUserData.UserId,
                    IsExternalDossier = false,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = true,
                    ShowTagLink = true,
                    ToMeSharedAsDepartment = SharingAccessType.Write,
                    TotalDepartmentShared = 1,
                    TotalUserShared = 1,
                    ToMeSharedAsUser = SharingAccessType.Write,
                };
                response.SharedUsers.AddRange(SharedUsers);
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier preview response shared with many users.
        /// </summary>
        /// <value>
        /// The dossier preview response shared with many users.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponseSharedWithManyUsers
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = TestUserData.UserId,
                    IsExternalDossier = false,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = true,
                    ShowTagLink = true,
                    ToMeSharedAsDepartment = SharingAccessType.Write,
                    TotalDepartmentShared = 1,
                    TotalUserShared = 1,
                    ToMeSharedAsUser = SharingAccessType.Write,
                    ShowMoreLink = true
                };
                response.SharedUsers.AddRange(SharedUsersMore);
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier preview response shared with another company users.
        /// </summary>
        /// <value>
        /// The dossier preview response shared with another company users.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponseSharedWithAnotherCompanyUsers
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = TestUserData.UserId,
                    IsExternalDossier = false,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = true,
                    ShowTagLink = true,
                    ToMeSharedAsDepartment = SharingAccessType.Write,
                    TotalDepartmentShared = 1,
                    TotalUserShared = 1,
                    ToMeSharedAsUser = SharingAccessType.Write,
                    ShowMoreLink = true,
                    SharedUserCountWithAnotherCompany = 3
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier preview response with not same user identifier.
        /// </summary>
        /// <value>
        /// The dossier preview response with not same user identifier.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponseWithNotSameUserId
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = 2,
                    IsExternalDossier = false,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = false,
                    ToMeSharedAsDepartment = SharingAccessType.Write,
                    TotalDepartmentShared = 1,
                    TotalUserShared = 1,
                    ToMeSharedAsUser = SharingAccessType.Write
                };
                response.SharedUsers.AddRange(SharedUsersMore);
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier preview response with is not news latter.
        /// </summary>
        /// <value>
        /// The dossier preview response with is not news latter.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponseWithNoAccess
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = TestUserData.UserId,
                    IsExternalDossier = true,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = true,
                    ToMeSharedAsUser = "W",
                    ToMeSharedAsDepartment = "W",
                    Status = ResponseStatus.NoAccess
                };
                response.SharedUsers.AddRange(SharedUsersMore);
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier preview response not shared to anybody.
        /// </summary>
        /// <value>
        /// The dossier preview response not shared to anybody.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponseNotSharedToAnyone
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = TestUserData.UserId,
                    IsExternalDossier = false,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = true,
                    Status = ResponseStatus.Success,
                    TotalDepartmentShared = 0,
                    TotalUserShared = 0,
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier preview response with tome shared as user.
        /// </summary>
        /// <value>
        /// The dossier preview response with tome shared as user.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponseWithTomeSharedAsUser
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = 2,
                    IsExternalDossier = false,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = false,
                    ToMeSharedAsUser = "W",
                    ToMeSharedAsDepartment = "W"
                };
                response.SharedUsers.AddRange(SharedUsersMore);
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier preview response with external dossier.
        /// </summary>
        /// <value>
        /// The dossier preview response with external dossier.
        /// </value>
        public static DossierPreviewResponse DossierPreviewResponseWithExternalDossier
        {
            get
            {
                var response = new DossierPreviewResponse
                {
                    CompanyAccessRights = "true",
                    DossierUserId = TestUserData.UserId,
                    IsExternalDossier = true,
                    DossierType = DossierType.Dossier,
                    Owner = TestUserData.FullName,
                    Remarks = "This Test Dossier for Preview",
                    ShowChangeOwner = true,
                    ShowPublicDossierLink = true
                };
                response.SharedUsers.AddRange(SharedUsers);
                return response;
            }
        }

        /// <summary>
        /// Gets the shared users.
        /// </summary>
        /// <value>
        /// The shared users.
        /// </value>
        public static List<string> SharedUsers
        {
            get
            {
                var sharedUsers = new List<string>
                {
                    "testuser1",
                    "testuser2",
                    "testuser3"
                };
                return sharedUsers;
            }
        }

        /// <summary>
        /// Gets the shared users more.
        /// </summary>
        /// <value>
        /// The shared users more.
        /// </value>
        public static List<string> SharedUsersMore
        {
            get
            {
                var sharedUsers = new List<string>
                {
                    "testuser1",
                    "testuser2",
                    "testuser3", "testuser4", "testuser5",
                    "testuser6", "testuser7", "testuser8", "testuser9",
                    "testuser10", "testuser11"
                };
                return sharedUsers;
            }
        }

        #region Home Page

        /// <summary>
        /// Gets the sso authentication request.
        /// </summary>
        /// <value>
        /// The sso authentication request.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationRequest SsoAuthenticationRequest
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationRequest
                {
                    AllowAccountCreate = true,
                    FunctionArea = "TestFuncation",
                    BaseUrlForEmailVerification = "https://localhost/LIWeb/",
                    CompanyCode = "263",
                    Department = "Science",
                    Email = TestUserData.Email,
                    EmailTemplateData = EmailTemplate,
                    FullName = TestUserData.FullName
                };
                ssoAuthenticationRequest.IpAddresses.Add("110.0.1.213");
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the automatic log on authentication request.
        /// </summary>
        /// <value>
        /// The automatic log on authentication request.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static AutoLogOnAuthenticationRequest AutoLogOnAuthenticationRequest
        {
            get
            {
                var autoLogOnAuthenticationRequest = new AutoLogOnAuthenticationRequest
                {
                    UserId = 11109,
                    IsSsoLogOn = false
                };
                autoLogOnAuthenticationRequest.IpAddresses.Add("110.0.1.213");
                return autoLogOnAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the sso authentication response.
        /// </summary>
        /// <value>
        /// The sso authentication response.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponse
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = true,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = true,
                    IsValid = true,
                    IsUserExist = true,
                    Status = "U",
                    UseAlternativeUserId = true

                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the sso authentication response.
        /// </summary>
        /// <value>
        /// The sso authentication response.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponseWithRedirectStatus
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = true,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = true,
                    IsValid = true,
                    IsUserExist = true,
                    Status = ResponseStatus.Redirect,
                    UseAlternativeUserId = true
                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the sso authentication response with no university companyuser.
        /// </summary>
        /// <value>
        /// The sso authentication response with no university companyuser.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponseWithNoUniversityCompanyUser
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = true,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = false,
                    IsValid = true,
                    IsUserExist = true,
                    Status = "V",
                    UseAlternativeUserId = true
                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the sso authentication response status redirect.
        /// </summary>
        /// <value>
        /// The sso authentication response status redirect.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponseStatusRedirect
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = true,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = true,
                    IsValid = true,
                    IsUserExist = true,
                    Status = ResponseStatus.Redirect
                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the sso authentication response is not valid unknown company.
        /// </summary>
        /// <value>
        /// The sso authentication response is not valid unknown company.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponseIsNotValidUnknownCompany
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = true,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = true,
                    IsValid = false,
                    IsUserExist = true,
                    Status = ResponseStatus.SsoUnknownCompany
                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the sso authentication response is not valid mandatory field missing.
        /// </summary>
        /// <value>
        /// The sso authentication response is not valid mandatory field missing.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponseIsNotValidMandatoryFieldMissing
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = true,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = true,
                    IsValid = false,
                    IsUserExist = true,
                    Status = ResponseStatus.LogOnBeforeUserContract,

                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the sso authentication response is valid true.
        /// </summary>
        /// <value>
        /// The sso authentication response is valid true.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponseIsValidTrue
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = true,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = true,
                    IsValid = true,
                    IsUserExist = true,
                    Status = ResponseStatus.Redirect,
                    UseAlternativeUserId = true
                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets or sets the user authentication response.
        /// </summary>
        /// <value>
        /// The user authentication response.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationUnblockedResponse
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Unblocked,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the sso authentication response for remember me.
        /// </summary>
        /// <value>
        /// The sso authentication response for remember me.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse SsoAuthenticationResponseForRememberMe
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = false,
                    AlternativeUserId = null,
                    IsIpRecognition = false,
                    IsRedirect = false,
                    IsSsoLogOn = false,
                    IsUniversityCompany = null,
                    IsValid = true,
                    IsUserExist = false,
                    Status = null,
                    UseAlternativeUserId = null
                };
                return ssoAuthenticationRequest;
            }
        }

        /// <summary>
        /// Gets the user authentication valid response for remember me.
        /// </summary>
        /// <value>
        /// The user authentication valid response for remember me.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationValidResponseForRememberMe
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsAllowUserLevelPasswordGeneration = false,
                    IsBypassSso = false,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = false,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = null,
                    SsoAuthenticationResult = null,
                    AuthenticateUser = AppUserData
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication valid response.
        /// </summary>
        /// <value>
        /// The user authentication valid response.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationValidResponse
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsAllowUserLevelPasswordGeneration = false,
                    IsBypassSso = false,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = false,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = null,
                    SsoAuthenticationResult = null,
                    AuthenticateUser = AppUserData
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user has only access for admin.
        /// </summary>
        /// <value>
        /// The user has only access for admin.
        /// </value>
        public static UserAuthenticationResponse UserOnlyAccessForAdmin
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Unblocked,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }


        /// <summary>
        /// Gets the user authentication multiple login sessions enable response.
        /// </summary>
        /// <value>
        /// The user authentication multiple login sessions enable response.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationMultipleLogOnSessionsEnableResponse
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = true,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Valid,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication is not valid.
        /// </summary>
        /// <value>
        /// The user authentication is not valid.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationIsNotValid
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = true,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoMandatoryFieldsMissing,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication automatic log on process not valid.
        /// </summary>
        /// <value>
        /// The user authentication automatic log on process not valid.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationAutoLogOnProcessNotValid
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = true,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.LogOnBeforeUserContract,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication valid response with is site selection.
        /// </summary>
        /// <value>
        /// The user authentication valid response with is site selection.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationValidResponseWithIsSiteSelection
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = true,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Valid,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication valid response is first time log on.
        /// </summary>
        /// <value>
        /// The user authentication valid response is first time log on.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationValidResponseIsFirstTimeLogOn
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Unblocked,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication valid response is not valid username.
        /// </summary>
        /// <value>
        /// The user authentication valid response is not valid username.
        /// </value>
        public static UserAuthenticationResponse UserResponseIsNotValidUserName
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {

                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.InvalidUserNamePassword,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the name of the user response with valid user.
        /// </summary>
        /// <value>
        /// The name of the user response with valid user.
        /// </value>
        public static UserAuthenticationResponse UserResponseWithValidUserName
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Success,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication valid response is not valid username.
        /// </summary>
        /// <value>
        /// The user authentication valid response is not valid username.
        /// </value>
        public static UserAuthenticationResponse UserResponseFrontEndAccessDenied
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response reactivation mail sent.
        /// </summary>
        /// <value>
        /// The user authentication not valid response reactivation mail sent.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationNotValidResponseReactivationMailSent
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.ReactivationMailSent,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response log on before contract.
        /// </summary>
        /// <value>
        /// The user authentication not valid response log on before contract.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationLogOnBeforeContract
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.LogOnBeforeContract,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the sub site information list test data.
        /// </summary>
        /// <value>
        /// The sub site informationslist test data.
        /// </value>
        public static List<SubSiteInformation> SubSiteInformationListTestData
        {

            get
            {
                var subSiteInformationsList = new List<SubSiteInformation>();
                var subSiteInformationLegal = new SubSiteInformation
                {
                    Code = "LI",
                    IsDefault = true,
                    DefaultTheme = "Red",
                    Id = 1,
                    Name = "Legal Intelligence",
                };
                var subSiteInformationTax = new SubSiteInformation
                {
                    Code = "TI",
                    IsDefault = false,
                    DefaultTheme = "TaxIntelligence",
                    Id = 2,
                    Name = "Tax Intelligence",
                };
                subSiteInformationsList.Add(subSiteInformationTax);
                subSiteInformationsList.Add(subSiteInformationLegal);

                return subSiteInformationsList;
            }
        }

        /// <summary>
        /// Gets the site selection.
        /// </summary>
        /// <value>
        /// The site selection.
        /// </value>
        public static SiteSelection SiteSelection
        {
            get
            {
                var siteSelection = new SiteSelection
                {
                    UserId = TestUserData.UserId,
                    EmailAddress = TestUserData.Email,
                    Department = string.Empty,
                    FullName = TestUserData.FullName,
                    FunctionArea = string.Empty,
                    IsFirstTimeLogOn = true,
                    IsSsoLogOn = false,
                    IsUniversity = false,
                    ShowNoAccessMessage = true,
                };

                return siteSelection;
            }
        }

        /// <summary>
        /// Gets the user session detail with university not star page preference.
        /// </summary>
        /// <value>
        /// The user session detail with university not star page preference.
        /// </value>
        public static UserSessionDetail UserSessionDetailWithUniversityNotStarPagePreference
        {
            get
            {
                var userSessionDetail = new UserSessionDetail
                {
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    CompanyId = TestUserData.CompanyId,
                    AllowInternalContent = true,
                    CompanyType = CompanyType.University,
                    IsSsoCompany = true,
                    CompanyName = "Company Name"
                };
                return userSessionDetail;
            }
        }

        /// <summary>
        /// Gets the site selection view model with d user status.
        /// </summary>
        /// <value>
        /// The site selection view model with d user status.
        /// </value>
        public static SiteSelectionViewModel SiteSelectionViewModelWithVUserStatus
        {
            get
            {
                var siteSelectionViewModel = new SiteSelectionViewModel
                {
                    SelectedSubSite = "LI",
                    SubSiteSelection = new SiteSelection { Department = string.Empty, EmailAddress = TestUserData.Email, FullName = TestUserData.FullName, FunctionArea = string.Empty, IsFirstTimeLogOn = true, IsRememberMe = false, IsSsoLogOn = true, IsUniversity = true, ShowNoAccessMessage = false, UserId = TestUserData.UserId, UserStatus = "V" },
                    SubSiteSelectionJson = "3xmacCrC7jjLtZrMKhm+c26asdpv0bn5Mx0QFEWDPDxsMcpMPoid7xq3w7LdTfzW9DbLbfNE2Z8GiIcGrjFQ+saP6wR9aQ9FyUfCw64+kOKQ61C4KMen48VAHkafq6WKBb8j+yfqAsLkZi2+MR9PyfmkjKzqGJmrD96i6jYBOS04W951mYCpEP2qlGtFvI30ykFxSi4eV4sJ+VZoDgslOzTTraOdz8NviXiuPJhvMfmlGRr4H0um8FvUCEBI0+CB4b96as76a0lUmFwMz7YOTRkw923Rldrnpp89jYg8oDwnjNj10Rko0ITbTQ3tFii4nlDDkTnscsR7Sq3fNgB8xAEuZhvSYwrknliSyswLG1miiDBBdijJHQ/d/twrxkLR0KPE48xf1fuycZGIqqRE/MfpaSYZPQgwtnYpmobu2WIzECMu17zHcgDeFOs+jCLMIxA4IaU+AtXbW75JIikvMzMwYdfEj2LjvHSO3kNrWu0sHPxPWMfd1W597Vtf2BEqXnFqN2GweNK/qhDb8YWOq/EuQEjY++OJG8UoTERYfdjJBdMkGDHxq2j9zrM4rOy53SzClx5mYFMPq7IX9k6piIrRIbp8+cBUqVVegBHGF8fgc+pVbv2GoLmUWs0W81Ys"
                };
                return siteSelectionViewModel;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response log on after contract.
        /// </summary>
        /// <value>
        /// The user authentication not valid response log on after contract.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationLogOnAfterContract
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.LogOnAfterContract,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response log on before emp contract.
        /// </summary>
        /// <value>
        /// The user authentication not valid response log on before emp contract.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationLogOnBeforeEmployeeContract
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.LogOnBeforeUserContract,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response log o after emp contract.
        /// </summary>
        /// <value>
        /// The user authentication not valid response log o after emp contract.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationLogOAfterEmployeeContract
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.LogOnAfterUserContract,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response new password send.
        /// </summary>
        /// <value>
        /// The user authentication not valid response new password send.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationNotValidResponseNewPasswordSend
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.NewPasswordSent,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response new account block.
        /// </summary>
        /// <value>
        /// The user authentication not valid response new account block.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationNewAccountBlock
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.AccountBlocked,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserData,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication not valid response user not conform.
        /// </summary>
        /// <value>
        /// The user authentication not valid response user not conform.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationUserNotConform
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.UserNotConfirm,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,

                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso account block.
        /// </summary>
        /// <value>
        /// The user authentication user sso account block.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static UserAuthenticationResponse UserAuthenticationUserSsoAccountBlock
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.AccountBlocked,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,

                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso in valid email.
        /// </summary>
        /// <value>
        /// The user authentication user sso in valid email.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        public static UserAuthenticationResponse UserAuthenticationUserSsoInValidEmail
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoEmailInvalid,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso automatic account create not allow.
        /// </summary>
        /// <value>
        /// The user authentication user sso automatic account create not allow.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static UserAuthenticationResponse UserAuthenticationUserSsoAutoAccountCreateNotAllow
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoAutoAccountCreationNotAllowedToUser,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso automatic sso maximum user data.
        /// </summary>
        /// <value>
        /// The user authentication user sso automatic sso maximum user data.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static UserAuthenticationResponse UserAuthenticationUserSsoMaxUserData
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoMaxUserExceeded,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso automatic creation not allow.
        /// </summary>
        /// <value>
        /// The user authentication user sso automatic creation not allow.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static UserAuthenticationResponse UserAuthenticationUserSsoAutoCreationAccountNotAllow
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoAutoAccountCreationNotAllowed,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso contract date fail.
        /// </summary>
        /// <value>
        /// The user authentication user sso contract date fail.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static UserAuthenticationResponse UserAuthenticationUserSsoContractDateFail
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoContractDateCheckFail,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso user exit.
        /// </summary>
        /// <value>
        /// The user authentication user sso user exit.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static UserAuthenticationResponse UserAuthenticationUserSsoUserExit
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoUserExists,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user no any responce.
        /// </summary>
        /// <value>
        /// The user authentication user no any responce.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationUserNoAnyResponse
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = string.Empty,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,

                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the application user data.
        /// </summary>
        /// <value>
        /// The application user data.
        /// </value>
        public static AppUser AppUserData
        {
            get
            {
                var appUserData = new AppUser
                {
                    UserId = TestUserData.UserId,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    ActiveStatus = "UNBLOCKED",
                    CompanyId = TestUserData.CompanyId,
                    Email = TestUserData.Email,
                    FullName = TestUserData.FullName,
                    UserStatus = "U",
                    Department = "Science",
                    FunctionArea = "Education",
                };
                return appUserData;
            }
        }

        /// <summary>
        /// Gets the application user with status u.
        /// </summary>
        /// <value>
        /// The application user with status u.
        /// </value>
        public static AppUser AppUserWithStatusU
        {
            get
            {
                var appUserData = new AppUser
                {
                    UserId = TestUserData.UserId,
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    ActiveStatus = "UNBLOCKED",
                    CompanyId = TestUserData.CompanyId,
                    Email = TestUserData.Email,
                    FullName = TestUserData.FullName,
                    UserStatus = "U",
                    Department = "Science",
                    FunctionArea = "Education",
                };
                return appUserData;
            }
        }

        /// <summary>
        /// Gets the user session detail.
        /// </summary>
        /// <value>
        /// The user session detail.
        /// </value>
        public static UserSessionDetail UserSessionDetailData
        {
            get
            {
                var userSessionDetail = new UserSessionDetail
                {
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    CompanyId = TestUserData.CompanyId,
                    AllowInternalContent = true,
                    CompanyName = "Company Name",
                    CustomerSegment = "Companies",
                    CustomerSegmentUnit = "Legal"
                };
                return userSessionDetail;
            }
        }

        /// <summary>
        /// Gets or sets the log off response.
        /// </summary>
        /// <value>
        /// The log off response.
        /// </value>
        public static LogOffResponse LogOffResponse
        {
            get
            {
                var logOffResponse = new LogOffResponse
                {
                    LoggedOnAnotherPC = true,
                    Status = ResponseStatus.Success
                };
                return logOffResponse;
            }
        }

        /// <summary>
        /// Gets the user session detail.
        /// </summary>
        /// <value>
        /// The user session detail.
        /// </value>
        public static UserSessionDetail UserSessionDetailDataWithNotStatUpPage
        {
            get
            {
                var userSessionDetail = new UserSessionDetail
                {
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    CompanyId = TestUserData.CompanyId,
                    AllowInternalContent = true
                };
                return userSessionDetail;
            }
        }

        /// <summary>
        /// Gets the home view model for public login.
        /// </summary>
        /// <value>
        /// The home view model for public login.
        /// </value>
        public static HomeViewModel HomeViewModelForPublicLogOn
        {
            get
            {
                var homeViewModel = new HomeViewModel
                {
                    LogOn = new LogOnViewModel { UserName = TestUserData.Email, Password = "welcome" },
                };
                return homeViewModel;
            }
        }

        /// <summary>
        /// Gets the home view model for public login invalid data.
        /// </summary>
        /// <value>
        /// The home view model for public login invalid data.
        /// </value>
        public static HomeViewModel HomeViewModelForPublicLogOnInvalidData
        {
            get
            {
                var homeViewModel = new HomeViewModel
                {
                    LogOn = new LogOnViewModel { UserName = string.Empty, Password = string.Empty },
                };
                return homeViewModel;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso new account failure.
        /// </summary>
        /// <value>
        /// The user authentication user sso new account failure.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationUserSsoNewAccountFailure
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoUserNewAccountFailure,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso account deactivated.
        /// </summary>
        /// <value>
        /// The user authentication user sso account deactivated.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationUserSsoAccountDeactivated
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.AccountDeactivated,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication user sso account validation required.
        /// </summary>
        /// <value>
        /// The user authentication user sso account validation required.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationUserSsoAccountValidationRequired
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = true,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = false,
                    SiteCode = "LI",
                    Status = ResponseStatus.SsoAccountValidationRequired,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,
                    IsBypassSso = true,
                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user session detail data with restrict multiple log on sessions.
        /// </summary>
        /// <value>
        /// The user session detail data with restrict multiple log on sessions.
        /// </value>
        public static UserSessionDetail UserSessionDetailDataWithRestrictMultipleLogOnSessions
        {
            get
            {
                var userSessionDetail = new UserSessionDetail
                {
                    AlternativeUserId = TestUserData.AlternativeUserId,
                    CompanyId = TestUserData.CompanyId,
                    AllowInternalContent = true,
                    CompanyName = "Company Name",
                    CustomerSegment = "Companies",
                    CustomerSegmentUnit = "Legal",
                    RestrictMultipleLogOnSessions = true,
                    UseAlternativeUserIdentification = true,
                    SortingPreference = "SortingPreference",
                    SourcePageSortingPreference = "NAME",
                    SortingDossier = "NAME",
                    SortingAlert = "NAME"
                };
                return userSessionDetail;
            }
        }

        #endregion

        /// <summary>
        /// Gets the type of the sso authentication result not same subscription.
        /// </summary>
        /// <value>
        /// The type of the sso authentication result not same subscription.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResult SsoAuthenticationResultNotSameSubscriptionType
        {
            get
            {
                var authenticatePublisherSsoResponse = new SsoAuthenticationResult
                {
                    CompanyId = 6,
                    FullSsoUrl = "https://localhost/LI_Web/",
                    IsSsoStatusLive = true,
                    IsStartSso = true,
                    PartnerIdPid = "1235",
                    ServerDetailType = "testDetails",
                    SubscriptionType = "L"
                };
                return authenticatePublisherSsoResponse;
            }
        }

        /// <summary>
        /// Gets the type of the user authentication sso email same subscription.
        /// </summary>
        /// <value>
        /// The type of the user authentication sso email same subscription.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static UserAuthenticationResponse UserAuthenticationSsoEmailSameSubscriptionType
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {
                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Unblocked,
                    SsoAuthenticationResult = SsoAuthenticationResultSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,

                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the user authentication process with response status not unblocked test data.
        /// </summary>
        /// <value>
        /// The user authentication process with response status not unblocked test data.
        /// </value>
        public static UserAuthenticationResponse UserAuthenticationProcessWithResponseStatusNotUnblocked
        {
            get
            {
                var userAuthenticationResponse = new UserAuthenticationResponse
                {

                    HasAccessOnSubSite = true,
                    IsFirstTimeLogOn = false,
                    IsSiteSelection = false,
                    IsSsoAuthorizationByEmail = true,
                    IsValid = true,
                    SiteCode = "LI",
                    Status = ResponseStatus.Valid,
                    SsoAuthenticationResult = SsoAuthenticationResultNotSameSubscriptionType,
                    AuthenticateUser = AppUserWithStatusU,

                };
                return userAuthenticationResponse;
            }
        }

        /// <summary>
        /// Gets the type of the sso authentication result same subscription.
        /// </summary>
        /// <value>
        /// The type of the sso authentication result same subscription.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResult SsoAuthenticationResultSameSubscriptionType
        {
            get
            {
                var authenticatePublisherSsoResponse = new SsoAuthenticationResult
                {
                    CompanyId = 6,
                    FullSsoUrl = "https://localhost/LI_Web/",
                    IsSsoStatusLive = true,
                    IsStartSso = true,
                    PartnerIdPid = "1235",
                    ServerDetailType = "testDetails",
                    SubscriptionType = "S"
                };
                return authenticatePublisherSsoResponse;
            }
        }

        /// <summary>
        /// Gets the email template.
        /// </summary>
        /// <value>
        /// The email template.
        /// </value>
        public static EmailTemplate EmailTemplate
        {
            get
            {
                var globalPlaceholders = new Dictionary<string, string>
                {
                    {"test GlobalPlaceholders1", "GlobalPlaceholders 1"},
                    {"test GlobalPlaceholders2", "GlobalPlaceholders 2"}
                };

                var innerTemplatePlaceholders = new Dictionary<string, string>
                {
                    {"test innerTemplatePlaceholders1", "innerTemplatePlaceholders 1"},
                    {"test innerTemplatePlaceholders2", "innerTemplatePlaceholders 2"}
                };

                var templatePlaceholders = new Dictionary<string, Dictionary<string, string>>
                {
                    {"test templatePlaceholders1 ", innerTemplatePlaceholders}
                };

                var emailTemplate = new EmailTemplate

                {
                    GlobalPlaceholders = globalPlaceholders,
                    TemplatePlaceholders = templatePlaceholders
                };
                return emailTemplate;
            }
        }

        /// <summary>
        /// Gets the site selection view model li site code.
        /// </summary>
        /// <value>
        /// The site selection view model li site code.
        /// </value>
        public static SiteSelectionViewModel SiteSelectionViewModelLiSiteCode
        {
            get
            {
                var siteSelectionViewModel = new SiteSelectionViewModel
                {
                    SelectedSubSite = "LI",
                    SubSiteSelection = new SiteSelection { Department = "Devlopment", EmailAddress = "test@gmail.com", FullName = TestUserData.FullName, FunctionArea = "Test", IsFirstTimeLogOn = true, IsRememberMe = true, IsSsoLogOn = true, IsUniversity = true, ShowNoAccessMessage = true, UserStatus = "U" },
                    SubSiteSelectionJson = "3xmacCrC7jjLtZrMKhm+c26asdpv0bn5Mx0QFEWDPDxsMcpMPoid7xq3w7LdTfzW9DbLbfNE2Z8GiIcGrjFQ+saP6wR9aQ9FyUfCw64+kOKQ61C4KMen48VAHkafq6WKBb8j+yfqAsLkZi2+MR9PyfmkjKzqGJmrD96i6jYBOS04W951mYCpEP2qlGtFvI30ykFxSi4eV4sJ+VZoDgslOzTTraOdz8NviXiuPJhvMfmlGRr4H0um8FvUCEBI0+CB4b96as76a0lUmFwMz7YOTRkw923Rldrnpp89jYg8oDwnjNj10Rko0ITbTQ3tFii4nlDDkTnscsR7Sq3fNgB8xAEuZhvSYwrknliSyswLG1miiDBBdijJHQ/d/twrxkLR0KPE48xf1fuycZGIqqRE/MfpaSYZPQgwtnYpmobu2WIzECMu17zHcgDeFOs+jCLMIxA4IaU+AtXbW75JIikvMzMwYdfEj2LjvHSO3kNrWu0sHPxPWMfd1W597Vtf2BEqXnFqN2GweNK/qhDb8YWOq/EuQEjY++OJG8UoTERYfdjJBdMkGDHxq2j9zrM4rOy53SzClx5mYFMPq7IX9k6piIrRIbp8+cBUqVVegBHGF8fgc+pVbv2GoLmUWs0W81Ys"

                };
                return siteSelectionViewModel;
            }
        }

        /// <summary>
        /// Gets the view model with is sso log on and is university and user status uli site code.
        /// </summary>
        /// <value>
        /// The view model with is sso log on and is university and user status uli site code.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SiteSelectionViewModel ViewModelWithIsSsoLogOnAndIsUniversityAndUserStatusUAndLiSiteCode
        {
            get
            {
                var siteSelectionViewModel = new SiteSelectionViewModel
                {
                    SelectedSubSite = "LI",
                    SubSiteSelection = new SiteSelection { Department = "Devlopment", EmailAddress = "test@gmail.com", FullName = TestUserData.FullName, FunctionArea = "Test", IsFirstTimeLogOn = true, IsRememberMe = true, IsSsoLogOn = true, IsUniversity = true, ShowNoAccessMessage = true, UserStatus = "U" },
                    SubSiteSelectionJson = "3xmacCrC7jjLtZrMKhm + c26asdpv0bn5Mx0QFEWDPDxsMcpMPoid7xq3w7LdTfzW9DbLbfNE2Z8GiIcGrjFQ + saP6wR9aQ9FyUfCw64 + kOKQ61C4KMen48VAHkafq6WKBb8j + yfqAsLkZi2 + MR9PyfmkjKzqGJmrD96i6jYBOS04W951mYCpEP2qlGtFvI30ykFxSi4eV4sJ + VZoDgslOzTTraOdz8NviXiuPJhvMfmlGRr4H0um8FvUCEBI0 + CB4b96as76a0lUmFwMz7YOTRkw923Rldrnpp89jYg8oDwnjNj10Rko0ITbTQ3tFii4nlDDkTnscsR7Sq3fNgB8xAEuZhvSYwrknliSyswLG1miiDBBdijJHQ / d / twrxkLR0KPE48xf1fuycZGIqqRE / MfpaSYZPQgwtnYpmobu2WIzECMu17zHcgDeFOs + jCLMIxA4IaU + AtXbW75JIikvMzMwYdfEj2LjvHSO3kNrWu0sHPxPWMfd1W597Vtf2BEqXnFqN2GweNK / qhDb8YWOq / EuQEjY++OJG8UoTERYfdjJBdMkGDHxq2j9zrM4rOy53SzClx5mYFMPq7IX9k6piIrRIbp8 + cBUqVVegBHGF8fgc + pVbv2GoLmUWs0W81Ys"

                };
                return siteSelectionViewModel;
            }
        }

        /// <summary>
        /// Gets the state of the view model with error.
        /// </summary>
        /// <value>
        /// The state of the view model with error.
        /// </value>
        public static SiteSelectionViewModel ViewModelWithErrorState
        {
            get
            {
                var siteSelectionViewModel = new SiteSelectionViewModel
                {
                    SelectedSubSite = "",
                    SubSiteSelection = null,
                    SubSiteSelectionJson = ""
                };
                return siteSelectionViewModel;
            }
        }

        /// <summary>
        /// Gets the detach dossier note view model with invalid hash.
        /// </summary>
        /// <value>
        /// The detach dossier note view model with invalid hash.
        /// </value>
        public static DetachDossierNoteViewModel DetachDossierNoteViewModelWithInvalidHash
        {
            get
            {
                var deleteDocumentInDossierViewModel = new DetachDossierNoteViewModel
                {
                    NoteId = 1235543,
                    DossierId = 1470,
                    Title = "Notitie: Test Note 1",
                    Hash = DataValidator.GetHash("1297"),
                };
                return deleteDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the detach dossier note view model.
        /// </summary>
        /// <value>
        /// The detach dossier note view model.
        /// </value>
        public static DetachDossierNoteViewModel DetachDossierNoteViewModel
        {
            get
            {
                var deleteDocumentInDossierViewModel = new DetachDossierNoteViewModel
                {
                    NoteId = 1235543,
                    DossierId = 1470,
                    Title = "Notitie: Test Note 1",
                    Hash = DataValidator.GetHash("1470"),
                };
                return deleteDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the dossier note view model.
        /// </summary>
        /// <value>
        /// The dossier note view model.
        /// </value>
        public static DossierNoteViewModel DossierNoteViewModel
        {
            get
            {
                var dossierNoteViewModel = new DossierNoteViewModel
                {
                    DossierDocumentId = 63875,
                    DossierId = 2135,
                    NoteId = 3357,
                    Hash = DataValidator.GetHash("2135")
                };
                return dossierNoteViewModel;
            }
        }

        /// <summary>
        /// Gets the dossier note view model with invalid hash.
        /// </summary>
        /// <value>
        /// The dossier note view model with invalid hash.
        /// </value>
        public static DossierNoteViewModel DossierNoteViewModelWithInvalidHash
        {
            get
            {
                var dossierNoteViewModel = new DossierNoteViewModel
                {
                    DossierDocumentId = 63875,
                    DossierId = 2135,
                    NoteId = 3357,
                    Hash = DataValidator.GetHash("2136")
                };
                return dossierNoteViewModel;
            }
        }

        /// <summary>
        /// Gets the sub dossier view model.
        /// </summary>
        /// <value>
        /// The sub dossier view model.
        /// </value>
        public static SubDossierViewModel SubDossierViewModel
        {
            get
            {
                var subDossierViewModel = new SubDossierViewModel
                {
                    DossierDocId = 56265,
                    DossierId = 2154,
                    Hash = DataValidator.GetHash("2154")
                };
                return subDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the dossier owner list model.
        /// </summary>
        /// <value>
        /// The dossier owner list model.
        /// </value>
        public static List<DossierOwner> DossierOwnerListModel
        {
            get
            {
                var dossierOwnerListModel = new List<DossierOwner>
                {
                    new DossierOwner
                    {
                        DossierId = 1297,
                        NewOwnerId = 11234
                    },
                    new DossierOwner
                    {
                        DossierId = 1257,
                        NewOwnerId = 11345
                    },
                    new DossierOwner
                    {
                        DossierId = 1257,
                        NewOwnerId = 11344
                    }
                };
                return dossierOwnerListModel;
            }
        }

        /// <summary>
        /// Gets the forgot password captcha model data.
        /// </summary>
        /// <value>
        /// The forgot password captcha model data.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public static CaptchaViewModel ForgotPasswordCaptchaModelData
        {
            get
            {
                var captcha = new CaptchaViewModel
                {
                    CaptchaCode = "YH7UJ",
                    Page = CaptchaCodeSupportPageNames.ForgotPassword
                };
                return captcha;
            }
        }

        /// <summary>
        /// Gets the registration captcha model data.
        /// </summary>
        /// <value>
        /// The registration captcha model data.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public static CaptchaViewModel RegistrationCaptchaModelData
        {
            get
            {
                var captcha = new CaptchaViewModel
                {
                    CaptchaCode = "YH7UJ",
                    Page = CaptchaCodeSupportPageNames.Registration
                };
                return captcha;
            }
        }

        /// <summary>
        /// Gets the registration invalid data.
        /// </summary>
        /// <value>
        /// The registration invalid data.
        /// </value>
        public static RegistrationViewModel RegistrationInvalidData
        {
            get
            {
                var registration = new RegistrationViewModel
                {
                    Email = "invalid.email",
                    FullName = "<a>",
                    Captcha = RegistrationCaptchaModelData
                };
                return registration;
            }
        }

        /// <summary>
        /// Gets the user information invalid data.
        /// </summary>
        /// <value>
        /// The user information invalid data.
        /// </value>
        public static UserInformationViewModel UserInformationInvalidData
        {
            get
            {
                return new UserInformationViewModel
                {
                    Email = "universitytest",
                    FullName = "",
                    Url = "create=1&done=1&ShouldUseAlternativeUserId=1",
                    UserId = TestUserData.UserId,
                    IsCreateMode = true,
                    UseAlternativeUserId = true
                };
            }
        }

        /// <summary>
        /// Gets the email verified contents.
        /// </summary>
        /// <value>
        /// The email verified contents.
        /// </value>
        public static Dictionary<string, string> EmailVerifiedContents
        {
            get
            {
                var contents = new Dictionary<string, string>
                {
                    {ContentKey.EmailVerifiedContent, "Congratulations!! Your email address is verified<br>Your Email  address is" + TestUserData.Email}
                };
                return contents;
            }
        }

        /// <summary>
        /// Gets the content of the get registration.
        /// </summary>
        /// <value>
        /// The content of the get registration.
        /// </value>
        public static string GetRegistrationContent
        {
            get { return "Als u al geregistreerd gebruiker dan kunt u zich aanmelden via de login pagina."; }
        }

        /// <summary>
        /// Gets the get registration content keys.
        /// </summary>
        /// <value>
        /// The get registration content keys.
        /// </value>
        public static Dictionary<string, string> GetRegistrationContentKeys
        {
            get
            {
                var contents = new Dictionary<string, string>
                {
                    {ContentKey.RegistrationProcessedContent, "Open in uw mailbox de bevestigingsmail en klik op de link in de mail. Vervolgens ontvangt u een gebruikersnaam en wachtwoord in een nieuwe e-mail"},
                    {ContentKey.RegistrationContentMessage, "<ol> <li>Vul onderstaande gegevens in en klik vervolgens op registereren.</li> <li>Je ontvangt een e-mail, Klik op de bevestigingslink om de registratie te voltooien.</li></ol>"}
                };
                return contents;
            }
        }

        /// <summary>
        /// Gets the registration content message.
        /// </summary>
        /// <value>
        /// The registration content message.
        /// </value>
        public static string RegistrationContentMessage
        {
            get { return "<ol> <li>Vul onderstaande gegevens in en klik vervolgens op registereren.</li> <li>Je ontvangt een e-mail, Klik op de bevestigingslink om de registratie te voltooien.</li></ol>."; }
        }

        /// <summary>
        /// Gets the owner list.
        /// </summary>
        /// <value>
        /// The owner list.
        /// </value>
        public static Dictionary<int, string> OwnerList
        {
            get
            {
                var ownerList = new Dictionary<int, string>
                {
                    {1, "TestUser1"},
                    {2, "TestUser2"},
                    {3, "TestUser3"},
                };

                return ownerList;
            }
        }

        /// <summary>
        ///  Forgot Password Contents
        /// </summary>
        public static string UniversityDetailContents
        {
            get { return "You have indicated that you have University detail contents. You will receive a confirmation."; }
        }

        /// <summary>
        /// Deletes the alert or dossier view model.
        /// </summary>
        /// <value>
        /// The delete dossier view model.
        /// </value>
        public static DeleteDossierViewModel DeleteDossierViewModel
        {
            get
            {
                var response = new DeleteDossierViewModel
                {
                    PrivateNoteDossiers = PrivateNoteDossiersData
                };
                response.SelectedDossiers.AddRange(SelectedItemsList);
                return response;
            }
        }

        /// <summary>
        /// Gets the delete multiple dossier view model.
        /// </summary>
        /// <value>
        /// The delete multiple dossier view model.
        /// </value>
        public static DeleteDossierViewModel DeleteMultipleDossierViewModel
        {
            get
            {
                var response = new DeleteDossierViewModel
                {
                    PrivateNoteDossiers = PrivateNoteDossiersData
                };
                response.SelectedDossiers.AddRange(SelectedDossierItems);
                return response;
            }
        }

        /// <summary>
        /// Gets the edit dossier view model.
        /// </summary>
        /// <value>
        /// The edit dossier view model.
        /// </value>
        public static EditDossierViewModel EditDossierViewModel
        {
            get
            {
                var response = new EditDossierViewModel
                {
                    DossierId = 1297,
                    Name = "Test for link to document",
                    Remarks = "Test for link to document This for Test",
                    Hash = DataValidator.GetHash("1297"),
                    OwnerId = TestUserData.UserId

                };
                return response;
            }
        }

        /// <summary>
        /// Gets the edit dossier view model invalid model.
        /// </summary>
        /// <value>
        /// The edit dossier view model invalid model.
        /// </value>
        public static EditDossierViewModel EditDossierViewModelInvalidModel
        {
            get
            {
                var response = new EditDossierViewModel
                {
                    DossierId = 1297,
                    Name = string.Empty,
                    Remarks = "Test for link to document This for Test",
                    Hash = DataValidator.GetHash("1297")

                };
                return response;
            }
        }

        /// <summary>
        /// Gets the edit dossier view model invalid hash.
        /// </summary>
        /// <value>
        /// The edit dossier view model invalid hash.
        /// </value>
        public static EditDossierViewModel EditDossierViewModelInvalidHash
        {
            get
            {
                var response = new EditDossierViewModel
                {
                    DossierId = 1297,
                    Name = "Test for link to document",
                    Remarks = "Test for link to document This for Test",
                    Hash = DataValidator.GetHash("1")

                };
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        public static List<long> DossierIds
        {
            get
            {
                var dossierIds = new List<long>
                {
                    2889,
                    2890,
                    3456
                };
                return dossierIds;
            }
        }

        /// <summary>
        /// Gets the selected items list.
        /// </summary>
        /// <value>
        /// The selected items list.
        /// </value>
        public static List<DeleteDossierData> SelectedItemsList
        {
            get
            {
                var selectedItemsList = new List<DeleteDossierData>
                {
                    new DeleteDossierData {DossierId = 1470, DossierName = "Test Data"},
                };
                return selectedItemsList;
            }
        }

        /// <summary>
        /// Gets the selected dossier items.
        /// </summary>
        /// <value>
        /// The selected dossier items.
        /// </value>
        public static List<DeleteDossierData> SelectedDossierItems
        {
            get
            {
                var selectedItemsList = new List<DeleteDossierData>
                {
                    new DeleteDossierData {DossierId = 1470, DossierName = "Test Data"},
                    new DeleteDossierData {DossierId = 4236, DossierName = "testDossier"}
                };
                return selectedItemsList;
            }
        }

        /// <summary>
        /// Gets the private note dossiers data.
        /// </summary>
        /// <value>
        /// The private note dossiers data.
        /// </value>
        public static Dictionary<long, string> PrivateNoteDossiersData
        {
            get
            {
                var privateNoteDossiersData = new Dictionary<long, string>
                {
                    {1470, "Test Data"}
                };
                return privateNoteDossiersData;
            }
        }

        /// <summary>
        /// Gets the dossier owner response data.
        /// </summary>
        /// <value>
        /// The dossier owner response data.
        /// </value>
        public static List<DossierOwnerResponse> DossierOwnerResponseData
        {
            get
            {
                var response = new List<DossierOwnerResponse>();
                var owner = new DossierOwnerResponse
                {
                    DossierId = 1470,
                    Name = "dosser 1",
                    HasWriteAccess = true,
                };
                owner.Owners.AddRange(OwnerList);
                response.Add(owner);
                return response;
            }
        }

        /// <summary>
        /// Gets the change dossier owner request data.
        /// </summary>
        /// <value>
        /// The change dossier owner request data.
        /// </value>
        public static ChangeDossierOwnerRequest ChangeDossierOwnerRequestData
        {
            get
            {
                var request = new ChangeDossierOwnerRequest
                {
                    UserId = TestUserData.UserId,
                    EmailTemplateData = EmailTemplate
                };
                request.DossierOwners.AddRange(DossierOwnerListModel);
                return request;
            }
        }

        /// <summary>
        /// Gets the document information link.
        /// </summary>
        /// <value>
        /// The document information link.
        /// </value>
        public static string DocumentInfoLink
        {
            get { return "http://10.0.1.213/LIWeb/Dossiers/1470"; }
        }

        /// <summary>
        /// Gets the sharing text automatic complete data.
        /// </summary>
        /// <value>
        /// The sharing text automatic complete data.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.User.SharingAutoCompleteData.set_Text(System.String)")]
        public static List<SharingAutoCompleteData> SharingAutoCompleteData
        {
            get
            {
                var sharingAutoCompleteData = new List<SharingAutoCompleteData>();
                var sharingData = new SharingAutoCompleteData
                {
                    ItemType = "Department",
                    Text = "IT",
                    Value = "IT",
                    DisplayText = "IT"
                };
                sharingAutoCompleteData.Add(sharingData);
                return sharingAutoCompleteData;
            }
        }

        /// <summary>
        /// Gets the validate users details from shred email list response.
        /// </summary>
        /// <value>
        /// The validate users details from shred email list response.
        /// </value>
        public static ValidateUserEmailsResponse ValidateBulkUserListResponse
        {
            get
            {
                var validateBulkUserListResponse = new ValidateUserEmailsResponse();
                validateBulkUserListResponse.ValidBulkEmailResponse.Add(new ValidateUsersFromEmailData { FullName = "User", UserId = 10, Email = "user1@li.comx" });
                validateBulkUserListResponse.InvalidEmails.AddRange(new[] { "user2@li.comx", "user3@li.comx", "user4@li.comx" });
                return validateBulkUserListResponse;
            }
        }

        /// <summary>
        /// Gets the validate response.
        /// </summary>
        /// <value>
        /// The search profile response.
        /// </value>
        public static ValidateBulkUserListViewModel ValidateBulkUserListViewModel
        {
            get
            {
                var requestModel = new ValidateBulkUserListViewModel
                {
                    DossierType = "",
                    UserEmails = new List<string> { "user1@li.comx", "user2@li.comx", "user3@li.comx", "user4@li.comx" }
                };
                return requestModel;
            }
        }

        /// <summary>
        /// Gets the suggestions search list.
        /// </summary>
        /// <value>
        /// The suggestions search list.
        /// </value>
        public static List<string> SuggestionsSearchList
        {
            get
            {
                var suggestionsSearchList = new List<string>
                {
                    "Administratieve rechtspraak",
                    "Onrechtmatige rechtspraak",
                    "Raad voor de rechtspraak",
                    "Rechtspraak  voor Medezeggenschap"
                };
                return suggestionsSearchList;
            }
        }

        /// <summary>
        /// Gets the newsletter distribution response data.
        /// </summary>
        /// <value>
        /// The newsletter distribution response data.
        /// </value>
        public static NewsletterDistributionResponse NewsletterDistributionResponseData
        {
            get
            {
                var response = new NewsletterDistributionResponse
                {
                    NewsletterDistributionListType = 1,
                    NewsletterName = "test newsletter",
                    SubscriptionType = NewsletterSubscriptionType.Month,
                    SubscribeFrom = Convert.ToDateTime("12/12/2018", CultureInfo.InvariantCulture)
                };
                response.ExternalRecipients.AddRange(new List<string> { "test@test.comx", "test1@test.comx" });
                response.UserDistribution.AddRange(UserSharingData);
                return response;
            }
        }

        /// <summary>
        /// Gets the user sharing data view model data.
        /// </summary>
        /// <value>
        /// The user sharing data view model data.
        /// </value>
        public static ICollection<UserSharingDataViewModel> UserSharingDataViewModelData
        {
            get
            {
                var disributionList = new List<UserSharingDataViewModel>();
                var disribution = new UserSharingDataViewModel
                {
                    UserId = TestUserData.UserId,
                    ItemType = "User",
                    UserName = TestUserData.FullName,
                    AccessType = "W",
                    Department = "IT",
                };
                disributionList.Add(disribution);

                return disributionList;
            }
        }

        /// <summary>
        /// Gets the delete document in dossier view model.
        /// </summary>
        /// <value>
        /// The delete document in dossier view model.
        /// </value>
        public static DeleteDocumentInDossierViewModel DeleteDocumentInDossierViewModel
        {
            get
            {
                var deleteDocumentInDossierViewModel = new DeleteDocumentInDossierViewModel
                {
                    DossierId = 2135,
                    Hash = DataValidator.GetHash("2135"),
                    DossierName = " daad onrechtmatig",
                    DossierDocuments = DossierDocuments
                };
                return deleteDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the delete document in dossier view model with invalid hash.
        /// </summary>
        /// <value>
        /// The delete document in dossier view model with invalid hash.
        /// </value>
        public static DeleteDocumentInDossierViewModel DeleteDocumentInDossierViewModelWithInvalidHash
        {
            get
            {
                var deleteDocumentInDossierViewModel = new DeleteDocumentInDossierViewModel
                {
                    DossierId = 2135,
                    Hash = DataValidator.GetHash("2134"),
                    DossierName = " daad onrechtmatig",
                    DossierDocuments = DossierDocuments
                };
                return deleteDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        public static List<DossierDocument> DossierDocuments
        {
            get
            {
                var dossierDocuments = new List<DossierDocument>();
                var dossierDocument = new DossierDocument
                {
                    DocumentId = "12084383"
                };
                dossierDocuments.Add(dossierDocument);
                return dossierDocuments;
            }
        }

        /// <summary>
        /// Gets the prevent auto account creation.
        /// </summary>
        /// <value>
        /// The prevent auto account creation.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static SsoAuthenticationResponse PreventAutoAccountCreation
        {
            get
            {
                var ssoAuthenticationRequest = new SsoAuthenticationResponse
                {
                    Email = TestUserData.Email,
                    IsInOffice = false,
                    AlternativeUserId = string.Empty,
                    IsIpRecognition = true,
                    IsRedirect = true,
                    IsSsoLogOn = true,
                    IsUniversityCompany = true,
                    IsValid = false,
                    IsUserExist = false,
                    Status = ResponseStatus.SsoAutoCreateNotAllowedToAlumniCompanyUser,

                };
                return ssoAuthenticationRequest;
            }
        }

        #endregion

        #region UserProfile Details

        /// <summary>
        /// Gets the email list with semicolon delimiter.
        /// </summary>
        /// <value>
        /// The email list with semicolon delimiter.
        /// </value>
        public static string EmailListWithSemicolonDelimiter
        {
            get
            {
                const string emailListTo = "TestUserData1@test.com;TestUserData2@test.com";
                return emailListTo;
            }
        }

        /// <summary>
        /// Copies to item.
        /// </summary>
        /// <returns></returns>
        public static List<string> CopyToItemList
        {
            get
            {
                var copyToItemlist = new List<string>
                {
                    "TestUserData1@test.com",
                    "TestUserData2@test.com",
                    "TestUserData3@test.com"
                };
                return copyToItemlist;
            }
        }

        /// <summary>
        /// Gets the shared dossier response data company group.
        /// </summary>
        /// <value>
        /// The shared dossier response data company group.
        /// </value>
        public static SharedDossierResponse SharedDossierResponseDataCompanyGroup
        {
            get
            {
                var sharedDossierResponse = new SharedDossierResponse
                {
                    DossierName = "09032014_Dossier_1",
                    IsShowOnPublicDossier = true,
                    SendEmail = true,
                    SharingType = SharingTypes.Group,
                    IsUniversity = true
                };
                sharedDossierResponse.SharingList.AddRange(UserSharingData);
                return sharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the shared dossier response data private.
        /// </summary>
        /// <value>
        /// The shared dossier response data private.
        /// </value>
        public static SharedDossierResponse SharedDossierResponseDataPrivate
        {
            get
            {
                var sharedDossierResponse = new SharedDossierResponse
                {
                    DossierName = "09032014_Dossier_1",
                    SendEmail = true,
                    SharingType = SharingTypes.Private
                };
                sharedDossierResponse.SharingList.AddRange(null);
                return sharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the shared dossier response data company share.
        /// </summary>
        /// <value>
        /// The shared dossier response data company share.
        /// </value>
        public static SharedDossierResponse SharedDossierResponseDataCompanyShare
        {
            get
            {
                var sharedDossierResponse = new SharedDossierResponse
                {
                    DossierName = "09032014_Dossier_1",
                    CompanyAccessType = "W",
                    IsShowOnPublicDossier = true,
                    SendEmail = true,
                    SharingType = SharingTypes.Company,
                };
                sharedDossierResponse.SharingList.AddRange(null);
                return sharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save shared dossier response data.
        /// </summary>
        /// <value>
        /// The save shared dossier response data.
        /// </value>
        public static SaveSharedDossierResponse SaveSharedDossierResponseData
        {
            get
            {
                var saveSharedDossierResponse = new SaveSharedDossierResponse
                {
                    IsSharingChange = false,
                    Status = ResponseStatus.Success
                };
                return saveSharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save shared dossier response not allowed status.
        /// </summary>
        /// <value>
        /// The save shared dossier response not allowed status.
        /// </value>
        public static SaveSharedDossierResponse SaveSharedDossierResponseNotAllowedStatus
        {
            get
            {
                var saveSharedDossierResponse = new SaveSharedDossierResponse
                {
                    ExternalCompanyDossierSharingInfo = null,
                    IsExternalCompanySharing = true,
                    IsSharingChange = false,
                    Status = ResponseStatus.NotAllowed
                };
                return saveSharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save shared dossier response not allowed status.
        /// </summary>
        /// <value>
        /// The save shared dossier response not allowed status.
        /// </value>
        public static SaveSharedDossierResponse SaveSharedDossierResponsePrivateNoteExistStatus
        {
            get
            {
                var saveSharedDossierResponse = new SaveSharedDossierResponse
                {
                    ExternalCompanyDossierSharingInfo = null,
                    IsExternalCompanySharing = true,
                    IsSharingChange = false,
                    Status = ResponseStatus.PrivateNoteExist
                };
                return saveSharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save shared dossier response not allowed status.
        /// </summary>
        /// <value>
        /// The save shared dossier response not allowed status.
        /// </value>
        public static SaveSharedDossierResponse SaveSharedDossierResponseSuccessStatus
        {
            get
            {
                var saveSharedDossierResponse = new SaveSharedDossierResponse
                {
                    ExternalCompanyDossierSharingInfo = null,
                    IsExternalCompanySharing = true,
                    IsSharingChange = false,
                    Status = ResponseStatus.Success
                };
                return saveSharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save shared dossier response email not exist status.
        /// </summary>
        /// <value>
        /// The save shared dossier response email not exist status.
        /// </value>
        public static SaveSharedDossierResponse SaveSharedDossierResponseEmailNotExistStatus
        {
            get
            {
                var saveSharedDossierResponse = new SaveSharedDossierResponse
                {
                    ExternalCompanyDossierSharingInfo = null,
                    IsExternalCompanySharing = true,
                    IsSharingChange = false,
                    Status = ResponseStatus.EmailNotExist
                };
                return saveSharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save shared dossier response invitation emails sent successfully status.
        /// </summary>
        /// <value>
        /// The save shared dossier response invitation emails sent successfully status.
        /// </value>
        public static SaveSharedDossierResponse SaveSharedDossierResponseInvitationEmailsSentSuccessfullyStatus
        {
            get
            {
                var saveSharedDossierResponse = new SaveSharedDossierResponse
                {
                    ExternalCompanyDossierSharingInfo = null,
                    IsExternalCompanySharing = true,
                    IsSharingChange = false,
                    Status = ResponseStatus.InvitationEmailsSentSuccessfully
                };
                return saveSharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the share dossier access view model request.
        /// </summary>
        /// <value>
        /// The share dossier access view model request.
        /// </value>
        public static ShareDossierAccessViewModel ShareDossierAccessViewModelRequest
        {
            get
            {
                var shareDossierAccessViewModel = new ShareDossierAccessViewModel
                {
                    DossierId = 2135,
                    Hash = DataValidator.GetHash("2135"),
                    AllowExternalSharing = null,
                    CompanyAccessType = "L",
                    IsEmailVerified = true,
                    IsExternalCompanySharing = true,
                    IsPublicDossier = true,
                    SharingList = Mapper.Map<List<UserSharingData>, List<UserSharingDataViewModel>>(UserSharingDataForExternalCompany),
                    SharingType = 2502,
                    ShowPartialSaveMessage = false
                };
                return shareDossierAccessViewModel;
            }
        }

        /// <summary>
        /// Gets the share dossier access view model with invalid sharing list request.
        /// </summary>
        /// <value>
        /// The share dossier access view model with invalid sharing list request.
        /// </value>
        public static ShareDossierAccessViewModel ShareDossierAccessViewModelWithInvalidSharingListRequest
        {
            get
            {
                var shareDossierAccessViewModel = new ShareDossierAccessViewModel
                {
                    DossierId = 2135,
                    Hash = DataValidator.GetHash("2135"),
                    AllowExternalSharing = null,
                    CompanyAccessType = "L",
                    IsEmailVerified = true,
                    IsExternalCompanySharing = true,
                    IsPublicDossier = true,
                    SharingList = Mapper.Map<List<UserSharingData>, List<UserSharingDataViewModel>>(UserSharingDataWithInvalidEmail),
                    SharingType = 2502,
                    ShowPartialSaveMessage = false
                };
                return shareDossierAccessViewModel;
            }
        }

        /// <summary>
        /// Gets the save shared dossier response failure data.
        /// </summary>
        /// <value>
        /// The save shared dossier response failure data.
        /// </value>
        public static SaveSharedDossierResponse SaveSharedDossierResponseFailureData
        {
            get
            {
                var saveSharedDossierResponse = new SaveSharedDossierResponse
                {
                    IsSharingChange = false,
                    Status = ResponseStatus.NoAccess
                };
                return saveSharedDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save document in dossier view model.
        /// </summary>
        /// <value>
        /// The save document in dossier view model.
        /// </value>
        public static SaveDocumentInDossierViewModel SaveDocumentInDossierViewModel
        {
            get
            {
                var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
                {
                    DossierName = "09032014_Dossier_1",
                    DocumentId = "01515444",
                    CompanyId = TestUserData.CompanyId,
                    CurrentlyOpenedDossierId = 11,
                    DossierId = 2504,
                    DossierRemarks = "09032014_Dossier_Remark",
                    DossierDocuments = DossierDocument,
                    ExistingDossiers = ExistingDossiersResponse,
                    DossierType = DossierType.Dossier
                };
                return saveDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the save document in dossier view model for collection.
        /// </summary>
        /// <value>
        /// The save document in dossier view model for collection.
        /// </value>
        public static SaveDocumentInDossierViewModel SaveDocumentInDossierViewModelForCollection
        {
            get
            {
                var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
                {
                    DossierName = "09032014_Dossier_1",
                    DocumentId = "01515444",
                    CompanyId = TestUserData.CompanyId,
                    CurrentlyOpenedDossierId = 11,
                    DossierId = 2504,
                    DossierRemarks = "09032014_Dossier_Remark",
                    DossierType = DossierType.Collection,
                    DossierDocuments = DossierDocumentForCollection
                };
                return saveDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the create new file dossier.
        /// </summary>
        /// <value>
        /// The create new file dossier.
        /// </value>
        public static SaveDocumentInDossierViewModel CreateNewFileDossier
        {
            get
            {
                var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
                {
                    DossierName = null,
                    DocumentId = null,
                    CompanyId = 0,
                    CurrentlyOpenedDossierId = null,
                    DossierId = 2504,
                    DossierRemarks = null,
                    DossierDocuments = DossierDocumentSaveSuccess,
                    ExistingDossiers = ExistingDossiersResponse
                };
                return saveDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the change dossier response.
        /// </summary>
        /// <value>
        /// The change dossier response.
        /// </value>
        public static ChangeDossierResponse ChangeDossierResponse
        {
            get
            {
                var changeDossierResponse = new ChangeDossierResponse
                {
                    Name = "dossier 1",
                    Remarks = "Test Remark",
                    OwnerId = TestUserData.UserId
                };
                return changeDossierResponse;
            }
        }

        /// <summary>
        /// Gets the save document in dossier view model save.
        /// </summary>
        /// <value>
        /// The save document in dossier view model save.
        /// </value>
        public static SaveDocumentInDossierViewModel SaveDocumentInDossierSave
        {
            get
            {
                var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
                {
                    DossierName = null,
                    DocumentId = null,
                    CompanyId = 0,
                    CurrentlyOpenedDossierId = null,
                    DossierId = 1297,
                    DossierRemarks = null,
                    DossierDocuments = DossierDocumentSaveSuccess,
                    ExistingDossiers = ExistingDossiersResponse

                };
                return saveDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the maximum dossier limit reached.
        /// </summary>
        /// <value>
        /// The maximum dossier limit reached.
        /// </value>
        public static SaveDocumentInDossierViewModel MaximumDossierLimitReached
        {
            get
            {
                var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
                {
                    DossierName = null,
                    DocumentId = null,
                    CompanyId = 0,
                    CurrentlyOpenedDossierId = null,
                    DossierId = 1297,
                    DossierRemarks = null,
                    DossierDocuments = DossierDocumentSaveSuccess

                };
                return saveDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the save document in dossier identifier not found.
        /// </summary>
        /// <value>
        /// The save document in dossier identifier not found.
        /// </value>
        public static SaveDocumentInDossierViewModel SaveDocumentInDossierIdNotFound
        {
            get
            {
                var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
                {
                    DossierName = null,
                    DocumentId = null,
                    CompanyId = 0,
                    CurrentlyOpenedDossierId = null,
                    DossierId = 0,
                    DossierRemarks = null,
                    DossierDocuments = DossierDocumentSaveSuccess,
                    ExistingDossiers = ExistingDossiersResponse

                };
                return saveDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the create new file dossier document identifier null.
        /// </summary>
        /// <value>
        /// The create new file dossier document identifier null.
        /// </value>
        public static SaveDocumentInDossierViewModel CreateNewFileDossierDocumentIdNull
        {
            get
            {
                var saveDocumentInDossierViewModel = new SaveDocumentInDossierViewModel
                {
                    DossierName = null,
                    DocumentId = null,
                    CompanyId = 0,
                    CurrentlyOpenedDossierId = null,
                    DossierId = 1297,
                    DossierRemarks = null,
                    DossierDocuments = null,
                    ExistingDossiers = ExistingDossiersResponse

                };
                return saveDocumentInDossierViewModel;
            }
        }

        /// <summary>
        /// Gets the dossier note response.
        /// </summary>
        /// <value>
        /// The dossier note response.
        /// </value>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.DossierNoteResponse.set_Text(System.String)")]
        public static DossierNoteResponse DossierNoteResponse
        {
            get
            {
                var dossierNoteViewModel = new DossierNoteResponse
                {
                    Title = "Note Response",
                    DocumentId = "63875",
                    Text = "Test Dossier Data",
                    Status = ResponseStatus.Success,
                    AdditionalText = "Dossier note Data"
                };
                return dossierNoteViewModel;
            }
        }

        /// <summary>
        /// Gets the tag view model.
        /// </summary>
        /// <value>
        /// The tag view model.
        /// </value>
        public static TagDossierViewModel TagViewModelDossier
        {
            get
            {
                var tagViewModel = new TagDossierViewModel
                {
                    DossierId = 1460,
                    Hash = DataValidator.GetHash("1460"),
                    DossierName = "dossier 1",
                    TagItemsViewModels = TagItemsViewModels
                };
                return tagViewModel;
            }
        }

        /// <summary>
        /// Gets the tag view model dossier invalid hash.
        /// </summary>
        /// <value>
        /// The tag view model dossier invalid hash.
        /// </value>
        public static TagDossierViewModel TagViewModelDossierInvalidHash
        {
            get
            {
                var tagViewModel = new TagDossierViewModel
                {
                    DossierId = 1460,
                    Hash = DataValidator.GetHash("1")
                };
                return tagViewModel;
            }
        }

        /// <summary>
        /// Gets the tag view model alert.
        /// </summary>
        /// <value>
        /// The tag view model alert.
        /// </value>
        public static TagDossierViewModel TagDossierViewModelData
        {
            get
            {
                var tagViewModel = new TagDossierViewModel
                {
                    DossierId = 1460,
                    Hash = DataValidator.GetHash("1460"),
                    DossierName = "dossier 1",
                    AddTags = "Tag 1",
                    TagItemsViewModels = TagItemsViewModels
                };
                tagViewModel.SelectedTagsItem.AddRange(SelectedTagsItem);
                return tagViewModel;
            }
        }

        /// <summary>
        /// Gets the duplicate tags dossier view model data.
        /// </summary>
        /// <value>
        /// The duplicate tags dossier view model data.
        /// </value>
        public static TagDossierViewModel DuplicateTagsDossierViewModelData
        {
            get
            {
                var tagViewModel = new TagDossierViewModel
                {
                    DossierId = 1460,
                    Hash = DataValidator.GetHash("1460"),
                    DossierName = "dossier 1",
                    AddTags = "Tag 1, Tag 2, Tag 1",
                    TagItemsViewModels = TagItemsViewModels
                };
                tagViewModel.SelectedTagsItem.AddRange(SelectedTagsItem);
                return tagViewModel;
            }
        }

        /// <summary>
        /// Gets the update share dossier data.
        /// </summary>
        /// <value>
        /// The update share dossier data.
        /// </value>
        public static UpdateShareDossier UpdateShareDossierData
        {
            get
            {
                var request = new UpdateShareDossier
                {
                    DossierId = 1460,
                    UserId = TestUserData.UserId
                };
                return request;
            }
        }

        /// <summary>
        /// Gets the duplicate tag and message dossier view model data.
        /// </summary>
        /// <value>
        /// The duplicate tag and message dossier view model data.
        /// </value>
        public static TagDossierViewModel DuplicateTagAndMessageDossierViewModelData
        {
            get
            {
                var tagViewModel = new TagDossierViewModel
                {
                    DossierId = 1460,
                    Hash = DataValidator.GetHash("1460"),
                    DossierName = "dossier 1",
                    AddTags = "Tag 1",
                    TagItemsViewModels = TagItemsViewModelSameAsTagName
                };
                tagViewModel.SelectedTagsItem.AddRange(SelectedTagsItem);
                return tagViewModel;
            }
        }

        /// <summary>
        /// Gets the selected tags item.
        /// </summary>
        /// <value>
        /// The selected tags item.
        /// </value>
        public static List<int> SelectedTagsItem
        {
            get
            {
                var tags = new List<int> { 1, 2, 3 };
                return tags;
            }
        }

        /// <summary>
        /// Gets the tag items view models.
        /// </summary>
        /// <value>
        /// The tag items view models.
        /// </value>
        public static IEnumerable<SelectionItemsViewModel> TagItemsViewModels
        {
            get
            {
                var tagItemsViewModels = new List<SelectionItemsViewModel>();
                var item = new SelectionItemsViewModel
                {
                    Id = 1,
                    IsSelected = true,
                    Name = "Tag"
                };
                tagItemsViewModels.Add(item);
                return tagItemsViewModels;
            }
        }

        /// <summary>
        /// Gets the name of the tag items view model same as tag.
        /// </summary>
        /// <value>
        /// The name of the tag items view model same as tag.
        /// </value>
        public static IEnumerable<SelectionItemsViewModel> TagItemsViewModelSameAsTagName
        {
            get
            {
                var tagItemsViewModels = new List<SelectionItemsViewModel>();
                var item = new SelectionItemsViewModel
                {
                    Id = 1,
                    IsSelected = true,
                    Name = "Tag 1"
                };
                tagItemsViewModels.Add(item);
                return tagItemsViewModels;
            }
        }

        /// <summary>
        /// Gets the dossier tag request data.
        /// </summary>
        /// <value>
        /// The dossier tag request data.
        /// </value>
        public static DossierTagRequest DossierTagRequestData
        {
            get
            {
                var request = new DossierTagRequest
                {
                    DossierId = 1460,
                    UserId = TestUserData.UserId,
                };
                return request;
            }
        }

        /// <summary>
        /// Gets the dossier tag response.
        /// </summary>
        /// <value>
        /// The dossier tag response.
        /// </value>
        public static DossierTagResponse DossierTagResponse
        {
            get
            {
                var dossierTagResponse = new DossierTagResponse
                {
                    Name = "Test for link to document "
                };
                dossierTagResponse.Tags.AddRange(DossierTags);
                return dossierTagResponse;
            }
        }

        /// <summary>
        /// Gets the alert tag response.
        /// </summary>
        /// <value>
        /// The alert tag response.
        /// </value>
        public static AlertTagResponse AlertTagResponse
        {
            get
            {
                var alertTagResponse = new AlertTagResponse
                {
                    Name = "Test for link to document ",
                    Status = ResponseStatus.Success
                };
                alertTagResponse.Tags.AddRange(AlertTags);
                return alertTagResponse;
            }
        }

        /// <summary>
        /// Gets the alert tag response with no access status.
        /// </summary>
        /// <value>
        /// The alert tag response with no access status.
        /// </value>
        public static AlertTagResponse AlertTagResponseWithNoAccessStatus
        {
            get
            {
                var alertTagResponse = new AlertTagResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return alertTagResponse;
            }
        }

        /// <summary>
        /// Gets the user sharing data.
        /// </summary>
        /// <value>
        /// The user sharing data.
        /// </value>
        public static ICollection<UserSharingData> UserSharingData
        {
            get
            {
                var userSharingDataListData = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        AccessType = "W",
                        Department = "IT",
                        UserId = 0,
                        ItemType = "Department",
                        UserName = string.Empty
                    },
                    new UserSharingData
                    {
                        AccessType = "L",
                        Department = "User",
                        UserId = TestUserData.UserId,
                        ItemType = "User",
                        UserName = TestUserData.FullName
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the user sharing data for external company.
        /// </summary>
        /// <value>
        /// The user sharing data for external company.
        /// </value>
        public static List<UserSharingData> UserSharingDataForExternalCompany
        {
            get
            {
                var userSharingDataListData = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        AccessType = "L",
                        CompanyId = 0,
                        Department = null,
                        Email = "user1@test.comx",
                        IsInvitationAccepted = null,
                        ItemType = "Email",
                        UserId = TestUserData.UserId,
                        UserName = "user1"
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the user sharing data with invalid email.
        /// </summary>
        /// <value>
        /// The user sharing data with invalid email.
        /// </value>
        public static List<UserSharingData> UserSharingDataWithInvalidEmail
        {
            get
            {
                var userSharingDataListData = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        AccessType = "L",
                        CompanyId = 0,
                        Department = null,
                        Email = "usertest.comx",
                        IsInvitationAccepted = null,
                        ItemType = "Email",
                        UserId = TestUserData.UserId,
                        UserName = "user1"
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the dossier tags.
        /// </summary>
        /// <value>
        /// The dossier tags.
        /// </value>
        public static List<DossierTags> DossierTags
        {
            get
            {
                var dossierTags = new List<DossierTags>
                {
                    new DossierTags
                    {
                        Name = "Test",
                        Id = 1297,
                        IsSelected = true,
                    },
                    new DossierTags
                    {
                        Name = "Test for link to document ",
                        Id = 1298,
                        IsSelected = true,
                    }
                };
                return dossierTags;
            }
        }

        /// <summary>
        /// Gets the alert tags.
        /// </summary>
        /// <value>
        /// The alert tags.
        /// </value>
        public static List<AlertTags> AlertTags
        {
            get
            {
                var alertTags = new List<AlertTags>
                {
                    new AlertTags
                    {
                        Name = "Test",
                        Id = 1297,
                        IsSelected = true,
                    },
                    new AlertTags
                    {
                        Name = "Test for link to document ",
                        Id = 1298,
                        IsSelected = true,
                    }
                };
                return alertTags;
            }
        }

        /// <summary>
        /// Gets the existing dossiers response.
        /// </summary>
        /// <value>
        /// The existing dossiers response.
        /// </value>
        public static ExistingDossiersData ExistingDossiersResponse
        {
            get
            {
                var existingDossierData = new ExistingDossiersData();
                var recentDossiers = new List<ExistingDossiersResponse>
                {
                    new ExistingDossiersResponse
                    {
                        DossierId = 12356,
                        Name = "Dossier Test"
                    },
                    new ExistingDossiersResponse
                    {
                        DossierId = 12356,
                        Name = "Upload Dossier Test"
                    },
                    new ExistingDossiersResponse
                    {
                        DossierId = 12356,
                        Name = "Upload Dossier Test"
                    }
                };
                existingDossierData.ExistingRecentDossiers = recentDossiers;

                var otherDossiers = new List<ExistingDossiersResponse>
                {
                    new ExistingDossiersResponse
                    {
                        DossierId = 12356,
                        Name = "Dossier Test"
                    },
                    new ExistingDossiersResponse
                    {
                        DossierId = 12356,
                        Name = "Upload Dossier Test"
                    },
                    new ExistingDossiersResponse
                    {
                        DossierId = 12356,
                        Name = "Upload Dossier Test"
                    }
                };
                existingDossierData.ExistingOtherDossiers = otherDossiers;

                return existingDossierData;
            }
        }

        /// <summary>
        /// Gets the dossier document.
        /// </summary>
        /// <value>
        /// The dossier document.
        /// </value>
        public static List<DossierDocument> DossierDocument
        {
            get
            {
                var userSharingDataListData = new List<DossierDocument>
                {
                    new DossierDocument
                    {
                        DocumentType = "Upload Document",
                        DocumentId = "12355",
                        DossierNoteId = 29746,
                    },
                    new DossierDocument
                    {
                        DocumentType = "Note ",
                        DocumentId = "12355",
                        DossierNoteId = 29746,
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the type of the dossier document with source document.
        /// </summary>
        /// <value>
        /// The type of the dossier document with source document.
        /// </value>
        public static List<DossierDocument> DossierDocumentWithSourceDocumentType
        {
            get
            {
                var userSharingDataListData = new List<DossierDocument>
                {
                    new DossierDocument
                    {
                        DocumentType = "Upload Document",
                        DocumentId = "12355",
                        DossierNoteId = 29746,
                    },
                    new DossierDocument
                    {
                        DocumentType = "SOURCE",
                        DocumentId = "12616359"
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the dossier document for collection.
        /// </summary>
        /// <value>
        /// The dossier document for collection.
        /// </value>
        public static List<DossierDocument> DossierDocumentForCollection
        {
            get
            {
                var userSharingDataListData = new List<DossierDocument>
                {
                    new DossierDocument
                    {
                        DocumentType = "Source",
                        DocumentId = "12355",
                        DossierNoteId = 29746,
                    },
                    new DossierDocument
                    {
                        DocumentType = "Note ",
                        DocumentId = "12355",
                        DossierNoteId = 29746,
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the dossier document save.
        /// </summary>
        /// <value>
        /// The dossier document save.
        /// </value>
        public static List<DossierDocument> DossierDocumentSaveSuccess
        {
            get
            {
                var dossierDocumentList = new List<DossierDocument>
                {
                    new DossierDocument
                    {
                        DocumentType = null,
                        DocumentId = "11373942",
                        DossierNoteId = null,
                    },
                };
                return dossierDocumentList;
            }
        }

        /// <summary>
        /// Gets the share social media view model list.
        /// </summary>
        /// <value>
        /// The share social media view model list.
        /// </value>
        public static List<ShareSocialMediaViewModel> ShareSocialMediaViewModelList
        {
            get
            {
                var shareSocialMediaViewModelList = new List<ShareSocialMediaViewModel>
                {
                    new ShareSocialMediaViewModel
                    {
                        Title = "Notitie: Stand alone Note",
                        DocumentId = "1198",
                        DocumentType = "NOTE",
                    }
                };
                return shareSocialMediaViewModelList;
            }
        }

        /// <summary>
        /// Gets the share social media view model.
        /// </summary>
        /// <value>
        /// The share social media view model.
        /// </value>
        public static List<ShareSocialMediaViewModel> ShareSocialMediaViewModel
        {
            get
            {
                var shareSocialMediaViewModel = new List<ShareSocialMediaViewModel>
                {
                    new ShareSocialMediaViewModel
                    {
                        Title = "RvdW 1989/13 - Hoge Raad - 23-12-1988",
                        DocumentId = "4949139",
                        Url = "documents/4949139?srcfrm=basic+search&stext=Wet+op+de+rechterlijke+organisatie"
                    }
                };
                return shareSocialMediaViewModel;
            }
        }

        /// <summary>
        /// Gets the share social media view model with multiple documents.
        /// </summary>
        /// <value>
        /// The share social media view model with multiple documents.
        /// </value>
        public static List<ShareSocialMediaViewModel> ShareSocialMediaViewModelWithMultipleDocuments
        {
            get
            {
                var shareSocialMediaViewModel = new List<ShareSocialMediaViewModel>
                {
                    new ShareSocialMediaViewModel
                    {
                        Title = "RvdW 1989/13 - Hoge Raad - 23-12-1988",
                        DocumentId = "4949139",
                        Url = "documents/4949139?srcfrm=basic+search&stext=Wet+op+de+rechterlijke+organisatie"
                    },
                    new ShareSocialMediaViewModel
                    {
                        Title = "You can’t always get what you want (you get what you need)",
                        DocumentId = "21817269",
                        Url = "documents/21817269?srcfrm=basic+search&docindex=3&stext=*"
                    }
                };
                return shareSocialMediaViewModel;
            }
        }

        /// <summary>
        /// Gets the sso user generate password view model.
        /// </summary>
        /// <value>
        /// The sso user generate password view model.
        /// </value>
        public static SsoUserGeneratePasswordViewModel SsoUserGeneratePasswordViewModel
        {
            get
            {
                var ssoUserGeneratePasswordViewModel = new SsoUserGeneratePasswordViewModel
                {
                    Email = "patel.dhaval@gatewaytechnolabs.co.in",
                    NewPassword = "Welcome1",
                    ConfirmPassword = "Welcome1"
                };
                return ssoUserGeneratePasswordViewModel;
            }
        }

        /// <summary>
        /// Gets the sso user generate password null view model.
        /// </summary>
        /// <value>
        /// The sso user generate password null view model.
        /// </value>
        public static SsoUserGeneratePasswordViewModel SsoUserGeneratePasswordNullViewModel
        {
            get
            {
                var ssoUserGeneratePasswordViewModel = new SsoUserGeneratePasswordViewModel
                {
                    NewPassword = "123456789",
                    ConfirmPassword = "12345"
                };
                return ssoUserGeneratePasswordViewModel;
            }
        }

        /// <summary>
        /// Gets the homepage news data.
        /// </summary>
        /// <value>
        /// The homepage news data.
        /// </value>
        public static ICollection<HomepageNews> HomepageNewsData
        {
            get
            {
                var homepageNews = new List<HomepageNews>();
                var news = new HomepageNews { NewsTitle = "New Test News", NewsId = 973, NewsDescription = "testing all new customer", Category = NewsCategory.Website };
                homepageNews.Add(news);
                return homepageNews;
            }
        }

        /// <summary>
        /// Gets the homepage company news data.
        /// </summary>
        /// <value>
        /// The homepage company news data.
        /// </value>
        public static ICollection<HomepageNews> HomepageCompanyNewsData
        {
            get
            {
                var homepageNews = new List<HomepageNews>();
                var news = new HomepageNews { NewsTitle = "Test Company News", NewsId = 973, NewsDescription = "testing company news", Category = NewsCategory.News };
                homepageNews.Add(news);
                return homepageNews;
            }
        }

        /// <summary>
        /// Gets the RSS feed response data.
        /// </summary>
        /// <value>
        /// The RSS feed response data.
        /// </value>
        public static List<RssFeedResponse> RssFeedResponseData
        {
            get
            {
                var doc = new RssFeedDocument
                {
                    Description = "Availability is not merely Disaster Recovery in the cloud",
                    Title = "Hybrid Cloud without the Hassle, Simply Connect to Azure with Availability on Demand",
                    Link = "http://azure.microsoft.com/blog/2015/03/26/hybrid-cloud-without-the-hassle-simply-connect-to-azure-with-availability-on-demand",
                    PublishedDate = Convert.ToDateTime("2015-03-26", CultureInfo.InvariantCulture)
                };
                var docs = new List<RssFeedDocument> { doc };
                var rssList = new List<RssFeedResponse>();
                var rss = new RssFeedResponse
                {
                    Id = 1,
                    Description = "Developer Tools Blogs",
                    Documents = docs,
                    NewResultCount = 0,
                    Status = "SUCCESS",
                    Title = "Developer Tools Blogs"

                };
                rssList.Add(rss);
                return rssList;
            }
        }

        /// <summary>
        /// Gets the email search request model.
        /// </summary>
        /// <value>
        /// The email search request model.
        /// </value>
        public static EmailSearchResultRequest EmailResultRequestModel
        {
            get
            {
                var model = new EmailSearchResultRequest
                {
                    SearchType = "bs"
                };
                model.SelectedDocuments.AddRange(EmailResultDocumentMetadata);
                return model;
            }
        }

        /// <summary>
        /// Gets the email result document meta data.
        /// </summary>
        /// <value>
        /// The email result document meta data.
        /// </value>
        public static List<EmailResultDocumentMetadata> EmailResultDocumentMetadata
        {
            get
            {
                var emailResultDocumentMetaData = new List<EmailResultDocumentMetadata>();
                var emailResultDocument = new EmailResultDocumentMetadata
                {
                    DocumentId = "7208936"
                };
                emailResultDocumentMetaData.Add(emailResultDocument);
                return emailResultDocumentMetaData;
            }
        }

        /// <summary>
        /// Gets the forgot password valid response.
        /// </summary>
        /// <value>
        /// The forgot password valid response.
        /// </value>
        public static ForgotPasswordResponse ForgotPasswordResponseValid
        {
            get
            {
                var forgotPasswordResponse = new ForgotPasswordResponse
                {
                    IsValid = true,
                    Status = ResponseStatus.Valid,

                };
                return forgotPasswordResponse;
            }
        }

        /// <summary>
        /// Gets the forgot password deactive response.
        /// </summary>
        /// <value>
        /// The forgot password deactive response.
        /// </value>
        public static ForgotPasswordResponse ForgotPasswordResponseDeactivated
        {
            get
            {
                var forgotPasswordResponse = new ForgotPasswordResponse
                {
                    IsValid = false,
                    Status = ResponseStatus.AccountDeactivated,

                };
                return forgotPasswordResponse;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Homepages the request data.
        /// </summary>
        /// <param name="logOff">The log off.</param>
        /// <param name="forceSsoLogOff">The force sso logout.</param>
        /// <param name="done">The done.</param>
        /// <param name="ignoreAutoSso">The ignore automatic sso.</param>
        /// <param name="ssoTest">The sso test.</param>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns>
        /// Returns Homepage request
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "5#")]
        public static HomepageRequest HomepageRequestData(string logOff, string forceSsoLogOff, string done, string ignoreAutoSso, string ssoTest, string returnUrl)
        {
            var request = new HomepageRequest
            {
                LogOff = logOff,
                ForceSsoLogOff = forceSsoLogOff,
                Done = done,
                IgnoreAutoSso = ignoreAutoSso,
                SsoTest = ssoTest,
                ReturnUrl = returnUrl
            };
            return request;
        }

        /// <summary>
        /// Gets the registration data.
        /// </summary>
        /// <param name="isRegistrationProcessed">if set to <c>true</c> [is registartion processed].</param>
        /// <returns>
        /// Returns Registration view model
        /// </returns>
        public static RegistrationViewModel GetRegistrationData(bool isRegistrationProcessed)
        {
            var registration = new RegistrationViewModel
            {
                Email = TestUserData.Email,
                IsRegistrationProcessed = isRegistrationProcessed,
                Captcha = RegistrationCaptchaModelData,
                FullName = TestUserData.FullName,
                Url = "localhost/liweb/",
            };
            return registration;
        }

        /// <summary>
        /// Gets the user information data with condition.
        /// </summary>
        /// <param name="isCreateMode">if set to <c>true</c> [is create mode].</param>
        /// <returns>
        /// Returns User information view model
        /// </returns>
        public static UserInformationViewModel GetUserInformationDataWithCondition(bool isCreateMode)
        {
            return new UserInformationViewModel
            {
                Email = TestUserData.Email,
                FullName = TestUserData.FullName,
                Url = GeneralQueryStringKey.UniversityDetailCreate + "=1&" + GeneralQueryStringKey.HomeDone + "=1&" + GeneralQueryStringKey.UniversityDetailShouldUseAlternativeUserId + "=1",
                UserId = TestUserData.UserId,
                IsCreateMode = isCreateMode,
                UseAlternativeUserId = true
            };
        }

        /// <summary>
        /// Gets the selected form elements of page.
        /// </summary>
        /// <param name="isAllCompany">if set to <c>true</c> [is all company].</param>
        /// <param name="isCustomCacheSelected">if set to <c>true</c> [is custom cache selected].</param>
        /// <param name="isTokenSet">if set to <c>true</c> [is token set].</param>
        /// <returns>
        /// Returns Expiry cache view model
        /// </returns>
        public static ExpiryCacheViewModel GetExpiryCacheViewModelData(bool isAllCompany, bool isCustomCacheSelected, bool? isTokenSet)
        {
            var token = string.Empty;
            if (isTokenSet.HasValue)
            {
                token = isTokenSet.Value ? "test" : "wrong token";
            }
            var model = new ExpiryCacheViewModel
            {
                IsAllCompany = isAllCompany,
                CompanyId = isAllCompany ? (int?)null : 2,
                CustomCache = CustomCacheData(isCustomCacheSelected),
                Token = token
            };
            return model;
        }

        /// <summary>
        /// Gets the custom cache.
        /// </summary>
        /// <param name="isNoCustomCache">if set to <c>true</c> [is no custom cache].</param>
        /// <returns>
        /// Returns Expiry cache view model
        /// </returns>
        public static ExpiryCacheViewModel GetCustomCache(bool isNoCustomCache)
        {
            var model = new ExpiryCacheViewModel
            {
                CustomCache = isNoCustomCache ? null : CustomCacheData(true),
            };
            return model;
        }

        /// <summary>
        /// Customs the cache data.
        /// </summary>
        /// <param name="isSelected">if set to <c>true</c> [is selected].</param>
        /// <returns>
        /// Returns Dictionary of custom cache
        /// </returns>
        public static Dictionary<string, bool> CustomCacheData(bool isSelected)
        {
            var customCache = new Dictionary<string, bool>
            {
                {CommonConstants.LoggingCache, isSelected},
                {CommonConstants.PublisherSamlData, isSelected},
                {CommonConstants.FallbackStatus, isSelected},
                {CommonConstants.AllAccessCodeCache, isSelected},
                {CommonConstants.PublisherCodeMapping, isSelected}
            };
            return customCache;
        }

        /// <summary>
        /// Gets the email verification response data.
        /// </summary>
        /// <param name="userStatus">if set to <c>true</c> [user status].</param>
        /// <returns>
        /// Returns Email verification response
        /// </returns>
        public static EmailVerificationResponse GetEmailVerificationResponseData(bool userStatus)
        {
            var response = new EmailVerificationResponse
            {
                Email = TestUserData.Email,
                IsEmailAlreadyVerified = userStatus
            };
            return response;
        }

        /// <summary>
        /// Users the session detail after site selection data.
        /// </summary>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        public static UserSessionDetail UserSessionDetailAfterSiteSelectionData()
        {
            var userSessionDetail = new UserSessionDetail
            {
                AlternativeUserId = TestUserData.AlternativeUserId,
                CompanyId = TestUserData.CompanyId,
                AllowInternalContent = true
            };
            return userSessionDetail;

        }

        /// <summary>
        /// Gets the dossier navigation filters data
        /// </summary>
        /// <value>
        /// The dossier navigation filters data.
        /// </value>
        public static Dictionary<string, DossierNavigationItem> DossierNavigationFiltersData
        {
            get
            {
                var filter = new Dictionary<string, DossierNavigationItem>();
                var navItem = new DossierNavigationItem
                {
                    Id = 1,
                    Name = "Openbaar",
                    TotalCount = 27
                };
                filter.Add("Type", navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 2,
                    Name = "1",
                    TotalCount = 25
                };
                filter.Add("Tag", navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 3,
                    Name = "Niet gedeeld",
                    TotalCount = 30
                };
                filter.Add("Delen", navItem);

                navItem = new DossierNavigationItem
                {
                    Id = 4,
                    Name = "Tag",
                    TotalCount = 20
                };
                filter.Add("Eigenaar", navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 5,
                    Name = "DossierType",
                    TotalCount = 21
                };
                filter.Add("DossierType", navItem);

                return filter;
            }
        }

        /// <summary>
        /// Gets the dossier navigation data.
        /// </summary>
        /// <value>
        /// The dossier navigation data.
        /// </value>
        public static List<DossierNavigation> DossierNavigationData
        {
            get
            {
                var navDataList = new List<DossierNavigation>();
                var nav = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Type
                };
                nav.DossierNavigationItems.AddRange(DossierNavigationItemDataForType);
                navDataList.Add(nav);
                nav = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Tag
                };
                nav.DossierNavigationItems.AddRange(DossierNavigationItemDataForTag);
                navDataList.Add(nav);
                nav = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Owner
                };
                nav.DossierNavigationItems.AddRange(DossierNavigationItemDataForOwner);
                navDataList.Add(nav);
                nav = new DossierNavigation
                {
                    Name = DossierNavigationFilter.Sharing
                };
                nav.DossierNavigationItems.AddRange(DossierNavigationItemDataForSharing);
                navDataList.Add(nav);
                nav = new DossierNavigation
                {
                    Name = DossierNavigationFilter.DossierType
                };
                nav.DossierNavigationItems.AddRange(DossierNavigationItemDataForDossierType);
                navDataList.Add(nav);
                return navDataList;
            }
        }

        /// <summary>
        /// Gets the archive dossier navigation data.
        /// </summary>
        /// <value>
        /// The archive dossier navigation data.
        /// </value>
        public static List<DossierNavigation> ArchiveDossierNavigationData
        {
            get
            {
                var navDataList = new List<DossierNavigation>();
                var nav = new DossierNavigation
                {
                    Name = DossierNavigationFilter.ParentNewsletter
                };
                nav.DossierNavigationItems.AddRange(DossierNavigationParentNewsletterData);
                navDataList.Add(nav);
                return navDataList;
            }
        }

        /// <summary>
        /// Gets the dossier navigation item data for sharing.
        /// </summary>
        /// <value>
        /// The dossier navigation item data for sharing.
        /// </value>
        public static List<DossierNavigationItem> DossierNavigationItemDataForSharing
        {
            get
            {
                var navItemList = new List<DossierNavigationItem>();
                var navItem = new DossierNavigationItem
                {
                    Id = 1,
                    Name = "Gedeeld door mij",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 2,
                    Name = "Gedeeld met mij",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                return navItemList;
            }
        }

        /// <summary>
        /// Gets the type of the dossier navigation item data for.
        /// </summary>
        /// <value>
        /// The type of the dossier navigation item data for.
        /// </value>
        public static List<DossierNavigationItem> DossierNavigationItemDataForType
        {
            get
            {
                var navItemList = new List<DossierNavigationItem>();
                var navItem = new DossierNavigationItem
                {
                    Id = 1,
                    Name = "Openbaar",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 2,
                    Name = "Prive",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                return navItemList;
            }
        }

        /// <summary>
        /// Gets the dossier navigation item data for tag.
        /// </summary>
        /// <value>
        /// The dossier navigation item data for tag.
        /// </value>
        public static List<DossierNavigationItem> DossierNavigationItemDataForTag
        {
            get
            {
                var navItemList = new List<DossierNavigationItem>();
                var navItem = new DossierNavigationItem
                {
                    Id = 1,
                    Name = "Tag1",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 2,
                    Name = "Tag2",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                return navItemList;
            }
        }

        /// <summary>
        /// Gets the dossier navigation item data for owner.
        /// </summary>
        /// <value>
        /// The dossier navigation item data for owner.
        /// </value>
        public static List<DossierNavigationItem> DossierNavigationItemDataForOwner
        {
            get
            {
                var navItemList = new List<DossierNavigationItem>();
                var navItem = new DossierNavigationItem
                {
                    Id = 1,
                    Name = "testuser1",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 2,
                    Name = "testuser2",
                    TotalCount = 1
                };
                navItemList.Add(navItem);

                return navItemList;
            }
        }

        /// <summary>
        /// Gets the type of the dossier navigation item data for dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier navigation item data for dossier.
        /// </value>
        public static List<DossierNavigationItem> DossierNavigationItemDataForDossierType
        {
            get
            {
                var navItemList = new List<DossierNavigationItem>();
                var navItem = new DossierNavigationItem
                {
                    Id = 1,
                    Name = "DOSSIER",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 2,
                    Name = "NEWSLETTER",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 0,
                    Name = "Archive",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 3,
                    Name = "COLLECTION",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 4,
                    Name = DossierType.Citation,
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                navItem = new DossierNavigationItem
                {
                    Id = 5,
                    Name = ArchiveNewsletter.Archive,
                    TotalCount = 1
                };
                navItemList.Add(navItem);

                return navItemList;
            }
        }

        /// <summary>
        /// Gets the dossier navigation parent newsletter data.
        /// </summary>
        /// <value>
        /// The dossier navigation parent newsletter data.
        /// </value>
        public static List<DossierNavigationItem> DossierNavigationParentNewsletterData
        {
            get
            {
                var navItemList = new List<DossierNavigationItem>();
                var navItem = new DossierNavigationItem
                {
                    Id = 1210,
                    Name = "Dossier A",
                    TotalCount = 1
                };
                navItemList.Add(navItem);
                return navItemList;
            }
        }

        /// <summary>
        /// Gets the dossier item data.
        /// </summary>
        /// <value>
        /// The dossier item data.
        /// </value>
        public static List<DossierItem> DossierItemData
        {
            get
            {
                var items = new List<DossierItem>();
                var item = new DossierItem
                {
                    Id = SharingTypes.Public,
                    Name = SharingTypeName.Public,
                    IsPublicDossier = true,
                    TypeName = "Openbaar"
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 1,
                    Name = "dossier 1",
                    DossierRights = "",
                    DossierType = DossierType.Collection,
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 2,
                    Name = "dossier 2",
                    DossierRights = "",
                    DossierType = DossierType.Dossier,
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 3,
                    Name = "dossier 3",
                    DossierRights = "",
                    DossierType = DossierType.Citation,
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 4,
                    Name = "dossier 4",
                    DossierRights = "",
                    DossierType = "Archive",
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 5,
                    Name = "dossier 5",
                    DossierRights = "",
                    DossierType = "",
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 6,
                    Name = "dossier 6",
                    DossierRights = "",
                    DossierType = "",
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 7,
                    Name = "dossier 7",
                    DossierRights = "",
                    DossierType = "",
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                item = new DossierItem
                {
                    Id = 8,
                    Name = "dossier 8",
                    DossierRights = "",
                    DossierType = "",
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 10,
                    TypeName = "public",
                    UserId = TestUserData.UserId
                };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets the archive dossier item data.
        /// </summary>
        /// <value>
        /// The archive dossier item data.
        /// </value>
        public static List<DossierItem> ArchiveDossierItemData
        {
            get
            {
                var items = new List<DossierItem>();
                var item = new DossierItem
                {
                    Id = 1,
                    Name = "dossier A; Editie 08-01-2016",
                    DossierRights = "",
                    DossierType = "",
                    IsPublicDossier = false,
                    LastChangedDate = "",
                    Remarks = "remarks remarks",
                    SharingInfo = "shared with",
                    SiteName = "Legal Intelligence",
                    TotalSharedDoc = 1,
                    TypeName = "public",
                    UserId = TestUserData.UserId,
                    ParentNewsletterId = 2222,
                };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Dossiers the list request view model data.
        /// </summary>
        /// <param name="isNavigationFiltersExist">if set to <c>true</c> [is navigation filters exist].</param>
        /// <returns>
        /// Returns Dossier list request view model
        /// </returns>
        public static DossierListRequestViewModel DossierListRequestViewModelData(bool isNavigationFiltersExist)
        {
            var request = new DossierListRequestViewModel
            {
                PageNo = 1,
                PageSize = 10,
                SearchText = string.Empty,
                SortBy = "name",
                NavigationFilters = isNavigationFiltersExist ? DossierNavigationFiltersData : null
            };
            return request;
        }

        /// <summary>
        /// Dossier response data.
        /// </summary>
        /// <returns>
        /// Returns Dossier response
        /// </returns>
        public static DossierResponse DossierListResponseData(bool isNavigationFiltersExist)
        {
            var response = new DossierResponse
            {
                Count = 4
            };
            response.DossierNavigation.AddRange(isNavigationFiltersExist ? DossierNavigationData : null);
            response.DossierItems.AddRange(DossierItemData);
            return response;
        }

        /// <summary>
        /// Archive dossiers list response data.
        /// </summary>
        /// <param name="isNavigationFiltersExist">if set to <c>true</c> if navigation filters exist.</param>
        /// <returns>
        /// Returns Dossier response
        /// </returns>
        public static DossierResponse ArchiveDossiersListResponseData(bool isNavigationFiltersExist)
        {
            var response = new DossierResponse
            {
                Count = 1
            };
            response.DossierNavigation.AddRange(isNavigationFiltersExist ? ArchiveDossierNavigationData : null);
            response.DossierItems.AddRange(ArchiveDossierItemData);
            return response;
        }

        /// <summary>
        /// Gets the selected items status.
        /// </summary>
        /// <value>
        /// The selected items status.
        /// </value>
        public static List<string> SelectedItemsStatus
        {
            get
            {
                var addItemsStatus = new List<string>
                {
                    ResponseStatus.MultipleSelectedItemsAlreadyOnPersonalHomepage,
                    ResponseStatus.MultipleAddItemsOnHomepageConfirmation
                };
                return addItemsStatus;
            }
        }

        /// <summary>
        /// Gets the selected dossier ids.
        /// </summary>
        /// <value>
        /// The selected dossier ids.
        /// </value>
        public static List<long> SelectedDossierIds
        {
            get
            {
                var selectedDossierIdValue = new List<long>
                {
                    842,
                    753,
                    900,
                    1111,
                    1731
                };
                return selectedDossierIdValue;
            }
        }

        /// <summary>
        /// Gets all ready added dossier items.
        /// </summary>
        /// <value>
        /// All ready added dossier items.
        /// </value>
        public static Dictionary<long, string> AllReadyAddedDossierItems
        {
            get
            {
                var allReadyAddedDossierItems = new Dictionary<long, string>
                {
                    {753, "111"},
                    {842, "Test New Dossier"}
                };
                return allReadyAddedDossierItems;
            }
        }

        /// <summary>
        /// Gets the new dossier items.
        /// </summary>
        /// <value>
        /// The new dossier items.
        /// </value>
        public static Dictionary<long, string> NewDossierItems
        {
            get
            {
                var newDossierItems = new Dictionary<long, string>
                {
                    {900, "...1"},
                    {1111, "Tested Dosser's"},
                    {1731, "...10 Dossier"}
                };
                return newDossierItems;
            }
        }

        /// <summary>
        /// Gets the add dossier on homepage response.
        /// </summary>
        /// <value>
        /// The add dossier on homepage response.
        /// </value>
        public static AddDossierOnHomepageResponse AddDossierOnHomepageResponse
        {
            get
            {
                var addDossierOnHomepageResponse = new AddDossierOnHomepageResponse
                {
                    AllReadyAddedDossierItems = AllReadyAddedDossierItems,
                    NewDossierItems = NewDossierItems
                };
                addDossierOnHomepageResponse.Status.AddRange(SelectedItemsStatus);
                return addDossierOnHomepageResponse;
            }
        }

        /// <summary>
        /// Gets the selected alerts.
        /// </summary>
        /// <value>
        /// The selected alerts.
        /// </value>
        public static Dictionary<int, string> SelectedAlerts
        {
            get
            {
                var selectedAlerts = new Dictionary<int, string>
                {
                    {6590, "Basic Search Test Alert"},
                    {7072, "Basic Search Alert"},
                    {7075, "Current Content Search Alert"}
                };
                return selectedAlerts;
            }
        }

        /// <summary>
        /// Gets the alert details with invalid access.
        /// </summary>
        /// <value>
        /// The alert details with invalid access.
        /// </value>
        public static Dictionary<int, string> AlertDetailsWithInvalidAccess
        {
            get
            {
                var selectedAlerts = new Dictionary<int, string>
                {
                    {6590, "Basic Search Test Alert"}
                };
                return selectedAlerts;
            }
        }

        /// <summary>
        /// Gets the delete custom filter view model.
        /// </summary>
        /// <value>
        /// The delete custom filter view model. 
        /// </value>
        public static DeleteCustomFilterViewModel DeleteCustomFilterViewModel
        {
            get
            {
                var deleteCustomFilterViewModel = new DeleteCustomFilterViewModel
                {
                    SelectedCustomFilters = SelectedCustomFilters
                };
                return deleteCustomFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the selected custom filters.
        /// </summary>
        /// <value>
        /// The selected custom filters.
        /// </value>
        public static Dictionary<int, string> SelectedCustomFilters
        {
            get
            {
                var selectedCustomFilters = new Dictionary<int, string>
                {
                    {216, "6.4.1 - bglive - makepublic"},
                    {238, "ArbeidsRecht AB"},
                    {287, "adv profile - metafilter"},
                    {333, "group psp 4"}
                };
                return selectedCustomFilters;
            }
        }

        /// <summary>
        /// Gets the delete custom filter view model with tamper data.
        /// </summary>
        /// <value>
        /// The delete custom filter view model with tamper data.
        /// </value>
        public static DeleteCustomFilterViewModel DeleteCustomFilterViewModelWithTamperData
        {
            get
            {
                var deleteCustomFilterViewModel = new DeleteCustomFilterViewModel
                {
                    SelectedCustomFilters = CustomFiltersWithTamperData
                };
                return deleteCustomFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filters with tamper data.
        /// </summary>
        /// <value>
        /// The custom filters with tamper data.
        /// </value>
        public static Dictionary<int, string> CustomFiltersWithTamperData
        {
            get
            {
                var selectedCustomFilters = new Dictionary<int, string>
                {
                    {216, "6.4.1 - bglive - makepublic"}
                };
                return selectedCustomFilters;
            }
        }

        /// <summary>
        /// Gets the accessible sites.
        /// </summary>
        /// <value>
        /// The accessible sites.
        /// </value>
        public static Dictionary<int, string> AccessibleSites
        {
            get
            {
                var accessibleSites = new Dictionary<int, string>
                {
                    {1, "Legal Intelligence"},
                    {2, "Tax Intelligence"},
                    {3, "Public Intelligence"}
                };
                return accessibleSites;
            }
        }

        /// <summary>
        /// Gets the groups.
        /// </summary>
        /// <value>
        /// The groups.
        /// </value>
        public static Dictionary<int, string> Groups
        {
            get
            {
                var groups = new Dictionary<int, string>
                {
                    {3, "Rechtspraak"},
                    {4, "Website"},
                    {5, "Internal"},
                    {500, "MVC Test Group"}
                };
                return groups;
            }
        }

        /// <summary>
        /// Gets the change password response.
        /// </summary>
        /// <value>
        /// The change password response.
        /// </value>
        public static ChangePasswordResponse ChangePasswordResponse
        {
            get
            {
                var changePasswordResponse = new ChangePasswordResponse
                {
                    Status = ResponseStatus.Success,
                    IsTermConditionAccepted = true
                };
                return changePasswordResponse;
            }
        }

        /// <summary>
        /// Gets the change password response with terms not accespted.
        /// </summary>
        /// <value>
        /// The change password response with terms not accespted.
        /// </value>
        public static ChangePasswordResponse ChangePasswordResponseWithTermsNotAccepted
        {
            get
            {
                var changePasswordResponse = new ChangePasswordResponse
                {
                    Status = ResponseStatus.Success,
                    IsTermConditionAccepted = false
                };
                return changePasswordResponse;
            }
        }

        /// <summary>
        /// Gets the change password response with no access status.
        /// </summary>
        /// <value>
        /// The change password response with no access status.
        /// </value>
        public static ChangePasswordResponse ChangePasswordResponseWithNoAccessStatus
        {
            get
            {
                var changePasswordResponse = new ChangePasswordResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return changePasswordResponse;
            }
        }

        #region Awareness

        /// <summary>
        /// Gets the type of the shared alert response data with private sharing type.
        /// </summary>
        /// <value>
        /// Shared alert response data with private sharing type.
        /// </value>
        public static SharedAlertResponse SharedAlertResponseDataWithPrivateSharingType
        {
            get
            {
                var sharedAlertResponse = new SharedAlertResponse
                {
                    AlertName = "09032014_Alert_1",
                    SendNotificationEmailToUser = true,
                    SharingType = SharingTypes.Private,
                    IsUniversity = true
                };
                return sharedAlertResponse;
            }
        }

        /// <summary>
        /// Gets the shared alert response data with no access status.
        /// </summary>
        /// <value>
        /// The shared alert response data with no access status.
        /// </value>
        public static SharedAlertResponse SharedAlertResponseDataWithNoAccessStatus
        {
            get
            {
                var sharedAlertResponse = new SharedAlertResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return sharedAlertResponse;
            }
        }

        /// <summary>
        /// Gets the type of the shared alert response data with entire company sharing type.
        /// </summary>
        /// <value>
        /// Shared alert response data with entire company sharing type.
        /// </value>
        public static SharedAlertResponse SharedAlertResponseDataWithEntireCompanySharingType
        {
            get
            {
                var sharedAlertResponse = new SharedAlertResponse
                {
                    AlertName = "09032014_Alert_1",
                    CompanyAccessType = "W",
                    SendNotificationEmailToUser = true,
                    SharingType = SharingTypes.Company
                };
                return sharedAlertResponse;
            }
        }

        /// <summary>
        /// Gets the type of the shared alert response data with group sharing type.
        /// </summary>
        /// <value>
        /// Shared alert response data with group sharing type.
        /// </value>
        public static SharedAlertResponse SharedAlertResponseDataWithGroupSharingType
        {
            get
            {
                var sharedAlertResponse = new SharedAlertResponse
                {
                    AlertName = "09032014_Dossier_1",
                    SendNotificationEmailToUser = true,
                    SharingList = UserSharingData.ToList(),
                    SharingType = SharingTypes.Group,
                    CopyToItem = CopyToItemList
                };
                return sharedAlertResponse;
            }
        }

        /// <summary>
        /// Gets the delete alert view model.
        /// </summary>
        /// <value>
        /// The delete alert view model.
        /// </value>
        public static DeleteAlertViewModel DeleteAlertViewModel
        {
            get
            {
                var deleteAlertViewModel = new DeleteAlertViewModel
                {
                    SelectedAlerts = SelectedAlerts
                };
                return deleteAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the delete alert view model with tamper data.
        /// </summary>
        /// <value>
        /// The delete alert view model with tamper data.
        /// </value>
        public static DeleteAlertViewModel DeleteAlertViewModelWithTamperData
        {
            get
            {
                var deleteAlertViewModel = new DeleteAlertViewModel
                {
                    SelectedAlerts = AlertDetailsWithInvalidAccess
                };
                return deleteAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter response.
        /// </summary>
        /// <value>
        /// The custom filter response.
        /// </value>
        public static CustomFilterDetailResponse CustomFilterResponse
        {
            get
            {
                var customFilterResponse = new CustomFilterDetailResponse
                {
                    Remarks = "Filter for NL/Rechtspraak",
                    SortingPriority = 2,
                    GroupId = 6,
                    GroupSortingPriority = 5
                };
                customFilterResponse.AccessibleSites.AddRange(AccessibleSites);
                customFilterResponse.Groups.AddRange(Groups);
                return customFilterResponse;
            }
        }

        /// <summary>
        /// Gets the custom filter response with no access status.
        /// </summary>
        /// <value>
        /// The custom filter response with no access status.
        /// </value>
        public static CustomFilterDetailResponse CustomFilterResponseWithNoAccessStatus
        {
            get
            {
                var customFilterResponse = new CustomFilterDetailResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return customFilterResponse;
            }
        }

        /// <summary>
        /// Gets the sub dossier details response.
        /// </summary>
        /// <value>
        /// The sub dossier details response.
        /// </value>
        public static SubDossierDetailsResponse SubDossierDetailsResponse
        {
            get
            {
                var subDossierDetailsResponse = new SubDossierDetailsResponse();
                subDossierDetailsResponse.SubDossierDetails.AddRange(SubDossier);
                return subDossierDetailsResponse;
            }
        }

        /// <summary>
        /// Gets the sub dossier.
        /// </summary>
        /// <value>
        /// The sub dossier.
        /// </value>
        public static Dictionary<long, string> SubDossier
        {
            get
            {
                var subDossier = new Dictionary<long, string>
                {
                    {992, "SharedUser_Header"},
                    {993, "DefaultUser_Header"}
                };
                return subDossier;
            }
        }

        /// <summary>
        /// Gets the alert view model.
        /// </summary>
        /// <value>
        /// The alert view model.
        /// </value>
        public static AlertViewModel AlertViewModel
        {
            get
            {
                var alertViewModel = new AlertViewModel
                {
                    Id = 7075,
                    IsEdit = true,
                    Hash = DataValidator.GetHash("7075")
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the edit search profile.
        /// </summary>
        /// <value>
        /// The edit search profile.
        /// </value>
        public static AlertViewModel EditSearchProfile
        {
            get
            {
                var alertViewModel = new AlertViewModel
                {
                    Id = 7924,
                    IsEditSearchProfile = true,
                    CallFrom = "SR"
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the alert view model with tamper data.
        /// </summary>
        /// <value>
        /// The alert view model with tamper data.
        /// </value>
        public static AlertViewModel AlertViewModelWithTamperData
        {
            get
            {
                var alertViewModel = new AlertViewModel
                {
                    Id = 8941,
                    IsEdit = false,
                    Hash = DataValidator.GetHash("8941")
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the alert information response.
        /// </summary>
        /// <value>
        /// The alert information response.
        /// </value>
        public static AlertInformationResponse AlertInformationResponse
        {
            get
            {
                var alertInformationResponse = new AlertInformationResponse
                {
                    Name = "Civiel recht",
                    Remarks = "New Note",
                    IsEmail = true,
                    Frequency = "N",
                    IsShowOnHomepage = false,
                    SubDossierId = 123,
                    DossierId = 1189,
                    Dossiers = Dossiers,
                    SubDossiers = SubDossierList1,
                    IsNewsletter = false,
                    MappedAlertDossiers = LinkedAlertDossier,
                    IsMultipleSources = false,
                    IsSeparateCc = false
                };
                return alertInformationResponse;
            }
        }

        /// <summary>
        /// Gets the alert information response.
        /// </summary>
        /// <value>
        /// The alert information response.
        /// </value>
        public static AlertInformationResponse AlertInformationResponseWhenNoDossiers
        {
            get
            {
                var alertInformationResponse = new AlertInformationResponse
                {
                    Name = "Civiel recht",
                    Remarks = "New Note",
                    IsEmail = true,
                    Frequency = "N",
                    IsShowOnHomepage = false,
                    SubDossierId = 123,
                    DossierId = 1189,
                    Dossiers = null,
                    SubDossiers = null,
                    IsNewsletter = false,
                    MappedAlertDossiers = LinkedAlertDossier,
                    IsMultipleSources = false,
                    IsSeparateCc = false
                };
                return alertInformationResponse;
            }
        }

        /// <summary>
        /// Gets the edit search profile response.
        /// </summary>
        /// <value>
        /// The edit search profile response.
        /// </value>
        public static AlertInformationResponse EditSearchProfileResponse
        {
            get
            {
                var alertInformationResponse = new AlertInformationResponse
                {
                    Name = "Test alert",
                    IsEmail = false,
                };
                return alertInformationResponse;
            }
        }

        /// <summary>
        /// Gets the alert information response with no access status.
        /// </summary>
        /// <value>
        /// The alert information response with no access status.
        /// </value>
        public static AlertInformationResponse AlertInformationResponseWithNoAccessStatus
        {
            get
            {
                var alertInformationResponse = new AlertInformationResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return alertInformationResponse;
            }
        }

        /// <summary>
        /// Gets the newsletter list.
        /// </summary>
        /// <value>
        /// The newsletter list.
        /// </value>
        public static Dictionary<long, string> Dossiers
        {
            get
            {
                var subDossier = new Dictionary<long, string>
                {
                    {1151, "NewsLetter_111"},
                    {1189, "NewsLetter(23-12-2013)"}
                };
                return subDossier;
            }
        }

        /// <summary>
        /// Gets the linked alert dossier.
        /// </summary>
        /// <value>
        /// The linked alert dossier.
        /// </value>
        public static ICollection<DossierAlertMappingDetails> LinkedAlertDossier
        {
            get
            {
                var alertViewModel = new List<DossierAlertMappingDetails>
                {
                    new DossierAlertMappingDetails {DossierId = 1151, SubDossierId = 15, DossierName = "", LinkedAlertNewsletterId = 210, SubDossiers = SubDossierList1},
                    new DossierAlertMappingDetails {DossierId = 1189, SubDossierId = 45, DossierName = "", LinkedAlertNewsletterId = 120, SubDossiers = SubDossierList2},
                    new DossierAlertMappingDetails {DossierId = -1, SubDossierId = 451, DossierName = "", LinkedAlertNewsletterId = 120, SubDossiers = SubDossierList3},
                    new DossierAlertMappingDetails {DossierId = 25, SubDossierId = 451, DossierName = "", LinkedAlertNewsletterId = 120, SubDossiers = SubDossierList3}
                };

                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public static Dictionary<long, string> SubDossierList1
        {
            get
            {
                var subDossierList = new Dictionary<long, string>
                {
                    {123, "Header1"},
                    {271, "Header2"},
                    {1069, "Header3"}
                };
                return subDossierList;
            }
        }

        /// <summary>
        /// Gets the sub dossier list.
        /// </summary>
        /// <value>
        /// The sub dossier list.
        /// </value>
        public static Dictionary<long, string> SubDossierList2
        {
            get
            {
                var subDossierList = new Dictionary<long, string>
                {
                    {1233, "Header11"},
                    {2713, "Header21"},
                    {10693, "Header31"}
                };
                return subDossierList;
            }
        }

        /// <summary>
        /// Gets the sub dossier list3.
        /// </summary>
        /// <value>
        /// The sub dossier list3.
        /// </value>
        public static Dictionary<long, string> SubDossierList3
        {
            get
            {
                var subDossierList = new Dictionary<long, string>
                {
                    {1233, "Header11"},
                    {2713, "Header21"},
                    {10693, "Header31"}
                };
                return subDossierList;
            }
        }

        /// <summary>
        /// Gets the alert preview response with daily frequency.
        /// </summary>
        /// <value>
        /// The alert preview response with daily frequency.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithDailyFrequency
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    Remarks = "New Note",
                    Frequency = AlertFrequency.Daily,
                    Owner = "Test user",
                    ShowChangeOwner = false,
                    IsSharedAlert = false,
                    OwnerUserId = 11741,
                    IsSendAlertEmail = true,
                    ShowEmailOnOff = true,
                    Status = ResponseStatus.Success
                };
                alertPreviewResponse.AlertInfo.AddRange(AlertInfo);
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with no access status.
        /// </summary>
        /// <value>
        /// The alert preview response with no access status.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithNoAccessStatus
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with intra day frequency.
        /// </summary>
        /// <value>
        /// The alert preview response with intra day frequency.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithIntradayFrequency
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    Frequency = AlertFrequency.Intraday,
                    Owner = "Test user",
                    OwnerUserId = 11741,
                    IsSendAlertEmail = true,
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with weekly frequency.
        /// </summary>
        /// <value>
        /// The alert preview response with weekly frequency.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithWeeklyFrequency
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    Frequency = AlertFrequency.Weekly,
                    Owner = "Test user",
                    OwnerUserId = 11741,
                    IsSendAlertEmail = true,
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with in applicable frequency.
        /// </summary>
        /// <value>
        /// The alert preview response with in applicable frequency.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithinApplicableFrequency
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    SearchType = LI.Core.Common.Constants.SearchType.CurrentContent,
                    ShowSeparateCcMessage = true,
                    IsSendAlertEmail = false,
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with combine alerts frequency.
        /// </summary>
        /// <value>
        /// The alert preview response with combine alerts frequency.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithCombineAlertsFrequency
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    SearchType = LI.Core.Common.Constants.SearchType.CurrentContent,
                    ShowSeparateCcMessage = false,
                    IsSendAlertEmail = false,
                    TotalMailSent = 5,
                    LastViewId = "20d9f571-2721-4495-96ac-3a665b906e8c",
                    Status = ResponseStatus.Success
                };
                alertPreviewResponse.SharedUsers.AddRange(SharedUsersForAlertPreview);
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with share users list.
        /// </summary>
        /// <value>
        /// The alert preview response with share users list.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithShareUsersList
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    IsSendAlertEmail = true,
                    TotalMailSent = 5,
                    LastViewId = "20d9f571-2721-4495-96ac-3a665b906e8c",
                    Status = ResponseStatus.Success
                };
                alertPreviewResponse.SharedUsers.AddRange(LimitedSharedUsersForAlertPreview);
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the limited shared users for alert preview.
        /// </summary>
        /// <value>
        /// The limited shared users for alert preview.
        /// </value>
        public static ICollection<string> LimitedSharedUsersForAlertPreview
        {
            get
            {
                var sharedUsers = new List<string>
                {
                    "Test User 1",
                    "Test User 2",
                    "Test User 3",
                    "Test User 4",
                    "Test User 5"
                };
                return sharedUsers;
            }
        }

        /// <summary>
        /// Gets the shared users for alert preview.
        /// </summary>
        /// <value>
        /// The shared users for alert preview.
        /// </value>
        public static List<string> SharedUsersForAlertPreview
        {
            get
            {
                var sharedUsers = new List<string>
                {
                    "Test User 1",
                    "Test User 2",
                    "Test User 3",
                    "Test User 4",
                    "Test User 5",
                    "Test User 6",
                    "Test User 7",
                    "Test User 8",
                    "Test User 9",
                    "Test User 10",
                    "Test User 11",
                    "Test User 12",
                };
                return sharedUsers;
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IDictionary<string, ICollection<string>> AlertInfo
        {
            get
            {
                var alertInfo = new Dictionary<string, ICollection<string>>
                {
                    {AlertSearchInformation.SearchType, AlertInfoForSearchType},
                    {AlertSearchInformation.SearchFor, AlertInfoForSearchFor},
                    {AlertSearchInformation.Filters, AlertInfoForFilters},
                    {AlertSearchInformation.SearchInTitles, AlertInfoForSearchTitle},
                    {AlertSearchInformation.Author, AlertInfoForAuthor},
                    {AlertSearchInformation.WithoutWords, AlertInfoForWithoutWords},
                    {AlertSearchInformation.Sources, AlertInfoForSources},
                    {AlertSearchInformation.Dossier, AlertInfoForDossier},
                    {AlertSearchInformation.Criteria, AlertInfoForCriteria}
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the type of the alert information for search.
        /// </summary>
        /// <value>
        /// The type of the alert information for search.
        /// </value>
        public static List<string> AlertInfoForSearchType
        {
            get
            {
                var alertSearchType = new List<string>
                {
                    "Uitgebreid"
                };
                return alertSearchType;
            }
        }

        /// <summary>
        /// Gets the alert information for search for.
        /// </summary>
        /// <value>
        /// The alert information for search for.
        /// </value>
        public static List<string> AlertInfoForSearchFor
        {
            get
            {
                var alertSearchFor = new List<string>
                {
                    "NewsLetter(23-12-2013)"
                };
                return alertSearchFor;
            }
        }

        /// <summary>
        /// Gets the alert information for filters.
        /// </summary>
        /// <value>
        /// The alert information for filters.
        /// </value>
        public static List<string> AlertInfoForFilters
        {
            get
            {
                var filters = new List<string>
                {
                    "Alle resultaten > Nederland/Officiële publicaties > 2000-2009 > Eerste Kamer - Stenografische Verslagen > 2005"
                };
                return filters;
            }
        }

        /// <summary>
        /// Gets the alert information for dossier.
        /// </summary>
        /// <value>
        /// The alert information for dossier.
        /// </value>
        public static List<string> AlertInfoForDossier
        {
            get
            {
                var dossier = new List<string>
                {
                    "Test Dossier"
                };
                return dossier;
            }
        }

        /// <summary>
        /// Gets the alert information for sources.
        /// </summary>
        /// <value>
        /// The alert information for sources.
        /// </value>
        public static List<string> AlertInfoForSources
        {
            get
            {
                var sources = new List<string>
                {
                    "Ned. Tijds. v. Europees Recht",
                    "Tijds. v. Bouwrecht",
                    "Belasting Magazine"
                };
                return sources;
            }
        }

        /// <summary>
        /// Gets the alert information for without words.
        /// </summary>
        /// <value>
        /// The alert information for without words.
        /// </value>
        public static List<string> AlertInfoForWithoutWords
        {
            get
            {
                var withoutWords = new List<string>
                {
                    "recht"
                };
                return withoutWords;
            }
        }

        /// <summary>
        /// Gets the alert information for search title.
        /// </summary>
        /// <value>
        /// The alert information for search title.
        /// </value>
        public static List<string> AlertInfoForSearchTitle
        {
            get
            {
                var searchTitle = new List<string>
                {
                    "Legaliteit"
                };
                return searchTitle;
            }
        }

        /// <summary>
        /// Gets the alert information for author.
        /// </summary>
        /// <value>
        /// The alert information for author.
        /// </value>
        public static List<string> AlertInfoForAuthor
        {
            get
            {
                var author = new List<string>
                {
                    "Teunissen"
                };
                return author;
            }
        }

        /// <summary>
        /// Gets the alert information for criteria.
        /// </summary>
        /// <value>
        /// The alert information for criteria.
        /// </value>
        public static List<string> AlertInfoForCriteria
        {
            get
            {
                var criteria = new List<string>
                {
                    "We searched with advanced search."
                };
                return criteria;
            }
        }

        /// <summary>
        /// Gets the alert preview response with shared to department.
        /// </summary>
        /// <value>
        /// The alert preview response with shared to department.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithSharedToDepartment
        {
            get
            {
                var alertPreviewResponseWithSharedToDepartment = new AlertPreviewResponse
                {
                    OwnerUserId = 1,
                    TotalDepartmentShared = 5,
                    SearchType = LI.Core.Common.Constants.SearchType.CurrentContent,
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponseWithSharedToDepartment;
            }
        }

        /// <summary>
        /// Gets the alert preview response with not shared to anyone.
        /// </summary>
        /// <value>
        /// The alert preview response with not shared to anyone.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithNotSharedToAnyone
        {
            get
            {
                var alertPreviewResponseWithNotSharedToAnyone = new AlertPreviewResponse
                {
                    OwnerUserId = 1,
                    SearchType = LI.Core.Common.Constants.SearchType.CurrentContent,
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponseWithNotSharedToAnyone;
            }
        }

        /// <summary>
        /// Gets the alert preview response with shared to me as individually.
        /// </summary>
        /// <value>
        /// The alert preview response with shared to me as individually.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithSharedTomeAsIndividually
        {
            get
            {
                var alertPreviewResponseWithSharedToMeAsIndividually = new AlertPreviewResponse
                {
                    OwnerUserId = 11,
                    SearchType = LI.Core.Common.Constants.SearchType.CurrentContent,
                    TomeSharedAsUser = "W",
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponseWithSharedToMeAsIndividually;
            }
        }

        /// <summary>
        /// Gets the alert preview response with shared to me as department.
        /// </summary>
        /// <value>
        /// The alert preview response with shared to me as department.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithSharedTomeAsDepartment
        {
            get
            {
                var alertPreviewResponseWithSharedToMeAsDepartment = new AlertPreviewResponse
                {
                    OwnerUserId = 11,
                    SearchType = LI.Core.Common.Constants.SearchType.CurrentContent,
                    TomeSharedAsDepartment = "L",
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponseWithSharedToMeAsDepartment;
            }
        }

        /// <summary>
        /// Gets the alert preview response with shared to me as company access rights.
        /// </summary>
        /// <value>
        /// The alert preview response with shared to me as company access rights.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithSharedTomeAsCompanyAccessRights
        {
            get
            {
                var alertPreviewResponseWithSharedToMeAsCompany = new AlertPreviewResponse
                {
                    OwnerUserId = 11,
                    SearchType = LI.Core.Common.Constants.SearchType.CurrentContent,
                    CompanyAccessRights = "L",
                    Status = ResponseStatus.Success
                };
                return alertPreviewResponseWithSharedToMeAsCompany;
            }
        }

        /// <summary>
        /// Gets the custom filter preview response with private sharing.
        /// </summary>
        /// <value>
        /// The custom filter preview response with private sharing.
        /// </value>
        public static CustomFilterPreviewResponse CustomFilterPreviewResponseWithPrivateSharing
        {
            get
            {
                var customFilterPreviewResponseWithPrivateSharing = new CustomFilterPreviewResponse
                {
                    CustomFilterUserId = 1,
                    SharingType = SharingTypes.Private,
                };
                return customFilterPreviewResponseWithPrivateSharing;
            }
        }

        /// <summary>
        /// Gets the custom filter preview response with group sharing.
        /// </summary>
        /// <value>
        /// The custom filter preview response with group sharing.
        /// </value>
        public static CustomFilterPreviewResponse CustomFilterPreviewResponseWithGroupSharing
        {
            get
            {
                var customFilterPreviewResponseWithGroupSharing = new CustomFilterPreviewResponse
                {
                    CustomFilterUserId = 1,
                    SharingType = SharingTypes.Group,
                    IsPreSelectionProfileShared = true
                };
                return customFilterPreviewResponseWithGroupSharing;
            }
        }

        /// <summary>
        /// Gets the custom filter preview response with company level sharing.
        /// </summary>
        /// <value>
        /// The custom filter preview response with company level sharing.
        /// </value>
        public static CustomFilterPreviewResponse CustomFilterPreviewResponseWithCompanyLevelSharing
        {
            get
            {
                var customFilterPreviewResponseWithCompanyLevelSharing = new CustomFilterPreviewResponse
                {
                    CustomFilterUserId = 1,
                    SharingType = SharingTypes.Company,
                    IsPreSelectionProfileShared = true,
                };
                customFilterPreviewResponseWithCompanyLevelSharing.MainShareInfoUserList.AddRange(MainShareInfoUserList);
                return customFilterPreviewResponseWithCompanyLevelSharing;
            }
        }

        /// <summary>
        /// Gets the custom filter preview response with not logged in user.
        /// </summary>
        /// <value>
        /// The custom filter preview response with not logged in user.
        /// </value>
        public static CustomFilterPreviewResponse CustomFilterPreviewResponseWithNotLoggedInUser
        {
            get
            {
                var customFilterPreviewResponseWithCompanyLevelSharing = new CustomFilterPreviewResponse
                {
                    CustomFilterUserId = 2,
                    SharingType = SharingTypes.Company,
                    IsPreSelectionProfileShared = true
                };
                return customFilterPreviewResponseWithCompanyLevelSharing;
            }
        }

        /// <summary>
        /// Gets the custom filter preview response with no access status.
        /// </summary>
        /// <value>
        /// The custom filter preview response with no access status.
        /// </value>
        public static CustomFilterPreviewResponse CustomFilterPreviewResponseWithNoAccessStatus
        {
            get
            {
                var customFilterPreviewResponse = new CustomFilterPreviewResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return customFilterPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the custom filter preview response with not owner private sharing.
        /// </summary>
        /// <value>
        /// The custom filter preview response with not owner private sharing.
        /// </value>
        public static CustomFilterPreviewResponse CustomFilterPreviewResponseWithNotOwnerPrivateSharing
        {
            get
            {
                var customFilterPreviewResponseWithNotOwnerPrivateSharing = new CustomFilterPreviewResponse
                {
                    CustomFilterUserId = 2,
                    SharingType = SharingTypes.Private,
                };
                return customFilterPreviewResponseWithNotOwnerPrivateSharing;
            }
        }

        /// <summary>
        /// Gets the main share information user list.
        /// </summary>
        /// <value>
        /// The main share information user list.
        /// </value>
        public static ICollection<string> MainShareInfoUserList
        {
            get
            {
                var mainShareInfoUser = new List<string>
                {
                    "testuser1",
                    "testuser2",
                    "testuser3"
                };
                return mainShareInfoUser;
            }
        }

        /// <summary>
        /// Gets the newsletters.
        /// </summary>
        /// <value>
        /// The newsletters.
        /// </value>
        public static Dictionary<string, string> DossiersDetail
        {
            get
            {
                var newsletters = new Dictionary<string, string>
                {
                    {"1123", "TestNewsLetter1"},
                    {"1124", "TestNewsLetter2"},
                    {"1125", "TestNewsLetter3"},
                    {"1126", "TestNewsLetter4"},
                    {"1127", "TestNewsLetter5"},
                    {"1128", "TestNewsLetter6"}
                };
                return newsletters;
            }
        }

        /// <summary>
        /// Gets the newsletters.
        /// </summary>
        /// <value>
        /// The newsletters.
        /// </value>
        public static Dictionary<long, string> NewsletterDetails
        {
            get
            {
                var newsletters = new Dictionary<long, string>
                {
                    {1123, "TestNewsLetter1"},
                    {1124, "TestNewsLetter2"},
                    {1125, "TestNewsLetter3"},
                    {1126, "TestNewsLetter4"},
                    {1127, "TestNewsLetter5"},
                    {1128, "TestNewsLetter6"}
                };
                return newsletters;
            }
        }

        /// <summary>
        /// Gets the sub dossier with default value for load alert.
        /// </summary>
        /// <value>
        /// The sub dossier with default value for load alert.
        /// </value>
        public static Dictionary<long, string> SubDossierWithDefaultValueForLoadAlert
        {
            get
            {
                var subDossier = new Dictionary<long, string>
                {
                    {0, TextResources.DropDownSelectText},
                    {-1, TextResources.SaveAlertCreateSubDossier}
                };
                return subDossier;
            }
        }

        /// <summary>
        /// Gets the dossier with default value for load alert.
        /// </summary>
        /// <value>
        /// The dossier with default value for load alert.
        /// </value>
        public static Dictionary<long, string> DossierWithDefaultValueForLoadAlert
        {
            get
            {
                var newsletters = new Dictionary<long, string>
                {
                    {0, TextResources.DropDownSelectText},
                    {-1, TextResources.SaveAlertCreateNewsletter}
                };
                return newsletters;
            }
        }

        /// <summary>
        /// Gets the alert view model for load alert.
        /// </summary>
        /// <value>
        /// The alert view model for load alert.
        /// </value>
        public static AlertViewModel AlertViewModelForLoadAlert
        {
            get
            {
                var alertViewModel = new AlertViewModel
                {
                    Dossiers = DossiersDetail
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the change alert owner view model.
        /// </summary>
        /// <value>
        /// The change alert owner view model.
        /// </value>
        public static ChangeAlertOwnerViewModel ChangeAlertOwnerViewModel
        {
            get
            {
                var changeAlertOwnerViewModel = new ChangeAlertOwnerViewModel
                {
                    AlertOwnerResponses = AlertOwnerResponseList
                };
                return changeAlertOwnerViewModel;
            }
        }

        /// <summary>
        /// Gets the alert owner list response.
        /// </summary>
        /// <value>
        /// The alert owner list response.
        /// </value>
        public static AlertOwnerListResponse AlertOwnerListResponse
        {
            get
            {
                var alertOwnerListResponse = new AlertOwnerListResponse
                {
                    AlertOwners = AlertOwnerResponseList
                };
                return alertOwnerListResponse;
            }
        }

        /// <summary>
        /// Gets the alert owner list response with no access status.
        /// </summary>
        /// <value>
        /// The alert owner list response with no access status.
        /// </value>
        public static AlertOwnerListResponse AlertOwnerListResponseWithNoAccessStatus
        {
            get
            {
                var alertOwnerListResponse = new AlertOwnerListResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return alertOwnerListResponse;
            }
        }

        /// <summary>
        /// Gets the alert owner response list.
        /// </summary>
        /// <value>
        /// The alert owner response list.
        /// </value>
        public static List<AlertOwnerResponse> AlertOwnerResponseList
        {
            get
            {
                var mainShareInfoUser = new List<AlertOwnerResponse>
                {
                    AlertOwnerResponse
                };
                return mainShareInfoUser;
            }
        }

        /// <summary>
        /// Gets the alert owner response.
        /// </summary>
        /// <value>
        /// The alert owner response.
        /// </value>
        public static AlertOwnerResponse AlertOwnerResponse
        {
            get
            {
                var alertOwnerResponse = new AlertOwnerResponse
                {
                    AlertId = 1,
                    Name = "Test Alert1",
                    Owners = Owners
                };
                return alertOwnerResponse;
            }
        }

        /// <summary>
        /// Gets the owners.
        /// </summary>
        /// <value>
        /// The owners.
        /// </value>
        public static Dictionary<int, string> Owners
        {
            get
            {
                var owner = new Dictionary<int, string>
                {
                    {1, "Test Owner 1"},
                    {2, "Test Owner 2"}
                };
                return owner;
            }
        }

        /// <summary>
        /// Gets the alert identifier list for load change alert owner.
        /// </summary>
        /// <value>
        /// The alert identifier list for load change alert owner.
        /// </value>
        public static List<int> AlertIdListForLoadChangeAlertOwner
        {
            get
            {
                var alertIds = new List<int>
                {
                    1,
                    2,
                    3
                };
                return alertIds;
            }
        }

        /// <summary>
        /// Gets the not access alert identifier list.
        /// </summary>
        /// <value>
        /// The not access alert identifier list.
        /// </value>
        public static List<int> NotAccessAlertIdList
        {
            get
            {
                var alertIds = new List<int>
                {
                    504
                };
                return alertIds;
            }
        }

        /// <summary>
        /// Gets the subscribe unsubscribe alert view model with confirm un subscription status.
        /// </summary>
        /// <value>
        /// The subscribe unsubscribe alert view model with confirm un subscription status.
        /// </value>
        public static SubscribeUnsubscribeAlertViewModel SubscribeUnsubscribeAlertViewModelWithConfirmUnsubscribeStatus
        {
            get
            {
                var subscribeUnsubscribeAlertViewModel = new SubscribeUnsubscribeAlertViewModel
                {
                    AlertId = 210,
                    Name = "Basic Search Test Alert",
                    TitleText = ResponseStatus.ConfirmUnsubscribe
                };
                return subscribeUnsubscribeAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the subscribe unsubscribe alert view model with confirm subscription status.
        /// </summary>
        /// <value>
        /// The subscribe unsubscribe alert view model with confirm subscription status.
        /// </value>
        public static SubscribeUnsubscribeAlertViewModel SubscribeUnsubscribeAlertViewModelWithConfirmSubscriptionStatus
        {
            get
            {
                var subscribeUnsubscribeAlertViewModel = new SubscribeUnsubscribeAlertViewModel
                {
                    AlertId = 812,
                    IsSubscribe = true
                };
                return subscribeUnsubscribeAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the subscribe unsubscribe alert view model with already un subscribed status.
        /// </summary>
        /// <value>
        /// The subscribe unsubscribe alert view model with already un subscribed status.
        /// </value>
        public static SubscribeUnsubscribeAlertViewModel SubscribeUnsubscribeAlertViewModelWithAlreadyUnsubscribedStatus
        {
            get
            {
                var subscribeUnsubscribeAlertViewModel = new SubscribeUnsubscribeAlertViewModel
                {
                    AlertId = 462,
                    Name = "Basic Search Test Alert",
                    TitleText = ResponseStatus.AlreadyUnsubscribed
                };
                return subscribeUnsubscribeAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the subscribe unsubscribe alert view model with alert not found status.
        /// </summary>
        /// <value>
        /// The subscribe unsubscribe alert view model with alert not found status.
        /// </value>
        public static SubscribeUnsubscribeAlertViewModel SubscribeUnsubscribeAlertViewModelWithAlertNotFoundStatus
        {
            get
            {
                var subscribeUnsubscribeAlertViewModel = new SubscribeUnsubscribeAlertViewModel
                {
                    AlertId = 549,
                    Name = "Basic Search Test Alert",
                    TitleText = ResponseStatus.AlertNotFound
                };
                return subscribeUnsubscribeAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the un authorized subscribe unsubscribe alert view model.
        /// </summary>
        /// <value>
        /// The un authorized subscribe unsubscribe alert view model.
        /// </value>
        public static SubscribeUnsubscribeAlertViewModel UnauthorizedSubscribeUnsubscribeAlertViewModel
        {
            get
            {
                var subscribeUnsubscribeAlertViewModel = new SubscribeUnsubscribeAlertViewModel
                {
                    AlertId = 789
                };
                return subscribeUnsubscribeAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the tag alert view model with invalid hash alert idvalue.
        /// </summary>
        /// <value>
        /// The tag alert view model with invalid hash alert idvalue.
        /// </value>
        public static TagAlertViewModel TagAlertViewModelWithInvalidHashAlertId
        {
            get
            {
                var tagAlertViewModel = new TagAlertViewModel
                {
                    AlertId = 992,
                    Hash = DataValidator.GetHash("900")
                };
                return tagAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model.
        /// </summary>
        /// <value>
        /// The custom filter view model.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModel
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 251,
                    Hash = DataValidator.GetHash("251")
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the un authorized custom filter view model.
        /// </summary>
        /// <value>
        /// The un authorized custom filter view model.
        /// </value>
        public static CustomFilterViewModel UnauthorizedCustomFilterViewModel
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 658,
                    Hash = DataValidator.GetHash("658")
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model with empty value.
        /// </summary>
        /// <value>
        /// The custom filter view model with empty value.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelWithEmptyValue
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel();
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model with invalid hash value.
        /// </summary>
        /// <value>
        /// The custom filter view model with invalid hash value.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelWithInvalidHashValue
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 255,
                    Hash = DataValidator.GetHash("256")
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter response for load custom filter method.
        /// </summary>
        /// <value>
        /// The custom filter response for load custom filter method.
        /// </value>
        public static CustomFilterDetailResponse CustomFilterResponseForLoadCustomFilterMethod
        {
            get
            {
                var customFilterResponse = new CustomFilterDetailResponse
                {
                    Name = "6.4.1 - bgmail - kluwer - 1",
                    Remarks = "Filter for NL/Rechtspraak",
                    SortingPriority = 2,
                    GroupId = 6,
                    GroupSortingPriority = 5
                };
                customFilterResponse.AccessibleSites.AddRange(AccessibleSites);
                customFilterResponse.SelectedSites.AddRange(SelectedSites);
                return customFilterResponse;
            }
        }

        /// <summary>
        /// Gets the selected sites.
        /// </summary>
        /// <value>
        /// The selected sites.
        /// </value>
        public static List<int> SelectedSites
        {
            get
            {
                var selectedSites = new List<int>
                {
                    1,
                    2,
                    3
                };
                return selectedSites;
            }
        }

        /// <summary>
        /// Gets the custom filter group response list.
        /// </summary>
        /// <value>
        /// The custom filter group response list.
        /// </value>
        public static List<CustomFilterGroupResponse> CustomFilterGroupResponseList
        {
            get
            {
                var customFilterGroupResponse = new List<CustomFilterGroupResponse>
                {
                    CustomFilterGroup1Response,
                    CustomFilterGroup2Response
                };
                return customFilterGroupResponse;
            }
        }

        /// <summary>
        /// Gets the custom filter group1 response.
        /// </summary>
        /// <value>
        /// The custom filter group1 response.
        /// </value>
        public static CustomFilterGroupResponse CustomFilterGroup1Response
        {
            get
            {
                var customFilterGroupResponse = new CustomFilterGroupResponse
                {
                    Id = 39,
                    Name = "NewPreselectionProfileJTest",
                    SortingPriority = 1
                };
                return customFilterGroupResponse;
            }
        }

        /// <summary>
        /// Gets the custom filter group2 response.
        /// </summary>
        /// <value>
        /// The custom filter group2 response.
        /// </value>
        public static CustomFilterGroupResponse CustomFilterGroup2Response
        {
            get
            {
                var customFilterGroupResponse = new CustomFilterGroupResponse
                {
                    Id = 42,
                    Name = "WebApi",
                    SortingPriority = 2
                };
                return customFilterGroupResponse;
            }
        }

        /// <summary>
        /// Gets the custom filter list.
        /// </summary>
        /// <value>
        /// The custom filter list.
        /// </value>
        public static Dictionary<int, string> CustomFilterList
        {
            get
            {
                var customFilterList = new Dictionary<int, string>
                {
                    {1, "Complex Custom Filter1"},
                    {2, "Complex Custom Filter2"}
                };
                return customFilterList;
            }
        }

        /// <summary>
        /// Gets the alert view model with basic search.
        /// </summary>
        /// <value>
        /// The alert view model with basic search.
        /// </value>
        public static AlertViewModel AlertViewModelWithBasicSearch
        {
            get
            {
                var alertViewModelWithBasicSearch = new AlertViewModel
                {
                    Name = "Basic Search Alert",
                    IsShowOnHomepage = true,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    Remarks = "Test Remarks",
                    Day = "1",
                    MappedAlertDossiers = LinkedAlertDossierList,
                    IsSeparateCc = false,
                    IsMultipleSources = false
                };
                return alertViewModelWithBasicSearch;
            }
        }

        /// <summary>
        /// Gets the alert view model with source and catalog.
        /// </summary>
        /// <value>
        /// The alert view model with source and catalog.
        /// </value>
        public static AlertViewModel AlertViewModelWithSourceAndCatalog
        {
            get
            {
                var alertViewModelWithSourceAndCatalog = new AlertViewModel
                {
                    Name = "Source and catalog Alert",
                    IsShowOnHomepage = true,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.SourceAndCatalog,
                    Remarks = "Test Remarks",
                    Day = "1",
                    MappedAlertDossiers = LinkedAlertDossierList,
                    IsSeparateCc = false,
                    IsMultipleSources = false,
                    Filters = new List<string> { "Publisher:Kluwer", "LawArea:Algemeen", "Source_HF:0|550_Boeken", "SOURCE_COLLECTION:7318" },
                };
                return alertViewModelWithSourceAndCatalog;
            }
        }

        /// <summary>
        /// Gets the alert view model with basic search and linked to new dossier only.
        /// </summary>
        /// <value>
        /// The alert view model with basic search and linked to new dossier only.
        /// </value>
        public static AlertViewModel AlertViewModelWithBasicSearchAndLinkedToNewDossierOnly
        {
            get
            {
                var newDossierLinkedToAlert = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel {DossierId = -1, DossierName = "New Dossier Case - 1", SubDossierId = null, SubDossierName = null, LinkedAlertNewsletterId = 0},
                    new AlertNewsletterViewModel {DossierId = -1, DossierName = "New Dossier Case - 2", SubDossierId = null, SubDossierName = null, LinkedAlertNewsletterId = 0}
                };
                var alertViewModelWithBasicSearch = new AlertViewModel
                {
                    Name = "Basic Search Alert",
                    IsShowOnHomepage = true,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    Remarks = "Test Remarks",
                    Day = "1",
                    MappedAlertDossiers = newDossierLinkedToAlert,
                    IsSeparateCc = false,
                    IsMultipleSources = false
                };
                return alertViewModelWithBasicSearch;
            }
        }

        /// <summary>
        /// Gets the linked alert dossier list.
        /// </summary>
        /// <value>
        /// The linked alert dossier list.
        /// </value>
        public static ICollection<AlertNewsletterViewModel> LinkedAlertDossierList
        {
            get
            {
                var alertViewModel = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel {DossierId = 4304, SubDossierId = 15, DossierName = "", SubDossierName = "", LinkedAlertNewsletterId = 0},
                    new AlertNewsletterViewModel {DossierId = 4311, SubDossierId = 45, DossierName = "", SubDossierName = "", LinkedAlertNewsletterId = 0}
                };

                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        public static SearchInformation SearchInfo
        {
            get
            {
                var searchInfo = new SearchInformation
                {
                    BreadCrumb = "Alle resultaten > Nederland/Rechtspraak",
                    SearchText = "recht",
                };
                return searchInfo;
            }
        }

        /// <summary>
        /// Gets or sets the alert view model with comprehensive search.
        /// </summary>
        /// <value>
        /// The alert view model with comprehensive search.
        /// </value>
        public static AlertViewModel AlertViewModelWithComprehensiveSearch
        {
            get
            {
                var alertViewModelWithComprehensiveSearch = new AlertViewModel
                {
                    Id = 43,
                    Name = "Comprehensive Search Alert",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "N",
                    IsNewsletter = false,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.ComprehensiveSearch,
                    Remarks = "Test Remarks for Comprehensive Search",
                    Day = "1",
                    DateFilterStartValue = "01-01-2014",
                    DateFilterEndValue = "01-01-2015"
                };
                alertViewModelWithComprehensiveSearch.CustomFilterIds.Add(709);
                return alertViewModelWithComprehensiveSearch;
            }
        }

        /// <summary>
        /// Gets the alert view model with parliament history search.
        /// </summary>
        /// <value>
        /// The alert view model with parliament history search.
        /// </value>
        public static AlertViewModel AlertViewModelWithParliamentHistorySearch
        {
            get
            {
                var alertViewModelWithParliamentHistorySearch = new AlertViewModel
                {
                    Name = "aw legal",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "W",
                    IsNewsletter = false,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfoForParliamentaryHistorySpecialFeatureSearch,
                    SearchType = Web.Core.General.WebConstants.SearchType.ParliamentHistorySearch,
                    Remarks = "Test Remarks for Parliament history Search",
                    Day = "1",
                    DateFilterStartValue = "01-01-2014",
                    DateFilterEndValue = "01-01-2015"
                };
                return alertViewModelWithParliamentHistorySearch;
            }
        }


        /// <summary>
        /// Gets the search information for parliamentary history special feature search.
        /// </summary>
        /// <value>
        /// The search information for parliamentary history special feature search.
        /// </value>
        public static SearchInformation SearchInfoForParliamentaryHistorySpecialFeatureSearch
        {
            get
            {
                var searchInfo = new SearchInformation
                {
                    BreadCrumb = "Alle resultaten",
                    DocumentId = "1785916",
                    SpecialFeatureName = SpecialFeatureLinkType.LawHistory
                };
                return searchInfo;
            }
        }

        /// <summary>
        /// Gets the alert view model with sources search.
        /// </summary>
        /// <value>
        /// The alert view model with sources search.
        /// </value>
        public static AlertViewModel AlertViewModelWithSourcesSearch
        {
            get
            {
                var alertViewModelWithSourcesSearch = new AlertViewModel
                {
                    Name = "Rechtmatigheid",
                    IsShowOnHomepage = false,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = false,
                    SearchType = Web.Core.General.WebConstants.SearchType.SourcesSearch
                };
                alertViewModelWithSourcesSearch.Sources.AddRange(SourceList);
                return alertViewModelWithSourcesSearch;
            }
        }

        /// <summary>
        /// Gets the source list.
        /// </summary>
        /// <value>
        /// The source list.
        /// </value>
        public static List<string> SourceList
        {
            get
            {
                var sourceList = new List<string>
                {
                    "Recht.nl"
                };
                return sourceList;
            }
        }

        /// <summary>
        /// Gets the alert view model with invalid newletter value.
        /// </summary>
        /// <value>
        /// The alert view model with invalid newletter value.
        /// </value>
        public static AlertViewModel AlertViewModelWithInvalidNewsletterValue
        {
            get
            {
                var alertViewModelWithInvalidNewletterValue = new AlertViewModel
                {
                    Id = 152,
                    Name = "Rechtmatigheid",
                    IsShowOnHomepage = false,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    DossierId = 287,
                };
                return alertViewModelWithInvalidNewletterValue;
            }
        }

        /// <summary>
        /// Gets the alert view model with invalid data.
        /// </summary>
        /// <value>
        /// The alert view model with invalid data.
        /// </value>
        public static AlertViewModel AlertViewModelWithInvalidData
        {
            get
            {
                var alertViewModel = new AlertViewModel
                {
                    Name = string.Empty,
                    IsShowOnHomepage = false,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    DossierId = 287,
                    SubDossierId = 0
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the alert view model with invalid alert identifier hash value.
        /// </summary>
        /// <value>
        /// The alert view model with invalid alert identifier hash value.
        /// </value>
        public static AlertViewModel AlertViewModelWithInvalidAlertIdHashValue
        {
            get
            {
                var alertViewModel = new AlertViewModel
                {
                    Id = 1512,
                    Hash = DataValidator.GetHash("1500"),
                    Name = "Basic + Navigation - Solr",
                    IsShowOnHomepage = false,
                    IsEmail = true,
                    Frequency = "N",
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    IsEdit = true
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the alert view model with comprehensive search with custom filter null value.
        /// </summary>
        /// <value>
        /// The alert view model with comprehensive search with custom filter null value.
        /// </value>
        public static AlertViewModel AlertViewModelWithComprehensiveSearchWithCustomFilterNullValue
        {
            get
            {
                var alertViewModelWithComprehensiveSearch = new AlertViewModel
                {
                    Id = 43,
                    Name = "Comprehensive Search Alert",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "N",
                    IsNewsletter = false,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.ComprehensiveSearch,
                    Remarks = "Test Remarks for Comprehensive Search",
                    Day = "1",
                    DateFilterStartValue = "01-01-2014",
                    DateFilterEndValue = "01-01-2015"
                };
                return alertViewModelWithComprehensiveSearch;
            }
        }

        /// <summary>
        /// Gets the alert view model with un authorized alert identifier.
        /// </summary>
        /// <value>
        /// The alert view model with un authorized alert identifier.
        /// </value>
        public static AlertViewModel AlertViewModelWithUnauthorizedAlertId
        {
            get
            {
                var alertViewModelWithComprehensiveSearch = new AlertViewModel
                {
                    Id = 954,
                    Name = "Algemeen / Uitgavenummer",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "N",
                    IsNewsletter = false,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.ComprehensiveSearch,
                    Remarks = "Test Remarks for Comprehensive Search",
                    Day = "1",
                    IsEditSearchProfile = true
                };
                return alertViewModelWithComprehensiveSearch;
            }
        }

        /// <summary>
        /// Gets the alert owner list.
        /// </summary>
        /// <value>
        /// The alert owner list.
        /// </value>
        public static ICollection<AlertOwner> AlertOwnerList
        {
            get
            {
                var owner = new List<AlertOwner>
                {
                    AlertOwner1,
                    AlertOwner2
                };
                return owner;
            }
        }

        /// <summary>
        /// Gets the alert owner1.
        /// </summary>
        /// <value>
        /// The alert owner1.
        /// </value>
        public static AlertOwner AlertOwner1
        {
            get
            {
                var alertOwner = new AlertOwner
                {
                    AlertId = 1512,
                    NewOwnerId = 11109
                };
                return alertOwner;
            }
        }

        /// <summary>
        /// Gets the alert owner2.
        /// </summary>
        /// <value>
        /// The alert owner2.
        /// </value>
        public static AlertOwner AlertOwner2
        {
            get
            {
                var alertOwner = new AlertOwner
                {
                    AlertId = 1522,
                    NewOwnerId = 11741
                };
                return alertOwner;
            }
        }

        /// <summary>
        /// Gets the custom filter view model for edit custom filter.
        /// </summary>
        /// <value>
        /// The custom filter view model for edit custom filter.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelForEditCustomFilter
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 20,
                    Hash = DataValidator.GetHash("20"),
                    IsEdit = true,
                    Name = "Nederland/Alternatieve geschiloplossing and Commissies, colleges en raden",
                    Remarks = "Created by 'NewOne' in 6.4 Test 1 company",
                    GroupId = 41,
                    SortingPriority = 14,
                    GroupSortingPriority = 2,
                    SiteSelectionItemsViewModels = SelectionItemsViewModelList
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model with un authorized custom filter identifier.
        /// </summary>
        /// <value>
        /// The custom filter view model with un authorized custom filter identifier.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelWithUnauthorizedCustomFilterId
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 150,
                    Hash = DataValidator.GetHash("150"),
                    IsEdit = true,
                    Name = "NL/Rechtspraak",
                    Remarks = "Filter for NL/Rechtspraak",
                    GroupId = 41,
                    SortingPriority = 14,
                    GroupSortingPriority = 2,
                    SiteSelectionItemsViewModels = SelectionItemsViewModelList
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the selection items view model list.
        /// </summary>
        /// <value>
        /// The selection items view model list.
        /// </value>
        public static List<SelectionItemsViewModel> SelectionItemsViewModelList
        {
            get
            {
                var selectionItemsViewModelList = new List<SelectionItemsViewModel>
                {
                    SelectionItemsViewModel
                };
                return selectionItemsViewModelList;
            }
        }

        /// <summary>
        /// Gets the selection items view model.
        /// </summary>
        /// <value>
        /// The selection items view model.
        /// </value>
        public static SelectionItemsViewModel SelectionItemsViewModel
        {
            get
            {
                var selectionItemsViewModel = new SelectionItemsViewModel
                {
                    Id = 1,
                    IsSelected = true,
                    Name = "Legal Intelligence"
                };
                return selectionItemsViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model for save custom filter.
        /// </summary>
        /// <value>
        /// The custom filter view model for save custom filter.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelForSaveCustomFilter
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 25,
                    Hash = DataValidator.GetHash("25"),
                    IsEdit = false,
                    Remarks = "Private Solr Inst...",
                    GroupId = 41,
                    SortingPriority = 14,
                    GroupSortingPriority = 2,
                    ProfileDataFromNewSearch = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]",
                    SiteSelectionItemsViewModels = null
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model without any site selection data.
        /// </summary>
        /// <value>
        /// The custom filter view model without any site selection data.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelWithoutAnySiteSelectionData
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    IsEdit = false,
                    Name = "Exclude Brieven",
                    Remarks = "Private Solr Inst...",
                    SiteSelectionItemsViewModels = DefaultSelectionItemsViewModelList
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the default selection items view model list.
        /// </summary>
        /// <value>
        /// The default selection items view model list.
        /// </value>
        public static List<SelectionItemsViewModel> DefaultSelectionItemsViewModelList
        {
            get
            {
                var selectionItemsViewModelList = new List<SelectionItemsViewModel>
                {
                    SelectionItemsViewModelWithoutSelectedItem
                };
                return selectionItemsViewModelList;
            }
        }

        /// <summary>
        /// Gets the selection items view model without selected item.
        /// </summary>
        /// <value>
        /// The selection items view model without selected item.
        /// </value>
        public static SelectionItemsViewModel SelectionItemsViewModelWithoutSelectedItem
        {
            get
            {
                var selectionItemsViewModel = new SelectionItemsViewModel
                {
                    Id = 1,
                    IsSelected = false,
                    Name = "Public Intelligence"
                };
                return selectionItemsViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model with invalid hash custom filter identifier value.
        /// </summary>
        /// <value>
        /// The custom filter view model with invalid hash custom filter identifier value.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelWithInvalidHashCustomFilterIdValue
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 19,
                    Hash = DataValidator.GetHash("25"),
                    IsEdit = true,
                    Name = "Company Preselection",
                    Remarks = "RVR Liadmin",
                    GroupId = 41,
                    SortingPriority = 14,
                    GroupSortingPriority = 2,
                    ProfileDataFromNewSearch = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]",
                    SiteSelectionItemsViewModels = null
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter view model with model state error.
        /// </summary>
        /// <value>
        /// The custom filter view model with model state error.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelWithModelStateError
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    Name = string.Empty,
                    IsEdit = false,
                    Remarks = "Private Solr Inst...",
                    GroupId = 41,
                    SortingPriority = 14,
                    GroupSortingPriority = 2,
                    ProfileDataFromNewSearch = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]",
                    SiteSelectionItemsViewModels = null
                };
                return customFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the subscribe unsubscribe alert view model.
        /// </summary>
        /// <value>
        /// The subscribe unsubscribe alert view model.
        /// </value>
        public static SubscribeUnsubscribeAlertViewModel SubscribeUnsubscribeAlertViewModel
        {
            get
            {
                var subscribeUnsubscribeAlertViewModel = new SubscribeUnsubscribeAlertViewModel
                {
                    AlertId = 254,
                    IsSubscribe = true
                };
                return subscribeUnsubscribeAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the shared custom filter response data.
        /// </summary>
        /// <value>
        /// The shared custom filter response data.
        /// </value>
        public static SharedCustomFilterResponse SharedCustomFilterPrivateResponseData
        {
            get
            {
                var sharedCustomFilterResponse = new SharedCustomFilterResponse
                {
                    FilterName = "09032014_CF_1",
                    SendEmail = true,
                    SharingType = SharingTypes.Private
                };
                return sharedCustomFilterResponse;
            }
        }

        /// <summary>
        /// Gets the un authorized shared custom filter response data.
        /// </summary>
        /// <value>
        /// The un authorized shared custom filter response data.
        /// </value>
        public static SharedCustomFilterResponse UnauthorizedSharedCustomFilterResponseData
        {
            get
            {
                var sharedCustomFilterResponse = new SharedCustomFilterResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return sharedCustomFilterResponse;
            }
        }

        /// <summary>
        /// Gets the shared custom filter company response data.
        /// </summary>
        /// <value>
        /// The shared custom filter company response data.
        /// </value>
        public static SharedCustomFilterResponse SharedCustomFilterCompanyResponseData
        {
            get
            {
                var sharedCustomFilterResponse = new SharedCustomFilterResponse
                {
                    FilterName = "09032014_CF_1",
                    SendEmail = true,
                    SharingType = SharingTypes.Company
                };
                return sharedCustomFilterResponse;
            }
        }

        /// <summary>
        /// Gets the shared custom filter group response data.
        /// </summary>
        /// <value>
        /// The shared custom filter group response data.
        /// </value>
        public static SharedCustomFilterResponse SharedCustomFilterGroupResponseData
        {
            get
            {
                var sharedCustomFilterResponse = new SharedCustomFilterResponse
                {
                    FilterName = "09032014_Dossier_1",
                    SharingList = UserSharingData.ToList(),
                    SendEmail = true,
                    SharingType = 2502,
                    IsGovernmentCompany = true
                };
                return sharedCustomFilterResponse;
            }
        }

        /// <summary>
        /// Gets the tag alert view model.
        /// </summary>
        /// <value>
        /// The tag alert view model.
        /// </value>
        public static TagAlertViewModel TagAlertViewModel
        {
            get
            {
                var tagAlertViewModel = new TagAlertViewModel
                {
                    AlertId = 992,
                    AddTags = "Test Tag4",
                    TagItemsViewModels = SelectionItemsViewModelListForSaveTagAlert
                };
                return tagAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the un authorized tag alert view model.
        /// </summary>
        /// <value>
        /// The un authorized tag alert view model.
        /// </value>
        public static TagAlertViewModel UnauthorizedTagAlertViewModel
        {
            get
            {
                var tagAlertViewModel = new TagAlertViewModel
                {
                    AlertId = 1054,
                    AddTags = "Test Tag1",
                };
                return tagAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the selection items view model list for save tag alert.
        /// </summary>
        /// <value>
        /// The selection items view model list for save tag alert.
        /// </value>
        public static List<SelectionItemsViewModel> SelectionItemsViewModelListForSaveTagAlert
        {
            get
            {
                var selectionItemsViewModelList = new List<SelectionItemsViewModel>
                {
                    SelectionItemsViewModel1,
                    SelectionItemsViewModel2,
                    SelectionItemsViewModel3
                };
                return selectionItemsViewModelList;
            }
        }

        /// <summary>
        /// Gets the selection items view model1.
        /// </summary>
        /// <value>
        /// The selection items view model1.
        /// </value>
        public static SelectionItemsViewModel SelectionItemsViewModel1
        {
            get
            {
                var selectionItemsViewModel = new SelectionItemsViewModel
                {
                    Id = 254,
                    Name = "Test Tag1",
                    IsSelected = true
                };
                return selectionItemsViewModel;
            }
        }

        /// <summary>
        /// Gets the selection items view model2.
        /// </summary>
        /// <value>
        /// The selection items view model2.
        /// </value>
        public static SelectionItemsViewModel SelectionItemsViewModel2
        {
            get
            {
                var selectionItemsViewModel = new SelectionItemsViewModel
                {
                    Id = 255,
                    Name = "Test Tag2",
                    IsSelected = true
                };
                return selectionItemsViewModel;
            }
        }

        /// <summary>
        /// Gets the selection items view model3.
        /// </summary>
        /// <value>
        /// The selection items view model3.
        /// </value>
        public static SelectionItemsViewModel SelectionItemsViewModel3
        {
            get
            {
                var selectionItemsViewModel = new SelectionItemsViewModel
                {
                    Id = 256,
                    Name = "Test Tag3",
                    IsSelected = true
                };
                return selectionItemsViewModel;
            }
        }

        /// <summary>
        /// Gets the name of the tag alert view model with duplicate tag.
        /// </summary>
        /// <value>
        /// The name of the tag alert view model with duplicate tag.
        /// </value>
        public static TagAlertViewModel TagAlertViewModelWithDuplicateTagName
        {
            get
            {
                var tagAlertViewModel = new TagAlertViewModel
                {
                    AlertId = 752,
                    AddTags = "1,1",
                    TagItemsViewModels = SelectionItemsViewModelListForSaveTagAlert
                };
                return tagAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the tag alert view model with tag name already exist.
        /// </summary>
        /// <value>
        /// The tag alert view model with tag name already exist.
        /// </value>
        public static TagAlertViewModel TagAlertViewModelWithTagNameAlreadyExist
        {
            get
            {
                var tagAlertViewModel = new TagAlertViewModel
                {
                    AlertId = 800,
                    AddTags = "Test Tag1,Test Tag9",
                    TagItemsViewModels = SelectionItemsViewModelListForSaveTagAlert
                };
                return tagAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the tag alert view model with tag name maximum length message.
        /// </summary>
        /// <value>
        /// The tag alert view model with tag name maximum length message.
        /// </value>
        public static TagAlertViewModel TagAlertViewModelWithTagNameMaxLengthMessage
        {
            get
            {
                var tagAlertViewModel = new TagAlertViewModel
                {
                    AlertId = 800,
                    AddTags = "Wet op de rechterlijke organisatie, Beginsel van rechtszekerheid, Circulaire legalisatie en verificatie buitenlandse bewijsstukken (staat van personen en toepassing DNA-onderzoek waarin bewijsstukken ontbreken), Overeenkomst tot vrijstelling van legalisatie voor bepaalde akten en documenten",
                    TagItemsViewModels = SelectionItemsViewModelListForSaveTagAlert
                };
                return tagAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the awareness list request view model.
        /// </summary>
        /// <value>
        /// The awareness list request view model.
        /// </value>
        public static AwarenessListRequestViewModel AwarenessListRequestViewModel
        {
            get
            {
                var awarenessListRequestViewModel = new AwarenessListRequestViewModel
                {
                    PageNo = 1,
                    PageSize = 20,
                    SortBy = "name",
                    NavigationFilters = AwarenessNavigationItemList
                };
                return awarenessListRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the awareness navigation item list.
        /// </summary>
        /// <value>
        /// The awareness navigation item list.
        /// </value>
        public static List<AwarenessNavigationItem> AwarenessNavigationItemList
        {
            get
            {
                var awarenessNavigationItemList = new List<AwarenessNavigationItem>
                {
                    AwarenessNavigationItemAsEmailNavigationType
                };
                return awarenessNavigationItemList;
            }
        }

        /// <summary>
        /// Gets the type of the awareness navigation item as email navigation.
        /// </summary>
        /// <value>
        /// The type of the awareness navigation item as email navigation.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemAsEmailNavigationType
        {
            get
            {
                var awarenessNavigationItem = new AwarenessNavigationItem
                {
                    NavigationType = AlertNavigationType.Email,
                    Name = "Nee",
                    Count = 2,
                    Value = "False"
                };
                return awarenessNavigationItem;
            }
        }

        /// <summary>
        /// Gets the awareness list response.
        /// </summary>
        /// <value>
        /// The awareness list response.
        /// </value>
        public static AwarenessListResponse AwarenessListResponse
        {
            get
            {
                var awarenessListResponse = new AwarenessListResponse();
                awarenessListResponse.AwarenessItems.AddRange(AwarenessItems);
                awarenessListResponse.Navigation.AddRange(NavigationItems);
                return awarenessListResponse;
            }
        }

        /// <summary>
        /// Gets the awareness items.
        /// </summary>
        /// <value>
        /// The awareness items.
        /// </value>
        public static List<AwarenessItem> AwarenessItems
        {
            get
            {
                var awarenessItems = new List<AwarenessItem>
                {
                    AwarenessItem1,
                    AwarenessItem2
                };
                return awarenessItems;
            }
        }

        /// <summary>
        /// Gets the awareness item1.
        /// </summary>
        /// <value>
        /// The awareness item1.
        /// </value>
        public static AwarenessItem AwarenessItem1
        {
            get
            {
                var awarenessItem = new AwarenessItem
                {
                    Id = 7935,
                    ItemType = AwarenessFixFilterType.Alert,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    LastUpdateDate = Convert.ToDateTime("2/18/2015 2:18:00 PM", CultureInfo.InvariantCulture),
                    Name = "Zakelijke rechten"
                };
                return awarenessItem;
            }
        }

        /// <summary>
        /// Gets the awareness item2.
        /// </summary>
        /// <value>
        /// The awareness item2.
        /// </value>
        public static AwarenessItem AwarenessItem2
        {
            get
            {
                var awarenessItem = new AwarenessItem
                {
                    Id = 7930,
                    ItemType = AwarenessFixFilterType.Alert,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    LastUpdateDate = Convert.ToDateTime("2/13/2015 1:15:00 PM", CultureInfo.InvariantCulture),
                    Name = "Administratief recht"
                };
                return awarenessItem;
            }
        }

        /// <summary>
        /// Gets the navigation items.
        /// </summary>
        /// <value>
        /// The navigation items.
        /// </value>
        public static List<AwarenessNavigationGroup> NavigationItems
        {
            get
            {
                var navigationItems = new List<AwarenessNavigationGroup>
                {
                    AwarenessNavigationGroupWithShareToNavigationType
                };
                return navigationItems;
            }
        }

        /// <summary>
        /// Gets the type of the awareness navigation group with share to navigation.
        /// </summary>
        /// <value>
        /// The type of the awareness navigation group with share to navigation.
        /// </value>
        public static AwarenessNavigationGroup AwarenessNavigationGroupWithShareToNavigationType
        {
            get
            {
                var awarenessNavigationGroup = new AwarenessNavigationGroup
                {
                    Name = "delen"
                };
                awarenessNavigationGroup.AwarenessNavigationItems.AddRange(AwarenessNavigationItems);
                return awarenessNavigationGroup;
            }
        }

        /// <summary>
        /// Gets the awareness navigation items.
        /// </summary>
        /// <value>
        /// The awareness navigation items.
        /// </value>
        public static List<AwarenessNavigationItem> AwarenessNavigationItems
        {
            get
            {
                var awarenessNavigationItems = new List<AwarenessNavigationItem>
                {
                    AwarenessNavigationItemResponseAsSharedByMeValue,
                    AwarenessNavigationItemResponseAsNotSharedValue
                };
                return awarenessNavigationItems;
            }
        }

        /// <summary>
        /// Gets the awareness navigation item response1.
        /// </summary>
        /// <value>
        /// The awareness navigation item response1.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsSharedByMeValue
        {
            get
            {
                var awarenessNavigationItem = new AwarenessNavigationItem
                {
                    NavigationType = AlertNavigationType.ShareTo,
                    Name = TextResources.SharedByMe,
                    Count = 1,
                    Value = TextResources.SharedByMe
                };
                return awarenessNavigationItem;
            }
        }

        /// <summary>
        /// Gets the awareness navigation item response2.
        /// </summary>
        /// <value>
        /// The awareness navigation item response2.
        /// </value>
        public static AwarenessNavigationItem AwarenessNavigationItemResponseAsNotSharedValue
        {
            get
            {
                var awarenessNavigationItem = new AwarenessNavigationItem
                {
                    NavigationType = AlertNavigationType.ShareTo,
                    Name = TextResources.NotShared,
                    Count = 1,
                    Value = TextResources.NotShared
                };
                return awarenessNavigationItem;
            }
        }

        /// <summary>
        /// Gets the awareness list request view model with null allow alert value.
        /// </summary>
        /// <value>
        /// The awareness list request view model with null allow alert value.
        /// </value>
        public static AwarenessListRequestViewModel AwarenessListRequestViewModelWithNullAllowAlertValue
        {
            get
            {
                var awarenessListRequestViewModel = new AwarenessListRequestViewModel
                {
                    PageNo = 1,
                    PageSize = 20,
                    SortBy = "name",
                    NavigationFilters = null
                };
                return awarenessListRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the awareness list response with item type custom filter.
        /// </summary>
        /// <value>
        /// The awareness list response with item type custom filter.
        /// </value>
        public static AwarenessListResponse AwarenessListResponseWithItemTypeCustomFilter
        {
            get
            {
                var awarenessListResponse = new AwarenessListResponse();
                awarenessListResponse.AwarenessItems.AddRange(AwarenessItemsWithItemTypeCustomFilter);
                return awarenessListResponse;
            }
        }

        /// <summary>
        /// Gets the awareness items with item type custom filter.
        /// </summary>
        /// <value>
        /// The awareness items with item type custom filter.
        /// </value>
        public static List<AwarenessItem> AwarenessItemsWithItemTypeCustomFilter
        {
            get
            {
                var awarenessItems = new List<AwarenessItem>
                {
                    AwarenessItemWithWithPrivateSharingType,
                    AwarenessItemWithWithGroupSharingType,
                    AwarenessItemWithWithCompanyLevelSharingType
                };
                return awarenessItems;
            }
        }

        /// <summary>
        /// Gets the type of the awareness item with with private sharing.
        /// </summary>
        /// <value>
        /// The type of the awareness item with with private sharing.
        /// </value>
        public static AwarenessItem AwarenessItemWithWithPrivateSharingType
        {
            get
            {
                var awarenessItem = new AwarenessItem
                {
                    Id = 602,
                    ItemType = AwarenessFixFilterType.CustomFilter,
                    LastUpdateDate = Convert.ToDateTime("3/2/2015 3:22:00 PM", CultureInfo.InvariantCulture),
                    Name = "6.4.1 - bgmail - kluwer - 1",
                    ShareTo = CustomSharingTypes.NotShared,
                    SharingType = SharingTypes.Private.ToString(CultureInfo.InvariantCulture),
                };
                return awarenessItem;
            }
        }

        /// <summary>
        /// Gets the type of the awareness item with with group sharing.
        /// </summary>
        /// <value>
        /// The type of the awareness item with with group sharing.
        /// </value>
        public static AwarenessItem AwarenessItemWithWithGroupSharingType
        {
            get
            {
                var awarenessItem = new AwarenessItem
                {
                    Id = 591,
                    ItemType = AwarenessFixFilterType.CustomFilter,
                    LastUpdateDate = Convert.ToDateTime("2/9/2015 3:16:00 PM", CultureInfo.InvariantCulture),
                    Name = "6.4.1 of newone - personal",
                    ShareTo = CustomSharingTypes.SharedByMe,
                    SharingType = SharingTypes.Group.ToString(CultureInfo.InvariantCulture)
                };
                return awarenessItem;
            }
        }

        /// <summary>
        /// Gets the type of the awareness item with with company level sharing.
        /// </summary>
        /// <value>
        /// The type of the awareness item with with company level sharing.
        /// </value>
        public static AwarenessItem AwarenessItemWithWithCompanyLevelSharingType
        {
            get
            {
                var awarenessItem = new AwarenessItem
                {
                    Id = 190,
                    ItemType = AwarenessFixFilterType.CustomFilter,
                    LastUpdateDate = Convert.ToDateTime("2/10/2015 11:16:00 PM", CultureInfo.InvariantCulture),
                    Name = "6.4.1 Hirangwn(LI)",
                    ShareTo = CustomSharingTypes.SharedWithMe,
                    SharingType = SharingTypes.Company.ToString(CultureInfo.InvariantCulture)
                };
                return awarenessItem;
            }
        }

        /// <summary>
        /// Gets the awareness list request for page load.
        /// </summary>
        /// <value>
        /// The awareness list request for page load.
        /// </value>
        public static AwarenessListRequestViewModel AwarenessListRequestForPageLoad
        {
            get
            {
                var awarenessListRequestViewModel = new AwarenessListRequestViewModel
                {
                    PageNo = 1,
                    PageSize = 20,
                    SortBy = "name",
                    NavigationFilters = null
                };
                return awarenessListRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the awareness list response for page load.
        /// </summary>
        /// <value>
        /// The awareness list response for page load.
        /// </value>
        public static AwarenessListResponse AwarenessListResponseForPageLoad
        {
            get
            {
                var awarenessListResponse = new AwarenessListResponse();
                awarenessListResponse.AwarenessItems.AddRange(AwarenessItemsWithItemTypeCustomFilter);
                awarenessListResponse.Navigation.AddRange(DefaultAwarenessNavigationGroup);
                return awarenessListResponse;
            }
        }

        /// <summary>
        /// Gets the default awareness navigation group.
        /// </summary>
        /// <value>
        /// The default awareness navigation group.
        /// </value>
        public static List<AwarenessNavigationGroup> DefaultAwarenessNavigationGroup
        {
            get
            {
                var awarenessNavigationGroup = new List<AwarenessNavigationGroup>
                {
                    AwarenessNavigationGroupForDifferentAlertTypes,
                };
                return awarenessNavigationGroup;
            }
        }

        /// <summary>
        /// Gets the awareness navigation group for different alert types.
        /// </summary>
        /// <value>
        /// The awareness navigation group for different alert types.
        /// </value>
        public static AwarenessNavigationGroup AwarenessNavigationGroupForDifferentAlertTypes
        {
            get
            {
                var awarenessNavigationGroup = new AwarenessNavigationGroup
                {
                    Name = "Soort attendering"
                };
                awarenessNavigationGroup.AwarenessNavigationItems.AddRange(DefaultAwarenessNavigationItems);
                return awarenessNavigationGroup;
            }
        }

        /// <summary>
        /// Gets the default awareness navigation items.
        /// </summary>
        /// <value>
        /// The default awareness navigation items.
        /// </value>
        public static List<AwarenessNavigationItem> DefaultAwarenessNavigationItems
        {
            get
            {
                var defaultAwarenessNavigationItems = new List<AwarenessNavigationItem>
                {
                    CustomFilterAwarenessNavigationItem,
                    AlertAwarenessNavigationItem,
                    HomepageAlertAwarenessNavigationItem,
                    NewsletterAwarenessNavigationItem
                };
                return defaultAwarenessNavigationItems;
            }
        }

        /// <summary>
        /// Gets the custom filter awareness navigation item.
        /// </summary>
        /// <value>
        /// The custom filter awareness navigation item.
        /// </value>
        public static AwarenessNavigationItem CustomFilterAwarenessNavigationItem
        {
            get
            {
                var customFilter = new AwarenessNavigationItem
                {
                    Count = 0,
                    Name = AwarenessFixFilterType.CustomFilterDisplayText,
                    NavigationType = AlertNavigationType.FixFilter,
                    Value = AwarenessFixFilterType.CustomFilter
                };
                return customFilter;
            }
        }

        /// <summary>
        /// Gets the alert awareness navigation item.
        /// </summary>
        /// <value>
        /// The alert awareness navigation item.
        /// </value>
        public static AwarenessNavigationItem AlertAwarenessNavigationItem
        {
            get
            {
                var alert = new AwarenessNavigationItem
                {
                    Count = 0,
                    Name = AwarenessFixFilterType.AlertDisplayText,
                    NavigationType = AwarenessFixFilterType.Alert,
                    Value = AwarenessFixFilterType.Alert
                };
                return alert;
            }
        }

        /// <summary>
        /// Gets the homepage alert awareness navigation item.
        /// </summary>
        /// <value>
        /// The homepage alert awareness navigation item.
        /// </value>
        public static AwarenessNavigationItem HomepageAlertAwarenessNavigationItem
        {
            get
            {
                var homepageAlert = new AwarenessNavigationItem
                {
                    Count = 0,
                    Name = AwarenessFixFilterType.HomepageAlertDisplayText,
                    NavigationType = AlertNavigationType.FixFilter,
                    Value = AwarenessFixFilterType.HomepageAlert
                };
                return homepageAlert;
            }
        }

        /// <summary>
        /// Gets the news letter awareness navigation item.
        /// </summary>
        /// <value>
        /// The news letter awareness navigation item.
        /// </value>
        public static AwarenessNavigationItem NewsletterAwarenessNavigationItem
        {
            get
            {
                var newsLetter = new AwarenessNavigationItem
                {
                    Count = 0,
                    Name = AwarenessFixFilterType.NewsletterDisplayText,
                    NavigationType = AlertNavigationType.FixFilter,
                    Value = AwarenessFixFilterType.Newsletter
                };
                return newsLetter;
            }
        }

        /// <summary>
        /// Gets the awareness list request view model with user custom filters.
        /// </summary>
        /// <value>
        /// The awareness list request view model with user custom filters.
        /// </value>
        public static AwarenessListRequestViewModel AwarenessListRequestViewModelWithUserCustomFilters
        {
            get
            {
                var awarenessListRequestViewModel = new AwarenessListRequestViewModel
                {
                    PageNo = 1,
                    PageSize = 20,
                    SortBy = "name",
                    NavigationFilters = CustomFilterAwarenessNavigationItemList
                };
                return awarenessListRequestViewModel;
            }
        }

        /// <summary>
        /// Gets the custom filter awareness navigation item list.
        /// </summary>
        /// <value>
        /// The custom filter awareness navigation item list.
        /// </value>
        public static List<AwarenessNavigationItem> CustomFilterAwarenessNavigationItemList
        {
            get
            {
                var customFilterAwarenessNavigationItemList = new List<AwarenessNavigationItem>
                {
                    CustomFilterAwarenessNavigationItem
                };
                return customFilterAwarenessNavigationItemList;
            }
        }

        #endregion

        #region Sources

        /// <summary>
        /// Gets the short name.
        /// </summary>
        /// <value>
        /// The short name.
        /// </value>
        public static List<string> ShortName
        {
            get
            {
                var shortName = new List<string>
                {
                    "Bouwrecht",
                    "Buitenlands Recht",
                    "Gemeenschapsrecht"
                };
                return shortName;
            }
        }

        /// <summary>
        /// Gets the source list for perform search.
        /// </summary>
        /// <value>
        /// The source list for perform search.
        /// </value>
        public static List<string> SourceListForPerformSearch
        {
            get
            {
                var sourceList = new List<string>
                {
                    "Recht.nl",
                    "ABkort (PDF)",
                    "Achtergestelde vorderingen"
                };
                return sourceList;
            }
        }

        #endregion

        #region Personal home page

        /// <summary>
        /// Gets the add RSS feed on personal home page view model.
        /// </summary>
        /// <value>
        /// The add RSS feed on personal home page view model.
        /// </value>
        public static AddRssFeedOnPersonalHomepageViewModel AddRssFeedOnPersonalHomepageViewModel
        {
            get
            {
                var viewModel = new AddRssFeedOnPersonalHomepageViewModel
                {
                    FeedUrl = "http://www.asp.net/rss/spotlight",
                    MaxFeed = 5,
                    Id = 0,
                    Name = "Rss Name"
                };
                return viewModel;
            }
        }

        /// <summary>
        /// Gets the source response model.
        /// </summary>
        /// <value>
        /// The source response model.
        /// </value>
        public static SourceResponse SourceResponseModel
        {
            get
            {
                var sourceResponse = new SourceResponse
                {
                    Sources = SourceItemsForSearchText
                };
                return sourceResponse;
            }
        }

        /// <summary>
        /// Gets the source selection response model for law area.
        /// </summary>
        /// <value>
        /// The source selection response model for law area.
        /// </value>
        public static SourceResponse SourceSelectionResponseModelForLawArea
        {
            get
            {
                var sourceResponse = new SourceResponse
                {
                    Sources = SourceForLawArea
                };
                return sourceResponse;
            }
        }

        /// <summary>
        /// Gets the source selection response model for publisher.
        /// </summary>
        /// <value>
        /// The source selection response model for publisher.
        /// </value>
        public static SourceResponse SourceSelectionResponseModelForPublisher
        {
            get
            {
                var sourceResponse = new SourceResponse
                {
                    Sources = SourceForPublisher
                };
                return sourceResponse;
            }
        }

        /// <summary>
        /// Gets the source selection response model for source type.
        /// </summary>
        /// <value>
        /// The source selection response model for source type.
        /// </value>
        public static SourceResponse SourceSelectionResponseModelForSourceType
        {
            get
            {
                var sourceResponse = new SourceResponse
                {
                    Sources = SourceForSourceType
                };
                return sourceResponse;
            }
        }

        /// <summary>
        /// Gets the source category response for law area.
        /// </summary>
        /// <value>
        /// The source category response for law area.
        /// </value>
        public static SourceCategoryResponse SourceCategoryResponseForLawArea
        {
            get
            {
                var sourceResponse = new SourceCategoryResponse
                {
                    Navigation = SourceGroupForDisplayModeOnlyLawArea,

                };
                return sourceResponse;
            }
        }

        /// <summary>
        /// Gets the source model for publisher.
        /// </summary>
        /// <value>
        /// The source model for publisher.
        /// </value>
        public static SourceCategoryResponse SourceModelForPublisher
        {
            get
            {
                var sourceResponse = new SourceCategoryResponse
                {
                    Navigation = SourceGroupForDisplayModePublisher,
                };
                return sourceResponse;
            }
        }

        /// <summary>
        /// Gets the source selection model with display mode naslagwerken.
        /// </summary>
        /// <value>
        /// The source selection model with display mode naslagwerken.
        /// </value>
        public static SourceResponse SourceSelectionModelWithDisplayModeNaslagwerken
        {
            get
            {
                var sourceResponse = new SourceResponse
                {
                    Sources = SourceItemsForNaslagwerken,
                };
                return sourceResponse;
            }
        }

        /// <summary>
        /// Gets the source category response for source types.
        /// </summary>
        /// <value>
        /// The source category response for source types.
        /// </value>
        public static SourceCategoryResponse SourceCategoryResponseForSourceTypes
        {
            get
            {
                var sourceCategoryResponse = new SourceCategoryResponse
                {
                    Navigation = SourceGroupForDisplayModePubType,
                };
                return sourceCategoryResponse;
            }
        }

        /// <summary>
        /// Gets the source items for naslagwerken.
        /// </summary>
        /// <value>
        /// The source items for naslagwerken.
        /// </value>
        public static List<SourceItem> SourceItemsForNaslagwerken
        {
            get
            {
                var sourceItemList = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    DisplayCode = "1001 Juridische vragen en antwoorden",
                    Title = "1001 Juridische vragen en antwoorden",
                    Id = 1256
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "50 vragen over privacy",
                    Title = "50 vragen over privacy",
                    Id = 1257
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Aanbestedingsbesluit, Tekst en Toelichting",
                    Title = "Aanbestedingsbesluit, Tekst en Toelichting",
                    Id = 1258
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Aanbestedingswet 2012, Tekst en Toelichting",
                    Title = "Aanbestedingswet 2012, Tekst en Toelichting",
                    Id = 1259
                };
                sourceItemList.Add(sourceItem);
                return sourceItemList;
            }
        }

        /// <summary>
        /// Gets the source group for display mode publisher.
        /// </summary>
        /// <value>
        /// The source group for display mode publisher.
        /// </value>
        public static List<NavigationItem> SourceGroupForDisplayModePublisher
        {
            get
            {
                var navigationItems = new List<NavigationItem>();
                var navigationItem = new NavigationItem
                {
                    DisplayText = "Ars Aequi",
                    Value = "Ars Aequi",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "Berghauser Pont",
                    Value = "Berghauser Pont",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "BJU",
                    Value = "BJU",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "Defence for Children",
                    Value = "Defence for Children",
                };
                navigationItems.Add(navigationItem);
                return navigationItems;
            }
        }

        /// <summary>
        /// Gets the type of the source group for display mode pubType.
        /// </summary>
        /// <value>
        /// The type of the source group for display mode pubType.
        /// </value>
        public static List<NavigationItem> SourceGroupForDisplayModePubType
        {
            get
            {
                var navigationItems = new List<NavigationItem>();
                var navigationItem = new NavigationItem
                {
                    DisplayText = "Boeken",
                    Value = "Boeken",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "Commentaar",
                    Value = "Commentaar",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "Module",
                    Value = "Module",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "Naslagwerken",
                    Value = "Naslagwerken",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "NDFR Boeken",
                    Value = "NDFR Boeken",
                };
                navigationItems.Add(navigationItem);
                return navigationItems;
            }
        }

        /// <summary>
        /// Gets the source group for display mode only law area.
        /// </summary>
        /// <value>
        /// The source group for display mode only law area.
        /// </value>
        public static ICollection<NavigationItem> SourceGroupForDisplayModeOnlyLawArea
        {
            get
            {
                var navigationItems = new List<NavigationItem>();
                var navigationItem = new NavigationItem
                {
                    DisplayText = "Algemeen",
                    Value = "Algemeen",
                };
                navigationItems.Add(navigationItem);
                navigationItem = new NavigationItem
                {
                    DisplayText = "Bouwrecht",
                    Value = "Bouwrecht",
                };
                navigationItems.Add(navigationItem);
                return navigationItems;
            }
        }

        /// <summary>
        /// Gets the source items for search text.
        /// </summary>
        /// <value>
        /// The source items for search text.
        /// </value>
        public static List<SourceItem> SourceItemsForSearchText
        {
            get
            {
                var sourceItemList = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    DisplayCode = "Recht & Praktijk - Contracten- en aansprakelijkheidsrecht",
                    Title = "Recht & Praktijk - Contracten- en aansprakelijkheidsrecht",
                    Id = 2881
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Recht & Praktijk - Contractenrecht",
                    Title = "Recht & Praktijk - Contractenrecht",
                    Id = 2880
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Recht & Praktijk - Financieel recht",
                    Title = "Recht & Praktijk - Financieel recht",
                    Id = 2882
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Recht & Praktijk - Ondernemingsrecht",
                    Title = "Recht & Praktijk - Ondernemingsrecht",
                    Id = 2883
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Recht & Praktijk - Vastgoedrecht",
                    Title = "Recht & Praktijk - Vastgoedrecht",
                    Id = 2884
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Recht en computer",
                    Title = "Recht en computer",
                    Id = 2885
                };
                sourceItemList.Add(sourceItem);
                sourceItem = new SourceItem
                {
                    DisplayCode = "Recht.nl",
                    Title = "Recht.nl",
                    Id = 2886
                };
                sourceItemList.Add(sourceItem);

                return sourceItemList;
            }
        }

        /// <summary>
        /// Gets the source for law area.
        /// </summary>
        /// <value>
        /// The source for law area.
        /// </value>
        public static List<SourceItem> SourceForLawArea
        {
            get
            {
                var sourceItemList = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    DisplayCode = "Accountantspraktijk",
                    Title = "Accountantspraktijk",
                    Id = 1258
                };
                sourceItemList.Add(sourceItem);
                return sourceItemList;
            }
        }

        /// <summary>
        /// Gets the source for publisher.
        /// </summary>
        /// <value>
        /// The source for publisher.
        /// </value>
        public static List<SourceItem> SourceForPublisher
        {
            get
            {
                var sourceItemList = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    DisplayCode = "ArA",
                    Title = "Arbeidsrechtelijke Annotaties (ArA)",
                    Id = 36
                };
                sourceItemList.Add(sourceItem);
                return sourceItemList;
            }
        }

        /// <summary>
        /// Gets the source for source type.
        /// </summary>
        /// <value>
        /// The source for source type.
        /// </value>
        public static List<SourceItem> SourceForSourceType
        {
            get
            {
                var sourceItemList = new List<SourceItem>();
                var sourceItem = new SourceItem
                {
                    DisplayCode = "TVWG",
                    Title = "Water Governance (TVWG)",
                    Id = 1036
                };
                sourceItemList.Add(sourceItem);
                return sourceItemList;
            }
        }

        /// <summary>
        /// Gets the add bronnen view model for only law area display mode.
        /// </summary>
        /// <value>
        /// The add bronnen view model for only law area display mode.
        /// </value>
        public static AddSourceOnPersonalHomepageViewModel AddSourceViewModelForOnlyLawAreaDisplayMode
        {
            get
            {
                var viewModel = new AddSourceOnPersonalHomepageViewModel
                {
                    DisplayMode = SourceSelectionDisplayMode.LawArea
                };
                viewModel.Navigation.AddRange(SourceGroupForDisplayModeOnlyLawArea);
                return viewModel;
            }
        }

        /// <summary>
        /// Gets the add bronnen view model for naslagwerken display mode.
        /// </summary>
        /// <value>
        /// The add bronnen view model for naslagwerken display mode.
        /// </value>
        public static AddSourceOnPersonalHomepageViewModel AddBronnenViewModelForNaslagwerkenDisplayMode
        {
            get
            {
                var viewModel = new AddSourceOnPersonalHomepageViewModel
                {
                    DisplayMode = SourceSelectionDisplayMode.Naslagwerken
                };
                viewModel.Sources.AddRange(SourceItemsForNaslagwerken);
                return viewModel;
            }
        }

        /// <summary>
        /// Gets the homepage source responses items.
        /// </summary>
        /// <value>
        /// The homepage source responses items.
        /// </value>
        public static List<HomepageSourceResponse> HomepageSourceResponsesItems
        {
            get
            {
                var responseItems = new List<HomepageSourceResponse>();
                var homepageSourceResponse = new HomepageSourceResponse
                {
                    Description = "EUR-Lex bevat het Publicatieblad van de Europese Unie en omvat met name de teksten van de Verdragen, de wetgeving, de voorbereidende besluiten en de jurisprudentie.",
                    DisplayCode = "Europese Unie",
                    PublisherName = "Diversen",
                    TitleId = 107,
                    IsPinned = true,
                    SourceType = new List<string>
                    {
                        "Websites"
                    }
                };
                responseItems.Add(homepageSourceResponse);
                homepageSourceResponse = new HomepageSourceResponse
                {
                    DisplayCode = "Accountantspraktijk",
                    PublisherName = "SDU (NDFR)",
                    TitleId = 744,
                    IsPinned = false,
                };
                responseItems.Add(homepageSourceResponse);
                return responseItems;
            }
        }

        /// <summary>
        /// Gets the add dossier to homepage response with no record.
        /// </summary>
        /// <value>
        /// The add dossier to homepage response with no record.
        /// </value>
        public static AddDossierToHomepageResponse AddDossierToHomepageResponseWithNoRecord
        {
            get
            {
                var response = new AddDossierToHomepageResponse
                {
                    Status = ResponseStatus.Success
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the add awareness to homepage response with no record.
        /// </summary>
        /// <value>
        /// The add awareness to homepage response with no record.
        /// </value>
        public static AddAwarenessToHomepageResponse AddAwarenessToHomepageResponseWithNoRecord
        {
            get
            {
                var response = new AddAwarenessToHomepageResponse
                {
                    Status = ResponseStatus.Success
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the add awareness to homepage response with maximum limit reach MSG.
        /// </summary>
        /// <value>
        /// The add awareness to homepage response with maximum limit reach MSG.
        /// </value>
        public static AddAwarenessToHomepageResponse AddAwarenessToHomepageResponseWithMaxLimitReachMessage
        {
            get
            {
                var response = new AddAwarenessToHomepageResponse
                {
                    Status = ResponseStatus.MaxLimitReached
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the add dossier to homepage response with maximum limit reach MSG.
        /// </summary>
        /// <value>
        /// The add dossier to homepage response with maximum limit reach MSG.
        /// </value>
        public static AddDossierToHomepageResponse AddDossierToHomepageResponseWithMaxLimitReachMessage
        {
            get
            {
                var response = new AddDossierToHomepageResponse
                {
                    Status = ResponseStatus.MaxLimitReached
                };
                return response;
            }
        }

        #endregion

        /// <summary>
        /// Gets the document open fallback status response with fallback on.
        /// </summary>
        /// <value>
        /// The document open fallback status response with fallback on.
        /// </value>
        public static FallbackStatusResponse DocumentOpenFallbackStatusResponseWithFallbackOn
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackOn = true,
                    AllowLocalPresentation = true,
                    DocumentData = new DocumentData
                    {
                        Id = "11482283",
                        Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                        Sources = new[] { "Rechtspraak.nl" },
                        Publisher = "Diversen",
                        PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                        AccessCodes = new[] { "_FREE_" }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the catalog document open fallback status.
        /// </summary>
        /// <value>
        /// The catalog document open fallback status.
        /// </value>
        public static FallbackStatusResponse CatalogDocumentOpenFallbackStatus
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackOn = true,
                    AllowLocalPresentation = false,
                    DocumentData = new DocumentData
                    {
                        Id = "11482283",
                        Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                        Sources = new[] { "Rechtspraak.nl" },
                        Publisher = "Diversen",
                        PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                        AccessCodes = new[] { "_FREE_" },
                        DocumentVisibility = DocumentVisibility.Catalog
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open fallback status response with fallback off.
        /// </summary>
        /// <value>
        /// The document open fallback status response with fallback off.
        /// </value>
        public static FallbackStatusResponse DocumentOpenFallbackStatusResponseWithFallbackOff
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.Success,
                    DocumentId = "11482283",
                    IsFallbackOn = false,
                    AllowLocalPresentation = false,
                    DocumentData = new DocumentData
                    {
                        Id = "11482283",
                        Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078",
                        Sources = new[] { "Rechtspraak.nl" },
                        Publisher = "Diversen",
                        PublicationNumber = "ECLI:NL:GHARL:2014:10078",
                        AccessCodes = new[] { "_FREE_" }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open service response data.
        /// </summary>
        /// <value>
        /// The document open service response data.
        /// </value>
        public static DocumentOpenServiceResponse DocumentOpenServiceResponseDataLocalContentPresentationHtml
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.Success,
                        DocumentId = "11482283",
                        DocumentType = ContentType.Html,
                        IsHighlighted = false,
                        DocumentEncoding = "utf-8",
                        IsFallbackDocument = true,
                        DocumentData = ReadDocument("LI.Web.Test.TestResources.11482283.html")
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets or sets the open digibieb document data.
        /// </summary>
        /// <value>
        /// The open digibieb document data.
        /// </value>
        public static DocumentOpenServiceResponse OpenDigibiebDocumentData
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.Success,
                        DocumentId = "11482283",
                        DocumentType = ContentType.Html,
                        IsHighlighted = false,
                        DocumentEncoding = "utf-8",
                        IsFallbackDocument = true,
                        SourceType = SourceType.Digibieb,
                        DocumentData = ReadDocument("LI.Web.Test.TestResources.11482283.html")
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open service response data local content presentation with highlighting HTML.
        /// </summary>
        /// <value>
        /// The document open service response data local content presentation with highlighting HTML.
        /// </value>
        public static DocumentOpenServiceResponse DocumentOpenServiceResponseDataLocalContentPresentationWithHighlightingHtml
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.Success,
                        DocumentId = "11482283",
                        DocumentType = ContentType.Html,
                        IsHighlighted = true,
                        DocumentEncoding = "utf-8",
                        IsFallbackDocument = true,
                        DocumentData = ReadDocument("LI.Web.Test.TestResources.11482283.html")
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open service response data external website redirect.
        /// </summary>
        /// <value>
        /// The document open service response data external website redirect.
        /// </value>
        public static DocumentOpenServiceResponse DocumentOpenServiceResponseDataExternalWebsiteRedirect
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.Success,
                        DocumentId = "11482283",
                        DocumentType = ContentType.Html,
                        IsHighlighted = false,
                        RedirectUrl = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:GHARL:2014:10078"
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Reads the document.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>
        /// Returns Byte[]
        /// </returns>
        public static byte[] ReadDocument(string path)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path))
            {
                if (stream != null)
                {
                    using (var ms = new MemoryStream())
                    {
                        stream.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Gets the dossier note details for permalink response.
        /// </summary>
        /// <value>
        /// The dossier note details for permalink response.
        /// </value>
        public static DossierNoteDetailsForPermalinkResponse DossierNoteDetailsForPermalinkResponse
        {
            get
            {
                var response = new DossierNoteDetailsForPermalinkResponse
                {
                    DossierId = 1950,
                    DossierNoteId = 3054,
                    Status = ResponseStatus.Success
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier note details for permalink with no access response.
        /// </summary>
        /// <value>
        /// The dossier note details for permalink with no access response.
        /// </value>
        public static DossierNoteDetailsForPermalinkResponse DossierNoteDetailsForPermalinkWithNoAccessResponse
        {
            get
            {
                var response = new DossierNoteDetailsForPermalinkResponse
                {
                    DossierId = 2154,
                    DossierNoteId = 2487,
                    Status = ResponseStatus.NoAccess
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open fallback status response for navigator.
        /// </summary>
        /// <value>
        /// The document open fallback status response for navigator.
        /// </value>
        public static FallbackStatusResponse DocumentOpenFallbackStatusResponseForNavigator
        {
            get
            {
                var response = new FallbackStatusResponse
                {
                    Status = ContentResponseStatus.Success,
                    IsFallbackOn = false,
                    AllowLocalPresentation = false,
                    DocumentData = new DocumentData
                    {
                        Url = "https://navigator.nl/bwb/BWBR0041875?artikel=C36625231"
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the document open service response data redirect navigator website.
        /// </summary>
        /// <value>
        /// The document open service response data redirect navigator website.
        /// </value>
        public static DocumentOpenServiceResponse DocumentOpenServiceResponseDataRedirectNavigatorWebsite
        {
            get
            {
                var response = new DocumentOpenServiceResponse
                {
                    Response = new DocumentOpenResponse
                    {
                        Status = ContentResponseStatus.Success,
                        IsHighlighted = false,                        
                        RedirectUrl = "https://navigator.nl/bwb/BWBR0041875?artikel=C36625231&idp=LegalIntelligence"
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the sub dossier details response with no access status.
        /// </summary>
        /// <value>
        /// The sub dossier details response with no access status.
        /// </value>
        public static SubDossierDetailsResponse SubDossierDetailsResponseWithNoAccessStatus
        {
            get
            {
                var subDossierDetailsResponse = new SubDossierDetailsResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return subDossierDetailsResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response with shared users.
        /// </summary>
        /// <value>
        /// The alert preview response with shared users.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithSharedUsers
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    IsSendAlertEmail = true,
                    TotalMailSent = 5,
                    LastViewId = "20d9f571-2721-4495-96ac-3a665b906e8c",
                    Status = ResponseStatus.Success,
                    ShowMoreLink = true,
                    SharedUserCountWithAnotherCompany = 0
                };
                alertPreviewResponse.SharedUsers.AddRange(LimitedSharedUsersForAlertPreview);
                alertPreviewResponse.AlertInfo.AddRange(AlertInfoWithNull);
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert preview response without shared users.
        /// </summary>
        /// <value>
        /// The alert preview response without shared users.
        /// </value>
        public static AlertPreviewResponse AlertPreviewResponseWithoutSharedUsers
        {
            get
            {
                var alertPreviewResponse = new AlertPreviewResponse
                {
                    IsSendAlertEmail = true,
                    TotalMailSent = 5,
                    LastViewId = "20d9f571-2721-4495-96ac-3a665b906e8c",
                    Status = ResponseStatus.Success,
                    ShowMoreLink = true,
                    SharedUserCountWithAnotherCompany = 2
                };
                alertPreviewResponse.AlertInfo.AddRange(AlertInfoWithNull);
                return alertPreviewResponse;
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IDictionary<string, ICollection<string>> AlertInfoWithNull
        {
            get
            {
                var alertInfo = new Dictionary<string, ICollection<string>>
                {
                    {AlertSearchInformation.SearchType, AlertInfoForSearchType},
                    {AlertSearchInformation.SearchFor, AlertInfoForSearchFor},
                    {AlertSearchInformation.Filters, AlertInfoForFilters},
                    {AlertSearchInformation.SearchInTitles, AlertInfoForSearchTitle},
                    {AlertSearchInformation.Author, AlertInfoForAuthor},
                    {AlertSearchInformation.WithoutWords, AlertInfoForWithoutWords},
                    {AlertSearchInformation.Sources, AlertInfoForSources},
                    {AlertSearchInformation.Dossier, null},
                    {AlertSearchInformation.Criteria, AlertInfoForCriteriaWithNull}
                };
                return alertInfo;
            }
        }

        /// <summary>
        /// Gets the alert information for criteria with null.
        /// </summary>
        /// <value>
        /// The alert information for criteria with null.
        /// </value>
        public static List<string> AlertInfoForCriteriaWithNull
        {
            get
            {
                var criteria = new List<string>
                {
                    ""
                };
                return criteria;
            }
        }

        /// <summary>
        /// Gets the alert view model with dossier search and maximum dossiers reached.
        /// </summary>
        /// <value>
        /// The alert view model with dossier search and maximum dossiers reached.
        /// </value>
        public static AlertViewModel AlertViewModelWithDossierSearchAndMaxDossiersReached
        {
            get
            {
                var newDossierLinkedToAlert = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel {DossierId = -1, DossierName = "New Dossier Case - 1", SubDossierId = null, SubDossierName = null, LinkedAlertNewsletterId = 0},
                    new AlertNewsletterViewModel {DossierId = -1, DossierName = "New Dossier Case - 2", SubDossierId = null, SubDossierName = null, LinkedAlertNewsletterId = 0}
                };

                var alertViewModelWithDossierSearch = new AlertViewModel
                {
                    Id = 150,
                    Hash = DataValidator.GetHash("150"),
                    Name = "Dossier Alert",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "N",
                    IsNewsletter = true,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.DossierSearch,
                    Remarks = "Test Remarks for Dossier",
                    Day = "1",
                    IsEdit = true,
                    MappedAlertDossiers = newDossierLinkedToAlert
                };
                return alertViewModelWithDossierSearch;
            }
        }

        /// <summary>
        /// Gets the name of the alert view model with dossier search and duplicate dossier.
        /// </summary>
        /// <value>
        /// The name of the alert view model with dossier search and duplicate dossier.
        /// </value>
        public static AlertViewModel AlertViewModelWithDossierSearchAndDuplicateSubDossierName
        {
            get
            {
                var newDossierLinkedToAlert = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel {DossierId = 12345, DossierName = "Dossier", SubDossierId = -1, SubDossierName = "New Sub Dossier", LinkedAlertNewsletterId = 0}
                };

                var alertViewModelWithDossierSearch = new AlertViewModel
                {
                    Id = 130,
                    Hash = DataValidator.GetHash("130"),
                    Name = "Dossier Alert",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "N",
                    IsNewsletter = true,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.DossierSearch,
                    Remarks = "Test Remarks for Duplicate Dossier name",
                    Day = "1",
                    IsEdit = true,
                    MappedAlertDossiers = newDossierLinkedToAlert
                };
                return alertViewModelWithDossierSearch;
            }
        }

        /// <summary>
        /// Gets the awareness list response with null awareness items.
        /// </summary>
        /// <value>
        /// The awareness list response with null awareness items.
        /// </value>
        public static AwarenessListResponse AwarenessListResponseWithNullAwarenessItems
        {
            get
            {
                var awarenessListResponse = new AwarenessListResponse();
                awarenessListResponse.Navigation.AddRange(DefaultAwarenessNavigationGroup);
                return awarenessListResponse;
            }
        }

        /// <summary>
        /// Gets the alert view model with validate comprehensive search.
        /// </summary>
        /// <value>
        /// The alert view model with validate comprehensive search.
        /// </value>
        public static AlertViewModel AlertViewModelWithComprehensiveSearchInvalidDateSelection
        {
            get
            {
                var alertViewModelWithComprehensiveSearchInvalidDateSelection = new AlertViewModel
                {
                    Id = 43,
                    Name = "Validate Comprehensive Search Alert",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "N",
                    IsNewsletter = false,
                    DossierId = 700,
                    SubDossierId = 902,
                    SearchInfo = ComprehensiveSearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.ComprehensiveSearch,
                    Remarks = "Test Remarks for Validate Comprehensive Search",
                    Day = "1",
                    DateFilterEndValue = "01-01-2014",
                    DateFilterStartValue = "01-01-2015"
                };
                alertViewModelWithComprehensiveSearchInvalidDateSelection.CustomFilterIds.Add(260);
                return alertViewModelWithComprehensiveSearchInvalidDateSelection;
            }
        }

        /// <summary>
        /// Gets the comprehensive search information.
        /// </summary>
        /// <value>
        /// The comprehensive search information.
        /// </value>
        public static SearchInformation ComprehensiveSearchInfo
        {
            get
            {
                var searchInfo = new SearchInformation
                {
                    BreadCrumb = "Alle resultaten > Nederland/Rechtspraak",
                    SearchText = "recht",
                    ComprehensiveSearchTitleText = "recht Search",
                    DatumPublication = "EnactmentDate"
                };
                return searchInfo;
            }
        }

        /// <summary>
        /// Gets the alert view model with comprehensive search with datum publication.
        /// </summary>
        /// <value>
        /// The alert view model with comprehensive search with datum publication.
        /// </value>
        public static AlertViewModel AlertViewModelWithComprehensiveSearchWithDatumPublication
        {
            get
            {
                var alertViewModelWithComprehensiveSearch = new AlertViewModel
                {
                    Id = 43,
                    Name = "Comprehensive Search Alert",
                    IsShowOnHomepage = false,
                    IsEmail = false,
                    Frequency = "N",
                    IsNewsletter = false,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = ComprehensiveSearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.ComprehensiveSearch,
                    Remarks = "Test Remarks for Comprehensive Search",
                    Day = "1",
                    DateFilterStartValue = "01-01-2014",
                    DateFilterEndValue = "01-01-2015"
                };
                alertViewModelWithComprehensiveSearch.CustomFilterIds.Add(709);
                return alertViewModelWithComprehensiveSearch;
            }
        }

        /// <summary>
        /// Gets the custom filter view model for profile data from new search.
        /// </summary>
        /// <value>
        /// The custom filter view model for profile data from new search.
        /// </value>
        public static CustomFilterViewModel CustomFilterViewModelForProfileDataFromNewSearch
        {
            get
            {
                var customFilterViewModel = new CustomFilterViewModel
                {
                    CustomFilterId = 25,
                    Hash = DataValidator.GetHash("25"),
                    IsEdit = false,
                    Name = "Test with New search",
                    Remarks = "Private Solr Inst...",
                    GroupId = 41,
                    SortingPriority = 14,
                    GroupSortingPriority = 2,
                    SiteSelectionItemsViewModels = SelectionItemsViewModelList,
                    ProfileDataFromNewSearch = "{ 'Filters':['Jurisdiction_HF:1|010_Nederland|020_Wet- en regelgeving']}]"
                };
                return customFilterViewModel;
            }
        }

        #region HealthCheck

        /// <summary>
        /// Gets the health status as ok.
        /// </summary>
        /// <value>
        /// The health status as ok.
        /// </value>
        public static HealthStatus HealthStatusAsOk
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ok,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.ApiService
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.WcfService
                        }
                    },
                    MachineName = Environment.MachineName
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status as ill.
        /// </summary>
        /// <value>
        /// The health status as ill.
        /// </value>
        public static HealthStatus HealthStatusAsIll
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ill,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.ApiService
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = HealthCheck.WcfService
                        }
                    },
                    MachineName = Environment.MachineName
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status as dead.
        /// </summary>
        /// <value>
        /// The health status as dead.
        /// </value>
        public static HealthStatus HealthStatusAsDead
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Dead,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = HealthCheck.ApiService
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.WcfService
                        }
                    },
                    MachineName = Environment.MachineName
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status for api service as ok.
        /// </summary>
        /// <value>
        /// The health status for api service as ok.
        /// </value>
        public static HealthStatus HealthStatusForApiServiceAsOk
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ok,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Database
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Solr
                        }
                    },
                    MachineName = Environment.MachineName
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status for API service as dead.
        /// </summary>
        /// <value>
        /// The health status for API service as dead.
        /// </value>
        public static HealthStatus HealthStatusForApiServiceAsDead
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Dead,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = HealthCheck.Database
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Solr
                        }
                    },
                    MachineName = Environment.MachineName
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status for Wcf service as ok.
        /// </summary>
        /// <value>
        /// The health status for Wcf service as ok.
        /// </value>
        public static Services.DocumentOpen.HealthStatus HealthStatusForWcfServiceAsOk
        {
            get
            {
                var response = new Services.DocumentOpen.HealthStatus
                {
                    Status = HealthCheckStatus.Ok,
                    Components = new[]
                    {
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Database
                        },
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.ContentService
                        },
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Memcached
                        },
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Solr
                        }
                    },
                    MachineName = Environment.MachineName
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status for wcf service as dead.
        /// </summary>
        /// <value>
        /// The health status for wcf service as dead.
        /// </value>
        public static Services.DocumentOpen.HealthStatus HealthStatusForWcfServiceAsDead
        {
            get
            {
                var response = new Services.DocumentOpen.HealthStatus
                {
                    Status = HealthCheckStatus.Dead,
                    Components = new[]
                    {
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Database
                        },
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = HealthCheck.ContentService
                        },
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Memcached
                        },
                        new Services.DocumentOpen.HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = HealthCheck.Solr
                        }
                    },
                    MachineName = Environment.MachineName
                };
                return response;
            }
        }

        #endregion

        #region DossierResult

        /// <summary>
        /// Gets the dossier note preview response.
        /// </summary>
        /// <value>
        /// The dossier note preview response.
        /// </value>
        public static DossierNotePreviewResponse DossierNotePreviewResponse
        {
            get
            {
                var response = new DossierNotePreviewResponse
                {
                    AuthorizationStatus = ResponseStatus.Success,
                    DateAdded = Convert.ToDateTime("7/16/2015", CultureInfo.InvariantCulture),
                    DateModified = Convert.ToDateTime("7/16/2015", CultureInfo.InvariantCulture),
                    DossierId = 838,
                    DossierNoteAddedBy = TestUserData.FullName,
                    DossierNoteUserId = TestUserData.UserId,
                    IsPublicNote = true,
                    LastModifiedByUser = TestUserData.FullName,
                    Name = "Toegevoegd aan dossier D66 op 15-3",
                    Status = "PROCESSED",
                    Tags = new List<string>
                    {
                        "Sample Tag"
                    },
                    UniqueId = "6cae8e1b-9481-468c-b321-fca910d1db9c"
                };
                return response;
            }
        }

        #endregion

        #region KnowhowResult

        /// <summary>
        /// Gets the knowhow response.
        /// </summary>
        /// <value>
        /// The knowhow response.
        /// </value>
        public static KnowhowResponse KnowhowResponse
        {
            get
            {
                var response = new KnowhowResponse
                {
                    SyncProgramRegistrationCodeId = 1,
                    Status = ResponseStatus.Success,
                    KnowhowLibrarySystemList = KnowhowLibraryList,
                    SyncProgramRegistrationList = SyncProgramRegistrationCodes,
                    KnowhowCustomerIntegrationList = KnowhowCustomerIntegrationData,
                    KnowhowCustomerDetails = KnowhowCustomerDetails
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the knowhow library list.
        /// </summary>
        /// <value>
        /// The knowhow library list.
        /// </value>
        public static Dictionary<int, string> KnowhowLibraryList
        {
            get
            {
                var libraryTypes = new Dictionary<int, string>
                {
                    {1, "CardBox"},
                    {2, "FileScanner"},
                    {3, "Bibs"}
                };
                return libraryTypes;
            }
        }

        /// <summary>
        /// Gets the synchronize program registration codes.
        /// </summary>
        /// <value>
        /// The synchronize program registration codes.
        /// </value>
        public static List<SyncProgramRegistrationData> SyncProgramRegistrationCodes
        {
            get
            {
                var codes = new List<SyncProgramRegistrationData>
                {
                    new SyncProgramRegistrationData {Id = 1, RegistrationCode = "K8425-13PP7-4K4WZ-5OKPJ-5SH6I-82DD4", RegistrationName = "RegistrationA"},
                    new SyncProgramRegistrationData {Id = 1, RegistrationCode = "K8425-13PP7-4K4WZ-5OKPJ-5SH6I-82DD2", RegistrationName = "RegistrationA"},
                    new SyncProgramRegistrationData {Id = 1, RegistrationCode = "K8425-13PP7-4K4WZ-5OKPJ-5SH6I-82DD3", RegistrationName = "RegistrationA"},
                };
                return codes;
            }
        }

        /// <summary>
        /// Gets the knowhow customer integration data.
        /// </summary>
        /// <value>
        /// The knowhow customer integration data.
        /// </value>
        public static List<KnowhowCustomerIntegrationData> KnowhowCustomerIntegrationData
        {
            get
            {
                var lists = new List<KnowhowCustomerIntegrationData>
                {
                    new KnowhowCustomerIntegrationData {Id = 1, KnowhowCustomerId = 1, AccountName = "Bibis Account", AccountPassword = "xyz", RemotePath = "BibisRemotePathUrl", CustomerBaseUrl = "BibisCustomerBaseUrlPath", AccessCode = "123xyz", Priority = 1, Threshold = 1, IsActive = true},
                    new KnowhowCustomerIntegrationData {Id = 1, KnowhowCustomerId = 1, AccountName = "FileScanner Account", AccountPassword = "mkix", RemotePath = "FileScannerRemotePathUrl", CustomerBaseUrl = "FileScannerCustomerBaseUrlPath", AccessCode = "123xyz", Priority = 1, Threshold = 1, IsActive = true},
                };
                return lists;
            }
        }

        /// <summary>
        /// Gets the knowhow customer details.
        /// </summary>
        /// <value>
        /// The knowhow customer details.
        /// </value>
        public static KnowhowCustomerData KnowhowCustomerDetails
        {
            get
            {
                var customerData = new KnowhowCustomerData
                {
                    ContactPersonEmail = "bh@gwn.com",
                    ContactPersonName = "Bhavnik Gajjar",
                    ContactPersonTelephone = "12345",
                    TechnicalPersonName = "Jaimin Patel",
                    TechnicalPersonEmail = "jp@gwn.com",
                    TechnicalPersonTelephone = "1112564",
                    SyncProgramDownloadPath = "SysnProgramdownloadPathUrl"
                };
                return customerData;
            }
        }

        #endregion

        #region Content

        /// <summary>
        /// Web-site text content site list data.
        /// </summary>
        /// <returns>
        /// Returns site list data
        /// </returns>
        public static List<SubSiteInformation> SubSiteList
        {
            get
            {
                var items = new List<SubSiteInformation>();
                var item = new SubSiteInformation { Id = 1, Name = "Legal Intelligence", Code = "LI" };
                items.Add(item);
                item = new SubSiteInformation { Id = 2, Name = "Tax Intelligence", Code = "TI" };
                items.Add(item);
                item = new SubSiteInformation { Id = 3, Name = "Public Intelligence", Code = "PI" };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Web-site text content list response data.
        /// </summary>
        /// <returns>
        /// Returns Web-site text content list response
        /// </returns>
        public static TextContentListResponse TextContentListResponseData()
        {
            var response = new TextContentListResponse
            {
                TotalResult = 5,
                TextContents = WebsiteTextItemData
            };
            return response;
        }

        /// <summary>
        /// Gets the web-site text content item data.
        /// </summary>
        /// <value>
        /// The web-site text content item data.
        /// </value>
        public static List<TextContent> WebsiteTextItemData
        {
            get
            {
                var items = new List<TextContent>();
                var item = new TextContent { Id = 1, Description = "Test", Content = "Text content1", Name = "Content1", SubSiteId = 3 };
                items.Add(item);
                item = new TextContent { Id = 2, Description = "Test2", Content = "Text content2", Name = "Content2", SubSiteId = 3 };
                items.Add(item);
                item = new TextContent { Id = 3, Description = "Test3", Content = "Text content3", Name = "Content3", SubSiteId = 3 };
                items.Add(item);
                item = new TextContent { Id = 4, Description = "Test4", Content = "Text content4", Name = "Content4", SubSiteId = 3 };
                items.Add(item);
                item = new TextContent { Id = 5, Description = "Test5", Content = "Text content5", Name = "Content5", SubSiteId = 3 };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets the change dossier response.
        /// </summary>
        /// <value>
        /// The change dossier response.
        /// </value>
        public static TextContent TextContentSaveData
        {
            get
            {
                var textContent = new TextContent
                {
                    Name = "test",
                    Content = "test content",
                    Description = "test description",
                    SubSiteId = 1,
                    Id = 1926
                };
                return textContent;
            }
        }

        /// <summary>
        /// Web-site text content list request data.
        /// </summary>
        /// <returns>
        /// Returns Web-site text content list request
        /// </returns>
        public static TextContentListRequest TextContentListRequestData()
        {
            var request = new TextContentListRequest
            {
                StartOffset = 1,
                SubSiteId = 1
            };
            return request;
        }

        /// <summary>
        /// Gets the change dossier response.
        /// </summary>
        /// <value>
        /// The change dossier response.
        /// </value>
        public static TextContent TextContentResponse
        {
            get
            {
                var textContentResponse = new TextContent
                {
                    Name = "test",
                    Content = "test content",
                    Description = "test description",
                    SubSiteId = 1,
                    Id = 1926
                };
                return textContentResponse;
            }
        }

        /// <summary>
        /// Web-site text content model.
        /// </summary>
        /// <returns>Return : web-site text content View Model</returns>
        public static TextContentViewModel TextContentViewModelPostData
        {
            get
            {
                var textContentViewModel = new TextContentViewModel
                {
                    Name = "Test",
                    Description = "Test description",
                    Content = "Test content",
                    SubSiteId = 1
                };

                return textContentViewModel;
            }
        }

        /// <summary>
        /// Web-site text content model.
        /// </summary>
        /// <returns>Return : web-site text content View Model</returns>
        public static TextContentViewModel TextContentViewModelPostBadData
        {
            get
            {
                var textContentViewModel = new TextContentViewModel
                {

                    Content = "Test content",
                    SubSiteId = 1,
                    CultureCode = CultureCode.EnglishUnitedStates
                };

                return textContentViewModel;
            }
        }

        #endregion

        #region Create/Edit user

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        public static UserDetails UserDetails
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    LastLoginDate = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    LastActivityDate = new DateTime(2016, 02, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    EducationPersonAffiliation = UniversityAffiliationType.Employee,
                    UniversityEmployeeType = UniversityEmployeeType.Teacher
                };
            }
        }

        /// <summary>
        /// Gets the user details new status.
        /// </summary>
        /// <value>
        /// The user details new status.
        /// </value>
        public static UserDetails UserDetailsNewStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "N",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    EducationPersonAffiliation = UniversityAffiliationType.Student
                };
            }
        }

        /// <summary>
        /// Gets the user details block status.
        /// </summary>
        /// <value>
        /// The user details block status.
        /// </value>
        public static UserDetails UserDetailsBlockStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "B",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    EducationPersonAffiliation = UniversityAffiliationType.Employee
                };
            }
        }

        /// <summary>
        /// Gets the user details released status.
        /// </summary>
        /// <value>
        /// The user details released status.
        /// </value>
        public static UserDetails UserDetailsReleasedStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "U",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the user details not yet active status.
        /// </summary>
        /// <value>
        /// The user details not yet active status.
        /// </value>
        public static UserDetails UserDetailsNotYetActiveStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "F",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the user details deactivated status.
        /// </summary>
        /// <value>
        /// The user details deactivated status.
        /// </value>
        public static UserDetails UserDetailsDeactivatedStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "D",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the user details not yet activated status.
        /// </summary>
        /// <value>
        /// The user details not yet activated status.
        /// </value>
        public static UserDetails UserDetailsNotYetActivatedStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2018, 03, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2017, 06, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the user details session status.
        /// </summary>
        /// <value>
        /// The user details session status.
        /// </value>
        public static UserDetails UserDetailsSessionStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "A",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the user details unconfirmed status.
        /// </summary>
        /// <value>
        /// The user details unconfirmed status.
        /// </value>
        public static UserDetails UserDetailsUnconfirmedStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "S",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the user details valid status.
        /// </summary>
        /// <value>
        /// The user details valid status.
        /// </value>
        public static UserDetails UserDetailsValidStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the user details empty status.
        /// </summary>
        /// <value>
        /// The user details empty status.
        /// </value>
        public static UserDetails UserDetailsEmptyStatus
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724
                };
            }
        }

        /// <summary>
        /// Gets the add user detail.
        /// </summary>
        /// <value>
        /// The add user detail.
        /// </value>
        public static UserDetails AddUserDetail
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 0
                };
            }
        }

        /// <summary>
        /// Gets the user details view model.
        /// </summary>
        /// <value>
        /// The user details view model.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModel
        {
            get
            {
                return new UserDetailViewModel
                {
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    EndDate = "03-01-2016",
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSaveNew = false,
                    SsoExist = false,
                    StartDate = "06-10-2015",
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    ApiSecretKey = "f311e315-959a-4d60-806b-7ececb6cb601",
                    IsAllowUserLevelPasswordGeneration = true
                };
            }
        }

        /// <summary>
        /// Gets the user details view model use alternative user identification.
        /// </summary>
        /// <value>
        /// The user details view model use alternative user identification.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelUseAlternativeUserIdentification
        {
            get
            {
                return new UserDetailViewModel
                {
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "",
                    EndDate = "03-01-2016",
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSaveNew = false,
                    SsoExist = false,
                    StartDate = "06-10-2015",
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    ApiSecretKey = "f311e315-959a-4d60-806b-7ececb6cb601",
                    IsAllowUserLevelPasswordGeneration = true,
                    IsEnableEmailAddress = true
                };
            }
        }

        /// <summary>
        /// Gets the user details view model.
        /// </summary>
        /// <value>
        /// The user details view model.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelAdd
        {
            get
            {
                return new UserDetailViewModel
                {
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    EndDate = "03-01-2016",
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSaveNew = false,
                    SsoExist = false,
                    StartDate = "06-10-2015",
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserId = 0,
                    ApiSecretKey = "f311e315-959a-4d60-806b-7ececb6cb601",
                    IsAllowUserLevelPasswordGeneration = true
                };
            }
        }

        /// <summary>
        /// Gets the user details view model.
        /// </summary>
        /// <value>
        /// The user details view model.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelCheckUserCountWithLimitAdd
        {
            get
            {
                return new UserDetailViewModel
                {
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    EndDate = "03-01-2016",
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSaveNew = false,
                    SsoExist = false,
                    StartDate = "06-10-2015",
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserId = 0,
                    ApiSecretKey = "f311e315-959a-4d60-806b-7ececb6cb601",
                    IsAllowUserLevelPasswordGeneration = true
                };
            }
        }

        /// <summary>
        /// Gets the user details view model with save and new.
        /// </summary>
        /// <value>
        /// The user details view model with save and new.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelWithSaveAndNew
        {
            get
            {
                return new UserDetailViewModel
                {
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    EndDate = "03-01-2016",
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSaveNew = true,
                    SsoExist = false,
                    StartDate = "06-10-2015",
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserId = 113724,
                    ApiSecretKey = "f311e315-959a-4d60-806b-7ececb6cb601",
                    IsAllowUserLevelPasswordGeneration = true
                };
            }
        }

        /// <summary>
        /// Gets the user details view model invalid start date.
        /// </summary>
        /// <value>
        /// The user details view model invalid start date.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelInvalidStartDate
        {
            get
            {
                return new UserDetailViewModel
                {
                    StartDate = "06-10-2015123"
                };
            }
        }

        /// <summary>
        /// Gets the user details view model invalid start date.
        /// </summary>
        /// <value>
        /// The user details view model invalid start date.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelInvalidGreaterStartDate
        {
            get
            {
                return new UserDetailViewModel
                {
                    StartDate = DateTime.Now.AddYears(12).Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture)
                };
            }
        }

        /// <summary>
        /// Gets the user details view model invalid end date.
        /// </summary>
        /// <value>
        /// The user details view model invalid end date.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelInvalidEndDate
        {
            get
            {
                return new UserDetailViewModel
                {
                    EndDate = "03-01-2016123"
                };
            }
        }

        /// <summary>
        /// Gets the user details view model validate start date end date.
        /// </summary>
        /// <value>
        /// The user details view model validate start date end date.
        /// </value>
        public static UserDetailViewModel UserDetailsViewModelValidateStartDateEndDate
        {
            get
            {
                return new UserDetailViewModel
                {
                    StartDate = "03-01-2016",
                    EndDate = "06-10-2015"
                };
            }
        }

        /// <summary>
        /// Gets the automatic complete data.
        /// </summary>
        /// <value>
        /// The automatic complete data.
        /// </value>
        public static List<string> AutoCompleteData
        {
            get
            {
                return new List<string>
                {
                    "IT",
                    "HR"
                };
            }
        }

        /// <summary>
        /// Gets the automatic function area data.
        /// </summary>
        /// <value>
        /// The automatic function area data.
        /// </value>
        public static List<string> AutoFunctionAreaData
        {
            get
            {
                return new List<string>
                {
                    "Test",
                    "Sales"
                };
            }
        }

        /// <summary>
        /// Gets the create user details.
        /// </summary>
        /// <value>
        /// The create user details.
        /// </value>
        public static UserDetails CreateUserDetails
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "",
                    Email = "",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = null,
                    SamlSubject = null,
                    SessionStatus = "",
                    SsoExist = false,
                    StartDate = new DateTime(2016, 01, 01, 00, 00, 00, DateTimeKind.Unspecified),
                    Status = "",
                    SubscriptionType = null,
                    Telephone = "",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 0
                };
            }
        }

        /// <summary>
        /// Gets the create user null.
        /// </summary>
        /// <value>
        /// The create user null.
        /// </value>
        public static UserDetails CreateUserNull
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the unblock user request.
        /// </summary>
        /// <value>
        /// The unblock user request.
        /// </value>
        public static UnblockUserRequest UnblockUserRequest
        {
            get
            {
                var unblockUserRequest = new UnblockUserRequest
                {
                    LoggedInUserId = 113720
                };
                unblockUserRequest.UserIds.AddRange(new List<int>(new[] { 113724 }));
                return unblockUserRequest;
            }
        }

        /// <summary>
        /// Gets the user response.
        /// </summary>
        /// <value>
        /// The user response.
        /// </value>
        public static UserEditResponse UserResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = UserDetails.UserId,
                    ResponseStatus = ResponseStatus.Success
                };
            }
        }

        /// <summary>
        /// Gets the no access user response.
        /// </summary>
        /// <value>
        /// The no access user response.
        /// </value>
        public static UserEditResponse NoAccessUserResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = UserDetails.UserId,
                    ResponseStatus = ResponseStatus.NoAccess
                };
            }
        }

        /// <summary>
        /// Gets the no access add user response.
        /// </summary>
        /// <value>
        /// The no access add user response.
        /// </value>
        public static UserEditResponse NoAccessAddUserResponse
        {
            get
            {
                return new UserEditResponse
                {
                    ResponseStatus = ResponseStatus.NoAccess
                };
            }
        }

        /// <summary>
        /// Gets the add user response.
        /// </summary>
        /// <value>
        /// The add user response.
        /// </value>
        public static UserEditResponse AddUserResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.Success
                };
            }
        }

        /// <summary>
        /// Gets the add user invalid start end date response.
        /// </summary>
        /// <value>
        /// The add user invalid start end date response.
        /// </value>
        public static UserEditResponse AddUserInvalidStartEndDateResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.InvalidDate
                };
            }
        }

        /// <summary>
        /// Gets the add user duplicate response.
        /// </summary>
        /// <value>
        /// The add user duplicate response.
        /// </value>
        public static UserEditResponse AddUserDuplicateResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.Duplicate
                };
            }
        }

        /// <summary>
        /// Gets the add user maximum limit reached response.
        /// </summary>
        /// <value>
        /// The add user maximum limit reached response.
        /// </value>
        public static UserEditResponse AddUserMaxLimitReachedResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.MaxLimitReached
                };
            }
        }

        /// <summary>
        /// Gets the add user start date response.
        /// </summary>
        /// <value>
        /// The add user start date response.
        /// </value>
        public static UserEditResponse AddUserStartDateResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.InvalidStartDate
                };
            }
        }

        /// <summary>
        /// Gets the add user end date response.
        /// </summary>
        /// <value>
        /// The add user end date response.
        /// </value>
        public static UserEditResponse AddUserEndDateResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.InvalidEndDate
                };
            }
        }

        /// <summary>
        /// Gets the add user invalid email response.
        /// </summary>
        /// <value>
        /// The add user invalid email response.
        /// </value>
        public static UserEditResponse AddUserInvalidEmailResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.InvalidEmail
                };
            }
        }

        /// <summary>
        /// Gets the add user fail response.
        /// </summary>
        /// <value>
        /// The add user fail response.
        /// </value>
        public static UserEditResponse AddUserFailResponse
        {
            get
            {
                return new UserEditResponse
                {
                    UserId = AddUserDetail.UserId,
                    ResponseStatus = ResponseStatus.Failure
                };
            }
        }

        /// <summary>
        /// Gets the API key request.
        /// </summary>
        /// <value>
        /// The API key request.
        /// </value>
        public static ApiKeyRequest ApiKeyRequest
        {
            get
            {
                return new ApiKeyRequest
                {
                    UserId = 113724,
                    LoggedInUserId = 113720
                };
            }
        }

        /// <summary>
        /// Gets the unblock user response.
        /// </summary>
        /// <value>
        /// The unblock user response.
        /// </value>
        public static UnblockUserResponse UnblockUserResponse
        {
            get
            {
                return new UnblockUserResponse
                {
                    Status = ResponseStatus.Success,
                    Password = "test"
                };
            }
        }

        /// <summary>
        /// Gets the unblock user no access response.
        /// </summary>
        /// <value>
        /// The unblock user no access response.
        /// </value>
        public static UnblockUserResponse UnblockUserNoAccessResponse
        {
            get
            {
                return new UnblockUserResponse
                {
                    Status = ResponseStatus.NoAccess,
                    Password = "test"
                };
            }
        }

        /// <summary>
        /// Gets the unblock user fail response.
        /// </summary>
        /// <value>
        /// The unblock user fail response.
        /// </value>
        public static UnblockUserResponse UnblockUserFailResponse
        {
            get
            {
                return new UnblockUserResponse
                {
                    Status = ResponseStatus.Failure,
                    Password = ""
                };
            }
        }

        /// <summary>
        /// Gets the API key response.
        /// </summary>
        /// <value>
        /// The API key response.
        /// </value>
        public static ApiKeyResponse ApiKeyResponse
        {
            get
            {
                return new ApiKeyResponse
                {
                    Status = ResponseStatus.Success,
                    ApiKey = "ba17972d-a498-40fa-b8c3-b466b778a119"
                };
            }
        }

        /// <summary>
        /// Gets the API key final response.
        /// </summary>
        /// <value>
        /// The API key final response.
        /// </value>
        public static ApiKeyResponse ApiKeyFinalResponse
        {
            get
            {
                return new ApiKeyResponse
                {
                    Status = ResponseStatus.Failure,
                    ApiKey = string.Empty
                };
            }
        }

        /// <summary>
        /// Gets the API key no access response.
        /// </summary>
        /// <value>
        /// The API key no access response.
        /// </value>
        public static ApiKeyResponse ApiKeyNoAccessResponse
        {
            get
            {
                return new ApiKeyResponse
                {
                    Status = ResponseStatus.NoAccess,
                    ApiKey = "ba17972d-a498-40fa-b8c3-b466b778a119"
                };
            }
        }

        #endregion

        #region News

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public static List<string> UserRoles
        {
            get
            {
                var userRoles = new List<string>
                {
                    UserRole.LegalIntelligenceAdministrator
                };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the selection items view model list.
        /// </summary>
        /// <value>
        /// The selection items view model list.
        /// </value>
        public static List<SubSiteInformation> SubSiteInformationList
        {
            get
            {
                var subSiteInformation = new List<SubSiteInformation>
                {
                    SelectionItemsViewModelForLI,
                    SelectionItemsViewModelForTi
                };
                return subSiteInformation;
            }
        }

        /// <summary>
        /// Gets the selection items view model for legal intelligence.
        /// </summary>
        /// <value>
        /// The selection items view model for legal intelligence.
        /// </value>
        public static SubSiteInformation SelectionItemsViewModelForLI
        {
            get
            {
                var subSiteInformationForLi = new SubSiteInformation
                {
                    Id = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                };
                return subSiteInformationForLi;
            }
        }

        /// <summary>
        /// Gets the selection items view model for tax intelligence.
        /// </summary>
        /// <value>
        /// The selection items view model for tax intelligence.
        /// </value>
        public static SubSiteInformation SelectionItemsViewModelForTi
        {
            get
            {
                var subSiteInformationForTi = new SubSiteInformation
                {
                    Id = 1,
                    Name = "Tax Intelligence",
                    Code = "TI"
                };
                return subSiteInformationForTi;
            }
        }

        /// <summary>
        /// Gets the company admin user roles.
        /// </summary>
        /// <value>
        /// The company admin user roles.
        /// </value>
        public static List<string> CompanyAdminUserRoles
        {
            get
            {
                var userRoles = new List<string>
                {
                    UserRole.CompanyAdministrator
                };
                return userRoles;
            }

        }

        #endregion

        #region Language

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <value>
        /// The language list.
        /// </value>
        public static ICollection<LanguageDetail> LanguageList => new List<LanguageDetail>
        {
            new LanguageDetail {Name = "Dutch", CultureCode = CultureCode.DutchNetherlands},
            new LanguageDetail {Name = "English", CultureCode = CultureCode.EnglishUnitedStates}
        };

        /// <summary>
        /// Gets the website tour list response.
        /// </summary>
        /// <value>
        /// The website tour list response.
        /// </value>
        public static ICollection<LanguageDetail> LanguageResponseData
        {
            get
            {
                var languageListResponse = new List<LanguageDetail>();
                languageListResponse.AddRange(LanguagesList);
                return languageListResponse;
            }
        }

        /// <summary>
        /// Gets the languages list.
        /// </summary>
        /// <value>
        /// The languages list.
        /// </value>
        public static ICollection<LanguageDetail> LanguagesList => new List<LanguageDetail>
        {
            new LanguageDetail
            {
                Name = "English",
                CultureCode = CultureCode.EnglishUnitedStates
            }
        };

        #endregion

        #region Library Book

        /// <summary>
        /// Gets the text from file.
        /// </summary>
        /// <param name="assemblyPath">The assembly path.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string GetTextFromFile(string assemblyPath)
        {
            Stream stream = null;
            var fileData = string.Empty;
            try
            {
                stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(assemblyPath);
                if (stream != null)
                {
                    using (var sr = new StreamReader(stream, Encoding.UTF8))
                    {
                        stream = null;
                        fileData = sr.ReadToEnd();
                    }
                }
            }
            finally
            {
                stream?.Close();
            }

            return fileData;
        }

        #endregion

        #endregion
    }
}