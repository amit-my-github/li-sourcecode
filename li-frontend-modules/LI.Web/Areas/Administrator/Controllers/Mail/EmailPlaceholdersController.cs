using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.General;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Language;
using LI.ServiceProxy.Mail;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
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

namespace LI.Web.Areas.Administrator.Controllers.Mail
{
    /// <summary>
    /// Email placeholder controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class EmailPlaceholdersController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The email placeholder management service
        /// </summary>
        private IEmailPlaceholderManagementServiceProxy _emailPlaceholderManagementService;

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
        /// Gets or sets the email placeholder management service.
        /// </summary>
        /// <value>
        /// The email placeholder management service.
        /// </value>
        public IEmailPlaceholderManagementServiceProxy EmailPlaceholderManagementService
        {
            get
            {
                return _emailPlaceholderManagementService ?? (_emailPlaceholderManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IEmailPlaceholderManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _emailPlaceholderManagementService = value; }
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
        /// Default action method for email placeholder list page.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns email placeholder list view.
        /// </returns>
        public ActionResult Index(int? subSiteId, string cultureCode)
        {
            var emailPlaceholderViewModel = new EmailPlaceholdersViewModel
            {
                SubSiteId = subSiteId,
                SubSiteInformation = GetSubSiteInformation(),
                CultureCode = cultureCode
            };
            emailPlaceholderViewModel.Languages.AddRange(GetLanguageList());
            return View(emailPlaceholderViewModel);
        }

        /// <summary>
        /// Get the email place holder data.
        /// </summary>
        /// <param name="subSiteId">The subsite identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns email placeholder list.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetEmailPlaceholders(int? subSiteId, int startOffset, string cultureCode)
        {
            var response = EmailPlaceholderManagementService.GetFixedEmailPlaceholders(startOffset, subSiteId, cultureCode);
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Edits the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns email placeholder edit view.</returns>
        public ActionResult Edit(int id)
        {
            if (id > 0)
            {
                var emailPlaceholderResult = EmailPlaceholderManagementService.GetEmailPlaceholder(id);
                if (emailPlaceholderResult != null)
                {
                    var emailPlaceholderViewModel = new EmailPlaceholderViewModel
                    {
                        Id = id,
                        Name = emailPlaceholderResult.Name,
                        Description = emailPlaceholderResult.Description,
                        Value = emailPlaceholderResult.Value,
                        SubSiteId = emailPlaceholderResult.SubSiteId,
                        SubSiteInformation = GetSubSiteInformation(),
                        CultureCode = emailPlaceholderResult.CultureCode
                    };
                    emailPlaceholderViewModel.Languages.AddRange(GetLanguageList());
                    return View("EditEmailPlaceholder", emailPlaceholderViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the email placeholder data.
        /// </summary>
        /// <param name="placeholderViewModel">The email placeholder view model.</param>
        /// <returns>Returns the Action result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(EmailPlaceholderViewModel placeholderViewModel)
        {
            if (ModelState.IsValid)
            {
                var emailPlaceholder = new EmailPlaceholder
                {
                    Id = placeholderViewModel.Id,
                    Name = placeholderViewModel.Name,
                    Value = placeholderViewModel.Value,
                    Description = placeholderViewModel.Description,
                    SubSiteId = placeholderViewModel.SubSiteId.HasValue && placeholderViewModel.SubSiteId.Value == 0 ? null : placeholderViewModel.SubSiteId,
                    UserId = SessionManager.UserId ?? 0,
                    CultureCode = placeholderViewModel.CultureCode
                };
                var status = EmailPlaceholderManagementService.SaveFixedEmailPlaceholder(emailPlaceholder);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return placeholderViewModel.SubSiteId > 0 ? RedirectToAction("Index", new { placeholderViewModel.SubSiteId }) : RedirectToAction("Index");
                }
                var message = string.Equals(status, ResponseStatus.Duplicate, StringComparison.OrdinalIgnoreCase) ? TextResources.AdminEmailPlaceholderDuplicateMessage : TextResources.AdminEmailPlaceholderNotFound;
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = message };
                placeholderViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                placeholderViewModel.SubSiteInformation = GetSubSiteInformation();
                return View("EditEmailPlaceholder", placeholderViewModel);
            }
            placeholderViewModel.SubSiteInformation = GetSubSiteInformation();
            return View("EditEmailPlaceholder", placeholderViewModel);
        }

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

        #endregion
    }
}
