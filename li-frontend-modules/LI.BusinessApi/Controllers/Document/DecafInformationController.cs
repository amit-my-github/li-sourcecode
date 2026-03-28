using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Document.Decaf;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Documents;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Document
{
    /// <summary>
    /// Decaf information controller class.
    /// </summary>
    public class DecafInformationController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <param name="decafRequest">The decaf request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetDecafInformation(DecafRequest decafRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (decafRequest != null)
                {
                    var decafProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<DecafProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = decafProvider.GetDecafInformation(decafRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(decafRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
