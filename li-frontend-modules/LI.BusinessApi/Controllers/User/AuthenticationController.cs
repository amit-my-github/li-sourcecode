using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.User;
using LI.Model.BusinessModel.User;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.User
{
    /// <summary>
    /// Authentication controller class
    /// </summary>
    public class AuthenticationController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Forces log off.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult ForceLogOff(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var userStatusHandler = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserStatusHandler>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    userStatusHandler.ForceLogOff(userId);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Processes log off stuff.
        /// </summary>
        /// <param name="logOffRequest">The log off request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ProcessLogOffStuff(LogOffRequest logOffRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (logOffRequest != null)
                {
                    if (logOffRequest.UserId > 0)
                    {
                        var userStatusHandler = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserStatusHandler>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var response = userStatusHandler.ProcessLogOffStuff(logOffRequest);
                        return Ok(response);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(logOffRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(logOffRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// The Sso authentication by ip addresses.
        /// </summary>
        /// <param name="ipAddresses">The ip addresses.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SsoAuthenticationByIpAddresses(ICollection<string> ipAddresses)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (ipAddresses != null)
                {
                    var authenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var ssoAuthenticationResponse = authenticationManager.SsoAuthenticationByIpAddresses(ipAddresses);
                    return ssoAuthenticationResponse != null ? (IHttpActionResult)Ok(ssoAuthenticationResponse) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(ipAddresses)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// The Sso authentication by email address.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SsoAuthenticationByEmailAddress([FromBody] string email)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(email))
                {
                    var authenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var ssoAuthenticationResponse = authenticationManager.SsoAuthenticationByEmailAddress(email);
                    return ssoAuthenticationResponse != null ? (IHttpActionResult)Ok(ssoAuthenticationResponse) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(email)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sso authentication.
        /// </summary>
        /// <param name="ssoAuthenticationRequest">The object sso authentication request.</param>
        /// <returns>
        /// Returns  HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SsoAuthentication(SsoAuthenticationRequest ssoAuthenticationRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (ssoAuthenticationRequest != null)
                {
                    var ssoAuthenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISsoAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var ssoAuthenticationResponse = ssoAuthenticationManager.Authenticate(ssoAuthenticationRequest);
                    return ssoAuthenticationResponse != null ? (IHttpActionResult)Ok(ssoAuthenticationResponse) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(ssoAuthenticationRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Authenticates the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult AuthenticateAutoLogOn(AutoLogOnAuthenticationRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var authenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = authenticationManager.AuthenticateAutoLogOn(request);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Authenticates publisher sso.
        /// </summary>
        /// <param name="authenticatePublisherSsoRequest">The authenticate publisher sso request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult AuthenticatePublisherSso(AuthenticatePublisherSsoRequest authenticatePublisherSsoRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (authenticatePublisherSsoRequest != null)
                {
                    var publisherSsoAuthenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherSsoAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = publisherSsoAuthenticationManager.Authenticate(authenticatePublisherSsoRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(authenticatePublisherSsoRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Processes the automatic log on.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ProcessAutoLogOn(AutoLogOnRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var authenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = authenticationManager.ProcessAutoLogOn(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Authenticate user.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Authenticate(AuthenticationRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var authenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(authenticationManager.Authenticate(request));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));

            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Checks the sso configuration.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult CheckSsoConfiguration(SsoConfigurationCheckRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var authenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = authenticationManager.CheckSsoConfiguration(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// APIs the user authentication.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult IsValidApiUser(ApiUserAuthenticationRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    if (string.IsNullOrWhiteSpace(request.ClientId))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(request.ClientId)));
                    }
                    if (string.IsNullOrWhiteSpace(request.ClientSecret))
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueCannotBeNull, nameof(request.ClientSecret)));
                    }
                    var apiUserAuthentication = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApiUserAuthentication>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = apiUserAuthentication.IsValid(request, DateTime.Now);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the API user detail.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetApiUserDetail(string clientId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(clientId))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(clientId)));
                }
                var apiUserAuthentication = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApiUserAuthentication>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var user = apiUserAuthentication.GetApiUserDetail(clientId);
                return user != null ? (IHttpActionResult)Ok(user) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sso authentication by URL code.
        /// </summary>
        /// <param name="urlCode">The URL code.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SsoAuthenticationByUrlCode([FromBody] string urlCode)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(urlCode))
                {
                    var authenticationManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var ssoAuthenticationResponse = authenticationManager.SsoAuthenticationByUrlCode(urlCode);
                    return ssoAuthenticationResponse != null ? (IHttpActionResult)Ok(ssoAuthenticationResponse) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(urlCode)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
