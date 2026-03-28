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
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.AccessRight
{
    /// <summary>
    /// Access right controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.CompanyAdministrator, UserRole.LegalIntelligenceAdministrator })]
    public class AccessRightController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The access rights service
        /// </summary>
        private IAccessCodeRightsServiceProxy _accessRightsService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The access rights profile management service
        /// </summary>
        private IAccessRightsProfileManagementServiceProxy _accessRightsProfileManagementService;

        /// <summary>
        /// The _user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the access rights service.
        /// </summary>
        /// <value>
        /// The access rights service.
        /// </value>
        public IAccessCodeRightsServiceProxy AccessRightsService
        {
            get
            {
                return _accessRightsService ?? (_accessRightsService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeRightsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _accessRightsService = value; }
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
                return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the access rights profile management service.
        /// </summary>
        /// <value>
        /// The access rights profile management service.
        /// </value>
        public IAccessRightsProfileManagementServiceProxy AccessRightsProfileManagementService
        {
            get
            {
                return _accessRightsProfileManagementService ?? (_accessRightsProfileManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProfileManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _accessRightsProfileManagementService = value; }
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
        /// Gets a value indicating whether this instance is company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company admin; otherwise, <c>false</c>.
        /// </value>
        private static bool IsCompanyAdmin
        {
            get { return SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Default action method for access right page.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>access codes view</returns>
        public ActionResult Index(int? companyId, int? userId)
        {
            var userCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId ?? 0;
            if (IsCompanyAdmin && companyId.HasValue)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Unauthorized, TextResources.InvalidData);
            }
            var accessRight = new AccessRightViewModel { CompanyId = userCompanyId };
            if (TempData[GeneralTempDataKeyName.UserDeviationAccessCodes] != null)
            {
                TempData.Remove(GeneralTempDataKeyName.UserDeviationAccessCodes);
            }
            if (userId.HasValue)
            {
                if (!IsAccessibleUser(userId.Value))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Unauthorized, TextResources.InvalidData);
                }
                accessRight.UserId = userId.Value;
                accessRight.IsUserMode = true;
                var publisherItems = AccessRightsService.GetPublishersByUser(userId.Value, userCompanyId);
                accessRight.Publishers = publisherItems;
                var userData = UserManagementService.GetNameAndCompanyNameById(userId.Value);
                if (userData != null)
                {
                    accessRight.UserName = userData.Name;
                    accessRight.CompanyName = userData.CompanyName;
                }
            }
            else
            {
                accessRight.Publishers = AccessRightsService.GetPublishersByCompany(userCompanyId);
                accessRight.CompanyName = CompanyManagementService.GetCompanyNameById(companyId ?? 0);
            }
            accessRight.IsValidCompany = CompanyManagementService.IsValidCompanyForSyncRights(userCompanyId);
            if (!accessRight.Publishers.HasItem())
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminAccessRightNoAccessCodeAssignedMessage };
                accessRight.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return View(accessRight);
        }

        /// <summary>
        /// Gets the access codes by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Access code binding information of publisher based on publisher Id 
        /// </returns>
        public ActionResult GetAccessCodesByPublisher(int? id, int? companyId, int? userId, string searchText)
        {
            var userCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId ?? 0;
            ICollection<AccessCodeViewModel> accessCodeViewModel = null;
            if (userId.HasValue && !IsAccessibleUser(userId.Value))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var accessCodes = AccessRightsService.GetAccessCodesByPublisher(id, userCompanyId, userId, searchText);
            if (accessCodes.HasItem())
            {
                accessCodeViewModel = Mapper.Map<ICollection<AccessCode>, ICollection<AccessCodeViewModel>>(accessCodes);
                foreach (var item in accessCodeViewModel)
                {
                    var accessCode = accessCodes.Where(x => x.Id == item.Id).Select(x => x).FirstOrDefault();
                    if (accessCode != null)
                    {
                        item.ContractMessage = GetContractMessage(accessCode.ContractStartDate, accessCode.ContractEndDate, DateTime.Now);
                    }
                }
            }
            return Json(accessCodeViewModel, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns profile details based on publisher id 
        /// </returns>
        public ActionResult GetProfilesByPublisher(int? id)
        {
            var accessCodeProfiles = AccessRightsService.GetProfilesByPublisher(id);
            ActionResult accessCodesActionResult = Json(accessCodeProfiles, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
            return accessCodesActionResult;
        }

        /// <summary>
        /// Loads the add access rights profile light box.
        /// </summary>
        /// <param name="accessRightProfileViewModel">The access right profile view model.</param>
        /// <returns>Returns save profile access right partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddAccessRightsProfileLightBox(AccessRightProfileViewModel accessRightProfileViewModel)
        {
            if (accessRightProfileViewModel != null && accessRightProfileViewModel.PublisherId >= 0)
            {
                accessRightProfileViewModel.Profiles = PublisherProfiles(accessRightProfileViewModel.PublisherId);
                return PartialView(PartialViewPath.AddAccessRightsProfile, accessRightProfileViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the delete access rights profile light box.
        /// </summary>
        /// <param name="accessRightProfileViewModels">The access right profile view models.</param>
        /// <returns>
        /// Returns delete access right partial view.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteAccessRightsProfileLightBox(ICollection<AccessRightProfileViewModel> accessRightProfileViewModels)
        {
            return accessRightProfileViewModels != null ? PartialView(PartialViewPath.DeleteAccessRightsProfile, accessRightProfileViewModels) : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Delete access rights profile the specified profile ids.
        /// </summary>
        /// <param name="profileIds">The profile ids.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns> Returns response status </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult DeleteAccessRightsProfile(ICollection<int> profileIds, int publisherId)
        {
            if (profileIds.Any())
            {
                var deleteAccessRightProfileRequest = new DeleteAccessRightProfileRequest
                {
                    Ids = profileIds,
                    PublisherId = publisherId
                };
                var status = AccessRightsProfileManagementService.DeleteAccessRightsProfile(deleteAccessRightProfileRequest);
                return Json(!string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase));
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Save access rights profile.
        /// </summary>
        /// <param name="accessRightProfileViewModel">The access right profile view model.</param>
        /// <returns>Returns response status</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult SaveAccessRightsProfile(AccessRightProfileViewModel accessRightProfileViewModel)
        {
            if (accessRightProfileViewModel.Id.HasValue && accessRightProfileViewModel.Id.Value > 0 && ModelState.ContainsKey("accessRightProfileViewModel.Name"))
            {
                ModelState["accessRightProfileViewModel.Name"].Errors.Clear();
            }
            if (ModelState.IsValid)
            {
                var accessRightProfileData = Mapper.Map<AccessRightProfileViewModel, AccessRightProfileRequest>(accessRightProfileViewModel);
                var status = AccessRightsProfileManagementService.SaveAccessRightsProfile(accessRightProfileData);
                if (string.Equals(status, ResponseStatus.Duplicate, StringComparison.OrdinalIgnoreCase))
                {
                    accessRightProfileViewModel.Message = TextResources.AdminAccessRightDuplicateProfileNameMessage;
                    accessRightProfileViewModel.MessageStatus = true;
                    return Json(accessRightProfileViewModel);
                }
                return Json(accessRightProfileViewModel);
            }
            accessRightProfileViewModel.Message = TextResources.InvalidData;
            accessRightProfileViewModel.MessageStatus = true;
            return Json(accessRightProfileViewModel);
        }

        /// <summary>
        /// Saves the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAccessCodes(int? companyId, int? userId, SaveAccessRightRequestViewModel saveRequestViewModel)
        {
            if (!ModelState.IsValid)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var saveResponseViewModel = new SaveAccessRightResponseViewModel();
            var userCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId;
            if (userId.HasValue)
            {
                if (saveRequestViewModel.PublisherIds != null || saveRequestViewModel.AccessCodeIds != null || saveRequestViewModel.UserAccessCodes != null)
                {
                    var requestData = GetUserAccessRightRequest(userCompanyId ?? 0, (int)userId, saveRequestViewModel);
                    var response = AccessRightsService.SaveAccessCodesForUser(requestData);
                    if (string.Equals(response, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        saveResponseViewModel.Status = response;
                        saveResponseViewModel.FrontEndActionMessageViewModel = GetSuccessMessage();
                    }
                    else if (string.Equals(response, AccessRightResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                }
            }
            else
            {
                var responseData = SaveForCompany(companyId, saveRequestViewModel);
                if (string.Equals(responseData.Status, AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    saveResponseViewModel.Status = responseData.Status;
                    saveResponseViewModel.FrontEndActionMessageViewModel = GetSuccessMessage();
                }
                else if (string.Equals(responseData.Status, AccessRightResponseStatus.AccessCodeDeviation, StringComparison.OrdinalIgnoreCase) && responseData.DeviationCodes.HasItem())
                {
                    saveResponseViewModel.Status = responseData.Status;
                    saveResponseViewModel.AccessCodes = AccessRightsService.UserDeviationAccessCodes(responseData.DeviationCodes.Select(x => x.DeviationCode.Id).ToList());
                    FillPublicationDetails(responseData.DeviationCodes, saveRequestViewModel.Publishers);
                    var userDeviationAccessCodes = Mapper.Map<List<AccessCodeDeviation>, List<AccessCodeDeviationViewModel>>(responseData.DeviationCodes.ToList());
                    TempData[GeneralTempDataKeyName.UserDeviationAccessCodes] = userDeviationAccessCodes;
                }
                else if (string.Equals(responseData.Status, AccessRightResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            var responseStatus = SaveAccessRightDetails(userCompanyId, userId, saveRequestViewModel);
            if (!string.Equals(responseStatus, AccessRightResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) && saveResponseViewModel.Status != AccessRightResponseStatus.AccessCodeDeviation)
            {
                saveResponseViewModel.Status = responseStatus;
            }
            else if (string.Equals(responseStatus, AccessRightResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return Json(saveResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the deviated access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response status after saving user deviation access rights.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveUserDeviationAccessCode(int companyId)
        {
            var userCompanyId = IsCompanyAdmin ? SessionManager.CompanyId ?? 0 : companyId;
            var save = new SaveAccessCodeDeviationRequest { CompanyId = userCompanyId, CompanyAdminId = SessionManager.UserId ?? 0 };
            if (TempData[GeneralTempDataKeyName.UserDeviationAccessCodes] != null)
            {
                var userDeviationAccessCodes = Mapper.Map<List<AccessCodeDeviationViewModel>, List<AccessCodeDeviation>>((List<AccessCodeDeviationViewModel>)TempData[GeneralTempDataKeyName.UserDeviationAccessCodes]);
                save.AccessCodes = userDeviationAccessCodes;
            }
            var response = AccessRightsService.SaveDeviatedAccessCode(save);
            return response == AccessRightResponseStatus.Success
                ? Json(response, ContentType.ApplicationJson, Encoding.UTF8)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the access right profile details.
        /// </summary>
        /// <param name="profileIds">The identifier.</param>
        /// <returns>
        /// Returns profile details 
        /// </returns>
        public ActionResult AccessRightProfileDetails(ICollection<int> profileIds)
        {
            var profiles = AccessRightsService.AccessRightProfiles(profileIds);
            return Json(profiles, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }


        /// <summary>
        /// Generates the wolters kluwer access rights deviation report.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns success as response if report generated successfully otherwise bad request. 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
        public ActionResult GenerateWoltersKluwerAccessRightsDeviationReport(int companyId)
        {
            if (CompanyManagementService.IsValidCompanyForSyncRights(companyId))
            {
                var request = new WoltersKluwerAccessRightsDeviationRequest
                {
                    CompanyId = companyId,
                    RequestedBy = SessionManager.UserId ?? 0
                };
                var response = AccessRightsService.GenerateWoltersKluwerAccessRightsDeviationReport(request);
                if (response.Equals(AccessRightResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Selected publisher profiles
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns the list of selected publisher profiles.
        /// </returns>
        private List<SelectListItem> PublisherProfiles(int publisherId)
        {
            var profiles = new List<SelectListItem>();
            var accessCodeProfiles = AccessRightsService.GetProfilesByPublisher(publisherId);
            if (accessCodeProfiles.Any())
            {
                profiles.AddRange(accessCodeProfiles.Select(accessRightProfile => new SelectListItem
                {
                    Text = accessRightProfile.Name,
                    Value = accessRightProfile.Id.ToString(CultureInfo.InvariantCulture)
                }));
            }
            var item = new SelectListItem { Text = TextResources.AdminAccessRightSelectProfile };
            profiles.Insert(0, item);
            return profiles;
        }

        /// <summary>
        /// Gets the contract message.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <param name="todayDate">The today date.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetContractMessage(DateTime? start, DateTime? end, DateTime todayDate)
        {
            var message = string.Empty;
            if (start.HasValue && end.HasValue)
            {
                message = (start.Value - todayDate).Days > 0
                    ? TextResources.StartDate + ' ' + CultureManager.GetShortDate(start.Value)
                    : TextResources.AdminAccessRightContractEnd + ' ' + CultureManager.GetShortDate(end.Value);
            }
            else if (start.HasValue)
            {
                if ((start.Value - todayDate).Days > 0)
                {
                    message = TextResources.StartDate + ' ' + CultureManager.GetShortDate(start.Value);
                }
            }
            else if (end.HasValue)
            {
                message = TextResources.AdminAccessRightContractEnd + ' ' + CultureManager.GetShortDate(end.Value);
            }
            return message;
        }

        /// <summary>
        /// Gets the user access right request.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns Save user access right request
        /// </returns>
        private SaveUserAccessRightRequest GetUserAccessRightRequest(int companyId, int userId, SaveAccessRightRequestViewModel saveRequestViewModel)
        {
            var requestData = new SaveUserAccessRightRequest { CompanyId = companyId, AccessCodeIds = saveRequestViewModel.AccessCodeIds, AccessCodes = saveRequestViewModel.UserAccessCodes, CompanyAdminId = SessionManager.UserId ?? 0, PublisherIds = saveRequestViewModel.PublisherIds, UserId = userId };
            var companyAccessCodes = AccessRightsService.GetCompanyAccessRightsDataByCompany(companyId);
            var userAccessCodes = new List<UserAccessCode>();
            if (companyAccessCodes.HasItem())
            {
                foreach (var item in companyAccessCodes)
                {
                    var userAccessCode = new UserAccessCode { Id = item.Id, SubSiteId = item.SubSiteId, UserId = userId };
                    if (saveRequestViewModel.UserAccessCodes.HasItem())
                    {
                        var exist = saveRequestViewModel.UserAccessCodes.FirstOrDefault(x => x.Id == item.Id && x.SubSiteId == item.SubSiteId);
                        userAccessCode.IsAccess = exist != null;
                    }
                    if (saveRequestViewModel.Publishers.HasItem())
                    {
                        var publicationInfo = saveRequestViewModel.Publishers.FirstOrDefault(x => x.AccessCodeId == item.Id);
                        if (publicationInfo != null)
                        {
                            userAccessCode.PublisherName = publicationInfo.PublisherName;
                            userAccessCode.PublicationTitleName = publicationInfo.PublicationTitleName;
                        }
                    }
                    userAccessCodes.Add(userAccessCode);
                }
            }
            requestData.AccessCodes = userAccessCodes;
            return requestData;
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
        /// Saves the access right details .
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        private string SaveAccessRightDetails(int? companyId, int? userId, SaveAccessRightRequestViewModel saveRequestViewModel)
        {
            var requestDataInvoice = new SaveAccessRightsDetailRequest { Invoices = saveRequestViewModel.Invoices };
            if (userId.HasValue)
            {
                requestDataInvoice.UserId = userId;
            }
            requestDataInvoice.CompanyId = companyId ?? 0;
            requestDataInvoice.CompanyAdminId = SessionManager.UserId ?? 0;
            requestDataInvoice.PublisherIds = saveRequestViewModel.SelectedPublisherIds;
            return AccessRightsService.SaveAccessRightDetails(requestDataInvoice);
        }

        /// <summary>
        /// Saves for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="saveRequestViewModel">The save request view model.</param>
        /// <returns>
        /// Returns save company access right response
        /// </returns>
        private SaveCompanyAccessRightResponse SaveForCompany(int? companyId, SaveAccessRightRequestViewModel saveRequestViewModel)
        {
            var requestData = new SaveCompanyAccessRightRequest { CompanyId = companyId ?? 0, CompanyAdminId = SessionManager.UserId ?? 0 };
            requestData.AccessCodeIds.AddRange(saveRequestViewModel.AccessCodeIds);
            requestData.PublisherIds.AddRange(saveRequestViewModel.PublisherIds);
            requestData.AccessCodes.AddRange(saveRequestViewModel.CompanyAccessCodes);
            if (requestData.AccessCodes.HasItem())
            {
                foreach (var item in requestData.AccessCodes)
                {
                    item.CompanyId = companyId ?? 0;
                }
            }
            return AccessRightsService.SaveAccessCodesForCompany(requestData);
        }

        /// <summary>
        /// Fills the publication details.
        /// </summary>
        /// <param name="userDeviationAccessCodes">The user deviation access codes.</param>
        /// <param name="publishers">The publishers.</param>
        private static void FillPublicationDetails(IEnumerable<AccessCodeDeviation> userDeviationAccessCodes, ICollection<AccessRightPublicationViewModel> publishers)
        {
            foreach (AccessCodeDeviation item in userDeviationAccessCodes)
            {
                if (publishers.HasItem())
                {
                    var publicationInfo = publishers.FirstOrDefault(x => x.AccessCodeId == item.DeviationCode.Id);
                    if (publicationInfo != null)
                    {
                        item.DeviationCode.PublisherName = publicationInfo.PublisherName;
                        item.DeviationCode.PublicationTitleName = publicationInfo.PublicationTitleName;
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether [is accessible user] [the specified user identifier].
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        private bool IsAccessibleUser(int userId)
        {
            bool isAccessibleUser = false;
            if (IsUserAdmin())
            {
                isAccessibleUser = true;
            }
            else if (IsCompanyAdmin)
            {
                isAccessibleUser = UserManagementService.IsAccessibleUser(SessionManager.UserId, userId);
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

        #endregion
    }
}