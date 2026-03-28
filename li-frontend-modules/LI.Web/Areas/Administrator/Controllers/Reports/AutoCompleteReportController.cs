using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.Model.BusinessModel.SubSite;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Automatic complete report controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class AutoCompleteReportController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The automatic complete report service proxy
        /// </summary>
        private IAutoCompleteReportServiceProxy _autoCompleteReportServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content management service.
        /// </summary>
        /// <value>
        /// The content management service.
        /// </value>
        public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderService
        {
            get
            {
                return _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _defaultCriteriaProviderServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the automatic complete report service.
        /// </summary>
        /// <value>
        /// The automatic complete report service.
        /// </value>
        public IAutoCompleteReportServiceProxy AutoCompleteReportService
        {
            get
            {
                return _autoCompleteReportServiceProxy ?? (_autoCompleteReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAutoCompleteReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _autoCompleteReportServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <returns>Returns view</returns>
        public ActionResult Index()
        {
            var autoCompleteReportData = DefaultCriteriaProviderService.GetAutoCompleteReportGeneralFilters();
            var autoCompleteReportViewModel = Mapper.Map<AutoCompleteReportData, AutoCompleteReportViewModel>(autoCompleteReportData);
            autoCompleteReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriodsForAutoComplete());
            autoCompleteReportViewModel.CustomerSegments.Clear();
            autoCompleteReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(autoCompleteReportData.CustomerSegmentItems));
            autoCompleteReportViewModel.CustomerSegmentUnits.Clear();
            autoCompleteReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(autoCompleteReportData.CustomerSegmentUnitItems));
            autoCompleteReportViewModel.Companies.Clear();
            autoCompleteReportViewModel.Companies.AddRange(CommonFunction.GetCompanies());
            var item = new SubSiteInformation { Name = TextResources.SelectAllSites };
            var subSites = autoCompleteReportViewModel.SubSites.ToList();
            subSites.Insert(0, item);
            autoCompleteReportViewModel.SubSites.Clear();
            autoCompleteReportViewModel.SubSites.AddRange(subSites);
            var currentDate = DateTime.Now;
            var firstDayOfYear = new DateTime(currentDate.Year, 1, 1);
            autoCompleteReportViewModel.StartDate = firstDayOfYear.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            autoCompleteReportViewModel.EndDate = currentDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            return View(autoCompleteReportViewModel);
        }

        /// <summary>
        /// Gets the total clicks report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetTotalClicksReport(AutoCompleteReportViewModel request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = DateTime.ParseExact(request.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    EndDate = DateTime.ParseExact(request.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    SubSiteId = request.SubSiteId,
                    ReportPeriod = request.ReportPeriod,
                    ReportOption = request.ReportOption
                };
                if (request.CustomerSegmentNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentNames.AddRange(request.CustomerSegmentNames);
                }
                if (request.CompanyIds.HasItem())
                {
                    autoCompleteReportRequest.CompanyIds.AddRange(request.CompanyIds);
                }
                if (request.CustomerSegmentUnitNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentUnitNames.AddRange(request.CustomerSegmentUnitNames);
                }
                autoCompleteReportRequest.UserId = SessionManager.UserId ?? 0;
                var response = AutoCompleteReportService.GetTotalClicksReport(autoCompleteReportRequest);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Exports the specified automatic complete report request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult Export(AutoCompleteReportViewModel request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var autoCompleteReportRequest = new AutoCompleteReportRequest
                    {
                        StartDate = DateTime.ParseExact(request.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                        EndDate = DateTime.ParseExact(request.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                        SubSiteId = request.SubSiteId,
                        ReportPeriod = request.ReportPeriod,
                        ReportOption = request.ReportOption,
                        ReportName = request.ReportName
                    };
                    if (request.CustomerSegmentNames.HasItem())
                    {
                        autoCompleteReportRequest.CustomerSegmentNames.AddRange(request.CustomerSegmentNames);
                    }
                    if (request.CompanyIds.HasItem())
                    {
                        autoCompleteReportRequest.CompanyIds.AddRange(request.CompanyIds);
                    }
                    if (request.CustomerSegmentUnitNames.HasItem())
                    {
                        autoCompleteReportRequest.CustomerSegmentUnitNames.AddRange(request.CustomerSegmentUnitNames);
                    }
                    autoCompleteReportRequest.UserId = SessionManager.UserId ?? 0;
                    AutoCompleteReportService.AutoCompleteReportExport(autoCompleteReportRequest);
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

        /// <summary>
        /// Gets the position clicked histogram report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetPositionClickedHistogramReport(AutoCompleteReportViewModel request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = DateTime.ParseExact(request.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    EndDate = DateTime.ParseExact(request.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    SubSiteId = request.SubSiteId,
                    ReportPeriod = request.ReportPeriod,
                    ReportOption = request.ReportOption
                };
                if (request.CustomerSegmentNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentNames.AddRange(request.CustomerSegmentNames);
                }
                if (request.CompanyIds.HasItem())
                {
                    autoCompleteReportRequest.CompanyIds.AddRange(request.CompanyIds);
                }
                if (request.CustomerSegmentUnitNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentUnitNames.AddRange(request.CustomerSegmentUnitNames);
                }
                autoCompleteReportRequest.UserId = SessionManager.UserId ?? 0;
                var response = AutoCompleteReportService.GetPositionClickedHistogramReport(autoCompleteReportRequest);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetUniqueUsersReport(AutoCompleteReportViewModel request)
        {
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { success = false, errorMessage = message }, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = DateTime.ParseExact(request.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    EndDate = DateTime.ParseExact(request.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    SubSiteId = request.SubSiteId,
                    ReportPeriod = request.ReportPeriod,
                    ReportOption = request.ReportOption
                };
                if (request.CustomerSegmentNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentNames.AddRange(request.CustomerSegmentNames);
                }
                if (request.CompanyIds.HasItem())
                {
                    autoCompleteReportRequest.CompanyIds.AddRange(request.CompanyIds);
                }
                if (request.CustomerSegmentUnitNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentUnitNames.AddRange(request.CustomerSegmentUnitNames);
                }
                autoCompleteReportRequest.UserId = SessionManager.UserId ?? 0;
                var response = AutoCompleteReportService.GetUniqueUsersReport(autoCompleteReportRequest);
                return Json(new { success = true, response }, ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(new { success = false, errorMessage = string.Empty }, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the total keystrokes saved report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns total keystrokes saved report data
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetTotalKeystrokesSavedReport(AutoCompleteReportViewModel request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    response.Message = message;
                    return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
                }
                var autoCompleteReportRequest = new AutoCompleteReportRequest
                {
                    StartDate = DateTime.ParseExact(request.StartDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    EndDate = DateTime.ParseExact(request.EndDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                    SubSiteId = request.SubSiteId,
                    ReportPeriod = request.ReportPeriod,
                    ReportOption = request.ReportOption
                };
                if (request.CustomerSegmentNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentNames.AddRange(request.CustomerSegmentNames);
                }
                if (request.CompanyIds.HasItem())
                {
                    autoCompleteReportRequest.CompanyIds.AddRange(request.CompanyIds);
                }
                if (request.CustomerSegmentUnitNames.HasItem())
                {
                    autoCompleteReportRequest.CustomerSegmentUnitNames.AddRange(request.CustomerSegmentUnitNames);
                }
                autoCompleteReportRequest.UserId = SessionManager.UserId ?? 0;
                var reportData = AutoCompleteReportService.GetTotalKeystrokesSavedReportData(autoCompleteReportRequest);
                response.Success = true;
                if (reportData != null)
                {
                    response.Data = reportData;
                }
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        #endregion
    }
}
