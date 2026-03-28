using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Source;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Source;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.PublicSourceSubSiteMapping
{
    /// <summary>
    /// Public source controller class.
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class PublicSourceSubSiteMappingController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The public source management service
        /// </summary>
        private IPublicSourceManagementServiceProxy _publicSourceManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the public source management service.
        /// </summary>
        /// <value>
        /// The public source management service.
        /// </value>
        public IPublicSourceManagementServiceProxy PublicSourceManagementService
        {
            get
            {
                return _publicSourceManagementService ?? (_publicSourceManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublicSourceManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _publicSourceManagementService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for public source page.
        /// </summary>
        /// <returns>Return public source view.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var publicSourceDetails = PublicSourceManagementService.GetPublicSourceDetails();
            var publicSourceDetailViewModel = new PublicSourceSubSiteMappingViewModel();
            if (publicSourceDetails.HasItem())
            {
                var publicSourcesDetailViewModel = Mapper.Map<List<PublicSourceDetails>, List<PublicSourceDetailsViewModel>>((List<PublicSourceDetails>)publicSourceDetails);
                publicSourceDetailViewModel.PublicSourceDetailsViewModels = publicSourcesDetailViewModel;
            }
            else
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminPublicSourceSubSiteMappingNoDataFound };
                publicSourceDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            }
            return View("Index", publicSourceDetailViewModel);
        }

        /// <summary>
        /// Public source save action method.
        /// </summary>
        /// <param name="publicSourceDetailViewModel">The public source detail view model.</param>
        /// <returns>Return public source view.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(PublicSourceSubSiteMappingViewModel publicSourceDetailViewModel)
        {
            if (publicSourceDetailViewModel != null)
            {
                var publicSourceDetails = Mapper.Map<List<PublicSourceDetailsViewModel>, List<PublicSourceDetails>>(publicSourceDetailViewModel.PublicSourceDetailsViewModels);
                var status = PublicSourceManagementService.SavePublicSourceMapping(publicSourceDetails);
                string message;
                MessageType messageType;
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    message = TextResources.AdminPublicSourceSubSiteMappingSaveSuccess;
                    messageType = MessageType.Success;
                }
                else if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    message = TextResources.NoAccess;
                    messageType = MessageType.Warning;
                }
                else
                {
                    message = TextResources.AdminPublicSourceSubSiteMappingSaveFailed;
                    messageType = MessageType.Error;
                }
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = messageType, Message = message };
                publicSourceDetailViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                return View("Index", publicSourceDetailViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion
    }
}