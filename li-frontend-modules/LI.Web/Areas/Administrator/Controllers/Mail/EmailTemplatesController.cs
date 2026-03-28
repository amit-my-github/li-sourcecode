using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Language;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Language;
using LI.ServiceProxy.Mail;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using StructureMap;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Mail
{
    /// <summary>
    /// The email template controller.
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class EmailTemplatesController : BaseController
    {
        #region Member Variables

        /// <summary>
        /// The email template management service.
        /// </summary>
        private IEmailTemplateManagementServiceProxy _emailTemplateManagementServiceProxy;

        /// <summary>
        /// The language management service
        /// </summary>
        private ILanguageServiceProxy _languageService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the email template management service.
        /// </summary>
        /// <value>
        /// The email template management service.
        /// </value>
        public IEmailTemplateManagementServiceProxy EmailTemplateManagementService
        {
            get
            {
                return _emailTemplateManagementServiceProxy ?? (_emailTemplateManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IEmailTemplateManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _emailTemplateManagementServiceProxy = value; }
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

        #region Methods

        /// <summary>
        /// Default action method for email template list page.
        /// </summary>
        /// <returns>
        /// Returns the email template list view.
        /// </returns>
        public ActionResult Index(string cultureCode)
        {
            var emailTemplateViewModel = new EmailTemplateViewModel
            {
                CultureCode = cultureCode
            };
            emailTemplateViewModel.Languages.AddRange(GetLanguageList());
            return View(emailTemplateViewModel);
        }

        /// <summary>
        /// Get the email template data.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns email template list.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetEmailTemplates(int startOffset, string cultureCode, string searchText)
        {
            var response = EmailTemplateManagementService.GetEmailTemplates(startOffset, cultureCode, searchText);
            return Json(LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Edits the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the email template edit view.
        /// </returns>
        public ActionResult Edit(int id)
        {
            if (id > 0)
            {
                var responseEmailTemplateResult = EmailTemplateManagementService.GetEmailTemplate(id);
                if (responseEmailTemplateResult != null)
                {
                    var emailTemplateViewModel = new EmailTemplateViewModel
                    {
                        Name = responseEmailTemplateResult.Name,
                        Value = responseEmailTemplateResult.Value,
                        Subject = responseEmailTemplateResult.Subject,
                        Description = responseEmailTemplateResult.Description,
                        CultureCode = responseEmailTemplateResult.CultureCode
                    };
                    emailTemplateViewModel.Languages.AddRange(GetLanguageList());
                    return View("EditEmailTemplate", emailTemplateViewModel);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the email template preview.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns Action result</returns>
        public ActionResult GetEmailTemplatePreview(int id)
        {
            var response = EmailTemplateManagementService.ProcessEmailTemplate(id);
            if (response != null)
            {
                var emailTemplateViewModel = new EmailTemplateViewModel
                {
                    Value = response
                };
                return View("GetEmailTemplatePreview", emailTemplateViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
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
