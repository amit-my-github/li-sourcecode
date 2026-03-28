using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Settings;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Settings
{
    /// <summary>
    /// Application setting controller class
    /// </summary>
    public class ApplicationSettingController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the application settings.
        /// </summary>
        /// <param name="key">Name of the key.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [HttpGet]
        public IHttpActionResult GetApplicationSetting(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(key)));
            }
            var applicationSettingProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApplicationSettingProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
            var response = applicationSettingProvider.GetApplicationSetting(key);
            return response != null ? (IHttpActionResult)Ok(response) : NotFound();
        }

        #endregion
    }
}