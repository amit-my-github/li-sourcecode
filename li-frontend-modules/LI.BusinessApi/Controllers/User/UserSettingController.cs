using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.User;
using LI.Model.BusinessModel.User;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.User
{
    /// <summary>
    /// User setting controller class
    /// </summary>
    public class UserSettingController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Resets password.
        /// </summary>
        /// <param name="resetPasswordData">The reset password data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ResetPassword(ResetPasswordRequest resetPasswordData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (resetPasswordData != null)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = userManagement.ResetPassword(resetPasswordData);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(resetPasswordData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates user details.
        /// </summary>
        /// <param name="userInformationData">The user detail data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateUserInformation(UpdateUserInformationRequest userInformationData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userInformationData != null)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = userManagement.UpdateUserInformation(userInformationData);
                    return string.IsNullOrWhiteSpace(status) ? NotFound() : (IHttpActionResult)Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userInformationData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets password.
        /// </summary>
        /// <param name="forgotPasswordRequest">The forgot password request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetPassword(ForgotPasswordRequest forgotPasswordRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (forgotPasswordRequest != null)
                {
                    if (string.IsNullOrWhiteSpace(forgotPasswordRequest.Email))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(forgotPasswordRequest.Email)));
                    }
                    if (string.IsNullOrWhiteSpace(forgotPasswordRequest.BaseUrl))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(forgotPasswordRequest.BaseUrl)));
                    }
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.GetPassword(forgotPasswordRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(forgotPasswordRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Generates password.
        /// </summary>
        /// <param name="generatePasswordRequest">The generate password request.</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GeneratePassword(GeneratePasswordRequest generatePasswordRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (generatePasswordRequest != null)
                {
                    if (string.IsNullOrWhiteSpace(generatePasswordRequest.EncryptEmail))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(generatePasswordRequest.EncryptEmail)));
                    }
                    if (string.IsNullOrWhiteSpace(generatePasswordRequest.UniqueId))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(generatePasswordRequest.UniqueId)));
                    }
                    if (generatePasswordRequest.UserId > 0)
                    {
                        var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = userManagement.GeneratePassword(generatePasswordRequest);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(generatePasswordRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(generatePasswordRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user session detail.
        /// </summary>
        /// <param name="userSessionDetailRequest">The user session detail request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetUserSessionDetail(UserSessionDetailRequest userSessionDetailRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userSessionDetailRequest != null)
                {
                    if (userSessionDetailRequest.UserId > 0)
                    {
                        var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var sessionDetail = userDetailProvider.GetUserSessionDetail(userSessionDetailRequest);
                        return Ok(sessionDetail);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userSessionDetailRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userSessionDetailRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets accessible sub sites.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetAccessibleSubSites(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var subSiteManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = subSiteManager.GetAccessibleSitesByUser(userId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the email verification status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetEmailVerificationStatus(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var isEmailVerified = userDetailProvider.GetEmailVerificationStatus(userId);
                    return Ok(isEmailVerified);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user session detail after site selection.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetUserSessionDetailAfterSiteSelection(int userId, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    if (companyId > 0)
                    {
                        var userDetailProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserDetailProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var sessionDetail = userDetailProvider.GetUserSessionDetailAfterSiteSelection(userId, companyId);
                        return Ok(sessionDetail);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user profile.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetUserProfile(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userPreferenceManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = userPreferenceManager.GetUserProfile(userId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the user profile.
        /// </summary>
        /// <param name="updateUserProfileRequest">The update user profile request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateUserProfile(UpdateUserProfileRequest updateUserProfileRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (updateUserProfileRequest != null)
                {
                    if (updateUserProfileRequest.UserId > 0)
                    {
                        var userPreferenceManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var response = userPreferenceManager.Update(updateUserProfileRequest);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(updateUserProfileRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(updateUserProfileRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the user email.
        /// </summary>
        /// <param name="emailVerificationRequest">The email verification request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateUserEmail(EmailVerificationRequest emailVerificationRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (emailVerificationRequest != null)
                {
                    if (emailVerificationRequest.UserId > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(emailVerificationRequest.Email))
                        {
                            var userPreferenceManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            var response = userPreferenceManager.UpdateUserEmail(emailVerificationRequest);
                            return Ok(response);
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(emailVerificationRequest.Email)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(emailVerificationRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(emailVerificationRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="changePasswordRequest">The change password request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ChangePassword(ChangePasswordRequest changePasswordRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (changePasswordRequest != null)
                {
                    if (changePasswordRequest.UserId > 0)
                    {
                        var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var userStatus = userManagement.ChangePassword(changePasswordRequest);
                        return Ok(userStatus);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(changePasswordRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(changePasswordRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateLastActivity(UpdateUserStatusRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (requestData.UserId > 0)
                    {
                        var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        userManagement.UpdateLastActivity(requestData);
                        return Ok();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(requestData.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetLastActivity(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.GetLastActivity(userId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the user terms and conditions status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns I HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetUserTermsAndConditionsStatus(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.GetUserTermsAndConditionsStatus(userId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the account validation mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendAccountValidationMail(AccountValidationMailRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (!string.IsNullOrWhiteSpace(request.Email))
                    {
                        var accountValidator = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccountValidator>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var status = accountValidator.SendAccountValidationMail(request);
                        return Ok(status);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request.Email)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Verifies the generate password link.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult Verify(int userId, string token)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(token)));
                }
                if (userId > 0)
                {
                    var generatePasswordLinkVerification = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IGeneratePasswordLinkVerification>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = generatePasswordLinkVerification.Verify(userId, token);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the email by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetEmailByUserId(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = userManagement.GetEmailByActiveUserId(userId); 
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sets as valid user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SetAsValidUser([FromBody] int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var accountValidator = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccountValidator>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = accountValidator.SetAsValidUser(userId);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
