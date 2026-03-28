using LI.Core.Common.RegularExpressions;
using LI.Resources.Localization;
using LI.WebApi.Core.Attributes;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Filters;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.User;
using LI.WebApi.Models.Version2.User;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;

namespace LI.WebApi.Controllers.Version2.User
{
    /// <summary>
    /// User v2 controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    [RoutePrefix(ApiVersion.Version2 + "/user")]
    [DefaultAuthorization]
    public class UserV2Controller : BaseApiController
    {
        #region Member variables

        /// <summary>
        /// The automatic login token service
        /// </summary>
        private IAutoLoginTokenService _autoLoginTokenService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the automatic login token service.
        /// </summary>
        /// <value>
        /// The automatic login token service.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public IAutoLoginTokenService AutoLoginTokenService
        {
            [ExcludeFromCodeCoverage]
            get
            {
                if (_autoLoginTokenService == null)
                {
                    _autoLoginTokenService = ObjectFactory.Container.GetInstance<IAutoLoginTokenService>();
                }
                _autoLoginTokenService.Controller = this;
                return _autoLoginTokenService;
            }
            set => _autoLoginTokenService = value;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the automatic login token.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns get auto login token response.
        /// </returns>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [HttpPost]
        [Route("token/generate")]
        [ResponseType(typeof(AutoLoginTokenResponse))]
        public IHttpActionResult GetAutoLoginToken([FromBody] string emailAddress)
        {
            var emailRegex = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (string.IsNullOrWhiteSpace(emailAddress) || !emailRegex.IsMatch(emailAddress))
            {
                return new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.BadRequest, new ValidationError { Message = TextResourceManager.GetResource(TextResourceKeys.UserAutoLoginEmailAddressNotValid, CultureCode) }));
            }

            var authorizationMessage = AutoLoginTokenService.IsAuthorized();
            return !string.IsNullOrWhiteSpace(authorizationMessage)
                ? new ResponseMessageResult(ActionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError { Message = authorizationMessage }))
                : (IHttpActionResult)Ok(AutoLoginTokenService.GenerateToken(emailAddress));
        }

        #endregion

    }
}