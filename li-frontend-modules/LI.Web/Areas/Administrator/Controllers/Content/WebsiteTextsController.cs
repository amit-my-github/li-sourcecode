using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.General;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Language;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// WebSiteText controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class WebsiteTextsController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The content management service
        /// </summary>
        private ITextContentManagementServiceProxy _contentManagementService;

        /// <summary>
        /// The sub site service
        /// </summary>
        private ISubSiteServiceProxy _subSiteService;

        /// <summary>
        /// The language management service
        /// </summary>
        private ILanguageServiceProxy _languageService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content management service.
        /// </summary>
        /// <value>
        /// The content management service.
        /// </value>
        public ITextContentManagementServiceProxy ContentManagementService
        {
            get
            {
                return _contentManagementService ?? (_contentManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITextContentManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _contentManagementService = value; }
        }


        /// <summary>
        /// Gets or sets the sub site service.
        /// </summary>
        /// <value>
        /// The sub site service.
        /// </value>
        public ISubSiteServiceProxy SubSiteService
        {
            get
            {
                return _subSiteService ?? (_subSiteService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISubSiteServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _subSiteService = value; }
        }


        /// <summary>
        /// Gets or sets the language service.
        /// </summary>
        /// <value>
        /// The language service.
        /// </value>
        public ILanguageServiceProxy LanguageService
        {
            get
            {
                return _languageService ?? (_languageService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILanguageServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _languageService = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Default action method for web-site content list page.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns website content list view
        /// </returns>
        public ActionResult Index(int? subSiteId, string cultureCode)
        {
            var textContentsViewModel = new TextContentsViewModel
            {
                SubSiteId = subSiteId,
                SubSiteInformation = GetSubSiteInformation(),
                CultureCode = cultureCode
            };
            textContentsViewModel.Languages.AddRange(GetLanguageList());
            return View(textContentsViewModel);
        }

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Website content list</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetContents(TextContentListRequest request)
        {
            var response = ContentManagementService.GetContents(request);
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Default action method for web-site content entry page.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns web-site content add view
        /// </returns>
        public ActionResult Create(int? subSiteId, string cultureCode)
        {
            var textContentViewModel = new TextContentViewModel
            {
                SubSiteId = subSiteId,
                SubSiteInformation = GetSubSiteInformation(),
                CultureCode = cultureCode
            };
            textContentViewModel.Languages.AddRange(GetLanguageList());
            return View("CreateEditWebSiteText", textContentViewModel);
        }


        /// <summary>
        /// Edits the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns website content edit view</returns>
        public ActionResult Edit(int id)
        {
            if (id > 0)
            {
                var responseContentResult = ContentManagementService.GetContent(id);
                if (responseContentResult != null)
                {
                    var textContentViewModel = new TextContentViewModel
                    {
                        ContentId = id,
                        Name = responseContentResult.Name,
                        Description = responseContentResult.Description,
                        Content = responseContentResult.Content,
                        SubSiteId = responseContentResult.SubSiteId,
                        SubSiteInformation = GetSubSiteInformation(),
                        CultureCode = responseContentResult.CultureCode
                    };
                    textContentViewModel.Languages.AddRange(GetLanguageList());
                    return View("CreateEditWebSiteText", textContentViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the website text content delete page URL.
        /// </summary>
        /// <param name="contentId">The content identifier.</param>
        /// <param name="contentName">Name of the content.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteLightBox(int contentId, string contentName)
        {
            if (contentId > 0)
            {
                var websiteContent = new TextContentViewModel
                {
                    ContentId = contentId,
                    Name = contentName
                };
                return PartialView(PartialViewPath.DeleteWebsiteText, websiteContent);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);

        }

        /// <summary>
        /// Deletes the content of the website text.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (id > 0)
            {
                var status = ContentManagementService.Delete(id);

                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }


        /// <summary>
        /// Saves the content of the website text.
        /// </summary>
        /// <param name="textContentViewModel">The text content view model.</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(TextContentViewModel textContentViewModel)
        {
            if (ModelState.IsValid)
            {
                var textContent = new TextContent
                {
                    Id = textContentViewModel.ContentId,
                    Name = textContentViewModel.Name,
                    Description = textContentViewModel.Description,
                    Content = textContentViewModel.Content ?? string.Empty,
                    UserId = SessionManager.UserId ?? 0,
                    SubSiteId = textContentViewModel.SubSiteId.HasValue && textContentViewModel.SubSiteId.Value == 0 ? null : textContentViewModel.SubSiteId,
                    CultureCode = textContentViewModel.CultureCode
                };
                var status = ContentManagementService.Save(textContent);
                if (string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase))
                {
                    return GetWebsiteTextContentView(textContentViewModel, MessageType.Error, TextResources.AdminWebSiteContentNotFound);
                }
                if (string.Equals(status, ResponseStatus.Duplicate, StringComparison.OrdinalIgnoreCase))
                {
                    return GetWebsiteTextContentView(textContentViewModel, MessageType.Error, TextResources.AdminWebsiteTextDuplicateMessage);
                }
                if (textContentViewModel.SubSiteId == 0 && !string.IsNullOrEmpty(textContentViewModel.CultureCode))
                {
                    return RedirectToAction("Index", new { textContentViewModel.CultureCode });
                }
                return textContentViewModel.SubSiteId > 0 && !string.IsNullOrEmpty(textContentViewModel.CultureCode) ? RedirectToAction("Index", new { textContentViewModel.SubSiteId, textContentViewModel.CultureCode }) : RedirectToAction("Index");
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get the subsite information.
        /// </summary>
        /// <returns>The list of subsite information.</returns>
        private List<SubSiteInformation> GetSubSiteInformation()
        {
            var subSites = SubSiteService.GetAllSubSites();
            var item = new SubSiteInformation { Name = TextResources.SelectAllSites };
            subSites.Insert(0, item);
            return subSites;
        }

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <returns>
        /// The List of Languages.
        /// </returns>
        private ICollection<LanguageDetail> GetLanguageList()
        {
            return LanguageService.GetLanguages();
        }

        /// <summary>
        /// Gets the website text content view.
        /// </summary>
        /// <param name="textContentViewModel">The text content view model.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Website Text Content
        /// </returns>
        private ActionResult GetWebsiteTextContentView(TextContentViewModel textContentViewModel, MessageType messageType, string message)
        {
            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel
            {
                MessageType = messageType,
                Message = message
            };
            textContentViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
            textContentViewModel.SubSiteInformation = GetSubSiteInformation();
            textContentViewModel.Languages.AddRange(GetLanguageList());
            return View("CreateEditWebSiteText", textContentViewModel);
        }

        #endregion

    }

}
