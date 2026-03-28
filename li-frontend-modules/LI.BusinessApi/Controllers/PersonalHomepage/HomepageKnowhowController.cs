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
    /// Homepage knowhow controller class.
    /// </summary>
    public class HomepageKnowhowController : BaseApiController
    {
        /// <summary>
        /// Gets the knowhow content of the company.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Return http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetUserKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageKnowhowFilterRequest != null)
                {
                    var homepageKnowhowManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var knowhowFilters = homepageKnowhowManager.GetUserKnowhowFilters(homepageKnowhowFilterRequest);
                    return Ok(knowhowFilters);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(homepageKnowhowFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the knowhow filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageKnowhowFilterRequest != null)
                {
                    var homepageKnowhowManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var knowhowCategories = homepageKnowhowManager.GetKnowhowFilters(homepageKnowhowFilterRequest);
                    return Ok(knowhowCategories);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(homepageKnowhowFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageKnowhowFilterRequest != null)
                {
                    var homepageKnowhowManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = homepageKnowhowManager.SaveFilter(homepageKnowhowFilterRequest);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(homepageKnowhowFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the newly added document count.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetNewlyAddedDocumentCount(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageKnowhowFilterRequest != null)
                {
                    var homepageKnowhowManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = homepageKnowhowManager.GetNewlyAddedDocumentCount(homepageKnowhowFilterRequest);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(homepageKnowhowFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageKnowhowFilterRequest != null)
                {
                    var homepageKnowhowManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = homepageKnowhowManager.DeleteFilter(homepageKnowhowFilterRequest);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(homepageKnowhowFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the visited date.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateVisitedDate(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageKnowhowFilterRequest != null)
                {
                    var homepageKnowhowManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = homepageKnowhowManager.UpdateVisitedDate(homepageKnowhowFilterRequest);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(homepageKnowhowFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the total document count by filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Returns http action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetTotalDocumentCountByFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (homepageKnowhowFilterRequest != null)
                {
                    var homepageKnowhowManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IHomepageKnowhowManager>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var status = homepageKnowhowManager.GetTotalDocumentCountByFilter(homepageKnowhowFilterRequest);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(homepageKnowhowFilterRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

    }
}