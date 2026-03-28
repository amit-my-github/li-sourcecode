using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.Models.Report;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Catalog usage report controller
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class CatalogUsageReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The _publisher and publication list provider service proxy
        /// </summary>
        private IPublisherAndPublicationListProviderServiceProxy _publisherAndPublicationListProviderServiceProxy;

        /// <summary>
        /// The catalog usage report service proxy
        /// </summary>
        private ICatalogUsageReportServiceProxy _catalogUsageReportServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the catalog usage report service proxy.
        /// </summary>
        /// <value>
        /// The catalog usage report service proxy.
        /// </value>
        public ICatalogUsageReportServiceProxy CatalogUsageReportServiceProxy
        {
            get => _catalogUsageReportServiceProxy ?? (_catalogUsageReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogUsageReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _catalogUsageReportServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the content management service.
        /// </summary>
        /// <value>
        /// The content management service.
        /// </value>
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderService
        {
            get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _defaultCriteriaProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the publisher and publication list provider service proxy.
        /// </summary>
        /// <value>
        /// The publisher and publication list provider service proxy.
        /// </value>
        public IPublisherAndPublicationListProviderServiceProxy PublisherAndPublicationListProviderServiceProxy
        {
            get => _publisherAndPublicationListProviderServiceProxy ?? (_publisherAndPublicationListProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherAndPublicationListProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _publisherAndPublicationListProviderServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>Returns view</returns>
        public ActionResult Index()
        {
            var catalogUsageReportViewModel = new CatalogUsageReportViewModel();
            var catalogUsageReportData = DefaultCriteriaProviderService.GetCatalogUsageReportGeneralFilters();
            if (catalogUsageReportData != null)
            {
                catalogUsageReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportData, CatalogUsageReportViewModel>(catalogUsageReportData);
                catalogUsageReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(catalogUsageReportData.CustomerSegmentItems));
                catalogUsageReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(catalogUsageReportData.CustomerSegmentUnitItems));
                catalogUsageReportViewModel.Companies.AddRange(GetCompanies(catalogUsageReportData.Companies));
                catalogUsageReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
                catalogUsageReportViewModel.CatalogTransactionTypes.AddRange(ReportsHelper.GetCatalogTransactionTypes);
                if (catalogUsageReportViewModel.Applications.Count > 0)
                {
                    foreach (var item in catalogUsageReportViewModel.Applications.Where(item => string.Equals(item.ApplicationName, Application.AllApplications, StringComparison.Ordinal)))
                    {
                        item.ApplicationName = TextResources.AdminReportAllApplication;
                    }
                }
                if (catalogUsageReportViewModel.SubSites.Count > 0)
                {
                    catalogUsageReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
                }
            }
            catalogUsageReportViewModel.StartDate = new DateTime(DateTime.Now.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            catalogUsageReportViewModel.EndDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return View(catalogUsageReportViewModel);
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetPublishers(ICollection<int> companyIds)
        {
            var publishers = PublisherAndPublicationListProviderServiceProxy.GetPublishersOfCompanies(companyIds.HasItem() ? companyIds : new List<int>());
            return publishers.HasItem() ? Json(publishers, ContentType.ApplicationJson, Encoding.UTF8) : Json(false, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetReportData(CatalogUsageReportRequest request)
        {
            var response = new JsonResponse();
            var message = GetValidationMessage(request);
            if (string.IsNullOrWhiteSpace(message))
            {
                var catalogUsageReportRequest = Mapper.Map<CatalogUsageReportRequest, LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest>(request);
                catalogUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                var responseData = CatalogUsageReportServiceProxy.GetChart(catalogUsageReportRequest);
                if (responseData != null && responseData.Years.Count > 0)
                {
                    response.Success = true;
                    response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportResponse, CatalogUsageReportResponse>(responseData);
                }
            }
            else
            {
                response.Message = message;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Sends the catalog usage report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult SendCatalogUsageReportData(CatalogUsageReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var catalogUsageReportRequest = Mapper.Map<CatalogUsageReportRequest, LI.Model.BusinessModel.Reports.CatalogUsage.CatalogUsageReportRequest>(request);
                    catalogUsageReportRequest.UserId = SessionManager.UserId ?? 0;
                    CatalogUsageReportServiceProxy.SendCatalogUsageReportData(catalogUsageReportRequest);
                    response.Success = true;
                }
                else
                {
                    response.Message = message;
                }
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion

        #region Methods 

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>
        /// Returns list of companies.
        /// </returns>
        private static ICollection<SelectListItem> GetCompanies(ICollection<CompanyData> companyData)
        {
            var companies = new List<SelectListItem>();
            if (companyData.HasItem())
            {
                companies.AddRange(companyData.Select(item => new SelectListItem
                {
                    Text = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", item.CompanyName, item.CompanyType),
                    Value = item.CompanyId.ToString(CultureInfo.InvariantCulture)
                }));
            }
            return companies;
        }

        /// <summary>
        /// Gets the validation message.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns validation message.
        /// </returns>
        private static string GetValidationMessage(CatalogUsageReportRequest request)
        {
            var validationMessage = string.Empty;
            if (request != null)
            {
                if (!ValidCatalogReportTypes.Contains(request.ReportType))
                {
                    validationMessage = TextResources.InvalidData;
                }
                else if (request.StartDate == DateTime.MinValue || request.EndDate == DateTime.MinValue)
                {
                    validationMessage = TextResources.ReportBlankDateMessage;
                }
                else if (request.StartDate > DateTime.Today.Date || request.EndDate > DateTime.Today.Date)
                {
                    validationMessage = TextResources.ReportDateNotValidMessage;
                }
                else if (request.StartDate > request.EndDate)
                {
                    validationMessage = TextResources.ReportDateDifferenceMessage;
                }
                else
                {
                    const int maxTimePeriodLimit = Core.Configuration.ConfigurationParameter.MaxDaysForReportExport;
                    var timeDifference = (request.EndDate - request.StartDate).TotalDays;
                    if (timeDifference > maxTimePeriodLimit)
                    {
                        validationMessage = TextResources.SearchReportMaximumDateMessage;
                    }
                }
            }
            else
            {
                validationMessage = TextResources.AdminReportNotFoundMessage;
            }
            return validationMessage;
        }

        /// <summary>
        /// Gets the valid catalog report types.
        /// </summary>
        /// <value>
        /// The valid catalog report types.
        /// </value>
        private static ICollection<string> ValidCatalogReportTypes => new List<string> {
            CatalogUsageReportType.CheckInCheckOutReport,
            CatalogUsageReportType.DocumentUsageReport
        };

        #endregion
    }
}