using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.AccessRights;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.AccessRights
{
    /// <summary>
    /// Access rights profile management controller class.
    /// </summary>
    public class AccessRightsProfileManagementController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Saves the access rights profile.
        /// </summary>
        /// <param name="accessRightProfileRequest">The access right profile request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveAccessRightsProfile(AccessRightProfileRequest accessRightProfileRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (accessRightProfileRequest != null)
                {
                    var accessRightsProfileManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProfileManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = accessRightsProfileManagement.SaveAccessRightsProfile(accessRightProfileRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(accessRightProfileRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Deletes the access rights profile.
        /// </summary>
        /// <param name="deleteAccessRightProfileRequest">The delete access right profile request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DeleteAccessRightsProfile(DeleteAccessRightProfileRequest deleteAccessRightProfileRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (deleteAccessRightProfileRequest != null)
                {
                    var accessRightsProfileManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAccessRightsProfileManagement>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = accessRightsProfileManagement.DeleteAccessRightsProfile(deleteAccessRightProfileRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(deleteAccessRightProfileRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion

    }
}