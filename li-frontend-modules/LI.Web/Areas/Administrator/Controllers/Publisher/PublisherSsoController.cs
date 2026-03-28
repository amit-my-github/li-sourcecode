using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.Publisher;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Publisher;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Core.Validators;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Publisher
{
    /// <summary>
    /// Publisher sso controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class PublisherSsoController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The publisher sso service
        /// </summary>
        private IPublisherSsoServiceProxy _publisherSsoService;

        /// <summary>
        /// The publisher sso validator
        /// </summary>
        private IPublisherSsoValidator _publisherSsoValidator;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publisher sso service.
        /// </summary>
        /// <value>
        /// The publisher sso service.
        /// </value>
        public IPublisherSsoServiceProxy PublisherSsoService
        {
            get
            {
                return _publisherSsoService ?? (_publisherSsoService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherSsoServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _publisherSsoService = value; }
        }

        /// <summary>
        /// Gets or sets the publisher sso validator.
        /// </summary>
        /// <value>
        /// The publisher sso validator.
        /// </value>
        public IPublisherSsoValidator PublisherSsoValidator
        {
            get { return _publisherSsoValidator ?? (_publisherSsoValidator = new PublisherSsoValidator()); }
            set { _publisherSsoValidator = value; }
        }

        #endregion

        #region Action

        /// <summary>
        ///  Default action method for publisher sso list page.
        /// </summary>
        /// <returns>Returns publisher sso list view</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Default action method for Publisher sso page 
        /// </summary>
        /// <returns>Returns Publisher sso add view </returns>
        public ActionResult Create()
        {
            var savePublisherSsoViewModel = new SavePublisherSsoViewModel();
            return View("CreateEditPublisherSsoDetail", savePublisherSsoViewModel);
        }

        /// <summary>
        /// Gets the publisher sso list.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns Pubisher sso list as per selection of product.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetPublisherSsoList(int startOffset)
        {
            if (startOffset >= 0)
            {
                var response = PublisherSsoService.GetPublisherSsoList(startOffset);
                return Json(new { response });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the delete publisher sso lightbox.
        /// </summary>
        /// <param name="deletePublisherSsoViewModel">The delete publisher sso view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeletePublisherSsoDetail(DeletePublisherSsoDetailViewModel deletePublisherSsoViewModel)
        {
            return PartialView(PartialViewPath.AdministratorDeletePublisherSso, deletePublisherSsoViewModel);
        }

        /// <summary>
        /// Delete the publisher sso.
        /// </summary>
        /// <param name="id">sso id of selected publisher sso</param>
        /// <returns>
        /// Returns success if delete operation performed successfully; otherwise bad request
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePublisherSsoDetail(long id)
        {
            if (id > 0)
            {
                var status = PublisherSsoService.DeletePublisherSso(id);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Edit the publisher sso.
        /// </summary>
        /// <param name="id">edit publisher sso for particular sso id.</param>
        /// <returns>Returns edit view</returns>
        public ActionResult Edit(int id)
        {
            var ssoDetail = new SavePublisherSsoViewModel();
            if (id > 0)
            {
                var model = PublisherSsoService.GetPublisherSso(id);
                if (model != null)
                {
                    ssoDetail = Mapper.Map<PublisherSso, SavePublisherSsoViewModel>(model);
                }
                else
                {
                    var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminPublisherSsoDetailErrorMessage };
                    ssoDetail.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                }
                return View("CreateEditPublisherSsoDetail", ssoDetail);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the specified save publisher sso view model.
        /// </summary>
        /// <param name="savePublisherSsoViewModel">The save publisher sso view model.</param>
        /// <returns>Returns response if save operation performed successfully; otherwise bad request</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(SavePublisherSsoViewModel savePublisherSsoViewModel)
        {
            if (ModelState.IsValid && savePublisherSsoViewModel != null && !string.IsNullOrWhiteSpace(savePublisherSsoViewModel.Name) && savePublisherSsoViewModel.UrlPrefixes.Count > 0 && PublisherSsoValidator.IsValid(savePublisherSsoViewModel))
            {
                savePublisherSsoViewModel.JwtSecret = string.Equals(savePublisherSsoViewModel.Protocol, PublisherSsoRequestProtocol.JwtBju, StringComparison.OrdinalIgnoreCase) || string.Equals(savePublisherSsoViewModel.Protocol, PublisherSsoRequestProtocol.Aes, StringComparison.OrdinalIgnoreCase) ? CryptoServiceProvider.EncryptAES(savePublisherSsoViewModel.JwtSecret) : string.Empty;
                var ssoData = Mapper.Map<SavePublisherSsoViewModel, PublisherSso>(savePublisherSsoViewModel);
                var response = PublisherSsoService.Save(ssoData);
                return Json(new { response });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Validates the saml value.
        /// </summary>
        /// <param name="samlParameterValue">The saml parameter value.</param>
        /// <returns>
        /// Returns response as ture when saml value is valid otherwise false.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ValidateSamlValue(string samlParameterValue)
        {
            var response = PublisherSsoValidator.IsValidSamlParameterValue(samlParameterValue);
            return Json(response);
        }

        #endregion
    }
}