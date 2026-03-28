using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.ProductOverview;
using LI.Model.BusinessModel.Source;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.ServiceProxy.Source;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;
using ProductOverviewReportRequest = LI.Web.Areas.Administrator.Models.Report.ProductOverviewReportRequest;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Product overview report controller.
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator, UserRole.CompanyAdministrator }, RestrictSalesAdmin = true)]
    public class ProductOverviewReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The product overview report service proxy
        /// </summary>
        private IProductOverviewReportServiceProxy _productOverviewReportServiceProxy;

        /// <summary>
        /// The source access right change report service proxy
        /// </summary>
        private ISourceAccessRightChangeReportServiceProxy _sourceAccessRightChangeReportServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the default criteria provider service.
        /// </summary>
        /// <value>
        /// The default criteria provider service.
        /// </value>
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderService
        {
            get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _defaultCriteriaProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the product overview report service proxy.
        /// </summary>
        /// <value>
        /// The product overview report service proxy.
        /// </value>
        public IProductOverviewReportServiceProxy ProductOverviewReportServiceProxy
        {
            get => _productOverviewReportServiceProxy ?? (_productOverviewReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IProductOverviewReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _productOverviewReportServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the source access right change report provider service.
        /// </summary>
        /// <value>
        /// The source access right change report provider service.
        /// </value>
        public ISourceAccessRightChangeReportServiceProxy SourceAccessRightChangeReportProviderService
        {
            get => _sourceAccessRightChangeReportServiceProxy ?? (_sourceAccessRightChangeReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceAccessRightChangeReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _sourceAccessRightChangeReportServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <returns>
        /// Returns view
        /// </returns>
        public ActionResult Index(bool fromSalesReportPage)
        {
            return View(GetProductOverviewReportViewFilter(fromSalesReportPage));
        }

        /// <summary>
        /// Gets the product overview details.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return product details
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetProductOverviewDetails(ProductOverviewReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var isFromSalesReportPage = request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value;
                if (!DataValidator.IsValid(isFromSalesReportPage.ToString(CultureInfo.InvariantCulture), request.SalesReportPageHashCode))
                {
                    response.Message = TextResources.InvalidRequestMessage;
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var productOverviewReportRequest = Mapper.Map<ProductOverviewReportRequest, LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest>(request);
                if (IsCompanyAdmin)
                {
                    productOverviewReportRequest.CompanyId = SessionManager.CompanyId ?? 0;
                }
                if (IsLIAdmin || (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value))
                {
                    productOverviewReportRequest.CompanyId = request.CompanyId;
                }
                productOverviewReportRequest.IsExportReport = false;
                var productOverviewDetails = ProductOverviewReportServiceProxy.GetProductOverviewDetails(productOverviewReportRequest);
                if (productOverviewDetails != null)
                {
                    var productOverviewReportData = Mapper.Map<ProductOverviewReportResponse, Models.Report.ProductOverviewReportResponse>(productOverviewDetails);
                    response.Success = true;
                    response.Data = productOverviewReportData;
                }
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult Export(ProductOverviewReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var isFromSalesReportPage = request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value;
                if (!DataValidator.IsValid(isFromSalesReportPage.ToString(CultureInfo.InvariantCulture), request.SalesReportPageHashCode))
                {
                    response.Message = TextResources.InvalidRequestMessage;
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var productOverviewReportRequest = Mapper.Map<ProductOverviewReportRequest, LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest>(request);
                if (IsCompanyAdmin)
                {
                    productOverviewReportRequest.CompanyId = SessionManager.CompanyId ?? 0;
                }
                if (IsLIAdmin || (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && request.IsFromSalesReportPage.HasValue && request.IsFromSalesReportPage.Value))
                {
                    productOverviewReportRequest.CompanyId = request.CompanyId;
                }
                productOverviewReportRequest.ExportedBy = SessionManager.UserId ?? 0;
                productOverviewReportRequest.IsExportReport = true;
                productOverviewReportRequest.IsCompanyAdmin = IsCompanyAdmin;
                ProductOverviewReportServiceProxy.Export(productOverviewReportRequest);
                response.Success = true;
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the source access right change report.
        /// </summary>
        /// <param name="selectedRunId">The selected run identifier.</param>
        /// <param name="companyId"></param>
        /// <returns>
        /// Returns response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult ExportSourceAccessRightChangeReport(long selectedRunId, int? companyId)
        {
            var response = new JsonResponse();
            if (selectedRunId > 0)
            {
                var sourceAccessRightsChangeReportRequest = new SourceAccessRightsChangeReportRequest
                {
                    RunId = selectedRunId,
                    CompanyId = (int)(IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : companyId),
                    ExportedBy = SessionManager.UserId ?? 0
                };
                ProductOverviewReportServiceProxy.ExportSourceAccessRightChangeReport(sourceAccessRightsChangeReportRequest);
                response.Success = true;
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the source access right change report.
        /// </summary>
        /// <param name="runId">The run identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the source access right change report Json result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetSourceAccessRightChangeReport(long runId, int? companyId)
        {
            var sourceAccessRightChangeReportViewModel = new SourceAccessRightChangeReportViewModel();
            if (companyId >= 0 && runId > 0)
            {
                var sourceAccessRightChangeReport = SourceAccessRightChangeReportProviderService.GetSourceAccessRightsChangeReport(runId, (int)(IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : companyId));
                if (sourceAccessRightChangeReport.HasItem())
                {
                    var sourceAccessRightsChanges = Mapper.Map<ICollection<SourceAccessRightsChange>, ICollection<SourceAccessRightChangeViewModel>>(sourceAccessRightChangeReport);
                    sourceAccessRightChangeReportViewModel.SourceAccessRightsChangeReportData.AddRange(sourceAccessRightsChanges);
                    sourceAccessRightChangeReportViewModel.TotalResult = sourceAccessRightsChanges.Count;
                }
            }
            return Json(sourceAccessRightChangeReportViewModel);
        }

        /// <summary>
        /// Saves the report export schedule.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveReportExportSchedule(Models.Report.ReportExportScheduleData<ProductOverviewReportRequest> request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var isFromSalesReportPage = request.ReportExportScheduleFiltersData.IsFromSalesReportPage.HasValue && request.ReportExportScheduleFiltersData.IsFromSalesReportPage.Value;
                if (!DataValidator.IsValid(isFromSalesReportPage.ToString(CultureInfo.InvariantCulture), request.ReportExportScheduleFiltersData.SalesReportPageHashCode))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (!CommonFunction.IsValidEmailAddress(request.Email))
                {
                    return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                }
                if (IsCompanyAdmin && !(request.ReportExportScheduleFiltersData.IsFromSalesReportPage.HasValue && request.ReportExportScheduleFiltersData.IsFromSalesReportPage.Value))
                {
                    request.ReportExportScheduleFiltersData.CompanyId = SessionManager.CompanyId ?? 0;
                    request.ReportExportScheduleFiltersData.IsCompanyAdmin = IsCompanyAdmin;
                }
                request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
                var scheduledRequest = Mapper.Map<Models.Report.ReportExportScheduleData<ProductOverviewReportRequest>, ReportExportScheduleData<LI.Model.BusinessModel.Reports.ProductOverview.ProductOverviewReportRequest>>(request);
                scheduledRequest.ReportCode = ReportType.ProductOverview;
                scheduledRequest.UserId = SessionManager.UserId ?? 0;
                scheduledRequest.ReportExportScheduleFiltersData.IsExportReport = true;
                scheduledRequest.ScheduledFor = ReportsHelper.GetScheduledFor(request.ReportExportScheduleFiltersData.IsFromSalesReportPage.Value);
                response.Success = true;
                response.Data = ProductOverviewReportServiceProxy.SaveExportSchedule(scheduledRequest);
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="isFromSalesReportPage">Set to true, if it is from sales report page.</param>
        /// <param name="salesReportPageHashCode">The sales report page hash code.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public JsonResult GetExportSchedules(bool isFromSalesReportPage, string salesReportPageHashCode)
        {
            var response = new JsonResponse();
            if (!DataValidator.IsValid(isFromSalesReportPage.ToString(), salesReportPageHashCode))
            {
                return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            var reportCode = ReportType.ProductOverview;
            var data = ProductOverviewReportServiceProxy.GetExportSchedules(SessionManager.UserId ?? 0, reportCode, ReportsHelper.GetScheduledFor(isFromSalesReportPage));
            if (data.HasItem())
            {
                response.Success = true;
                response.Data = data;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Gets the report periods by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetReportPeriodsByCompanyId(int? companyId)
        {
            var reportPeriods = SourceAccessRightChangeReportProviderService.GetReportPeriods((int)(IsCompanyAdmin ? (SessionManager.CompanyId ?? 0) : companyId));
            var reportPeriodDetail = new List<SourceAccessRightChangeReportPeriodViewModel>();
            if (reportPeriods != null)
            {
                foreach (var reportPeriod in reportPeriods)
                {
                    reportPeriodDetail.Add(new SourceAccessRightChangeReportPeriodViewModel
                    {
                        RunId = reportPeriod.RunId,
                        DateAdded = CultureManager.GetShortDate(reportPeriod.DateAdded)
                    });
                }
            }
            return Json(reportPeriodDetail, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the product overview report view filter.
        /// </summary>
        /// <returns>
        /// Return product overview report filters
        /// </returns>
        private ProductOverviewReportViewModel GetProductOverviewReportViewFilter(bool fromSalesReportPage)
        {
            var productOverviewReportViewModel = new ProductOverviewReportViewModel();
            var productOverviewReportData = DefaultCriteriaProviderService.GetProductOverviewReportFilters(IsCompanyAdmin ? SessionManager.CompanyId : null, fromSalesReportPage);
            if (productOverviewReportData != null)
            {
                productOverviewReportViewModel = Mapper.Map<ProductOverviewReportFilterData, ProductOverviewReportViewModel>(productOverviewReportData);
                if (IsLIAdmin || (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && fromSalesReportPage))
                {
                    productOverviewReportViewModel.Companies.Clear();
                    productOverviewReportViewModel.Companies.AddRange(GetCompanies(productOverviewReportData.Companies));
                }
                productOverviewReportViewModel.AccessType.AddRange(SetAccessType());
                productOverviewReportViewModel.LawAreaOptions.Clear();
                productOverviewReportViewModel.LawAreaOptions.Add(new SelectListItem { Text = TextResources.All, Value = string.Empty, Selected = true });
                productOverviewReportViewModel.IsFromSalesReportPage = fromSalesReportPage;
                productOverviewReportData.SourceAccessRightsChangeData.ToList().ForEach(data => productOverviewReportViewModel.SourceAccessRightsChangeData.Add(new SourceAccessRightChangeReportPeriodViewModel
                {
                    RunId = data.RunId,
                    DateAdded = CultureManager.GetShortDate(data.DateAdded)
                }));
                if (productOverviewReportData.LawAreas.HasItem())
                {
                    productOverviewReportViewModel.LawAreaOptions.AddRange(productOverviewReportData.LawAreas.Select(x => new SelectListItem { Text = x, Value = x }).ToList());
                }
                if (productOverviewReportViewModel.SubSites.Count > 0)
                {
                    productOverviewReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
                }
                if (productOverviewReportViewModel.SourceTypes.Count > 0)
                {
                    productOverviewReportViewModel.SourceTypes.Insert(0, new SourceTypeData { Text = TextResources.All });
                }
                var hash = DataValidator.GetHash(fromSalesReportPage.ToString());
                productOverviewReportViewModel.SalesReportPageHashCode = hash;
            }
            return productOverviewReportViewModel;
        }

        /// <summary>
        /// Sets the type of the access.
        /// </summary>
        /// <returns>
        /// Returns access type.
        /// </returns>
        private static ICollection<SelectListItem> SetAccessType()
        {
            var accessTypes = new List<SelectListItem>
            {
                new SelectListItem {Text = TextResources.All},
                new SelectListItem {Text = TextResources.FreeAccessType, Value = ProductAccessType.Free},
                new SelectListItem {Text = TextResources.PaidAccessType, Value = ProductAccessType.Paid},
                new SelectListItem {Text = TextResources.LibraryAccessType, Value = ProductAccessType.Library}
            };
            return accessTypes;
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>
        /// Returns companies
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
        /// Gets indicating whether this instance is company admin with enable new company admin reports.
        /// </summary>
        /// <value>
        /// True, if this instance is company admin; otherwise, false.
        /// </value>
        private static bool IsCompanyAdmin => SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator);

        /// <summary>
        /// Gets a value indicating whether this instance is li admin.
        /// </summary>
        /// <value>
        /// True, if current user is li admin; otherwise false.
        /// </value>
        private static bool IsLIAdmin => SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator);

        #endregion
    }
}