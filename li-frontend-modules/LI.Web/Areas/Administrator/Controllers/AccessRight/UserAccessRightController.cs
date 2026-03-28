using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AccessRights;
using LI.ServiceProxy.AccessRights;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.AccessRight
{
    /// <summary>
    /// User access right controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class UserAccessRightController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The _user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The user level access right service
        /// </summary>
        private IUserLevelAccessRightServiceProxy _userLevelAccessRightService;

        #endregion

        #region Properties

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
                return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public IUserManagementServiceProxy UserManagementService
        {
            get
            {
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the user level access right service.
        /// </summary>
        /// <value>
        /// The user level access right service.
        /// </value>
        public IUserLevelAccessRightServiceProxy UserLevelAccessRightService
        {
            get
            {
                return _userLevelAccessRightService ?? (_userLevelAccessRightService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserLevelAccessRightServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userLevelAccessRightService = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Default action method for user access right page.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user level access codes view
        /// </returns>
        public ActionResult Index(int companyId, int userId)
        {
            var userAccessRightViewModel = new UserAccessRightViewModel
            {
                CompanyId = companyId
            };
            if (userId > 0)
            {
                if (!IsUserAdmin())
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Unauthorized, TextResources.InvalidData);
                }
                userAccessRightViewModel.UserId = userId;
                var userData = UserManagementService.GetNameAndCompanyNameById(userId);
                if (userData != null)
                {
                    userAccessRightViewModel.UserName = userData.Name;
                    userAccessRightViewModel.CompanyName = userData.CompanyName;
                }
            }
            return View(userAccessRightViewModel);
        }

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code information based on user Id
        /// </returns>
        public ActionResult GetAccessCodesByUser(int companyId, int userId, string searchText)
        {
            ICollection<UserLevelAccessCodeViewModel> userLevelAccessCodeViewModel = null;
            var accessCodes = UserLevelAccessRightService.GetAccessCodesByUser(companyId, userId, searchText);
            if (accessCodes.HasItem())
            {
                userLevelAccessCodeViewModel = Mapper.Map<ICollection<UserLevelAccessCode>, ICollection<UserLevelAccessCodeViewModel>>(accessCodes);
            }
            return Json(userLevelAccessCodeViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAccessCodes(int companyId, int userId, SaveUserAccessRightRequestViewModel saveRequestViewModel)
        {
            if (!ModelState.IsValid)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var saveResponseViewModel = new SaveUserAccessRightResponseViewModel();
            if (userId > 0)
            {
                var adminId = SessionManager.UserId ?? 0;
                if (saveRequestViewModel.UserAccessCodes != null)
                {
                    var saveRequest = new SaveUserLevelAccessRightRequest()
                    {
                        UserId = userId,
                        AdminId = adminId,
                        CompanyId = companyId,
                        CompanyName = CompanyManagementService.GetCompanyName(companyId)
                    };
                    saveRequest.UserAccessCodes.AddRange(saveRequestViewModel.UserAccessCodes);
                    var adminData = UserManagementService.GetNameAndCompanyNameById(adminId);
                    if (adminData != null)
                    {
                        saveRequest.AdminName = adminData.Name;
                        saveRequest.AdminCompanyName = adminData.CompanyName;
                    }

                    var response = UserLevelAccessRightService.SaveAccessCodes(saveRequest);
                    if (string.Equals(response, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        saveResponseViewModel.Status = response;
                        saveResponseViewModel.FrontEndActionMessageViewModel = GetSuccessMessage();
                    }
                    else if (string.Equals(response, AccessRightResponseStatus.UnSuccess, StringComparison.OrdinalIgnoreCase))
                    {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }
            }
            return Json(saveResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the add user level access rights light box.
        /// </summary>
        /// <returns>
        /// Returns the add user level access right partial view.
        /// </returns>
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddAccessLightBox()
        {
            ModelState.Clear();
            var searchAccessCodeResponseViewModel = new SearchAccessCodeResponseViewModel();
            return PartialView(PartialViewPath.AddUserAccessRight, searchAccessCodeResponseViewModel);
        }

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code information based on user Id
        /// </returns>
        public ActionResult GetAccessCodes(int companyId, int userId, string searchText)
        {
            var searchAccessCodeResponseViewModel = new SearchAccessCodeResponseViewModel();
            var accessCodeResponse = UserLevelAccessRightService.GetAccessCodes(companyId, userId, searchText);
            if (accessCodeResponse.UserAccessCodes.Count > 0)
            {
                searchAccessCodeResponseViewModel.UserAccessCodes = Mapper.Map<ICollection<UserLevelAccessCode>, ICollection<UserLevelAccessCodeViewModel>>(accessCodeResponse.UserAccessCodes);
            }
            else
            {
                if (accessCodeResponse.Status.Equals(AccessRightResponseStatus.Invalid))
                {
                    searchAccessCodeResponseViewModel.FrontEndErrorActionMessageViewModel = GetErrorMessage(TextResources.AdminAccessRightNoAccessCodeFoundMessage);
                }
                else if (accessCodeResponse.Status.Equals(AccessRightResponseStatus.UnSuccess))
                {
                    searchAccessCodeResponseViewModel.FrontEndErrorActionMessageViewModel = GetErrorMessage(TextResources.AdminAccessRightAlreadyAddedMessage);
                }

            }
            searchAccessCodeResponseViewModel.Status = accessCodeResponse.Status;
            return Json(searchAccessCodeResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Saves the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddAccessCodes(int companyId, int userId, SaveUserAccessRightRequestViewModel saveRequestViewModel)
        {
            if (!ModelState.IsValid)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var saveResponseViewModel = new SaveUserAccessRightResponseViewModel();
            if (userId > 0 && saveRequestViewModel.UserAccessCodes != null && saveRequestViewModel.UserAccessCodes.Any(x => x.HasAccess))
            {
                if (saveRequestViewModel.UserAccessCodes.Any(x => x.SubSites.Any(y => y.HasAccess)))
                {
                    var saveRequest = new SaveUserLevelAccessRightRequest
                    {
                        UserId = userId,
                        AdminId = SessionManager.UserId ?? 0,
                        CompanyId = companyId,
                        CompanyName = CompanyManagementService.GetCompanyName(companyId)
                    };
                    saveRequest.UserAccessCodes.AddRange(saveRequestViewModel.UserAccessCodes);
                    var adminData = UserManagementService.GetNameAndCompanyNameById(SessionManager.UserId ?? 0);
                    if (adminData != null)
                    {
                        saveRequest.AdminName = adminData.Name;
                        saveRequest.AdminCompanyName = adminData.CompanyName;
                    }

                    var response = UserLevelAccessRightService.AddAccessCodes(saveRequest);
                    if (string.Equals(response, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        saveResponseViewModel.Status = response;
                        saveResponseViewModel.FrontEndActionMessageViewModel = GetSuccessMessage();
                    }
                    else if (string.Equals(response, AccessRightResponseStatus.UnSuccess, StringComparison.OrdinalIgnoreCase))
                    {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }
                else
                {
                    saveResponseViewModel.Status = AccessRightResponseStatus.Error;
                    saveResponseViewModel.FrontEndErrorActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.UserLevelAccessSelectSubSiteMessage };
                }
            }
            return Json(saveResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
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
        /// Gets the message.
        /// </summary>
        /// <returns>
        /// Returns Front end action message view model
        /// </returns>
        private static FrontEndActionMessageViewModel GetSuccessMessage()
        {
            return new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminAccessRightSaveMessage };
        }

        /// <summary>
        /// Gets the error message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns Front end action message view model
        /// </returns>
        private static FrontEndActionMessageViewModel GetErrorMessage(string message)
        {
            return new FrontEndActionMessageViewModel { MessageType = MessageType.Warning, Message = message };
        }

        #endregion
    }
}