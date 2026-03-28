using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.AccessRights
{

    /// <summary>
    /// Content Api Access Rights Controller Class.
    /// </summary>
    public class ContentApiAccessRightsController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetPublishers(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var contentApiAccessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentApiAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var publishers = contentApiAccessRightsProvider.GetPublishers(companyId);
                return Ok(publishers);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetIpAddress(int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var contentApiAccessRightsProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentApiAccessRightsProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var publishers = contentApiAccessRightsProvider.GetIpAddress(companyId);
                return Ok(publishers);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }


        /// <summary>
        /// Saves the ip address access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveIpAddressAccess(SaveContentApiIpAddressAccessRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var contentApiAccessRightsManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentApiAccessRightsManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = contentApiAccessRightsManager.SaveIpAddressAccess(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the publisher access.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns HTTP action result.
        /// </returns>
        [HttpPost]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult SavePublisherAccess(SaveContentApiPublisherAccessRequest requestData)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var contentApiAccessRightsManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentApiAccessRightsManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                var response = contentApiAccessRightsManager.SavePublisherAccess(requestData);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Determines, duplicate ip address in database.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult DuplicateApiIpAccessCheck(ContentApiIpAddress companyIp)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyIp != null)
                {
                    var contentApiAccessRightsManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentApiAccessRightsManagement>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var status = contentApiAccessRightsManager.DuplicateApiIpAccessCheck(companyIp);
                    return Ok(status);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(companyIp)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}