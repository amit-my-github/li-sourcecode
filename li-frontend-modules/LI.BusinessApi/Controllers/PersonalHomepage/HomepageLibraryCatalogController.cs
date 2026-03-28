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
    /// Homepage library catalog controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    public class HomepageLibraryCatalogController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Determines whether is added source on homepage the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult CheckCatalogAddOnHomepage(HomepageCatalogRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var catalogWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = catalogWidgetManager.CheckCatalogAddOnHomepage(requestData);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the source on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveCatalogOnHomepage(HomepageCatalogRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    var catalogWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = catalogWidgetManager.SaveCatalogOnHomepage(requestData);
                    return string.IsNullOrWhiteSpace(status) ? NotFound() : (IHttpActionResult)Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the catalogs for homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetCatalogsForHomepage(HomepageCatalogRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var catalogWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var catalogs = catalogWidgetManager.GetHomepageCatalogs(request);
                    return catalogs.HasItem() ? (IHttpActionResult)Ok(catalogs) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ChangePinnedCatalogStatusOfPersonalHomepage(PinnedUnpinnedCatalogFromHomepageRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (requestData != null)
                {
                    if (!string.IsNullOrWhiteSpace(requestData.DocumentId))
                    {
                        var catalogWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                        var status = catalogWidgetManager.ChangePinnedCatalogStatusOfPersonalHomepage(requestData);
                        return Ok(status);
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData.DocumentId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(requestData)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Removes the selected catalog from homepage.
        /// </summary>
        /// <param name="removeCatalogFromHomepageRequest">The remove catalog from homepage request.</param>
        /// <returns>
        /// Return HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult RemoveSelectedCatalogFromHomepage(RemoveCatalogFromHomepageRequest removeCatalogFromHomepageRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (removeCatalogFromHomepageRequest != null)
                {
                    if (removeCatalogFromHomepageRequest.UserId > 0)
                    {
                        if (!string.IsNullOrWhiteSpace(removeCatalogFromHomepageRequest.DocumentId))
                        {
                            var catalogWidgetManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogWidgetManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                            var response = catalogWidgetManager.RemoveSelectedCatalogFromHomepage(removeCatalogFromHomepageRequest);
                            return Ok(response);
                        }
                        return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(removeCatalogFromHomepageRequest.DocumentId)));
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(removeCatalogFromHomepageRequest.UserId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(removeCatalogFromHomepageRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
