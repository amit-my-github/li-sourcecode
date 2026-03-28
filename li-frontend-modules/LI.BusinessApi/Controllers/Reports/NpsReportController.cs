using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.Nps;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Nps;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
	/// <summary>
	/// NPS report controller class
	/// </summary>
	public class NpsReportController : BaseApiController
	{
		#region Methods

		/// <summary>
		/// Gets the NPS score chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetNpsScoreChartData(NpsReportRequest npsReportRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (npsReportRequest != null)
				{
					var npsReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = npsReportChartProvider.GetNpsScoreChartData(npsReportRequest);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(npsReportRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Sends the chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns> Returns HTTP action result </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult NpsReportExport(NpsReportRequest npsReportRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (npsReportRequest != null)
				{
					var npsReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					npsReportSender.SendNpsReport(npsReportRequest);
					return Ok();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(npsReportRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the NPS monthly report data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetNpsMonthlyReportData(NpsReportRequest npsReportRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (npsReportRequest != null)
				{
					var npsReportDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = npsReportDataProvider.GetNpsMonthlyReportData(npsReportRequest);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(npsReportRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the NPS driver chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetNpsDriverChart(NpsReportRequest npsReportRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (npsReportRequest != null)
				{
					var NpsReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = NpsReportChartProvider.GetNpsDriversChart(npsReportRequest);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(npsReportRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the NPS score chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetNpsResponsesReportData(NpsReportRequest npsReportRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (npsReportRequest != null)
				{
					var npsReportDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = npsReportDataProvider.GetNpsResponsesReportData(npsReportRequest);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(npsReportRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the NPS response user details.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpGet]
		public IHttpActionResult GetNpsResponseUserDetails(int userId)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var npsReportDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = npsReportDataProvider.GetNpsResponseUserDetails(userId);
					return response != null ? (IHttpActionResult)Ok(response) : NotFound();
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the NPS usage type chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult GetNpsUsageTypeChart(NpsReportRequest npsReportRequest)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (npsReportRequest != null)
				{
					var NpsReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INpsReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = NpsReportChartProvider.GetNpsUsageTypeChart(npsReportRequest);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(npsReportRequest)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Saves the export schedule.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		[HttpPost]
		public IHttpActionResult SaveExportSchedule(ReportExportScheduleData<NpsReportRequest> request)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (request != null)
				{
					var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = reportExportScheduleManager.SaveExportSchedule(request);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		/// <summary>
		/// Gets the export schedules.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="reportCode">The report code.</param>
		/// <param name="scheduleFor">The schedule for.</param>
		/// <returns>
		/// Returns HTTP action result
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
		public IHttpActionResult GetExportSchedules(int userId, string reportCode, string scheduleFor)
		{
			if (!string.IsNullOrWhiteSpace(SubSiteCode))
			{
				if (userId > 0)
				{
					var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
					var response = reportExportScheduleManager.GetExportSchedules<NpsReportScheduleResponse>(userId, reportCode, scheduleFor);
					return Ok(response);
				}
				return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
			}
			return BadRequest(CustomResponseMessage.NullSiteCode);
		}

		#endregion
	}
}
