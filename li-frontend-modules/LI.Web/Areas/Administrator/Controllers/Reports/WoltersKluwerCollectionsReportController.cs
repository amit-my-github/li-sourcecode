using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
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
using WoltersKluwerCollectionsReportRequest = LI.Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportRequest;
using WoltersKluwerCollectionsReportResponse = LI.Web.Areas.Administrator.Models.Report.WoltersKluwerCollectionsReportResponse;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
	/// <summary>
	/// Wolters kluwer collections report controller class
	/// </summary>
	/// <seealso cref="BaseController" />
	[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator, UserRole.SalesAdministrator }, RestrictSalesAdmin = true)]
	public class WoltersKluwerCollectionsReportController : BaseController
	{
		#region Member variables

		/// <summary>
		/// The default criteria provider service proxy
		/// </summary>
		private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

		/// <summary>
		/// The wolters kluwer collections service proxy
		/// </summary>
		private IWoltersKluwerCollectionsReportsServiceProxy _woltersKluwerCollectionsServiceProxy;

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
		/// Gets or sets the wolters kluwer collections reports service.
		/// </summary>
		/// <value>
		/// The wolters kluwer collections reports service.
		/// </value>
		public IWoltersKluwerCollectionsReportsServiceProxy WoltersKluwerCollectionsReportsService
		{
			get => _woltersKluwerCollectionsServiceProxy ?? (_woltersKluwerCollectionsServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWoltersKluwerCollectionsReportsServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			set => _woltersKluwerCollectionsServiceProxy = value;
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
			return View(GetWoltersKluwerCollectionsReportFilters(fromSalesReportPage));
		}

		/// <summary>
		/// Gets the wolters kluwer collections details.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns wolters kluwer collections details.
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				if (!DataValidator.IsValid(request.IsFromSalesReportPage.ToString(CultureInfo.InvariantCulture), request.SalesReportPageHashCode))
				{
					response.Message = TextResources.InvalidRequestMessage;
					return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
				}
				var woltersKluwerCollectionsReportRequest = Mapper.Map<WoltersKluwerCollectionsReportRequest, LI.Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest>(request);
				if (IsCompanyAdministrator)
				{
					woltersKluwerCollectionsReportRequest.CompanyId = SessionManager.CompanyId ?? 0;
				}
				if (IsLIadministrator || (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && request.IsFromSalesReportPage))
				{
					woltersKluwerCollectionsReportRequest.CompanyId = request.CompanyId;
				}
				var woltersKluwerCollectionsDetails = WoltersKluwerCollectionsReportsService.GetWoltersKluwerCollectionsDetails(woltersKluwerCollectionsReportRequest);
				if (woltersKluwerCollectionsDetails != null)
				{
					var woltersKluwerCollectionsReportData = ParseReportData(woltersKluwerCollectionsDetails);
					response.Success = true;
					response.Data = woltersKluwerCollectionsReportData;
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
		public JsonResult Export(WoltersKluwerCollectionsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				if (!DataValidator.IsValid(request.IsFromSalesReportPage.ToString(CultureInfo.InvariantCulture), request.SalesReportPageHashCode))
				{
					response.Message = TextResources.InvalidRequestMessage;
					return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
				}
				var woltersKluwerCollectionsReportRequest = Mapper.Map<WoltersKluwerCollectionsReportRequest, LI.Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest>(request);
				if (IsCompanyAdministrator && !request.IsFromSalesReportPage)
				{
					woltersKluwerCollectionsReportRequest.CompanyId = SessionManager.CompanyId ?? 0;
					woltersKluwerCollectionsReportRequest.IsCompanyAdministrator = IsCompanyAdministrator;
				}
				if (IsLIadministrator || (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && request.IsFromSalesReportPage))
				{
					woltersKluwerCollectionsReportRequest.CompanyId = request.CompanyId;
				}
				woltersKluwerCollectionsReportRequest.ExportedBy = SessionManager.UserId ?? 0;
				WoltersKluwerCollectionsReportsService.Export(woltersKluwerCollectionsReportRequest);
				response.Success = true;
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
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
		public ActionResult SaveReportExportSchedule(Models.Report.ReportExportScheduleData<WoltersKluwerCollectionsReportRequest> request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				if (!DataValidator.IsValid(request.ReportExportScheduleFiltersData.IsFromSalesReportPage.ToString(CultureInfo.InvariantCulture), request.ReportExportScheduleFiltersData.SalesReportPageHashCode))
				{
					return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
				}
				if (!CommonFunction.IsValidEmailAddress(request.Email))
				{
					return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
				}
				if (IsCompanyAdministrator && !request.ReportExportScheduleFiltersData.IsFromSalesReportPage)
				{
					request.ReportExportScheduleFiltersData.CompanyId = SessionManager.CompanyId ?? 0;
					request.ReportExportScheduleFiltersData.IsCompanyAdministrator = IsCompanyAdministrator;
				}
				request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
				var scheduledRequest = Mapper.Map<Models.Report.ReportExportScheduleData<WoltersKluwerCollectionsReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportRequest>>(request);
				scheduledRequest.UserId = SessionManager.UserId ?? 0;
				scheduledRequest.ReportCode = ReportType.WoltersKluwerCollections;
				scheduledRequest.ScheduledFor = ReportsHelper.GetScheduledFor(request.ReportExportScheduleFiltersData.IsFromSalesReportPage);
				response.Success = true;
				response.Data = WoltersKluwerCollectionsReportsService.SaveExportSchedule(scheduledRequest);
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
			var reportCode = ReportType.WoltersKluwerCollections;
			var data = WoltersKluwerCollectionsReportsService.GetExportSchedules(SessionManager.UserId ?? 0, reportCode, ReportsHelper.GetScheduledFor(isFromSalesReportPage));
			if (data.HasItem())
			{
				response.Success = true;
				response.Data = data;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the wolters kluwer collections report filters.
		/// </summary>
		/// <returns>
		/// Returns Wolters kluwer collections report view model
		/// </returns>
		private WoltersKluwerCollectionsReportViewModel GetWoltersKluwerCollectionsReportFilters(bool fromSalesReportPage)
		{
			var woltersKluwerCollectionsReportViewModel = new WoltersKluwerCollectionsReportViewModel();
			var request = new WoltersKluwerCollectionsReportFilterRequest { IsFromSalesReportPage = fromSalesReportPage, IsLIAdministrator = IsLIadministrator, CompanyId = SessionManager.CompanyId ?? 0 };
			var woltersKluwerCollectionsReportFilterData = DefaultCriteriaProviderService.GetWoltersKluwerCollectionsReportFilters(request);
			if (woltersKluwerCollectionsReportFilterData != null)
			{
				woltersKluwerCollectionsReportViewModel = Mapper.Map<WoltersKluwerCollectionsReportFilterData, WoltersKluwerCollectionsReportViewModel>(woltersKluwerCollectionsReportFilterData);
				woltersKluwerCollectionsReportViewModel.LawAreaOptions.Clear();
				woltersKluwerCollectionsReportViewModel.LawAreaOptions.Add(new SelectListItem { Text = TextResources.All, Value = string.Empty, Selected = true });
				woltersKluwerCollectionsReportViewModel.Collections.Clear();
				woltersKluwerCollectionsReportViewModel.Collections.Add(new SelectListItem { Text = TextResources.All, Value = "0", Selected = true });
				if (woltersKluwerCollectionsReportFilterData.LawAreas.HasItem())
				{
					woltersKluwerCollectionsReportViewModel.LawAreaOptions.AddRange(woltersKluwerCollectionsReportFilterData.LawAreas.Select(x => new SelectListItem { Text = x, Value = x }).ToList());
				}
				if (woltersKluwerCollectionsReportViewModel.SubSites.Count > 0)
				{
					woltersKluwerCollectionsReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
				}
				if (woltersKluwerCollectionsReportViewModel.SourceTypes.Count > 0)
				{
					woltersKluwerCollectionsReportViewModel.SourceTypes.Insert(0, new SourceTypeData { Text = TextResources.All });
				}
				if (woltersKluwerCollectionsReportFilterData.Collections.Count > 0)
				{
					woltersKluwerCollectionsReportViewModel.Collections.AddRange(woltersKluwerCollectionsReportFilterData.Collections.Select(x => new SelectListItem { Text = x.PublicationName, Value = x.PublicationId.ToString(CultureInfo.InvariantCulture) }).ToList());
				}
				if (IsLIadministrator || (SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && fromSalesReportPage))
				{
					woltersKluwerCollectionsReportViewModel.IsFromSalesReportPage = request.IsFromSalesReportPage;
					woltersKluwerCollectionsReportViewModel.Companies.Clear();
					woltersKluwerCollectionsReportViewModel.Companies.AddRange(GetCompanies(woltersKluwerCollectionsReportFilterData.Companies));
				}
				var hash = DataValidator.GetHash(fromSalesReportPage.ToString());
				woltersKluwerCollectionsReportViewModel.SalesReportPageHashCode = hash;
			}
			return woltersKluwerCollectionsReportViewModel;
		}

		/// <summary>
		/// Parses the report data.
		/// </summary>
		/// <param name="woltersKluwerCollectionsReportResponse">The wolters kluwer collections report response.</param>
		/// <returns>
		/// Returns Wolters kluwer collections report response
		/// </returns>
		private static WoltersKluwerCollectionsReportResponse ParseReportData(LI.Model.BusinessModel.Reports.WoltersKluwerCollections.WoltersKluwerCollectionsReportResponse woltersKluwerCollectionsReportResponse)
		{
			var response = new WoltersKluwerCollectionsReportResponse();
			if (woltersKluwerCollectionsReportResponse != null && woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.HasItem())
			{
				var woltersKluwerCollections = woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.GroupBy(m => new { m.Publication, m.SourceType, m.LawArea }).Select(x => new WoltersKluwerCollectionsReportDetails
				{
					Publication = x.Key.Publication,
					LawArea = x.Key.LawArea,
					SourceType = x.Key.SourceType,
				}).ToList();
				foreach (var data in woltersKluwerCollections)
				{
					var collections = woltersKluwerCollectionsReportResponse.WoltersKluwerCollectionsReportData.Where(x => string.Equals(x.Publication, data.Publication, StringComparison.OrdinalIgnoreCase)).Select(x => x.CollectionName).ToList();
					data.Collections.AddRange(collections);
				}
				response.WoltersKluwerCollectionsReportDetails.AddRange(woltersKluwerCollections);
				response.TotalRows = woltersKluwerCollectionsReportResponse.TotalRows;
			}
			return response;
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
		/// Gets indicating whether this instance is company administrator with new company admin reports enabled.
		/// </summary>
		/// <value>
		/// True, if this instance is company administrator; otherwise, false.
		/// </value>
		private static bool IsCompanyAdministrator => SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator);

		/// <summary>
		/// Gets a value indicating whether this instance is li administrator.
		/// </summary>
		/// <value>
		/// True, if current user is li administrator; otherwise false.
		/// </value>
		private static bool IsLIadministrator => SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator);

		#endregion
	}
}