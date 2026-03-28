using AutoMapper;
using Ganss.Xss;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.Controllers.Content;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using LumenWorks.Framework.IO.Csv;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.User
{
    /// <summary>
    /// Users controller class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
    public class UsersController : BaseController
    {

        #region Member variables

        private readonly List<string> _highlighStatusValue = new List<string> { TextResources.Expired, TextResources.AdminUserDetailStatusNotYetActivated, TextResources.Blocked };

        /// <summary>
        /// The user management service proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementServiceProxy;

        /// <summary>
        /// The company management service proxy
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementServiceProxy;

        /// <summary>
        /// The user department automatic complete service proxy
        /// </summary>
        private IUserDepartmentAutoCompleteServiceProxy _userDepartmentAutoCompleteServiceProxy;

        /// <summary>
        /// The user function area automatic complete service proxy
        /// </summary>
        private IUserFunctionAreaAutoCompleteServiceProxy _userFunctionAreaAutoCompleteServiceProxy;

        /// <summary>
        /// The password generator service proxy
        /// </summary>
        private IPasswordGeneratorServiceProxy _passwordGeneratorServiceProxy;

        /// <summary>
        /// The user status handler service proxy
        /// </summary>
        private IUserStatusHandlerServiceProxy _userStatusHandlerServiceProxy;

        /// <summary>
        /// The api secret key registration handler service proxy
        /// </summary>
        private IApiSecretKeyRegistrationHandlerServiceProxy _apiSecretKeyRegistrationHandlerServiceProxy;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        /// <summary>
        /// The email address
        /// </summary>
        private const string EmailAddress = "E-mail address";

        /// <summary>
        /// The name
        /// </summary>
        private const string Name = "Name";

        /// <summary>
        /// The telephone
        /// </summary>
        private const string Telephone = "Phone";

        /// <summary>
        /// The department
        /// </summary>
        private const string Department = "Department";

        /// <summary>
        /// The function
        /// </summary>
        private const string Function = "Function";

        /// <summary>
        /// The start date
        /// </summary>
        private const string StartDate = "Start";

        /// <summary>
        /// The free
        /// </summary>
        private const string Free = "Free";

        /// <summary>
        /// The end date
        /// </summary>
        private const string EndDate = "End";

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user management service proxy.
        /// </summary>
        /// <value>
        /// The user management service proxy.
        /// </value>
        public IUserManagementServiceProxy UserManagementServiceProxy
        {
            get
            {
                return _userManagementServiceProxy ?? (_userManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get
            {
                return _companyManagementServiceProxy ?? (_companyManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user department automatic complete service proxy.
        /// </summary>
        /// <value>
        /// The user department automatic complete service proxy.
        /// </value>
        public IUserDepartmentAutoCompleteServiceProxy UserDepartmentAutoCompleteServiceProxy
        {
            get
            {
                return _userDepartmentAutoCompleteServiceProxy ?? (_userDepartmentAutoCompleteServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDepartmentAutoCompleteServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userDepartmentAutoCompleteServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user function area automatic complete service proxy.
        /// </summary>
        /// <value>
        /// The user function area automatic complete service proxy.
        /// </value>
        public IUserFunctionAreaAutoCompleteServiceProxy UserFunctionAreaAutoCompleteServiceProxy
        {
            get
            {
                return _userFunctionAreaAutoCompleteServiceProxy ?? (_userFunctionAreaAutoCompleteServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserFunctionAreaAutoCompleteServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userFunctionAreaAutoCompleteServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the password generator service proxy.
        /// </summary>
        /// <value>
        /// The password generator service proxy.
        /// </value>
        public IPasswordGeneratorServiceProxy PasswordGeneratorServiceProxy
        {
            get
            {
                return _passwordGeneratorServiceProxy ?? (_passwordGeneratorServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPasswordGeneratorServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _passwordGeneratorServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user status handler service proxy.
        /// </summary>
        /// <value>
        /// The user status handler service proxy.
        /// </value>
        public IUserStatusHandlerServiceProxy UserStatusHandlerServiceProxy
        {
            get
            {
                return _userStatusHandlerServiceProxy ?? (_userStatusHandlerServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserStatusHandlerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userStatusHandlerServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the API secret key registration handler service proxy.
        /// </summary>
        /// <value>
        /// The API secret key registration handler service proxy.
        /// </value>
        public IApiSecretKeyRegistrationHandlerServiceProxy ApiSecretKeyRegistrationHandlerServiceProxy
        {
            get
            {
                return _apiSecretKeyRegistrationHandlerServiceProxy ?? (_apiSecretKeyRegistrationHandlerServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApiSecretKeyRegistrationHandlerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _apiSecretKeyRegistrationHandlerServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company admin; otherwise, <c>false</c>.
        /// </value>
        private static bool IsCompanyAdmin
        {
            get { return SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether user is authenticated as li staff or not.
        /// </summary>
        /// <value>
        /// Returns true if user is authorized otherwise false.
        /// </value>
        private static bool IsLIStaff
        {
            get { return SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator); }
        }

        #endregion

        #region Actions

        /// <summary>
        /// User list page for specified company id.
        /// </summary>
        /// <returns>
        /// Default action of user list
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index(int? companyId)
        {
            var effectiveCompanyId = GetCompanyId(companyId);
            var userListUserCountModel = UserManagementServiceProxy.GetUserCounts(effectiveCompanyId, SessionManager.UserId ?? 0);
            var userListUserCountViewModel = Mapper.Map<CompanyDataWithUserCounts, CompanyDataWithUserCountsViewModel>(userListUserCountModel);
            userListUserCountViewModel.CompanyId = effectiveCompanyId;
            userListUserCountViewModel.FilterOptions.AddRange(FilterOptions(userListUserCountViewModel.CompanyType));
            userListUserCountViewModel.AllowMoveOperation = IsLIStaff;
            userListUserCountViewModel.IsCompanyAdmin = IsCompanyAdmin;
            return View(userListUserCountViewModel);
        }

        /// <summary>
        /// Gets the users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetUsers(int? companyId, UserListRequest request)
        {
            request.CompanyId = GetCompanyId(companyId);
            var response = UserManagementServiceProxy.GetUsers(request);
            var userListViewModel = new UserListViewModel();
            if (response.Users != null && response.Users.Count > 0)
            {
                userListViewModel.Users.AddRange(Mapper.Map<ICollection<UserData>, ICollection<UserDetailsViewModel>>(response.Users));
                foreach (var userData in userListViewModel.Users)
                {
                    userData.CanBeActivated = userData.Status == UserStatusCode.Deactivated;
                    userData.CanBeUnBlocked = userData.Status == UserStatusCode.Blocked;
                    userData.IsExpired = userData.EndDate.HasValue && (userData.EndDate.Value.AddDays(1) < DateTime.Now);
                    userData.IsNotYetActive = userData.StartDate > DateTime.Now;
                }
                userListViewModel.AllowMoveUsersAction = !userListViewModel.Users.ElementAt(0).UseAlternativeUserIdentification;
            }
            userListViewModel.TotalResult = response.TotalResult;
            userListViewModel.UserActiveStatusToleranceTime = response.UserActiveStatusToleranceTime;
            return Json(LightBoxResult.GetResult(true, false, false, userListViewModel), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the user details as per requested parameters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="exportUserRequest">The export user request.</param>
        /// <returns>
        /// Returns report list in format of excel
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [ValidateAntiForgeryToken]
        public FileResult Export(int? companyId, ExportUserRequestViewModel exportUserRequest)
        {
            exportUserRequest.CompanyId = GetCompanyId(companyId);
            var exportUserRequestData = Mapper.Map<ExportUserRequestViewModel, UserListRequest>(exportUserRequest);
            var response = UserManagementServiceProxy.Export(exportUserRequestData);
            return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), string.Format(CultureInfo.InvariantCulture, "{0}{1}", InternalContentController.GetTextWithoutSpecialCharacter(TextResources.UserExportReportName), ".xlsx"));
        }

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="userDetailsViewModels">The user information view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public ActionResult ActivateUsers(ICollection<UserDetailsViewModel> userDetailsViewModels)
        {
            var userActionViewModel = new UserActionViewModel();
            if (userDetailsViewModels != null && userDetailsViewModels.Count > 0)
            {
                var userDetailsList = userDetailsViewModels.OrderBy(x => x.Name);
                var userNames = string.Empty;
                userNames = userDetailsList.Aggregate(userNames, (current, userDetails) => current + userDetails.Name + ", ").Trim(',');
                userActionViewModel.UserIds.AddRange(userDetailsViewModels.Select(x => x.UserId).ToList());
                userActionViewModel.DisplayText = userNames;
            }
            return PartialView(PartialViewPath.AdministratorActivateUsers, userActionViewModel);
        }

        /// <summary>
        /// Activates the selected users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>Returns true if user status has been updated successfully, otherwise returns false</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public ActionResult ActivateSelectedUsers(ICollection<int> userIds)
        {
            var activateUserRequest = new ActivateUserRequest
            {
                LoggedInUserId = SessionManager.UserId ?? 0
            };
            activateUserRequest.UserIds.AddRange(userIds);
            var response = UserManagementServiceProxy.ActivateUsers(activateUserRequest);
            JsonResult result = Json(string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(false, false, false, TextResources.AdminDetailUnauthorizedAccess) : LightBoxResult.GetResult(response == ResponseStatus.Success, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            return result;
        }

        /// <summary>
        /// Gets the group emails.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public ActionResult GetGroupEmails(ICollection<int> userIds)
        {
            var groupEmailRequest = new GroupEmailRequest
            {
                LoggedInUserId = SessionManager.UserId ?? 0
            };
            groupEmailRequest.UserIds.AddRange(userIds);
            var response = UserManagementServiceProxy.GetEmailsByUserIds(groupEmailRequest);
            var userDetails = string.Empty;

            if (!string.IsNullOrWhiteSpace(response.Status) && string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                return Json(LightBoxResult.GetResult(false, false, false, TextResources.AdminDetailUnauthorizedAccess), ContentType.ApplicationJson, Encoding.UTF8);
            }
            if (response.Users != null && response.Users.Count > 0)
            {
                var userDetailsList = response.Users.OrderBy(x => x.FullName);
                userDetails = userDetailsList.Aggregate(userDetails, (current, appUser) => string.Format(CultureInfo.InvariantCulture, "{0}{1}", current, string.Concat(appUser.FullName, ' ', "<", appUser.Email, ">; "))).Trim(';');
            }
            return PartialView(PartialViewPath.AdministratorGroupEmailUsers, userDetails);
        }

        /// <summary>
        /// Unblocks the users.
        /// </summary>
        /// <param name="userDetailsViewModels">The user details view models.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public ActionResult UnblockUsers(ICollection<UserDetailsViewModel> userDetailsViewModels)
        {
            var userActionViewModel = new UserActionViewModel();
            if (userDetailsViewModels != null && userDetailsViewModels.Count > 0)
            {
                var userDetailsList = userDetailsViewModels.OrderBy(x => x.Name);
                var userNames = string.Empty;
                userNames = userDetailsList.Aggregate(userNames, (current, userDetails) => current + userDetails.Name + ", ").Trim(',');
                userActionViewModel.UserIds.AddRange(userDetailsViewModels.Select(x => x.UserId).ToList());
                userActionViewModel.DisplayText = userNames;
                userActionViewModel.IsLoadFromUserEdit = false;
            }
            return PartialView(PartialViewPath.AdministratorUnblockUsers, userActionViewModel);
        }

        /// <summary>
        /// Creates the password.
        /// </summary>
        /// <param name="userDetailsViewModels">The user details view models.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public ActionResult CreatePassword(ICollection<UserDetailsViewModel> userDetailsViewModels)
        {
            var userActionViewModel = new UserActionViewModel();
            if (userDetailsViewModels != null && userDetailsViewModels.Count > 0)
            {
                var userDetailsList = userDetailsViewModels.OrderBy(x => x.Name);
                var userNames = string.Empty;
                userNames = userDetailsList.Aggregate(userNames, (current, userDetails) => current + userDetails.Name + ", ").Trim().TrimEnd(',');
                userActionViewModel.UserIds.AddRange(userDetailsViewModels.Select(x => x.UserId).ToList());
                userActionViewModel.DisplayText = userNames;
                userActionViewModel.IsLoadFromUserEdit = false;
            }
            return PartialView(PartialViewPath.AdministratorCreatePassword, userActionViewModel);
        }

        /// <summary>
        /// Generates the password.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="isLoadFromUserEdit">if set to <c>true</c> is load from user edit.</param>
        /// <returns>Returns Json result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public JsonResult GeneratePassword(ICollection<int> userIds, bool isLoadFromUserEdit)
        {
            var passwordRequest = new PasswordRequest
            {
                LoggedInUserId = SessionManager.UserId ?? 0,
                CallFromUserEdit = isLoadFromUserEdit
            };
            passwordRequest.UserIds.AddRange(userIds);
            var response = PasswordGeneratorServiceProxy.Generate(passwordRequest);
            JsonResult result;
            if (!string.IsNullOrWhiteSpace(response.Status) && !string.Equals(response.Status, ResponseStatus.Failure, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    result = Json(LightBoxResult.GetResult(false, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else
                {
                    result = Json(LightBoxResult.GetResult(true, false, false, TextResources.CreatePasswordSuccessMessage), ContentType.ApplicationJson, Encoding.UTF8);
                    if (isLoadFromUserEdit)
                    {
                        result = Json(UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }) ? LightBoxResult.GetResult(true, false, false, TextResources.AdminUserDetailPasswordGenerationSuccessMessage.Replace("*pwd*", response.Password)) : LightBoxResult.GetResult(true, false, false, TextResources.AdminUserDetailPasswordGenerationSuccessMessage.Replace("*pwd*", string.Empty)), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Moves the users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userDetailsViewModels">The user details view models.</param>
        /// <param name="callFrom">The call from.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult MoveUsers(int? companyId, ICollection<UserDetailsViewModel> userDetailsViewModels, string callFrom)
        {
            var companyList = CompanyManagementService.GetCompanyListExcludingSelectedCompany(GetCompanyId(companyId)) as List<CompanyData>;
            var moveUserViewModel = new MoveUserViewModel
            {
                CallFrom = callFrom,
                CompanyId = companyId
            };
            moveUserViewModel.UserDetailsViewModelList.AddRange(userDetailsViewModels != null && userDetailsViewModels.Any() ? userDetailsViewModels.OrderBy(x => x.Name).ToList() : userDetailsViewModels);
            moveUserViewModel.CompanyDataList.AddRange(companyList);
            return PartialView(PartialViewPath.AdministratorMoveUsers, moveUserViewModel);
        }

        /// <summary>
        /// Moves the selected users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="newCompanyId">The new company identifier.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public JsonResult MoveSelectedUsers(int companyId, ICollection<int> userIds, int newCompanyId)
        {
            var moveUserRequest = new MoveUserRequest
            {
                CurrentLoggedInUserId = SessionManager.UserId ?? 0,
                CompanyId = newCompanyId,
                PreviousCompanyId = GetCompanyId(companyId)
            };
            moveUserRequest.UserIds.AddRange(userIds);
            var response = UserManagementServiceProxy.MoveUsers(moveUserRequest);
            JsonResult result;
            result = Json(LightBoxResult.GetResult(false, false, false, string.Empty), ContentType.ApplicationJson, Encoding.UTF8);
            if (!string.IsNullOrWhiteSpace(response))
            {
                result = Json(string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(false, false, false, TextResources.AdminDetailUnauthorizedAccess) : LightBoxResult.GetResult(response == ResponseStatus.Success, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Removes the users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userDetailsViewModels">The user details view models.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public ActionResult RemoveUsers(int? companyId, ICollection<UserDetailsViewModel> userDetailsViewModels)
        {
            var userIds = userDetailsViewModels.Select(userDetailsViewModel => userDetailsViewModel.UserId).ToList();
            var removeUserViewModel = new RemoveUserViewModel { CompanyId = GetCompanyId(companyId), UserIds = userIds };
            var removeUserRequest = Mapper.Map<RemoveUserViewModel, RemoveUserRequest>(removeUserViewModel);
            var response = UserManagementServiceProxy.GetAdminAndDossierDetails(removeUserRequest);
            removeUserViewModel = Mapper.Map<RemoveUserResponse, RemoveUserViewModel>(response);
            removeUserViewModel.UserDetailsViewModel = userDetailsViewModels.OrderBy(x => x.Email).ToList();
            removeUserViewModel.UserIds = userDetailsViewModels.Select(x => x.UserId).ToList();
            return PartialView(PartialViewPath.AdministratorRemoveUsers, removeUserViewModel);
        }

        /// <summary>
        /// Removes the selected users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="removeUserViewModel">The remove user view model.</param>
        /// <param name="newOwnerUserId">The new owner user identifier.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public JsonResult RemoveSelectedUsers(int? companyId, RemoveUserViewModel removeUserViewModel, int newOwnerUserId)
        {
            removeUserViewModel.CompanyId = GetCompanyId(companyId);
            var removeUserRequest = Mapper.Map<RemoveUserViewModel, RemoveUserRequest>(removeUserViewModel);
            removeUserRequest.NewOwnerUserId = newOwnerUserId;
            if (removeUserViewModel.DossierIds != null)
            {
                removeUserRequest.DossierIds = new Dictionary<int, ICollection<long>>();
                foreach (var dossier in removeUserViewModel.DossierIds)
                {
                    removeUserRequest.DossierIds.Add(Convert.ToInt32(dossier.Key, CultureInfo.InvariantCulture), dossier.Value.ToList<long>(",") as List<long>);
                }
            }
            if (removeUserViewModel.AlertIds != null)
            {
                removeUserRequest.AlertIds = new Dictionary<int, ICollection<int>>();
                foreach (var alert in removeUserViewModel.AlertIds)
                {
                    removeUserRequest.AlertIds.Add(Convert.ToInt32(alert.Key, CultureInfo.InvariantCulture), alert.Value.ToList<int>(",") as List<int>);
                }
            }
            if (removeUserViewModel.ShareProfileIds != null)
            {
                removeUserRequest.ShareProfileIds = new Dictionary<int, ICollection<int>>();
                foreach (var shareProfile in removeUserViewModel.ShareProfileIds)
                {
                    removeUserRequest.ShareProfileIds.Add(Convert.ToInt32(shareProfile.Key, CultureInfo.InvariantCulture), shareProfile.Value.ToList<int>(",") as List<int>);
                }
            }
            removeUserRequest.CurrentLoggedInUserId = SessionManager.UserId ?? 0;
            var response = UserManagementServiceProxy.RemoveUsers(removeUserRequest);
            JsonResult result;
            result = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            if (!string.IsNullOrWhiteSpace(response))
            {
                result = Json(string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(false, false, false, ResponseStatus.NoAccess) : LightBoxResult.GetResult(response == ResponseStatus.Success, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }


        /// <summary>
        /// Loads the delete userguid lightbox.
        /// </summary>
        /// <param name="deleteUserGuidViewModel">The delete user unique identifier view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult LoadDeleteUserGuid(DeleteUserGuidViewModel deleteUserGuidViewModel)
        {
            return PartialView(PartialViewPath.AdministratorDeleteUserGuid, deleteUserGuidViewModel);
        }

        /// <summary>
        /// Delete selected users guid.
        /// </summary>
        /// <param name="deleteUserGuidViewModel">The delete user unique identifier view model.</param>
        /// <returns>
        /// Returns success if delete operation performed successfully; otherwise bad request
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult DeleteSelectedUserGuid(DeleteUserGuidViewModel deleteUserGuidViewModel)
        {
            ActionResult userActionResult;
            var status = UserManagementServiceProxy.DeleteUserGuid(deleteUserGuidViewModel.SelectedUsers.Keys.ToList());
            userActionResult = string.Equals(status, ResponseStatus.Success)
                ? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            return userActionResult;
        }

        /// <summary>
        /// Edits the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="message">The message.</param>
        /// <param name="isFromAllCompanyUserList">The is from all company user list.</param>
        /// <param name="filterName">Name of the filter.</param>
        /// <returns>Return view for edit user</returns>
        [HttpGet]
        public ActionResult Edit(int? companyId, int id, string message, bool? isFromAllCompanyUserList, string filterName)
        {
            ActionResult result;
            if (id > 0)
            {
                if (!IsAccessibleUser(id))
                {
                    result = new HttpStatusCodeResult(HttpStatusCode.Unauthorized, TextResources.InvalidData);
                }
                else
                {

                    var responseResult = UserManagementServiceProxy.UserDetails(id);
                    if (responseResult != null)
                    {
                        var userDetailViewModel = Mapper.Map<UserDetails, UserDetailViewModel>(responseResult);
                        if (responseResult.StartDate != null) { userDetailViewModel.StartDate = responseResult.StartDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture); }
                        if (responseResult.EndDate != null) { userDetailViewModel.EndDate = responseResult.EndDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture); }
                        if (responseResult.LastActivityDate != null) { userDetailViewModel.LastActivityDate = CultureManager.GetShortDate(responseResult.LastActivityDate.Value); }
                        userDetailViewModel.DisplayStatus = GetStatus(userDetailViewModel);
                        userDetailViewModel.SessionStatus = GetSessionStatus(userDetailViewModel.SessionStatus);
                        userDetailViewModel.CompanyId = companyId ?? SessionManager.CompanyId ?? 0;
                        userDetailViewModel.HighlightedStatusValue = _highlighStatusValue;
                        userDetailViewModel.IsAllowUserLevelPasswordGeneration = userDetailViewModel.IsAllowUserLevelPasswordGeneration ?? false;
                        userDetailViewModel.AllowToLoginViaAutoLoginToken = responseResult.AllowToLoginViaAutoLoginToken;
                        if (!string.IsNullOrWhiteSpace(message) && string.Equals(message, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
                        {
                            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.UserDetailSaveSuccess };
                            userDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        }

                        if (!string.IsNullOrWhiteSpace(responseResult.EducationPersonAffiliation))
                        {
                            userDetailViewModel.EducationAffiliation = SetEducationAffiliation(responseResult.EducationPersonAffiliation, responseResult.UniversityEmployeeType);
                        }

                        if (isFromAllCompanyUserList.HasValue)
                        {
                            userDetailViewModel.IsFromAllCompanyUserList = isFromAllCompanyUserList.Value;
                            userDetailViewModel.FilterName = filterName;
                        }
                        userDetailViewModel.ShowUserId = IsLIStaff;
                        result = View("CreateEditUser", userDetailViewModel);
                    }
                    else
                    {
                        result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }
            }
            else
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return result;
        }

        /// <summary>
        /// Edits the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <returns>Returns Action result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? companyId, int? id, UserDetailViewModel userDetailViewModel)
        {
            userDetailViewModel.HighlightedStatusValue = _highlighStatusValue;
            userDetailViewModel.UserId = id ?? 0;
            userDetailViewModel.IsAllowUserLevelPasswordGeneration = userDetailViewModel.IsAllowUserLevelPasswordGeneration ?? false;
            if (ModelState.IsValid)
            {
                if (!userDetailViewModel.UseAlternativeUserIdentification && userDetailViewModel.IsEnableEmailAddress && string.IsNullOrWhiteSpace(userDetailViewModel.Email))
                {
                    ModelState.AddModelError("Email", TextResources.UserDetailEmailRequiredMessage);
                    return View("CreateEditUser", userDetailViewModel);
                }

                //Date validation
                if (!string.IsNullOrWhiteSpace(userDetailViewModel.StartDate) && !ValidateDate(userDetailViewModel.StartDate))
                {
                    ModelState.AddModelError("StartDate", TextResources.UserDetailInvalidStartDateMessage);
                    return View("CreateEditUser", userDetailViewModel);
                }
                if (!string.IsNullOrWhiteSpace(userDetailViewModel.EndDate) && !ValidateDate(userDetailViewModel.EndDate))
                {
                    ModelState.AddModelError("EndDate", TextResources.UserDetailInvalidEndDateMessage);
                    return View("CreateEditUser", userDetailViewModel);
                }
                userDetailViewModel.CompanyId = GetCompanyId(companyId);
                var userDetails = Mapper.Map<UserDetailViewModel, UserDetails>(userDetailViewModel);
                if (userDetailViewModel.StartDate != null) userDetails.StartDate = DateTime.ParseExact(userDetailViewModel.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                if (userDetailViewModel.EndDate != null) userDetails.EndDate = DateTime.ParseExact(userDetailViewModel.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                userDetails.LoggedInUserId = SessionManager.UserId;
                userDetails.IsImportUser = false;
                userDetailViewModel.DisplayStatus = GetStatus(userDetailViewModel);
                userDetailViewModel.SessionStatus = GetSessionStatus(userDetailViewModel.SessionStatus);
                var response = (id > 0) ? UserManagementServiceProxy.Update(userDetails) : UserManagementServiceProxy.Add(userDetails);
                var messageType = GetMessage(response.ResponseStatus, out string message);
                var actionResult = RedirectToRoute(userDetailViewModel, messageType, message, response);
                if (actionResult != null) return actionResult;
            }
            return View("CreateEditUser", userDetailViewModel);
        }

        /// <summary>
        /// Automatics the complete department list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpGet]
        public ActionResult AutoCompleteDepartmentList(string query, int? companyId)
        {
            companyId = GetCompanyId(companyId);
            AutoCompleteResultsAdvance result = null;
            if (companyId > 0)
            {
                var suggestionsEmailList = UserDepartmentAutoCompleteServiceProxy.GetDepartment(companyId.Value, query);
                var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
                if (suggestionsEmailList != null)
                {
                    autoCompleteSuggestionlist.AddRange(suggestionsEmailList.Select(items => new AutoCompleteSuggestion
                    {
                        Value = items,
                        Data = items
                    }));
                }
                result = new AutoCompleteResultsAdvance
                {
                    Query = query,
                    Suggestions = autoCompleteSuggestionlist
                };
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Automatics the complete function area list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpGet]
        public ActionResult AutoCompleteFunctionAreaList(string query, int? companyId)
        {
            companyId = GetCompanyId(companyId);
            AutoCompleteResultsAdvance result = null;
            if (companyId > 0)
            {
                var suggestionsEmailList = UserFunctionAreaAutoCompleteServiceProxy.GetFunction(companyId.Value, query);
                var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
                if (suggestionsEmailList != null)
                {
                    autoCompleteSuggestionlist.AddRange(suggestionsEmailList.Select(items => new AutoCompleteSuggestion
                    {
                        Value = items,
                        Data = items
                    }));
                }
                result = new AutoCompleteResultsAdvance
                {
                    Query = query,
                    Suggestions = autoCompleteSuggestionlist
                };
            }
            return new JsonNetActionResult(result);
        }

        /// <summary>
        /// Creates the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="message">The message.</param>
        /// <returns>Returns Action result</returns>
        public ActionResult Create(int? companyId, string message)
        {
            var userCompanyId = GetCompanyId(companyId);
            if (userCompanyId > 0)
            {
                var responseResult = UserManagementServiceProxy.GetDefaultDetailForNewUser(userCompanyId);
                FrontEndActionMessageViewModel frontEndActionMessageViewModel;
                var userDetailViewModel = new UserDetailViewModel();
                if (responseResult != null)
                {
                    userDetailViewModel = Mapper.Map<UserDetails, UserDetailViewModel>(responseResult);
                    if (responseResult.StartDate != null) userDetailViewModel.StartDate = responseResult.StartDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    userDetailViewModel.HighlightedStatusValue = _highlighStatusValue;
                    userDetailViewModel.SsoPasswordGeneration = responseResult.SsoPasswordGeneration;
                    userDetailViewModel.IsAllowUserLevelPasswordGeneration = responseResult.IsAllowUserLevelPasswordGeneration ?? false;
                    userDetailViewModel.AllowToLoginViaAutoLoginToken = responseResult.AllowToLoginViaAutoLoginToken;
                    if (!string.IsNullOrWhiteSpace(message) && string.Equals(message, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
                    {
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.UserDetailSaveSuccess };
                        userDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    }
                    userDetailViewModel.DisplayStatus = string.Empty;
                }
                else
                {
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData };
                    userDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                }
                return View("CreateEditUser", userDetailViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the change password.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <returns>Return password change partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadChangePassword(int id, UserDetailViewModel userDetailViewModel)
        {
            var userActionViewModel = new UserActionViewModel();
            if (userDetailViewModel != null)
            {
                userActionViewModel.DisplayText = userDetailViewModel.FullName;
                userActionViewModel.UserIds.Add(id);
                userActionViewModel.IsLoadFromUserEdit = true;
            }
            return PartialView(PartialViewPath.AdministratorCreatePassword, userActionViewModel);
        }

        /// <summary>
        /// Loads the unblock user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <returns>Return block user partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadUnblockUser(int id, UserDetailViewModel userDetailViewModel)
        {
            var userActionViewModel = new UserActionViewModel();
            if (userDetailViewModel != null)
            {
                userActionViewModel.DisplayText = userDetailViewModel.FullName;
                userActionViewModel.UserIds.Add(id);
                userActionViewModel.IsLoadFromUserEdit = true;
            }
            return PartialView(PartialViewPath.AdministratorUnblockUsers, userActionViewModel);
        }

        /// <summary>
        /// Uns the block user.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="isLoadFromUserEdit">if set to <c>true</c> is load from user edit.</param>
        /// <returns>Returns Json result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult UnblockUser(ICollection<int> userIds, bool isLoadFromUserEdit)
        {
            var unblockUserRequest = new UnblockUserRequest
            {
                LoggedInUserId = SessionManager.UserId ?? 0,
                CallFromUserEdit = isLoadFromUserEdit
            };
            unblockUserRequest.UserIds.AddRange(userIds);
            var response = UserStatusHandlerServiceProxy.Unblock(unblockUserRequest);
            JsonResult result;
            if (!string.IsNullOrWhiteSpace(response.Status) && !string.Equals(response.Status, ResponseStatus.Failure, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    result = Json(LightBoxResult.GetResult(!string.IsNullOrWhiteSpace(response.Password), false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else if (isLoadFromUserEdit)
                {
                    result = Json(LightBoxResult.GetResult(true, false, false, TextResources.AdminUserDetailUnBlockUserSuccessMessage.Replace("*pwd*", string.Empty)), ContentType.ApplicationJson, Encoding.UTF8);
                    if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }) && !string.IsNullOrWhiteSpace(response.Password))
                    {
                        result = Json(LightBoxResult.GetResult(true, false, false, TextResources.AdminUserDetailUnBlockUserSuccessMessage.Replace("*pwd*", response.Password)), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    result = Json(LightBoxResult.GetResult(true, false, false, TextResources.UnblockUserSuccessMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Loads the API secret key.
        /// </summary>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <returns>Return api secret key partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadApiSecretKey(UserDetailViewModel userDetailViewModel)
        {
            var userActionViewModel = new UserActionViewModel();
            if (userDetailViewModel != null)
            {
                userActionViewModel.DisplayText = userDetailViewModel.FullName;
                userActionViewModel.IsLoadFromUserEdit = true;
            }
            return PartialView(PartialViewPath.AdministratorApiSecretKey, userActionViewModel);
        }

        /// <summary>
        /// Generates API secret key
        /// </summary>
        /// <param name="id">The user identifier.</param>
        /// <returns>Returns the generated API secret key</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public JsonResult ApiSecretKey(int id)
        {
            JsonResult result;
            var apiKeyRequest = new ApiKeyRequest { UserId = id, LoggedInUserId = SessionManager.UserId };
            var response = ApiSecretKeyRegistrationHandlerServiceProxy.GenerateApiKey(apiKeyRequest);
            result = Json(LightBoxResult.GetResult(false, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            if (!string.IsNullOrWhiteSpace(response.Status) && !string.Equals(response.Status, ResponseStatus.Failure, StringComparison.OrdinalIgnoreCase))
            {
                result = Json(string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(false, false, false, response) : LightBoxResult.GetResult(true, false, false, response.ApiKey), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Role assignment.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Role assignment view page for assign role to user.
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Role(int? companyId, int id)
        {
            var selectedCompanyId = IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : (companyId ?? 0);
            var userData = UserManagementServiceProxy.GetNameAndCompanyNameById(id);
            var response = UserManagementServiceProxy.GetUserRoleAssignments(selectedCompanyId, id, SessionManager.UserId ?? 0);
            var userRoleAssignmentViewModel = new UserRoleAssignmentViewModel
            {
                UserId = id,
                UserName = userData.Name,
                CompanyName = userData.CompanyName,
                Roles = response.ToList(),
                SuperAdministrators = UserRole.SuperAdministrators as List<string>,
                CompanyAdministrators = UserRole.CompanyAdministrators as List<string>,
                CompanyId = selectedCompanyId
            };
            return View("RoleAssignment", userRoleAssignmentViewModel);
        }

        /// <summary>
        /// Saves the user role.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="selectedRoles">The roles</param>
        /// <returns>
        /// Returns response message in json format
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveRole(int? companyId, int id, ICollection<string> selectedRoles)
        {
            companyId = companyId ?? 0;
            var userRoleAssignmentRequest = new UserRoleAssignmentRequest { UserId = id, CompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId.Value, LoggedInUserId = SessionManager.UserId ?? 0 };
            userRoleAssignmentRequest.Roles.AddRange(selectedRoles);
            var response = UserManagementServiceProxy.SaveRoleAssignmentDetails(userRoleAssignmentRequest);
            return Json(response);
        }

        /// <summary>
        /// All company users.
        /// </summary>
        /// <param name="filterName">Name of the filter.</param>
        /// <returns>Returns all company user view.</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult AllCompanyUsers(string filterName)
        {
            var companyStatisticsDataCounts = CompanyManagementService.GetCompanyStatisticsDataCounts();
            var companyStatisticsCountsViewModel = Mapper.Map<CompanyStatisticsDataCounts, CompanyStatisticsCountsViewModel>(companyStatisticsDataCounts);
            var allCompanyUserListViewModel = new AllCompanyUserListViewModel
            {
                FilterName = filterName,
                CompanyId = SessionManager.CompanyId ?? 0,
                CompanyStatisticsCountsViewModel = companyStatisticsCountsViewModel
            };
            return View("AllCompanyUsers", allCompanyUserListViewModel);
        }

        /// <summary>
        /// Gets all company users data.
        /// </summary>
        /// <param name="userListRequest">The user list request.</param>
        /// <returns>Returns all company users data json result</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult GetAllCompanyUsersData(UserListRequest userListRequest)
        {
            JsonResult result;
            if (!string.IsNullOrWhiteSpace(userListRequest.SearchText) || !string.IsNullOrWhiteSpace(userListRequest.SortOrder))
            {
                var response = UserManagementServiceProxy.GetAllCompanyUsers(userListRequest);
                result = Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false, string.Empty), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Gets the group emails for all company.
        /// </summary>
        /// <param name="isForCompanyAdmin">if set to <c>true</c> is for company admin.</param>
        /// <returns>Returns partial view for all company group emails.</returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult GetGroupEmailsForAllCompany(bool isForCompanyAdmin)
        {
            var response = isForCompanyAdmin ? UserManagementServiceProxy.GetEmailsForAllCompanyAdmin() : UserManagementServiceProxy.GetEmailsForUserMailing();
            var userDetails = string.Empty;
            if (response.Users != null && response.Users.Count > 0)
            {
                var userDetailsList = response.Users.OrderBy(x => x.FullName);
                userDetails = userDetailsList.Aggregate(userDetails, (current, appUser) => string.Format(CultureInfo.InvariantCulture, "{0}{1}", current, string.Concat(appUser.FullName, ' ', "<", appUser.Email, ">; "))).TrimEnd(';');
            }
            return PartialView(PartialViewPath.AdministratorGroupEmailUsers, userDetails);
        }

        /// <summary>
        /// Imports the users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="importUsersViewModel">The import users view model.</param>
        /// <returns>Returns import user view.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.ViewModel.FrontEndActionMessageViewModel.set_Message(System.String)")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult Import(int companyId, ImportUsersViewModel importUsersViewModel)
        {
            importUsersViewModel.CompanyName = CompanyManagementService.GetCompanyName(companyId);
            importUsersViewModel.CompanyId = companyId;
            var result = ValidateFile(importUsersViewModel);
            if (result != null)
            {
                return result;
            }
            var delimiterFormat = GetDelimiterFormat(importUsersViewModel.File.FileName);
            using (var fileData = new CsvReader(new StreamReader(importUsersViewModel.File.InputStream, Encoding.Default), true, delimiterFormat))
            {
                try
                {
                    var fieldCount = fileData.FieldCount;
                    var headers = fileData.GetFieldHeaders();
                    fileData.MissingFieldAction = MissingFieldAction.ReplaceByEmpty;
                    if (headers != null && fieldCount > 1)
                    {
                        result = ValidateHeaders(importUsersViewModel, headers);
                        if (result != null)
                        {
                            return result;
                        }
                        importUsersViewModel.UserDetails = new List<ImportUserDetailsViewModel>();
                        AssingCsvValuesToListForImportUsers(importUsersViewModel, fileData);
                        var importUsers = UserManagementServiceProxy.GetImportUsers(Mapper.Map<ImportUsersViewModel, ImportUserRequest>(importUsersViewModel));
                        importUsersViewModel.UserDetails = Mapper.Map<List<ImportUserDetails>, List<ImportUserDetailsViewModel>>(importUsers.UserDetails);
                        result = CheckImportUserResponse(importUsersViewModel, importUsers);
                        if (result != null)
                        {
                            return result;
                        }
                        importUsersViewModel.IsShowSaveButton = importUsersViewModel.UserDetails.TrueForAll(u => u.IsImportValid);
                        SetMessageValuesForImportUsersList(importUsersViewModel);
                    }
                    else
                    {
                        importUsersViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUserImportInvalidFormat };
                        return View("Import", importUsersViewModel);
                    }
                }
                catch (MalformedCsvException ex)
                {
                    var errorId = LoggingManager.AddErrorId(ex);
                    var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUserImportInvalidFileFormat + string.Format(CultureInfo.InvariantCulture, "{0}:{1} {2}:{3}", TextResources.ErrorId, errorId, TextResources.Timestamp, CultureManager.GetLongDateTime(DateTime.Now)) };
                    importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    LogManager.LogException(ex, HttpContext);
                    return View("Import", importUsersViewModel);
                }
            }
            ModelState.Clear();
            return View("Import", importUsersViewModel);
        }

        /// <summary>
        /// Imports the users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns import users view.</returns>
        [HttpGet]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult Import(int companyId)
        {
            var importUsersViewModel = new ImportUsersViewModel { CompanyName = CompanyManagementService.GetCompanyName(companyId), CompanyId = companyId };
            return View("Import", importUsersViewModel);
        }

        /// <summary>
        /// Confirms the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="importUsersViewModel">The import users view model.</param>
        /// <returns>Returns import user view.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult Confirm(int companyId, ImportUsersViewModel importUsersViewModel)
        {
            importUsersViewModel.CompanyName = CompanyManagementService.GetCompanyName(companyId);
            importUsersViewModel.CompanyId = companyId;
            var importusers = Mapper.Map<ImportUsersViewModel, ImportUserRequest>(importUsersViewModel);
            importusers.LoggedInUserId = SessionManager.UserId ?? 0;
            var status = UserManagementServiceProxy.AddUsers(importusers);
            var message = string.Empty;
            var messageType = MessageType.Error;
            if (string.Equals(status, ResponseStatus.InvalidUserImportNoData, StringComparison.OrdinalIgnoreCase))
            {
                message = TextResources.AdminUserImportInvalidData;
                messageType = MessageType.Error;
            }
            else if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                message = TextResources.AdminUserImportSuccessfully;
                messageType = MessageType.Success;
            }
            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = messageType, Message = message };
            importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            importUsersViewModel.UserDetails = null;
            return View("Import", importUsersViewModel);
        }

        /// <summary>
        /// Automatics the complete change ownership users.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user list for change ownership.
        /// </returns>
        [HttpGet]
        public ActionResult AutoCompleteChangeOwnershipUsers(string prefix, string userIds, int? companyId)
        {
            var autoCompleteUserRequest = new AutoCompleteUserRequest
            {
                CompanyId = GetCompanyId(companyId),
                Prefix = prefix
            };
            autoCompleteUserRequest.UserIds.AddRange(!string.IsNullOrWhiteSpace(userIds) ? userIds.Split(',').Select(int.Parse).ToList() : null);
            var users = UserManagementServiceProxy.GetUsersForChangeOwnership(autoCompleteUserRequest);
            var autoCompleteSuggestionlist = new List<AutoCompleteSuggestion>();
            if (users != null)
            {
                autoCompleteSuggestionlist.AddRange(users.Select(items => new AutoCompleteSuggestion
                {
                    Value = items.FullName + (items.IsAdmin ? " (Admin)" : string.Empty),
                    Data = Convert.ToString(items.UserId, CultureInfo.InvariantCulture)
                }));
            }
            var result = new AutoCompleteResultsAdvance
            {
                Query = prefix,
                Suggestions = autoCompleteSuggestionlist
            };
            return new JsonNetActionResult(result);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the session status.
        /// </summary>
        /// <param name="sessionStatus">The session status.</param>
        /// <returns>Return user session status.</returns>
        private static string GetSessionStatus(string sessionStatus)
        {
            string displaySessionStatus;
            switch (sessionStatus)
            {
                case UserActiveStatusCode.Active:
                case UserActiveStatusCode.ActiveRegular:
                case UserActiveStatusCode.ActiveSsoOffice:
                case UserActiveStatusCode.ActiveSsoOutside:
                    displaySessionStatus = TextResources.LoggedIn;
                    break;
                case UserActiveStatusCode.NotLoggedIn:
                    displaySessionStatus = TextResources.AdminUserDetailSessionStatusNotLoggedIn;
                    break;
                default:
                    displaySessionStatus = sessionStatus;
                    break;
            }
            return displaySessionStatus;
        }

        /// <summary>
        /// Gets the status.
        /// </summary>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <returns>Return user status.</returns>
        private static string GetStatus(UserDetailViewModel userDetailViewModel)
        {
            string status;
            if (userDetailViewModel.EndDate != null && DateTime.ParseExact(userDetailViewModel.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture).AddDays(1) < DateTime.Now)
            {
                status = TextResources.Expired;
            }
            else if (userDetailViewModel.StartDate != null && DateTime.ParseExact(userDetailViewModel.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) > DateTime.Now)
            {
                status = TextResources.AdminUserDetailStatusNotYetActivated;
            }
            else
            {
                switch (userDetailViewModel.Status)
                {
                    case UserStatusCode.New:
                        status = TextResources.New;
                        break;
                    case UserStatusCode.Blocked:
                        status = TextResources.Blocked;
                        break;
                    case UserStatusCode.Valid:
                        status = TextResources.Valid;
                        break;
                    case UserStatusCode.Released:
                        status = TextResources.AdminUserDetailStatusReleased;
                        break;
                    case UserStatusCode.NotYetActive:
                        status = TextResources.NotYetActive;
                        break;
                    case UserStatusCode.Deactivated:
                        status = TextResources.Deactivated;
                        break;
                    case UserStatusCode.Unconfirmed:
                        status = TextResources.Unconfirmed;
                        break;
                    default:
                        status = string.Empty;
                        break;
                }
            }
            return status;
        }

        /// <summary>
        /// Validates the date.
        /// </summary>
        /// <param name="dateValue">The date value.</param>
        /// <returns>Return true if date is valid.</returns>
        private static bool ValidateDate(string dateValue)
        {
            return DateTime.TryParseExact(dateValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tempDate);
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns selected company id
        /// </returns>
        private static int GetCompanyId(int? companyId)
        {
            var selectedCompanyId = 0;
            if (IsUserAdmin())
            {
                selectedCompanyId = companyId ?? 0;
            }
            else if (IsCompanyAdmin)
            {
                selectedCompanyId = SessionManager.CompanyId ?? 0;
            }
            return selectedCompanyId;
        }

        /// <summary>
        /// Determines whether is accessible user the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return true if loggedin user's company id and edit user's company id are equal.</returns>
        private bool IsAccessibleUser(int userId)
        {
            var isAccessibleUser = false;
            if (IsUserAdmin())
            {
                isAccessibleUser = true;
            }
            else if (IsCompanyAdmin)
            {
                isAccessibleUser = UserManagementServiceProxy.IsAccessibleUser(SessionManager.UserId, userId);
            }
            return isAccessibleUser;
        }

        /// <summary>
        /// Determines whether is user admin.
        /// </summary>
        /// <returns>true for admin user else false</returns>
        private static bool IsUserAdmin()
        {
            return UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator });
        }

        /// <summary>
        /// Message type.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <param name="message">The message.</param>
        /// <returns>Return message value and messge type.</returns>
        private static MessageType GetMessage(string status, out string message)
        {
            var messageType = MessageType.Warning;
            message = null;
            switch (status)
            {
                case ResponseStatus.InvalidDate:
                    message = TextResources.AdminUserDetailStartEndDateValidation;
                    break;
                case ResponseStatus.InvalidStartDate:
                    message = TextResources.AdminUserDetailStartAndContractStartDateValidation;
                    break;
                case ResponseStatus.InvalidEndDate:
                    message = TextResources.AdminUserDetailEndAndContractEndDateValidation;
                    break;
                case ResponseStatus.MaxLimitReached:
                    message = TextResources.AdminUserDetailIsFreeValidation;
                    break;
                case ResponseStatus.Success:
                    messageType = MessageType.Success;
                    message = TextResources.UserDetailSaveSuccess;
                    break;
                case ResponseStatus.Duplicate:
                    messageType = MessageType.Error;
                    message = TextResources.AdminUserImportExistEmailAddress;
                    break;
                case ResponseStatus.InvalidEmail:
                    messageType = MessageType.Error;
                    message = TextResources.UserDetailInvalidEmailSubMessage;
                    break;
                case ResponseStatus.Failure:
                    messageType = MessageType.Error;
                    message = TextResources.AdminUserDetailAddUpdateFailMessage;
                    break;
                case ResponseStatus.NoAccess:
                    messageType = MessageType.Error;
                    message = TextResources.AdminDetailUnauthorizedAccess;
                    break;
            }
            return messageType;
        }

        /// <summary>
        /// Redirects to route.
        /// </summary>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="message">The message.</param>
        /// <param name="response">The response.</param>
        /// <returns>Return action result based on result</returns>
        private ActionResult RedirectToRoute(UserDetailViewModel userDetailViewModel, MessageType messageType, string message, UserEditResponse response)
        {
            ActionResult actionResult = null;
            userDetailViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
            {
                MessageType = messageType,
                Message = message
            };

            if (messageType == MessageType.Success && userDetailViewModel.IsSaveNew)
            {
                if (IsUserAdmin())
                {
                    actionResult = RedirectToRoute("Administrator_User_New", new
                    {
                        Controller = "Users",
                        action = "Create",
                        companyId = userDetailViewModel.CompanyId,
                        Message = response.ResponseStatus
                    });
                }
                if (IsCompanyAdmin)
                {
                    actionResult = RedirectToRoute("ComapnyAdministrator_User_New", new
                    {
                        Controller = "Users",
                        action = "Create",
                        Message = response.ResponseStatus
                    });
                }
            }
            else if (messageType == MessageType.Success)
            {
                if (IsUserAdmin())
                {
                    actionResult = RedirectToRoute("Administrator_User_Action", new
                    {
                        Controller = "Users",
                        action = "Edit",
                        id = response.UserId,
                        isFromAllCompanyUserList = userDetailViewModel.IsFromAllCompanyUserList,
                        Message = response.ResponseStatus
                    });
                }
                if (IsCompanyAdmin)
                {
                    actionResult = RedirectToRoute("CompanyAdministrator_User_Action", new
                    {
                        Controller = "Users",
                        action = "Edit",
                        id = response.UserId,
                        Message = response.ResponseStatus
                    });
                }
            }
            return actionResult;
        }

        /// <summary>
        /// Gets the name of the must exist field.
        /// </summary>
        /// <returns>Returns mandatory field names.</returns>
        private static IEnumerable<string> GetMustExistFieldsName()
        {
            var lstField = new List<string> { EmailAddress, Name, StartDate };
            return lstField;
        }

        /// <summary>
        /// Gets the name of the fields.
        /// </summary>
        /// <returns>Get fields name.</returns>
        private static IEnumerable<string> GetFieldsName()
        {
            var lstField = new List<string> { EmailAddress, Name, Telephone, Department, Function, StartDate, Free, EndDate };
            return lstField;
        }

        /// <summary>
        /// Assings the CSV values to list for import users.
        /// </summary>
        /// <param name="importUsersViewModel">The import users view model.</param>
        /// <param name="fileData">The file data.</param>
        private static void AssingCsvValuesToListForImportUsers(ImportUsersViewModel importUsersViewModel, CsvReader fileData)
        {
            while (fileData.ReadNextRecord())
            {
                var isAllowAdd = false;
                var importUserDetailsViewModel = new ImportUserDetailsViewModel();
                for (int i = 0; i <= fileData.FieldCount - 1; i++)
                {
                    if (!string.IsNullOrWhiteSpace(fileData[i]))
                    {
                        switch (fileData.Columns[i].Name)
                        {
                            case EmailAddress:
                                importUserDetailsViewModel.Email = fileData[i];
                                break;
                            case Name:
                                importUserDetailsViewModel.FullName = fileData[i];
                                break;
                            case Telephone:
                                importUserDetailsViewModel.Telephone = fileData[i];
                                break;
                            case Department:
                                importUserDetailsViewModel.Department = fileData[i];
                                break;
                            case Function:
                                importUserDetailsViewModel.FunctionArea = fileData[i];
                                break;
                            case StartDate:
                                importUserDetailsViewModel.StartDate = fileData[i];
                                break;
                            case Free:
                                importUserDetailsViewModel.IsFree = fileData[i];
                                break;
                            case EndDate:
                                importUserDetailsViewModel.EndDate = fileData[i];
                                break;
                        }
                        isAllowAdd = true;
                    }
                }
                if (isAllowAdd)
                {
                    importUsersViewModel.UserDetails.Add(importUserDetailsViewModel);
                }
            }
        }

        /// <summary>
        /// Sets the message values for import users list.
        /// </summary>
        /// <param name="importUsersViewModel">The import users view model.</param>
        private static void SetMessageValuesForImportUsersList(ImportUsersViewModel importUsersViewModel)
        {
            foreach (var userDetails in importUsersViewModel.UserDetails)
            {
                switch (userDetails.ImportUserDetailStatus)
                {
                    case ResponseStatus.BlankName:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportBlankName;
                        break;
                    case ResponseStatus.BlankEmail:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportBlankEmailAddress;
                        break;
                    case ResponseStatus.MaxLength:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportInvalidMaxLength;
                        break;
                    case ResponseStatus.InvalidEmail:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportInvalidEmailAddress;
                        break;
                    case ResponseStatus.InvalidTelephone:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportInvalidTelephone;
                        break;
                    case ResponseStatus.InvalidDate:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportInvalidDate;
                        break;
                    case ResponseStatus.EmailExist:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportDuplicateEmailAddress;
                        break;
                    case ResponseStatus.EmailAlreadyExist:
                        userDetails.ImportUserDetailStatus = TextResources.AdminUserImportExistEmailAddress;
                        break;
                    case ResponseStatus.SuccessImportFutureUser:
                        userDetails.ImportUserDetailStatus = ImportUserStatusForFutureDate(userDetails);
                        break;
                    case ResponseStatus.SuccessImportUser:
                        userDetails.ImportUserDetailStatus = TextResources.Ok;
                        break;
                }
            }
        }

        /// <summary>
        /// Imports the user detail status for future date.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>
        /// Returns import user future date
        /// </returns>
        private static string ImportUserStatusForFutureDate(ImportUserDetailsViewModel userDetails)
        {
            return !string.IsNullOrWhiteSpace(userDetails.StartDate) ? string.Format(CultureInfo.CurrentCulture, "{0} {1}", TextResources.AdminUserImportFutureUser, userDetails.StartDate) : TextResources.Ok;
        }

        /// <summary>
        /// Checks the import user response.
        /// </summary>
        /// <param name="importUsersViewModel">The import users view model.</param>
        /// <param name="importUsers">The import users.</param>
        /// <returns>Return action result based on file validation.</returns>
        private ActionResult CheckImportUserResponse(ImportUsersViewModel importUsersViewModel, ImportUserResponse importUsers)
        {
            ActionResult result = null;
            FrontEndActionMessageViewModel frontEndActionMessageViewModel;
            if (string.Equals(importUsers.ImportUsersStatus, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
            {
                frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUserImportMaxUserLimit };
                importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                result = View("Import", importUsersViewModel);
            }
            if (string.Equals(importUsers.ImportUsersStatus, ResponseStatus.UserImportNoData, StringComparison.OrdinalIgnoreCase))
            {
                frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUserImportMaxUserLimit };
                importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                result = View("Import", importUsersViewModel);
            }
            if (string.Equals(importUsers.ImportUsersStatus, ResponseStatus.InvalidUserImportNoData, StringComparison.OrdinalIgnoreCase))
            {
                frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUserImportInvalidData };
                importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                result = View("Import", importUsersViewModel);
            }
            return result;
        }

        /// <summary>
        /// Validates the file.
        /// </summary>
        /// <param name="importUsersViewModel">The import users view model.</param>
        /// <returns>Returns action result based on file validation.</returns>
        private ActionResult ValidateFile(ImportUsersViewModel importUsersViewModel)
        {
            var message = string.Empty;
            ActionResult result = null;
            if (importUsersViewModel.File == null)
            {
                message = TextResources.AdminUserImportSelectFile;
            }
            else if (!string.IsNullOrWhiteSpace(importUsersViewModel.File.FileName) && !(string.Equals(Path.GetExtension(importUsersViewModel.File.FileName), FileExtension.Txt, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(importUsersViewModel.File.FileName), FileExtension.Csv, StringComparison.OrdinalIgnoreCase)))
            {
                message = TextResources.AdminUserImportInvalidFileType;

            }
            if (!string.IsNullOrWhiteSpace(message))
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
                importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                importUsersViewModel.UserDetails = null;
                result = View("Import", importUsersViewModel);
            }
            return result;
        }

        /// <summary>
        /// Loads the email to users light box.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [ValidateHttpAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator })]
        public ActionResult LoadEmailToUsersLightBox(int? companyId)
        {
            var selectedCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId ?? 0;
            if (selectedCompanyId == 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var emailToUserViewModel = new EmailToUserViewModel
            {
                CompanyName = CompanyManagementService.GetCompanyName(selectedCompanyId)
            };
            emailToUserViewModel.UserGroups.AddRange(GetUsersList());
            return PartialView(PartialViewPath.SendEmail, emailToUserViewModel);
        }

        /// <summary>
        /// Sends the email to users.
        /// </summary>
        /// <param name="emailToUserViewModel">The email to user view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SendEmailToUsers(EmailToUserViewModel emailToUserViewModel)
        {
            if (emailToUserViewModel != null && ModelState.IsValid && IsValidUserGroup(emailToUserViewModel))
            {
                var selectedCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : emailToUserViewModel.CompanyId ?? 0;
                if (selectedCompanyId == 0)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                if (string.IsNullOrWhiteSpace(emailToUserViewModel.EditorContent))
                {
                    emailToUserViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.UserEmailTextRequiredMessage };
                    return Json(LightBoxResult.GetResult(false, false, false, emailToUserViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                var sanitizer = new HtmlSanitizer();
                emailToUserViewModel.EditorContent = sanitizer.Sanitize(emailToUserViewModel.EditorContent);
                var emailToUsersRequest = Mapper.Map<EmailToUserViewModel, EmailToUsersRequest>(emailToUserViewModel);
                emailToUsersRequest.LoggedInUserId = SessionManager.UserId;
                var status = UserManagementServiceProxy.SendMail(emailToUsersRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    emailToUserViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.UserEmailSentSuccessfully, MessageType = MessageType.Success };
                }
                else if (string.Equals(status, ResponseStatus.UserNotFound, StringComparison.OrdinalIgnoreCase))
                {
                    emailToUserViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.UserNotFoundMain, MessageType = MessageType.Error };
                    return Json(LightBoxResult.GetResult(false, false, false, emailToUserViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else
                {
                    emailToUserViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.InvalidData, MessageType = MessageType.Error };
                    return Json(LightBoxResult.GetResult(false, false, false, emailToUserViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(LightBoxResult.GetResult(false, false, false, new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.InvalidData }), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the user list filter options.
        /// </summary>
        /// <param name="companyType">Type of the company.</param>
        /// <returns>
        /// Returns the user list filter options.
        /// </returns>
        private static Dictionary<string, string> FilterOptions(string companyType)
        {
            var filterOptions = new Dictionary<string, string>
            {
                {UserListOptions.UserName, TextResources.UserListFilterByAllUserName},
                {UserListOptions.ActiveUserName, TextResources.UserListFilterByActiveUserName},
                {UserListOptions.Administrators, TextResources.Administrators},
                {UserListOptions.Department, TextResources.Department},
                {UserListOptions.Function, TextResources.Function},
                {UserListOptions.Blocked, TextResources.Blocked},
                {UserListOptions.Deactivated, TextResources.Deactivated},
                {UserListOptions.Valid, TextResources.Valid},
                {UserListOptions.LoggedIn, TextResources.LoggedIn},
                {UserListOptions.LastUsedMoreThan30Days, TextResources.UserListFilterByLastUsedMoreThan30Days},
                {UserListOptions.NotActivated, TextResources.NotYetActive},
                {UserListOptions.Released, TextResources.UserListFilterByNotUsedYet},
                {UserListOptions.Unconfirmed, TextResources.Unconfirmed},
                {UserListOptions.Expired, TextResources.Expired},
                {UserListOptions.Status, TextResources.Status},
                {UserListOptions.StartDate, TextResources.StartDate},
                {UserListOptions.DeletedCustomers, TextResources.UserListDeletedCustomer}
            };
            if (string.Equals(companyType, CompanyType.University, StringComparison.OrdinalIgnoreCase))
            {
                filterOptions.Add(UserListOptions.UniversityStudents, TextResources.UserEducationAffiliationTypeStudents);
                filterOptions.Add(UserListOptions.UniversityEmployees, TextResources.UserEducationAffiliationTypeEmployees);
                filterOptions.Add(UserListOptions.UniversityTeachers, TextResources.UserEducationAffiliationTypeTeachers);
            }
            return filterOptions;
        }

        /// <summary>
        /// Gets the users list.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<SelectListItem> GetUsersList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.Valid,
                    Value = UserListOptions.Valid
                },
                new SelectListItem
                {
                    Text = TextResources.LoggedIn,
                    Value = UserListOptions.LoggedIn
                },
                new SelectListItem
                {
                    Text = TextResources.Unconfirmed,
                    Value = UserListOptions.Unconfirmed
                },
                new SelectListItem
                {
                    Text = TextResources.UserListFilterByNotUsedYet,
                    Value = UserListOptions.Released
                },
                new SelectListItem
                {
                    Text = TextResources.Blocked,
                    Value = UserListOptions.Blocked
                },
                new SelectListItem
                {
                    Text = TextResources.UserListFilterByLastUsedMoreThan30Days,
                    Value = UserListOptions.LastUsedMoreThan30Days
                },
                new SelectListItem
                {
                    Text = TextResources.Deactivated,
                    Value = UserListOptions.Deactivated
                }
            };
        }

        /// <summary>
        /// Determines whether it is valid user group for the specified view model.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>
        /// <c>true</c> if it is valid user group for the specified view model; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidUserGroup(EmailToUserViewModel viewModel)
        {
            var userGroups = GetUsersList().Select(x => x.Value);
            if (!viewModel.SelectedUserGroups.HasItem() || !viewModel.SelectedUserGroups.Any(x => userGroups.Contains(x)))
            {
                viewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.UserStatusInvalidSelection, MessageType = MessageType.Warning };
                return false;
            }
            return true;
        }

        /// <summary>
        /// Sets the education affiliation.
        /// </summary>
        /// <param name="affiliationType">Type of the affiliation.</param>
        /// <param name="universityEmployeeType">Type of the university employee.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string SetEducationAffiliation(string affiliationType, string universityEmployeeType)
        {
            var educationAffiliation = TextResources.AccessTypeStudent;
            if (string.Equals(affiliationType, UniversityAffiliationType.Employee, StringComparison.OrdinalIgnoreCase))
            {
                educationAffiliation = string.Equals(universityEmployeeType, UniversityEmployeeType.Teacher, StringComparison.OrdinalIgnoreCase) ? string.Format(CultureInfo.InvariantCulture, "{0} ({1})", TextResources.AccessTypeEmployee, TextResources.AccessTypeTeacher) : TextResources.AccessTypeEmployee;
            }
            return educationAffiliation;
        }

        /// <summary>
        /// Gets the delimiter format.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns delimiter format.
        /// </returns>
        private static char GetDelimiterFormat(string fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName) && string.Equals(Path.GetExtension(fileName), FileExtension.Csv, StringComparison.OrdinalIgnoreCase)
                ? Convert.ToChar(",", CultureInfo.InvariantCulture)
                : Convert.ToChar("\t", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Validates the headers.
        /// </summary>
        /// <param name="importUsersViewModel">The import users view model.</param>
        /// <param name="headers">The headers.</param>
        /// <returns>
        /// Returns action result based on headers validation.
        /// </returns>
        private ActionResult ValidateHeaders(ImportUsersViewModel importUsersViewModel, string[] headers)
        {
            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminUserImportInvalidFormat };
            var mandatoryFields = GetMustExistFieldsName();
            if (mandatoryFields.Select(item => headers.Where(val => string.Equals(val, item, StringComparison.OrdinalIgnoreCase))).Any(item => !item.Any()))
            {
                importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                return View("Import", importUsersViewModel);
            }
            var fieldsName = GetFieldsName();
            if (Array.Exists(headers, item => !fieldsName.Contains(item, StringComparer.OrdinalIgnoreCase)))
            {
                importUsersViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                return View("Import", importUsersViewModel);
            }
            return null;
        }

        #endregion
    }
}