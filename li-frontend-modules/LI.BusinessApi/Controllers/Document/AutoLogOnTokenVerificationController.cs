using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Document
{
    /// <summary>
    /// Auto log on token verification controller
    /// </summary>
    /// <seealso cref="ApiController" />
    public class AutoLogOnTokenVerificationController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Verifies the specified automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns auto log on token verification response.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Verify([FromBody] int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var autoLogOnTokenVerification = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoLogOnTokenVerification>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = autoLogOnTokenVerification.Verify(userId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        } 
        
        #endregion
    }
}
