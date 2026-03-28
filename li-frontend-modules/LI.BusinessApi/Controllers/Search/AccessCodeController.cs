using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Search.Source;
using StructureMap;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Search
{
    /// <summary>
    /// Access code controller class
    /// </summary>
    public class AccessCodeController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAccessCodes()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodes = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeList>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = accessCodes.GetAccessCodes();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
