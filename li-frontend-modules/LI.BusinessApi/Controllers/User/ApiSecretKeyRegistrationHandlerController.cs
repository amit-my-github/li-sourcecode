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
    /// Api secret key registration handler controller class
    /// </summary>
    public class ApiSecretKeyRegistrationHandlerController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Generates the API key.
        /// </summary>
        /// <param name="apiKeyRequest">The API key request.</param>
        /// <returns>Generate api secret key and return api key response.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GenerateApiKey(ApiKeyRequest apiKeyRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (apiKeyRequest == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(apiKeyRequest)));
                }
                var apiSecretKeyRegistrationHandler = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApiSecretKeyRegistrationHandler>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = apiSecretKeyRegistrationHandler.GenerateApiKey(apiKeyRequest);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
