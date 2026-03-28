using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Security;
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
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
	/// <summary>
	/// NPS report controller class
	/// </summary>
	[RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
	public class NpsReportController : BaseController
	{
		#region Member variables

		/// <summary>
		/// The default criteria provider service proxy
		/// </summary>
		private IDefaultCriteriaProviderServiceProxy _defaultCriteriaProviderServiceProxy;

		/// <summary>
		/// The NPS report service proxy
		/// </summary>
		private INpsReportServiceProxy _npsReportServiceProxy;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the NPS report service proxy.
		/// </summary>
		/// <value>
		/// The NPS report service proxy.
		/// </value>
		public INpsReportServiceProxy NpsReportServiceProxy
		{
			get => _npsReportServiceProxy ?? (_npsReportServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			set => _npsReportServiceProxy = value;
		}

		/// <summary>
		/// Gets or sets the default criteria provider service proxy.
		/// </summary>
		/// <value>
		/// The default criteria provider service proxy.
		/// </value>
		public IDefaultCriteriaProviderServiceProxy DefaultCriteriaProviderServiceProxy
		{
			get => _defaultCriteriaProviderServiceProxy ?? (_defaultCriteriaProviderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDefaultCriteriaProviderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
			set => _defaultCriteriaProviderServiceProxy = value;
		}

		#endregion

		#region Actions

		/// <summary>
		/// Indexes this instance.
		/// </summary>
		/// <returns>
		/// Return NPS report main page
		/// </returns>
		public ActionResult Index()
		{
			var npsReportViewModel = new NpsReportViewModel();
			var npsReportData = DefaultCriteriaProviderServiceProxy.GetNpsReportGeneralFilters();
			if (npsReportData != null)
			{
				npsReportViewModel = Mapper.Map<LI.Model.BusinessModel.Reports.Nps.NpsReportData, NpsReportViewModel>(npsReportData);
				npsReportViewModel.CustomerSegments.Clear();
				npsReportViewModel.CustomerSegments.AddRange(CommonFunction.GetCustomerSegments(npsReportData.CustomerSegmentItems));
				npsReportViewModel.CustomerSegmentUnits.Clear();
				npsReportViewModel.CustomerSegmentUnits.AddRange(CommonFunction.GetCustomerSegmentUnits(npsReportData.CustomerSegmentUnitItems));
				npsReportViewModel.Companies.Clear();
				npsReportViewModel.Companies.AddRange(GetCompanies(npsReportData.Companies));
				npsReportViewModel.Years.Clear();
				npsReportViewModel.Years.AddRange(GetYears());
				if (npsReportViewModel.SubSites.Count > 0)
				{
					npsReportViewModel.SubSites.Insert(0, new SubSiteInformationViewModel { Name = TextResources.SelectAllSites });
				}
				npsReportViewModel.ReportPeriods.AddRange(ReportsHelper.GetReportPeriods());
			}
			var currentDate = DateTime.Now;
			var firstDayOfYear = new DateTime(currentDate.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
			npsReportViewModel.StartDate = firstDayOfYear.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
			npsReportViewModel.EndDate = currentDate.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
			return View(npsReportViewModel);
		}

		/// <summary>
		/// Gets the NPS score report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetNpsScoreReportData(NpsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var npsReportRequest = Mapper.Map<NpsReportRequest, LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>(request);
					npsReportRequest.UserId = SessionManager.UserId ?? 0;
					var responseData = NpsReportServiceProxy.GetNpsScoreChartData(npsReportRequest);
					if (responseData != null)
					{
						response.Success = true;
						response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.Nps.NpsReportResponse, NpsReportResponse>(responseData);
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
		/// NPS the report export.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult NpsReportExport(NpsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = ValidateSendReportRequest(request);
				if (string.IsNullOrWhiteSpace(message))
				{
					var npsReportRequest = Mapper.Map<NpsReportRequest, LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>(request);
					npsReportRequest.UserId = SessionManager.UserId ?? 0;
					NpsReportServiceProxy.NpsReportExport(npsReportRequest);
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
		/// Gets the NPS monthly report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetNpsMonthlyReportData(NpsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var npsReportRequest = Mapper.Map<NpsReportRequest, LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>(request);
				npsReportRequest.UserId = SessionManager.UserId ?? 0;
				var responseData = NpsReportServiceProxy.GetNpsMonthlyReportData(npsReportRequest);
				if (responseData != null)
				{
					response.Success = true;
					response.Data = responseData;
				}
			}
			else
			{
				response.Message = TextResources.AdminReportNotFoundMessage;
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the NPS driver report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetNpsDriversChart(NpsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var userReportRequest = Mapper.Map<NpsReportRequest, LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>(request);
					userReportRequest.UserId = SessionManager.UserId ?? 0;
					var responseData = NpsReportServiceProxy.GetNpsDriverChart(userReportRequest);
					if (responseData != null)
					{
						response.Success = true;
						response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.Nps.NpsReportResponse, NpsReportResponse>(responseData);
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
		/// Gets the NPS responses report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetNpsResponsesReportData(NpsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var npsReportRequest = Mapper.Map<NpsReportRequest, LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>(request);
					npsReportRequest.UserId = SessionManager.UserId ?? 0;
					var responseData = NpsReportServiceProxy.GetNpsResponsesReportData(npsReportRequest);
					if (responseData != null)
					{
						response.Success = true;
						response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.Nps.NpsReportResponse, NpsReportResponse>(responseData);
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
		/// Gets the NPS response user details.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public ActionResult GetNpsResponseUserDetails(int userId)
		{
			if (userId > 0)
			{
				var responseData = NpsReportServiceProxy.GetNpsResponseUserDetails(userId);
				if (responseData != null)
				{
					return PartialView(PartialViewPath.NpsUserMetadata, Mapper.Map<LI.Model.BusinessModel.Reports.Nps.NpsUserMetadata, NpsUserMetadataViewModel>(responseData));
				}
			}
			return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
		}

		/// <summary>
		/// Gets the NPS usage type chart.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns Json result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public JsonResult GetNpsUsageTypeChart(NpsReportRequest request)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				var message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
				if (string.IsNullOrWhiteSpace(message))
				{
					var userReportRequest = Mapper.Map<NpsReportRequest, LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>(request);
					userReportRequest.UserId = SessionManager.UserId ?? 0;
					var responseData = NpsReportServiceProxy.GetNpsUsageTypeChart(userReportRequest);
					if (responseData != null)
					{
						response.Success = true;
						response.Data = Mapper.Map<LI.Model.BusinessModel.Reports.Nps.NpsUsageTypeReportResponse, NpsUsageTypeReportResponse>(responseData);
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
		/// Saves the report export schedule.
		/// </summary>
		/// <returns>
		/// Returns Action result
		/// </returns>
		[HttpPost]
		[ValidateHttpAntiForgeryToken]
		[ActionSessionState(SessionStateBehavior.ReadOnly)]
		public ActionResult SaveReportExportSchedule(ReportExportScheduleData<NpsReportRequest> request, string reportCodeHash)
		{
			var response = new JsonResponse();
			if (request != null)
			{
				if (!DataValidator.IsValid(request.ReportCode, reportCodeHash))
				{
					return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
				}
				if (!CommonFunction.IsValidEmailAddress(request.Email))
				{
					return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
				}
				request.ScheduleType = string.Equals(request.ScheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? request.ScheduleType : ReportScheduleType.Weekly;
				var scheduledRequest = Mapper.Map<ReportExportScheduleData<NpsReportRequest>, LI.Model.BusinessModel.Reports.ReportExportScheduleData<LI.Model.BusinessModel.Reports.Nps.NpsReportRequest>>(request);
				scheduledRequest.UserId = SessionManager.UserId ?? 0;
				scheduledRequest.ScheduledFor = UserRole.LegalIntelligenceAdministrator;
				response.Success = true;
				response.Data = NpsReportServiceProxy.SaveExportSchedule(scheduledRequest);
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8);
		}

		/// <summary>
		/// Gets the export schedules.
		/// </summary>
		/// <param name="reportCode">The report code.</param>
		/// <param name="reportCodeHash">The report code hash.</param>
		/// <returns>
		/// Returns export schedule data
		/// </returns>
		public JsonResult GetExportSchedules(string reportCode, string reportCodeHash)
		{
			var response = new JsonResponse();
			if (!string.IsNullOrWhiteSpace(reportCode))
			{
				if (!DataValidator.IsValid(reportCode, reportCodeHash))
				{
					return Json(LightBoxResult.GetResult(false, false, false, TextResources.InvalidRequestMessage), ContentType.ApplicationJson, Encoding.UTF8);
				}
				var data = NpsReportServiceProxy.GetExportSchedules(SessionManager.UserId ?? 0, reportCode, UserRole.LegalIntelligenceAdministrator);
				if (data.HasItem())
				{
					response.Success = true;
					response.Data = data;
				}
			}
			return Json(response, ContentType.ApplicationJson, Encoding.UTF8, JsonRequestBehavior.AllowGet);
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
		/// Gets the years.
		/// </summary>
		/// <returns>
		/// Returns list of years.
		/// </returns>
		private static ICollection<SelectListItem> GetYears()
		{
			var currentYear = DateTime.Now.Year;
			var yearList = new List<SelectListItem> {
				new SelectListItem {
						Text = currentYear.ToString(CultureInfo.InvariantCulture),
						Value = currentYear.ToString(CultureInfo.InvariantCulture),
						Selected = true
				}
			};
			for (int i = currentYear - 1; i >= 2019; i--)
			{
				yearList.Add(new SelectListItem
				{
					Text = i.ToString(CultureInfo.InvariantCulture),
					Value = i.ToString(CultureInfo.InvariantCulture)
				});

			}
			return yearList;
		}

		/// <summary>
		/// Validates the send report request.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns validation message
		/// </returns>
		private static string ValidateSendReportRequest(NpsReportRequest request)
		{
			var message = string.Empty;
			if (!string.Equals(request.ReportName, NpsReportType.NpsMonthlyData, StringComparison.OrdinalIgnoreCase))
			{
				message = CommonFunction.GetDateValidationMessage(request.StartDate, request.EndDate);
			}
			return message;
		}

		#endregion
	}
}