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
    /// Automatic login token controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public class AutoLoginTokenController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return status of authorization</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult IsAuthorized([FromBody]int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var autoLoginTokenProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoLoginTokenProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(autoLoginTokenProvider.IsAuthorized(userId)); 
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Verifies the specified user identifier and update first log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return status of authorized user with email address</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult VerifyAndUpdateFirstLogOn([FromBody] int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var autoLoginTokenProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoLoginTokenProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    return Ok(autoLoginTokenProvider.VerifyAndUpdateFirstLogOn(userId));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <param name="autoLoginTokenRequest">The automatic login token request.</param>
        /// <returns>
        /// Returns auto login token response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [HttpPost]
        public IHttpActionResult GenerateToken(AutoLoginTokenRequest autoLoginTokenRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (autoLoginTokenRequest != null)
                {
                    if (autoLoginTokenRequest.ReferencedUserId > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(autoLoginTokenRequest.EmailAddress))
                        {
                            var autoLoginTokenManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoLoginTokenManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            return Ok(autoLoginTokenManager.GenerateToken(autoLoginTokenRequest));
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(autoLoginTokenRequest.EmailAddress)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(autoLoginTokenRequest.ReferencedUserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(autoLoginTokenRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
