using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Documents;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Publisher;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using ISourceServiceProxy = LI.ServiceProxy.Source.ISourceServiceProxy;

namespace LI.Web.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Fallback settings controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class FallbackSettingsController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The fallback setting service 
        /// </summary>
        private IFallbackSettingServiceProxy _fallbackSettingService;

        /// <summary>
        /// The publisher service
        /// </summary>
        private IPublisherServiceProxy _publisherService;

        /// <summary>
        /// The source service 
        /// </summary>
        private ISourceServiceProxy _sourceService;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the fallback setting service.
        /// </summary>
        /// <value>
        /// The fallback setting service.
        /// </value>
        public IFallbackSettingServiceProxy FallbackSettingService
        {
            get
            {
                return _fallbackSettingService ?? (_fallbackSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IFallbackSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _fallbackSettingService = value; }
        }

        /// <summary>
        /// Gets or sets the publisher service.
        /// </summary>
        /// <value>
        /// The publisher service.
        /// </value>
        public IPublisherServiceProxy PublisherService
        {
            get
            {
                return _publisherService ?? (_publisherService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _publisherService = value; }
        }

        /// <summary>
        /// Gets or sets the publisher sso service.
        /// </summary>
        /// <value>
        /// The publisher sso service.
        /// </value>
        public ISourceServiceProxy SourceService
        {
            get
            {
                return _sourceService ?? (_sourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _sourceService = value; }
        }

        /// <summary>
        /// Gets or sets the company management service.
        /// </summary>
        /// <value>
        /// The company management service.
        /// </value>
        public ICompanyManagementServiceProxy CompanyManagementService
        {
            get
            {
                return _companyManagementService ?? (_companyManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICompanyManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _companyManagementService = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Default action method for fallback setting page.
        /// </summary>
        /// <returns>Returns publishers</returns>
        public ActionResult Index()
        {
            var companyData = CompanyManagementService.GetCompanies() as List<CompanyData>;
            if (companyData != null && companyData.Count > 0)
            {
                companyData.Insert(0, new CompanyData { CompanyName = TextResources.AdminFallbackSettingCompanySelect });
            }
            var fallbackSettingViewModel = new FallbackSettingViewModel { PresentationTypes = PresentationTypes(), CompaniesData = companyData };
            var publishers = new List<PublisherViewModel>();
            var publishersFromSolr = PublisherService.GetPublishersFromSolr();
            if (publishersFromSolr.HasItem())
            {
                publishers = publishersFromSolr.Select(x => new PublisherViewModel { Name = x, Value = x }).ToList();
            }
            publishers.Insert(0, new PublisherViewModel { Value = string.Empty, Name = TextResources.AdminFallbackSettingPublisherSelect });
            fallbackSettingViewModel.Publishers = publishers;
            return View(fallbackSettingViewModel);
        }

        /// <summary>
        /// Gets the sources by publisher.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpGet]
        public JsonResult GetSourcesByPublisher(string publisher)
        {
            var sources = new List<SelectListItem>();
            if (!string.IsNullOrWhiteSpace(publisher))
            {
                var solrSources = SourceService.GetSourcesFromSolr(publisher);
                if (solrSources.HasItem())
                {
                    sources = solrSources.Select(x => new SelectListItem { Value = x, Text = x }).ToList();
                }
            }
            sources.Insert(0, new SelectListItem { Value = string.Empty, Text = TextResources.AdminFallbackSettingAllPublications });
            return Json(sources, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the fallback setting list.
        /// </summary>
        /// <returns>
        /// Returns fallback settings.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [HttpGet]
        public ActionResult GetFallbackSettings()
        {
            var response = Mapper.Map<ICollection<FallbackSetting>, ICollection<FallbackSettingDetailViewModel>>(FallbackSettingService.GetDocumentFallbacks());
            return Json(new { response }, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Delete the fallback setting data.
        /// </summary>
        /// <param name="id">fallback id for selected fallback setting.</param>
        /// <returns>
        /// Returns success if delete operation performed successfully; otherwise bad request
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveFallbackSettings(long id)
        {
            if (id > 0)
            {
                var userId = SessionManager.UserId ?? 0;
                var status = FallbackSettingService.RemoveDocumentFallback(id, userId);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(new { status });
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the specified save fallback setting view model.
        /// </summary>
        /// <param name="saveFallbackSettingViewModel">The save fallback setting view model.</param>
        /// <returns>Returns response if save operation performed successfully; otherwise bad request</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(SaveFallbackSettingViewModel saveFallbackSettingViewModel)
        {
            if (saveFallbackSettingViewModel != null)
            {
                if (IsValidPresentationType(saveFallbackSettingViewModel))
                {
                    var fallbackDetail = Mapper.Map<SaveFallbackSettingViewModel, FallbackSetting>(saveFallbackSettingViewModel);
                    fallbackDetail.UserId = SessionManager.UserId ?? 0;
                    fallbackDetail.CompanyId = fallbackDetail.CompanyId == 0 ? null : fallbackDetail.CompanyId;
                    var response = FallbackSettingService.Save(fallbackDetail);
                    return Json(new { response });
                }
                else
                {
                    return Json(new { response = ResponseStatus.InvalidPresentationType });
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Determines whether the specified presentation type is valid.
        /// </summary>
        /// <param name="saveFallbackSettingViewModel">The save fallback setting view model.</param>
        /// <returns>
        ///   <c>true</c> if the specified presentation type is valid; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidPresentationType(SaveFallbackSettingViewModel saveFallbackSettingViewModel)
        {
            var isValid = true;
            if ((string.Equals(saveFallbackSettingViewModel.PresentationType, PresentationType.LawBrowser, StringComparison.OrdinalIgnoreCase) && !string.Equals(saveFallbackSettingViewModel.Source, SourceName.Wetten, StringComparison.OrdinalIgnoreCase)) || (string.Equals(saveFallbackSettingViewModel.PresentationType, PresentationType.JurisprudenceViewer, StringComparison.OrdinalIgnoreCase) && !string.Equals(saveFallbackSettingViewModel.Source, SourceName.RechtspraakSource, StringComparison.OrdinalIgnoreCase)))
            {
                isValid = false;
            }
            return isValid;
        }

        /// <summary>
        /// Presentation types.
        /// </summary>
        /// <returns>Returns the list of presentation type.</returns>
        private static ICollection<SelectListItem> PresentationTypes() => new List<SelectListItem>
        {
            new SelectListItem {Text = TextResources.AdminFallbackSettingPresentationTypeSelect},
            new SelectListItem {Text = TextResources.Source, Value = PresentationType.Original},
            new SelectListItem {Text = TextResources.AdminFallbackSettingPresentationTypeLocalContentPresentation, Value = PresentationType.LocalContentPresentation},
            new SelectListItem {Text = TextResources.AdminFallbackSettingPresentationTypeLawBrowser, Value = PresentationType.LawBrowser},
            new SelectListItem {Text = TextResources.PresentationTypeJurisprudenceViewer, Value = PresentationType.JurisprudenceViewer}
        };

        #endregion
    }
}