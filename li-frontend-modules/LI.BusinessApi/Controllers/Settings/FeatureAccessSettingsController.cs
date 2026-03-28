using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Settings;
using LI.Model.BusinessModel.Settings;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Settings
{
    /// <summary>
    /// Feature access setting controller class
    /// </summary>
    public class FeatureAccessSettingsController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the features list.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetFeatures()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var featureAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = featureAccessSetting.GetFeatures();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the feature access.
        /// </summary>
        /// <param name="featureSettingContent">Content of the feature setting.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveFeatureAccess(FeatureAccessSettingData featureSettingContent)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (featureSettingContent == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureSettingContent)));
                }
                var featuresAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = featuresAccessSetting.SaveFeatureAccess(featureSettingContent);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the companies by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCompaniesByFeatureId(long featureId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (featureId > 0)
                {
                    var featureAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = featureAccessSetting.GetCompaniesByFeatureId(featureId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the users by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetUsersByFeatureId(long featureId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (featureId > 0)
                {
                    var featureAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = featureAccessSetting.GetUsersByFeatureId(featureId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the roles by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetRolesByFeatureId(long featureId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (featureId > 0)
                {
                    var featureAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = featureAccessSetting.GetRolesByFeatureId(featureId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the feature access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult DeleteFeatureAccess(long id, string type)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (id > 0)
                {
                    var featureAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = featureAccessSetting.DeleteFeatureAccess(id, type);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(id)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the feature company access.
        /// </summary>
        /// <param name="featureCompanyAccessData">The feature company access data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveFeatureCompanyAccess(FeatureCompanyAccessData featureCompanyAccessData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (featureCompanyAccessData == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureCompanyAccessData)));
                }
                var featuresAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = featuresAccessSetting.SaveFeatureCompanyAccess(featureCompanyAccessData);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccessData">The feature user access data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveFeatureUserAccess(FeatureUserAccessData featureUserAccessData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (featureUserAccessData == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureUserAccessData)));
                }
                var featuresAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = featuresAccessSetting.SaveFeatureUserAccess(featureUserAccessData);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the feature role access.
        /// </summary>
        /// <param name="featureRoleAccessData">The feature role access data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveFeatureRoleAccess(FeatureRoleAccessData featureRoleAccessData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (featureRoleAccessData == null)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureRoleAccessData)));
                }
                var featuresAccessSetting = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessSettings>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = featuresAccessSetting.SaveFeatureRoleAccess(featureRoleAccessData);
                return string.IsNullOrWhiteSpace(response) ? (IHttpActionResult)NotFound() : Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether the specified feature is enable for specfied user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsEnable(int userId, string featureCode)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(featureCode))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureCode)));
                }
                if (userId > 0)
                {
                    var featuresAccessProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = featuresAccessProvider.IsEnable(userId, featureCode);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether feature is enable for all users.
        /// </summary>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// Return response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult IsFeatureEnableForAllUsers(string featureCode)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (string.IsNullOrWhiteSpace(featureCode))
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(featureCode)));
                }
                var featuresAccessProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFeatureAccessProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = featuresAccessProvider.IsFeatureEnableForAllUsers(featureCode);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}