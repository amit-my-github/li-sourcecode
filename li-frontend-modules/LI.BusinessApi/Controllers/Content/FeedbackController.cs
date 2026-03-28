using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Helpdesk;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Content;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Content
{
    /// <summary>
    /// Feedback controller class
    /// </summary>
    public class FeedbackController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="contentSiteCode">The content site code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetContent(string contentSiteCode, int? companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (!string.IsNullOrWhiteSpace(contentSiteCode))
                {
                    var contentProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var content = contentProvider.GetFeedbackContent(contentSiteCode, companyId);
                    return Ok(content);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(contentSiteCode)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the feedback.
        /// </summary>
        /// <param name="feedbackData">The feedback data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendFeedback(Feedback feedbackData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (feedbackData != null)
                {
                    var feedbackReceiver = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeedbackReceiver>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    feedbackReceiver.SendFeedback(feedbackData);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(feedbackData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}