using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.AccessRights;
using StructureMap;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.AccessRights
{
    /// <summary>
    /// Access code sub site mapping management controller class
    /// </summary>
    public class AccessCodeSubSiteMappingManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the paid access code sub site mapping details.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetPaidAccessCodeSubSiteMappingDetails(string filterOption, string filterText)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeSubSiteMappingManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeSubSiteMappingManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = accessCodeSubSiteMappingManagement.GetPaidAccessCodeSubSiteMappingDetails(filterOption, filterText);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the publisher name for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetPublisherNameForAutoComplete(string prefix)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {

                var accessCodeSubSiteMappingManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeSubSiteMappingManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = accessCodeSubSiteMappingManagement.GetPublisherNameForAutoComplete(prefix);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the display codes for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetDisplayCodesForAutoComplete(string prefix)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var accessCodeSubSiteMappingManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeSubSiteMappingManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = accessCodeSubSiteMappingManagement.GetDisplayCodesForAutoComplete(prefix);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the access code for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetAccessCodeForAutoComplete(string prefix)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {

                var accessCodeSubSiteMappingManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeSubSiteMappingManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = accessCodeSubSiteMappingManagement.GetAccessCodeForAutoComplete(prefix);
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the specified access code sub site mapping request.
        /// </summary>
        /// <param name="accessCodeSubSiteMappingRequest">The access code sub site mapping request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Save(AccessCodeSubSiteMappingRequest accessCodeSubSiteMappingRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (accessCodeSubSiteMappingRequest != null)
                {
                    var accessCodeSubSiteMappingManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessCodeSubSiteMappingManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = accessCodeSubSiteMappingManagement.Save(accessCodeSubSiteMappingRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(accessCodeSubSiteMappingRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion

    }
}