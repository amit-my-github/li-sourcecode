using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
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
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;


namespace LI.Web.Areas.Administrator.Controllers.Company
{
    /// <summary>
    /// Company setting controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.CompanyAdministrator })]
    public class CompanySettingController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The content management service
        /// </summary>
        private ICompanySettingManagementServiceProxy _companySettingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company setting management service.
        /// </summary>
        /// <value>
        /// The company setting management service.
        /// </value>
        public ICompanySettingManagementServiceProxy CompanySettingManagementService
        {
            get
            {
                return _companySettingServiceProxy ?? (_companySettingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanySettingManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companySettingServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default action method for company setting page.
        /// </summary>
        /// <returns>
        /// Returns company setting view
        /// </returns>
        public ActionResult Index()
        {
            return View(GetCompanySettingInformation());
        }

        /// <summary>
        /// To save the company setting page
        /// </summary>
        /// <param name="companySettingViewModel">companySettingViewModel</param>
        /// <returns>Returns Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Index")]
        public ActionResult Save(CompanySettingViewModel companySettingViewModel)
        {
            if (companySettingViewModel != null && ModelState.IsValid)
            {
                FrontEndActionMessageViewModel frontEndActionMessageViewModel;
                if (companySettingViewModel.HelpdeskAvailable && (string.IsNullOrWhiteSpace(companySettingViewModel.HelpdeskEmail) || string.IsNullOrWhiteSpace(companySettingViewModel.CompanySettingTextOnFeedbackPage)))
                {
                    if (string.IsNullOrWhiteSpace(companySettingViewModel.HelpdeskEmail))
                    {
                        ModelState.AddModelError("HelpdeskEmail", TextResources.AdminCompanySettingHelpdeskEmail);
                    }
                    if (string.IsNullOrWhiteSpace(companySettingViewModel.CompanySettingTextOnFeedbackPage))
                    {
                        ModelState.AddModelError("CompanySettingTextOnFeedbackPage", TextResources.AdminCompanySettingFeedbackPageTextMessage);
                    }
                    companySettingViewModel = GetCompanySettingInformation();
                    return View(companySettingViewModel);
                }
                var companySettingData = Mapper.Map<CompanySettingViewModel, CompanySettingData>(companySettingViewModel);
                companySettingData.Id = SessionManager.CompanyId ?? 0;
                companySettingData.UserId = SessionManager.UserId ?? 0;
                if (companySettingViewModel.CompanySettingSiteConfigurationViewModel != null)
                {
                    if (companySettingViewModel.CompanySettingSiteConfigurationViewModel.Exists(companySetting => companySetting.File != null && !string.IsNullOrWhiteSpace(companySetting.File.FileName) && !(string.Equals(Path.GetExtension(companySetting.File.FileName), FileExtension.Gif, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(companySetting.File.FileName), FileExtension.Jpeg, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(companySetting.File.FileName), FileExtension.Jpg, StringComparison.OrdinalIgnoreCase) || string.Equals(Path.GetExtension(companySetting.File.FileName), FileExtension.Png, StringComparison.OrdinalIgnoreCase))))
                    {
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminCompanySettingImageFormatMessage };
                        companySettingViewModel = GetCompanySettingInformation();
                        companySettingViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        return View(companySettingViewModel);
                    }
                    SetLogoDetail(companySettingData.CompanySettingSiteConfiguration, companySettingViewModel.CompanySettingSiteConfigurationViewModel);
                }
                var status = CompanySettingManagementService.UpdateCompanySettings(companySettingData);
                if (string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase))
                {
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminCompanySettingNotFound };
                    companySettingViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    return View(companySettingViewModel);
                }
                if (string.Equals(status, ResponseStatus.Duplicate, StringComparison.OrdinalIgnoreCase))
                {
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.AdminCompanySettingDuplicateSystemLibrary };
                    companySettingViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    return View(companySettingViewModel);
                }
                frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.AdminCompanySettingSaveSuccessfully };
                companySettingViewModel = GetCompanySettingInformation();
                companySettingViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                return View(companySettingViewModel);
            }
            return View(companySettingViewModel);
        }

        /// <summary>
        /// To delete the company logo
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCompanyLogo(int subSiteId)
        {
            var status = CompanySettingManagementService.DeleteCompanyLogo(SessionManager.CompanyId ?? 0, subSiteId);
            return string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                ? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the logo image information.
        /// </summary>
        /// <returns>Return image file</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public ActionResult GetLogoImage(int subSiteId)
        {
            ActionResult companyActionResult = null;
            var responseResult = CompanySettingManagementService.GetLogo(SessionManager.CompanyId ?? 0, subSiteId);
            if (responseResult != null && !string.IsNullOrWhiteSpace(responseResult.LogoImageContentType) && responseResult.LogoImage != null && responseResult.LogoImage.Length > 0)
            {
                byte[] imageData = responseResult.LogoImage;
                companyActionResult = File(imageData, responseResult.LogoImageContentType);
            }
            return companyActionResult;
        }

        /// <summary>
        /// Previews the color selection.
        /// </summary>
        /// <param name="previewColorSelectionViewModel">The preview color selection view model.</param>
        /// <returns>
        /// Returns preview color selection view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult PreviewColorSelection(PreviewColorSelectionViewModel previewColorSelectionViewModel)
        {
            return PartialView(PartialViewPath.PreviewColorSelection, CompaniesController.GetPreviewColorSelectionModel(previewColorSelectionViewModel));
        }

        /// <summary>
        /// Get all information for company setting page.
        /// </summary>
        private CompanySettingViewModel GetCompanySettingInformation()
        {
            var companySettingViewModel = new CompanySettingViewModel();
            var responseResult = CompanySettingManagementService.GetCompanySettings(SessionManager.CompanyId ?? 0);
            if (responseResult != null)
            {
                companySettingViewModel = Mapper.Map<CompanySettingData, CompanySettingViewModel>(responseResult);
            }
            return companySettingViewModel;
        }

        /// <summary>
        /// Sets the logo detail.
        /// </summary>
        /// <param name="companySettingSiteConfiguration">The company setting site configuration.</param>
        /// <param name="companySettingSiteConfigurationViewModel">The company setting site configuration view model.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static void SetLogoDetail(ICollection<CompanySettingSiteConfiguration> companySettingSiteConfiguration, List<CompanySettingSiteConfigurationViewModel> companySettingSiteConfigurationViewModel)
        {
            if (companySettingSiteConfigurationViewModel.Any())
            {
                foreach (var item in companySettingSiteConfiguration)
                {
                    var file = companySettingSiteConfigurationViewModel.Where(x => x.SubSiteId == item.SubSiteId).Select(x => x.File).FirstOrDefault();
                    if (file != null)
                    {
                        item.Logo = new Logo { LogoImage = file.InputStream.ToByteArray(), LogoImageContentType = file.ContentType };
                    }
                }
            }
        }

        #endregion

    }
}