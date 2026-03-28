using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Mail;
using LI.Model.BusinessModel.Mail;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Mail
{
    /// <summary>
    /// Email placeholder controller class.
    /// </summary>
    public class EmailPlaceholderManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the fixed email placeholder.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="subSiteId">The subSite identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetFixedEmailPlaceholders(int startOffset, int? subSiteId, string cultureCode)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (startOffset < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(startOffset)));
                }
                var emailPlaceholderListProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IEmailPlaceholderListProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = emailPlaceholderListProvider.GetFixedEmailPlaceholders(startOffset, subSiteId, cultureCode);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the fixed email placeholder data.
        /// </summary>
        /// <param name="placeholder">The placeholder data.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveFixedEmailPlaceholder(EmailPlaceholder placeholder)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (placeholder == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(placeholder)));
                }
                var emailPlaceholderManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IEmailPlaceholderManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = emailPlaceholderManagement.SaveFixedEmailPlaceholder(placeholder);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the email placeholder based on identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetEmailPlaceholder(int id)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id < 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(id)));
                }
                var emailPlaceholderManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IEmailPlaceholderManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = emailPlaceholderManagement.GetEmailPlaceholder(id);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
