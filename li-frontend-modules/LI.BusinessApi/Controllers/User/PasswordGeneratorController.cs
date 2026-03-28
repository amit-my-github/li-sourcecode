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
    /// Generate password controller class
    /// </summary>
    public class PasswordGeneratorController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Generates the specified password request.
        /// </summary>
        /// <param name="passwordRequest">The password request.</param>
        /// <returns>Generate password, change it and return password response.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Generate(PasswordRequest passwordRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (passwordRequest == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, "passwordRequest"));
                }
                var passwordGenerator = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPasswordGenerator>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = passwordGenerator.Generate(passwordRequest);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
