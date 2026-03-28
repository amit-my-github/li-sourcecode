using AutoMapper;
using LI.Core.Common.Constants;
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
    /// General report controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator }, RestrictSalesAdmin = true)]
    public class GeneralReportController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The default criteria provider service proxy
        /// </summary>
        private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

        /// <summary>
        /// The general report service proxy
        /// </summary>
        private IGeneralReportServiceProxy _generalReportServiceProxy;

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
            get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _defaultCriteriaProviderServiceProxy = value;
        }

        /// <summary>
        /// Gets or sets the general report service proxy.
        /// </summary>
        /// <value>
        /// The general report service proxy.
        /// </value>
        public IGeneralReportServiceProxy GeneralReportServiceProxy
        {
            get => _generalReportServiceProxy ?? (_generalReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IGeneralReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            set => _generalReportServiceProxy = value;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Return general report main page
        /// </returns>
        public ActionResult Index(bool? fromSalesReportPage)
        {
            return View(GetDefaultGeneralReportModel(fromSalesReportPage));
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
        public JsonResult GetReportData(GeneralReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
                if (string.IsNullOrWhiteSpace(message))
                {
                    var generalReportRequest = Mapper.Map<GeneralReportRequest, LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest>(request);
                    generalReportRequest.UserId = SessionManager.UserId ?? 0;
                    var responseData = GeneralReportServiceProxy.GetChartData(generalReportRequest);
                    if (responseData != null)
                    {
                        response.Success = true;
                        response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportData, GeneralReportResponse>(responseData);
                    }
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
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Net promoter score chart data.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetNetPromoterScoreChartData(GeneralReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null && SessionManager.UserRoles.Contains(UserRole.SalesAdministrator))
            {
                request.StartDate = DateTime.Now.AddYears(-1);
                request.EndDate = DateTime.Now;
                request.ReportPeriod = ReportPeriod.Month;
                var generalReportRequest = Mapper.Map<GeneralReportRequest, LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest>(request);
                var responseData = GeneralReportServiceProxy.GetNetPromoterScoreChartData(generalReportRequest);
                if (responseData != null)
                {
                    response.Success = true;
                    response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportData, GeneralReportResponse>(responseData);
                }
            }
            else
            {
                response.Message = TextResources.AdminReportNotFoundMessage;
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the general information report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data for general info report
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetGeneralInfoReportData(GeneralReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null)
            {
                var generalReportRequest = Mapper.Map<GeneralReportRequest, LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest>(request);
                var responseData = GeneralReportServiceProxy.GetCompanyDetailsForGeneralReport(generalReportRequest);
                if (responseData != null)
                {
                    foreach (var data in responseData.Companies)
                    {
                        switch (data.CompanyType)
                        {
                            case CompanyType.Regular:
                                {
                                    data.CompanyType = TextResources.Customer;
                                    break;
                                }
                            case CompanyType.University:
                                {
                                    data.CompanyType = TextResources.University;
                                    break;
                                }
                            case CompanyType.Government:
                                {
                                    data.CompanyType = TextResources.Government;
                                    break;
                                }
                        }
                        switch (data.PilotType)
                        {
                            case PilotType.Internal:
                                {
                                    data.PilotType = TextResources.Internal;
                                    break;
                                }
                            case PilotType.Customer:
                                {
                                    data.PilotType = TextResources.Customer;
                                    break;
                                }
                        }
                    }
                    response.Success = true;
                    response.Data = responseData;
                }
            }
            return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the unique user visits chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the unique user visits chart data.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public JsonResult GetUniqueUserVisitsChartData(GeneralReportRequest request)
        {
            var response = new JsonResponse();
            if (request != null && SessionManager.UserRoles.Contains(UserRole.SalesAdministrator))
            {
                request.StartDate = DateTime.Now.AddYears(-1);
                request.EndDate = DateTime.Now;
                request.ReportPeriod = ReportPeriod.Month;
                var generalReportRequest = Mapper.Map<GeneralReportRequest, LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest>(request);
                generalReportRequest.UserId = SessionManager.UserId ?? 0;
                var responseData = GeneralReportServiceProxy.GetUniqueUserVisitsChartData(generalReportRequest);
                if (responseData != null)
                {
                    response.Success = true;
                    response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportData, GeneralReportResponse>(responseData);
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
        /// Gets the default general report model.
        /// </summary>
        /// <param name="fromSalesReportPage">From sales report page.</param>
        /// <returns>
        /// Returns general report data
        /// </returns>
        private GeneralReportViewModel GetDefaultGeneralReportModel(bool? fromSalesReportPage)
        {
            var generalReportViewModel = new GeneralReportViewModel();
            var generalReportData = DefaultCriteriaProviderService.GetGeneralReportFilters();
            if (generalReportData != null)
            {
                generalReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.GeneralReport.GeneralReportData, GeneralReportViewModel>(generalReportData);
                generalReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
                generalReportViewModel.CustomerSegments.Clear();
                generalReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(generalReportData.CustomerSegmentItems));
                generalReportViewModel.CustomerSegmentUnits.Clear();
                generalReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(generalReportData.CustomerSegmentUnitItems));
                generalReportViewModel.Companies.Clear();
                generalReportViewModel.Companies.AddRange(GetCompanies(generalReportData.Companies));
                if (generalReportViewModel.Applications.Count > 0)
                {
                    var index = generalReportViewModel.Applications.ToList().FindIndex(x => string.Equals(x.ApplicationName, Application.AllApplications, StringComparison.Ordinal));
                    if (index >= 0)
                    {
                        generalReportViewModel.Applications.ElementAt(index).ApplicationName = TextResources.AdminReportAllApplication;
                    }
                }
                if (generalReportViewModel.SubSites.Count > 0)
                {
                    generalReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
                }
            }
            if (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && fromSalesReportPage.HasValue && fromSalesReportPage.Value)
            {
                generalReportViewModel.AccountManagers.Clear();
                generalReportViewModel.AccountManagers.AddRange(CommonFunction.GetAccountManagers(DefaultCriteriaProviderService.GetAccountManagers()));
            }
            var currentDate = DateTime.Now;
            generalReportViewModel.StartDate = new DateTime(currentDate.Year, 1, 1).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            generalReportViewModel.EndDate = currentDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            generalReportViewModel.IsFromSalesReportPage = fromSalesReportPage;
            return generalReportViewModel;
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

        #endregion

    }
}