using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepage;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.PersonalHomepage
{
    /// <summary>
    /// Custom filter widget manager controller class
    /// </summary>
    public class CustomFilterWidgetManagerController : BaseApiController
    {

        /// <summary>
        /// Gets the add to homepage custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns i HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAddToHomepageCustomFilters(int userId, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                if (userId > 0)
                {
                    var customFilterWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var customFilters = customFilterWidgetManager.GetCustomFiltersToAddOnHomepage(userId, companyId);
                    return customFilters != null ? (IHttpActionResult)Ok(customFilters) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines whether is added customFilter on homepage the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// return response is added customfilter on homepage
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult CheckCustomFiltersAddOnHomepage(AddCustomFilterOnHomepageRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var customFilterWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = customFilterWidgetManager.CheckCustomFiltersAddOnHomepage(requestData);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Adds the custom filter on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult AddCustomFilterOnHomepage(AddCustomFilterOnHomepageRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (requestData.CustomFilterIds == null || requestData.CustomFilterIds.Count == 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.CustomFilterIds)));
                    }
                    if (requestData.CompanyId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.CompanyId)));
                    }
                    if (requestData.UserId > 0)
                    {
                        var customFilterWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var status = customFilterWidgetManager.AddCustomFilterOnHomepage(requestData);
                        return Ok(status);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the custom filters for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetCustomFiltersForHomepage(int userId, int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                if (userId > 0)
                {
                    var customFilterWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var customFilters = customFilterWidgetManager.GetCustomFiltersForHomepage(userId, companyId);
                    return customFilters != null ? (IHttpActionResult)Ok(customFilters) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Changes the pinned homepage custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns i HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ChangePinnedCustomFilterStatusOfPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (requestData.UserId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.UserId)));
                    }
                    if (requestData.CompanyId <= 0)
                    {
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.CompanyId)));
                    }
                    if (requestData.AwarenessId > 0)
                    {
                        var customFilterWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var status = customFilterWidgetManager.ChangePinnedCustomFilterStatusOfPersonalHomepage(requestData);
                        return Ok(status);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(requestData.AwarenessId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Adds the unpinned custom filter on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult AddUnpinnedCustomFilterOnHomepage(int userId, int customFilterId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    if (customFilterId > 0)
                    {
                        var customFilterWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        customFilterWidgetManager.AddUnpinnedCustomFilterOnHomepage(userId, customFilterId);
                        return Ok();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(customFilterId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Removes the custom filter from homepage.
        /// </summary>
        /// <param name="removeCustomFilterFromHomepageRequest">The remove custom filter from homepage request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RemoveCustomFilterFromHomepage(RemoveCustomFilterFromHomepageRequest removeCustomFilterFromHomepageRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (removeCustomFilterFromHomepageRequest != null)
                {
                    if (removeCustomFilterFromHomepageRequest.UserId > 0)
                    {
                        if (removeCustomFilterFromHomepageRequest.Id > 0)
                        {
                            var customFilterWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                            var status = customFilterWidgetManager.RemoveCustomFilterFromHomepage(removeCustomFilterFromHomepageRequest);
                            return Ok(status);
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(removeCustomFilterFromHomepageRequest.Id)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(removeCustomFilterFromHomepageRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(removeCustomFilterFromHomepageRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

    }
}