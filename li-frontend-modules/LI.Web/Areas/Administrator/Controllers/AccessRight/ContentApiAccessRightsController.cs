using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using LI.ServiceProxy.AccessRights;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.Web.Areas.Administrator.ViewModel.ContentApiAccess;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.AccessRight
{

    /// <summary>
    /// ContentApi Access Rights Controller Class. 
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class ContentApiAccessRightsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The content API access rights service
        /// </summary>
        private IContentApiAccessRightsServiceProxy _contentApiAccessRightsService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get { return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _companyManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the content API access rights service.
        /// </summary>
        /// <value>
        /// The content API access rights service.
        /// </value>
        public IContentApiAccessRightsServiceProxy ContentApiAccessRightsService
        {
            get { return _contentApiAccessRightsService ?? (_contentApiAccessRightsService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IContentApiAccessRightsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _contentApiAccessRightsService = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Default action method for content api access rights page.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// content api access rights view.
        /// </returns>
        public ActionResult Index(int? companyId)
        {
            var userCompanyId = companyId ?? 0;
            if (!CommonFunction.IsAllowAccessToContentApi(userCompanyId))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var contentApiAccessRights = new ContentApiAccessRightsViewModel
            {
                CompanyId = userCompanyId
            };
            var publisherAccess = ContentApiAccessRightsService.GetPublishers(userCompanyId);
            if (publisherAccess.HasItem())
            {
                contentApiAccessRights.Publishers.AddRange(publisherAccess);
            }

            var whitelistIpAddress = ContentApiAccessRightsService.GetIpAddress(userCompanyId);
            if (whitelistIpAddress.HasItem())
            {
                contentApiAccessRights.WhitelistIpAddress.AddRange(whitelistIpAddress);
            }
            contentApiAccessRights.CompanyName = CompanyManagementService.GetCompanyNameById(userCompanyId);
            return View(contentApiAccessRights);
        }

        /// <summary>
        /// Saves the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveIpAddressAccess(int? companyId, SaveContentApiIpAddressAccessRequestViewModel request)
        {
            var userCompanyId = companyId ?? 0;
            if (request == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            var saveResponseViewModel = new SaveContentApiAccessRightsResponseViewModel();
            var saveRequest = new SaveContentApiIpAddressAccessRequest
            {
                CompanyId = userCompanyId
            };
            if (request.IpAddress.HasItem())
            {
                saveRequest.IpAddress.AddRange(request.IpAddress);
            }
            var status = ContentApiAccessRightsService.SaveIpAddressAccess(saveRequest);
            if (string.Equals(status, ContentApiResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                saveResponseViewModel.Status = ContentApiResponseStatus.Success;
                saveResponseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Success,
                    Message = TextResources.AdminContentApiAccessRightsIpAddressSaveMessage
                };
            }
            else if (string.Equals(status, ContentApiResponseStatus.ContentApiIpAccessRemovedSuccessfully, StringComparison.OrdinalIgnoreCase))
            {
                saveResponseViewModel.Status = ContentApiResponseStatus.Success;
                saveResponseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Success,
                    Message = TextResources.AdminContentApiAccessRightsIpAddressRemoveMessage
                };
            }
            return Json(saveResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Saves the publisher access.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SavePublisherAccess(int? companyId, SaveContentApiPublisherAccessRequestViewModel request)
        {
            var userCompanyId = companyId ?? 0;
            if (request == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            var saveResponseViewModel = new SaveContentApiAccessRightsResponseViewModel();
            var saveRequest = new SaveContentApiPublisherAccessRequest
            {
                CompanyId = userCompanyId
            };
            if (request.Publishers.HasItem())
            {
                saveRequest.Publishers.AddRange(request.Publishers);
            }
            var status = ContentApiAccessRightsService.SavePublisherAccess(saveRequest);
            if (string.Equals(status, ContentApiResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                saveResponseViewModel.Status = ContentApiResponseStatus.Success;
                saveResponseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Success,
                    Message = TextResources.AdminContentApiAccessRightsPublishersSaveMessage
                };
            }
            else if (string.Equals(status, ContentApiResponseStatus.ContentApiPublisherAccessRemovedSuccessfully, StringComparison.OrdinalIgnoreCase))
            {
                saveResponseViewModel.Status = ContentApiResponseStatus.Success;
                saveResponseViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Success,
                    Message = TextResources.AdminContentApiAccessRightsPublishersRemoveMessage
                };
            }
            return Json(saveResponseViewModel, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Determines, duplicate ip address in database.
        /// </summary>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if ip address exist for other company.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DuplicateApiIpAccessCheck(int? companyId, string ipAddress)
        {
            var userCompanyId = companyId ?? 0;
            if (!string.IsNullOrWhiteSpace(ipAddress))
            {
                var ipsContentApiIpAddress = new ContentApiIpAddress
                {
                    IpAddress = ipAddress,
                    CompanyId = userCompanyId
                };
                var response = ContentApiAccessRightsService.DuplicateApiIpAccessCheck(ipsContentApiIpAddress);
                return Json(new { response });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return collection of ip address.</returns>
        [HttpGet]
        public ActionResult GetPublishers(int? companyId)
        {
            var userCompanyId = companyId ?? 0;
            var contentApiAccessRights = new ContentApiAccessRightsViewModel();
            var publisherAccess = ContentApiAccessRightsService.GetPublishers(userCompanyId);
            if (publisherAccess.HasItem())
            {
                contentApiAccessRights.Publishers.AddRange(publisherAccess);
            }
            return Json(contentApiAccessRights, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns collection of publishers.</returns>
        [HttpGet]
        public ActionResult GetIpAddress(int? companyId)
        {
            var userCompanyId = companyId ?? 0;
            var contentApiAccessRights = new ContentApiAccessRightsViewModel();
            var whitelistIpAddress = ContentApiAccessRightsService.GetIpAddress(userCompanyId);
            if (whitelistIpAddress.HasItem())
            {
                contentApiAccessRights.WhitelistIpAddress.AddRange(whitelistIpAddress);
            }
            return Json(contentApiAccessRights, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}