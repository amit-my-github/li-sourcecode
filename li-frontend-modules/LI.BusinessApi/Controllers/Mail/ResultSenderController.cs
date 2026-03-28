using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Mail;
using LI.Model.BusinessModel.Search;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Mail
{
    /// <summary>
    /// Result sender controller class
    /// </summary>
    /// <seealso cref="ApiController" />
    public class ResultSenderController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Sends the specified email with results.
        /// </summary>
        /// <param name="emailSearchRequest">The email search request.</param>
        /// <returns>
        /// Returns the status of sending result email.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Send(EmailSearchResultRequest emailSearchRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (emailSearchRequest != null)
                {
                    var resultSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IResultSender>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = resultSender.Send(emailSearchRequest);
                    return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(emailSearchRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
