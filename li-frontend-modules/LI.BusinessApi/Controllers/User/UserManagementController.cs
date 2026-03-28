using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.User;
using LI.Core.Extensions;
using LI.Model.BusinessModel.User;
using StructureMap;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.User
{
    /// <summary>
    /// User management controller class
    /// </summary>
    public class UserManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Verifies the email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns I HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult VerifyEmailAddress(int userId, string emailAddress)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.VerifyEmailAddress(userId, emailAddress);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Registers the user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RegisterUser(RegistrationRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (!string.IsNullOrWhiteSpace(requestData.Email))
                    {
                        var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = userManagement.RegisterUser(requestData);
                        return string.IsNullOrWhiteSpace(response.ResponseStatus) ? NotFound() : (IHttpActionResult)Ok(response.ResponseStatus);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(requestData.Email)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Confirms the registration.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ConfirmRegistration(ConfirmRegistrationRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (requestData.UserId > 0)
                    {
                        var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var status = userManagement.ConfirmRegistration(requestData);
                        return string.IsNullOrWhiteSpace(status) ? NotFound() : (IHttpActionResult)Ok(status);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user identifier by email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserIdByEmail(string email)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(email))
                {
                    var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var userId = userDetailProvider.GetUserIdByEmail(email);
                    return userId > 0 ? (IHttpActionResult)Ok(userId) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(email)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user and department list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetUserAndDepartmentList(string searchText, int userId, string dossierType)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
                }
                var userAndDepartmentAutoComplete = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserAndDepartmentAutoComplete>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var userItem = userAndDepartmentAutoComplete.GetUserAndDepartmentAutoCompleteList(searchText, userId, dossierType);
                return userItem != null ? (IHttpActionResult)Ok(userItem) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Validate the bulk users list
        /// </summary>
        /// <param name="requestData">The Request data .</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetValidatedUsers(ValidateUserEmailsRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (requestData.UserId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.UserId)));
                    }
                    var userAndDepartmentAutoComplete = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDepartmentAutoComplete>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var userItem = userAndDepartmentAutoComplete.GetValidateBulkUserList(requestData.UserId, requestData.UserEmails);
                    return userItem != null ? (IHttpActionResult)Ok(userItem) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Ssoes the user password generation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult SsoUserPasswordGeneration(int userId, string password)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(password))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(password)));
                }
                if (userId > 0)
                {
                    var passwordGenerator = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPasswordGenerator>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    passwordGenerator.SsoUserPasswordGeneration(userId, password);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Gets the user role assignments.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="loggedInUserId">The login user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserRoleAssignments(int companyId, int userId, int loggedInUserId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    if (loggedInUserId > 0)
                    {
                        if (companyId > 0)
                        {
                            var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            var isAllowed = userManagement.CheckUsersBelongToSelectedCompany(companyId, userId.ToString(CultureInfo.InvariantCulture));
                            if (isAllowed)
                            {
                                var userRoleManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserRoleManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                                var userRoleDetail = userRoleManagement.GetUserRoleAssignments(userId, loggedInUserId);
                                return userRoleDetail != null ? (IHttpActionResult)Ok(userRoleDetail) : NotFound();
                            }
                            return BadRequest(CustomResponseMessage.InvalidRequest);
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(loggedInUserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user name and company name by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetNameAndCompanyNameById(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var userData = userManagement.GetNameAndCompanyNameById(userId);
                    return userData != null ? (IHttpActionResult)Ok(userData) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the role assignment details.
        /// </summary>
        /// <param name="userRoleAssignmentRequest">The user role assignment request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveRoleAssignmentDetails(UserRoleAssignmentRequest userRoleAssignmentRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userRoleAssignmentRequest != null)
                {
                    if (userRoleAssignmentRequest.UserId > 0)
                    {
                        if (userRoleAssignmentRequest.CompanyId > 0)
                        {
                            var userLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            var isSaveAllowed = userLogic.CheckUsersBelongToSelectedCompany(userRoleAssignmentRequest.CompanyId, userRoleAssignmentRequest.UserId.ToString(CultureInfo.InvariantCulture));
                            if (isSaveAllowed)
                            {
                                var userRoleManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserRoleManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                                var userItem = userRoleManagement.Save(userRoleAssignmentRequest);
                                return !string.IsNullOrWhiteSpace(userItem) ? (IHttpActionResult)Ok(userItem) : NotFound();
                            }
                            return BadRequest(CustomResponseMessage.InvalidRequest);
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userRoleAssignmentRequest.CompanyId)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userRoleAssignmentRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userRoleAssignmentRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Gets the user counts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserCounts(int companyId, int currentLoggedInUserId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (currentLoggedInUserId > 0)
                {
                    if (companyId > 0)
                    {
                        var userLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = userLogic.GetUserCounts(companyId, currentLoggedInUserId);
                        return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(currentLoggedInUserId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetUsers(UserListRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var userLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userLogic.GetUsers(requestData);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(UserListRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var userDetails = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userDetails.Export(requestData);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="activateUserRequest">The activate user request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ActivateUsers(ActivateUserRequest activateUserRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (activateUserRequest == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(activateUserRequest)));
                }
                var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userManagement.ActivateUsers(activateUserRequest);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the emails by user ids.
        /// </summary>
        /// <param name="groupEmailRequest">The group email request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetEmailsByUserIds(GroupEmailRequest groupEmailRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (groupEmailRequest != null)
                {
                    if (groupEmailRequest.UserIds != null && groupEmailRequest.UserIds.Count > 0)
                    {
                        var userListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = userListProvider.GetEmailsByUserIds(groupEmailRequest);
                        return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(groupEmailRequest.UserIds)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(groupEmailRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Moves the users.
        /// </summary>
        /// <param name="moveUserRequest">The move user request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult MoveUsers(MoveUserRequest moveUserRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (moveUserRequest == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(moveUserRequest)));
                }
                var moveUserManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IMoveUserManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = moveUserManager.MoveUsers(moveUserRequest);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the admin and dossier details.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetAdminAndDossierDetails(RemoveUserRequest removeUserRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (removeUserRequest != null)
                {
                    if (removeUserRequest.UserIds != null && removeUserRequest.UserIds.Count > 0)
                    {
                        if (removeUserRequest.CompanyId > 0)
                        {
                            var userLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IRemoveUserManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            var response = userLogic.GetAdminAndDossierDetails(removeUserRequest);
                            return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(removeUserRequest.CompanyId)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(removeUserRequest.UserIds)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(removeUserRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Removes the users.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RemoveUsers(RemoveUserRequest removeUserRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (removeUserRequest == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(removeUserRequest)));
                }
                var removeUserManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IRemoveUserManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = removeUserManager.RemoveUsers(removeUserRequest);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the user unique identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteUserGuid(ICollection<int> userIds)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userIds != null && userIds.HasItem() && userIds.Count > 0)
                {
                    var userLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = userLogic.DeleteUserGuid(userIds);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userIds)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user details data.
        /// </summary>
        /// <param name="userId">The comapny identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult UserDetails(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userDetailLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userDetailLogic.UserDetails(userId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>Return operation status.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Update(UserDetails userDetails)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userDetails == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userDetails)));
                }
                var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userManagement.Update(userDetails);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Adds the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>Return operation status.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Add(UserDetails userDetails)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userDetails == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userDetails)));
                }
                var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userManagement.Add(userDetails);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Gets the default detail for new user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return basic information when new user is created.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDefaultDetailForNewUser(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var userDetailLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userDetailLogic.GetDefaultDetailForNewUser(companyId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the departments by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDepartmentsByCompanyId(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var userLogic = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var userItem = userLogic.GetDepartmentsByCompanyId(companyId);
                    return userItem != null ? (IHttpActionResult)Ok(userItem) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether is valid edit the specified logged in user identifier.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return true if loggedin user's companyid and edit user company id are same else return false</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsAccessibleUser(int? loggedInUserId, int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (loggedInUserId.HasValue && loggedInUserId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(loggedInUserId)));
                }
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.IsAccessibleUser(loggedInUserId, userId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets all company users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetAllCompanyUsers(UserListRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var userListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userListProvider.GetAllCompanyUsers(requestData);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetEmailsForAllCompanyAdmin()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var userListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userListProvider.GetEmailsForAllCompanyAdmin();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();

            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the emails for user mailing.
        /// </summary>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetEmailsForUserMailing()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var userListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userListProvider.GetEmailsForUserMailing();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the import users.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>Returns HTTP action result.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetImportUsers(ImportUserRequest importUserRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (importUserRequest != null)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.CheckUserImport(importUserRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(importUserRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Adds the users.
        /// </summary>
        /// <param name="importUsers">The import users.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult AddUsers(ImportUserRequest importUsers)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (importUsers == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(importUsers)));
                }
                var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userManagement.AddUsers(importUsers);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the users for change ownership.
        /// </summary>
        /// <param name="autoCompleteUserRequest">The automatic complete user request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetUsersForChangeOwnership(AutoCompleteUserRequest autoCompleteUserRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (autoCompleteUserRequest == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(autoCompleteUserRequest)));
                }
                var removeUserManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IRemoveUserManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = removeUserManager.GetUsersForChangeOwnership(autoCompleteUserRequest);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAllRoles()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var userRoleManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserRoleManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var userRoleDetail = userRoleManagement.GetAllRoles();
                return userRoleDetail != null ? (IHttpActionResult)Ok(userRoleDetail) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserAutoCompleteListForFeatureAccess(string searchText, int companyId, int featureId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    if (featureId > 0)
                    {
                        var userListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = userListProvider.GetUserAutoCompleteListForFeatureAccess(searchText, companyId, featureId);
                        return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(featureId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the email contacts which was used by user recently.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email contacts which was used by user recently.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetEmailContacts(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var emailContacts = userDetailProvider.GetEmailContacts(userId);
                    return Ok(emailContacts);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the given user id is valid.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsValidUser(int userId, string identity)
        {
            // NO MORE USED IN NEW .NET WEBSIET
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var isValidUser = userManagement.IsValidUser(userId, identity);
                    return Ok(isValidUser);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the specified user identifier has valid automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsValidAutoLogOnToken(int userId, string autoLogOnKey)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var isValidUser = userManagement.IsValidAutoLogOnToken(userId, autoLogOnKey);
                    return Ok(isValidUser);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the alternative user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetAlternativeUserId(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var isValidUser = userManagement.GetAlternativeUserId(userId);
                    return Ok(isValidUser);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user unique identifier by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserUniqueIdById(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var userUniqueId = userManagement.GetUserUniqueIdById(userId);
                    return Ok(userUniqueId);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the given automatic log on key is valid.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsValidAutoLogOnKey(int userId, string autoLogOnKey)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var isValidUser = userManagement.IsValidAutoLogOnKey(userId, autoLogOnKey);
                    return Ok(isValidUser);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user automatic log on key by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserAutoLogOnKeyById(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var autoLogOnKey = userManagement.GetUserAutoLogOnKeyById(userId);
                    return Ok(autoLogOnKey);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="emailToUsersRequest">The email to users request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult SendMail(EmailToUsersRequest emailToUsersRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (emailToUsersRequest == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(emailToUsersRequest)));
                }
                var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userManagement.SendMail(emailToUsersRequest);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Adds the multiple session prevention token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult AddMultipleSessionsPreventionToken(MultipleSessionsPreventionTokenRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
                }
                var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userManagement.AddMultipleSessionsPreventionToken(request);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Removes the multiple sessions token cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RemoveMultipleSessionsTokenCache([FromBody] int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    userManagement.RemoveMultipleSessionsTokenCache(userId);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Gets the multiple session prevention token.    
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetMultipleSessionsPreventionToken(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var autoLogOnKey = userManagement.GetMultipleSessionsPreventionToken(userId);
                    return Ok(autoLogOnKey);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user disciplines.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUserDisciplines()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var userDisciplineProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDisciplineProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = userDisciplineProvider.GetUserDisciplines();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RegisterAsTeacher(RegisterAsTeacherRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.RegisterAsTeacher(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the pending alumni company move request status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetPendingAlumniCompanyMoveRequestStatus(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var alumniUserMoveQueueManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlumniUserMoveQueueManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(alumniUserMoveQueueManager.GetPendingRequestStatus(userId));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether alumni company exist.
        /// </summary>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsAlumniCompanyExist()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var alumniUserMoveQueueManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlumniUserMoveQueueManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                return Ok(alumniUserMoveQueueManager.IsAlumniCompanyExist());
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the specified email address exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsEmailAddressExist(int userId, string emailAddress)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    if (!string.IsNullOrWhiteSpace(emailAddress))
                    {
                        var alumniUserMoveQueueManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlumniUserMoveQueueManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        return Ok(alumniUserMoveQueueManager.IsEmailAddressExist(userId, emailAddress));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(emailAddress)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Moves to alumni company.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult MoveToAlumniCompany(MoveToAlumniCompanyRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var alumniUserMoveQueueManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlumniUserMoveQueueManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(alumniUserMoveQueueManager.MoveToAlumniCompany(request));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Validates the move to alumni company request.
        /// </summary>
        /// <param name="queueId">The queue identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ValidateMoveToAlumniCompanyRequest([FromBody] long queueId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var alumniUserMoveQueueManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlumniUserMoveQueueManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                return Ok(alumniUserMoveQueueManager.Validate(queueId));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the specified user identifier is teacher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsTeacher(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var isTeacher = userDetailProvider.IsTeacher(userId);
                    return Ok(isTeacher);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Cancels the move to alumni company request.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult CancelMoveToAlumniCompanyRequest([FromBody] int id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var alumniUserMoveQueueManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlumniUserMoveQueueManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(alumniUserMoveQueueManager.CancelMoveToAlumniCompany(id));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult DeleteRecentEmailAddress(int userId, string email)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0 && !string.IsNullOrWhiteSpace(email))
                {
                    var userEmailHistoryManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserEmailHistoryManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userEmailHistoryManager.DeleteRecentEmailAddress(userId, email);
                    return string.IsNullOrWhiteSpace(response) ? NotFound() : (IHttpActionResult)Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}