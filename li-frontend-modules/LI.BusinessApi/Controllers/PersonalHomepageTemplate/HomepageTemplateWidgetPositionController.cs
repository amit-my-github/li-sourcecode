using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.Core.Extensions;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.PersonalHomepageTemplate
{
    /// <summary>
    /// HomepageTemplate WidgetPositionController class
    /// </summary>
    /// <seealso cref="ApiController" />
    public class HomepageTemplateWidgetPositionController : BaseApiController
    {
        /// <summary>
        /// Gets the homepage layout columns by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template layout</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetHomepageLayoutColumnsByTemplateId(int templateId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (templateId > 0)
                {
                    var homepageTemplateManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateWidgetPositionManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = homepageTemplateManager.GetHomepageLayoutColumnsByTemplateId(templateId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(templateId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template collection of details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetHomepageWidgetsPositionByTemplateId(int templateId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (templateId > 0)
                {
                    var homepageWidgetPositionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateWidgetPositionManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var homepageWidgetsPosition = homepageWidgetPositionManager.GetHomepageWidgetsPositionByTemplateId(templateId);
                    return homepageWidgetsPosition.HasItem() ? (IHttpActionResult)Ok(homepageWidgetsPosition) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(templateId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveWidgetsPosition(ConfigureTemplateWidgetsPositionRequest configureWidgetsPositionRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (configureWidgetsPositionRequest != null)
                {
                    if (configureWidgetsPositionRequest.TemplateId > 0)
                    {
                        if (configureWidgetsPositionRequest.HomepageTemplateWidgetsPosition.HasItem())
                        {
                            var homepageWidgetPositionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageTemplateWidgetPositionManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            homepageWidgetPositionManager.SaveWidgetsPosition(configureWidgetsPositionRequest);
                            return Ok();
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(configureWidgetsPositionRequest.HomepageTemplateWidgetsPosition)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(configureWidgetsPositionRequest.HomepageTemplateWidgetsPosition)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(configureWidgetsPositionRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
