using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Extensions;
using LI.Model.BusinessModel.PersonalHomepage;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.PersonalHomepage
{
    /// <summary>
    /// Homepage widget position controller class
    /// </summary>
    public class HomepageWidgetPositionController: BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the homepage widgets position by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetHomepageWidgetsPositionByUserId(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var homepageWidgetPositionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageWidgetPositionManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var homepageWidgetsPosition = homepageWidgetPositionManager.GetHomepageWidgetsPositionByUserId(userId);
                    return homepageWidgetsPosition.HasItem() ? (IHttpActionResult)Ok(homepageWidgetsPosition) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the homepage layout by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetHomepageLayoutByUserId(int userId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var homepageWidgetPositionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageWidgetPositionManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = homepageWidgetPositionManager.GetHomepageLayoutByUserId(userId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the widgets position.
        /// </summary>
        /// <param name="configureWidgetsPositionRequest">The configure widgets position request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveWidgetsPosition(ConfigureWidgetsPositionRequest configureWidgetsPositionRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (configureWidgetsPositionRequest != null)
                {
                    if (configureWidgetsPositionRequest.UserId > 0)
                    {
                        if (configureWidgetsPositionRequest.HomepageWidgetsPosition.HasItem())
                        {
                            var homepageWidgetPositionManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageWidgetPositionManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                            homepageWidgetPositionManager.SaveWidgetsPosition(configureWidgetsPositionRequest);
                            return Ok();
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(configureWidgetsPositionRequest.HomepageWidgetsPosition)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(configureWidgetsPositionRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(configureWidgetsPositionRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
