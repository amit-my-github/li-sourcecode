using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Source;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Source
{
    /// <summary>
    /// Exclude public source management controller class
    /// </summary>
    public class ExcludePublicSourceAccessManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the exclude public sources accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetExcludePublicSourcesAccesses(int companyId, int subSiteId, int? profileId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    if (subSiteId > 0)
                    {
                        var excludePublicSourceAccessManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<BusinessLayer.Source.IExcludePublicSourceAccessManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                        var response = excludePublicSourceAccessManagement.GetExcludePublicSourcesAccesses(companyId, subSiteId, profileId);
                        return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                    }
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(subSiteId)));
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetSubSiteAccessByCompanyId(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId <= 0)
                {
                    return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
                }
                var excludePublicSourceAccessManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<BusinessLayer.Source.IExcludePublicSourceAccessManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = excludePublicSourceAccessManagement.GetSubSiteAccessByCompanyId(companyId);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAccessRightsProfileForPublicSources(int subSiteId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (subSiteId > 0)
                {
                    var excludePublicSourceAccessManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<BusinessLayer.Source.IExcludePublicSourceAccessManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = excludePublicSourceAccessManagement.GetAccessRightsProfileForPublicSources(subSiteId);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.PropertyValueMustBeGreaterThanZero, nameof(subSiteId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified exclude public source access request.
        /// </summary>
        /// <param name="excludePublicSourceAccessRequest">The exclude public source access request.</param>
        /// <returns>Returns HTTP action result</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(ExcludePublicSourceAccessRequest excludePublicSourceAccessRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (excludePublicSourceAccessRequest != null)
                {
                    var excludePublicSourceAccessManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<BusinessLayer.Source.IExcludePublicSourceAccessManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = excludePublicSourceAccessManagement.Save(excludePublicSourceAccessRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(excludePublicSourceAccessRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
