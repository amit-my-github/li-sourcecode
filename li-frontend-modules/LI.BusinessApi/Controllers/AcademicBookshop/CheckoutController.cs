using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.AcademicBookshop
{
    /// <summary>
    /// Checkout controller class
    /// </summary>
    public class CheckoutController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Logs the checkout details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult LogCheckoutDetails(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var checkoutLogger = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICheckoutLogger>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    checkoutLogger.LogCheckoutDetails(userId);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}