using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Nps;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
	/// <summary>
	/// NPS report service proxy class
	/// </summary>
	public class NpsReportServiceProxy : ServiceProxyBase, INpsReportServiceProxy
	{
		#region Member variables

		/// <summary>
		/// The extended timeout
		/// </summary>
		private const double ExtendedTimeout = 120;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="NpsReportServiceProxy"/> class.
		/// </summary>
		/// <param name="siteCode">The site code.</param>
		public NpsReportServiceProxy(string siteCode)
		{
			ServiceUrlPrefix = "api/Reports/NpsReport/";
			SubSiteCode = siteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the NPS score chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		public NpsReportResponse GetNpsScoreChartData(NpsReportRequest npsReportRequest)
		{
			return MakeRequest<NpsReportResponse, NpsReportRequest>("GetNpsScoreChartData", ServiceRequestType.Post, npsReportRequest, ExtendedTimeout);
		}

		/// <summary>
		/// Sends the chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		public void NpsReportExport(NpsReportRequest npsReportRequest)
		{
			MakeRequest<object, NpsReportRequest>("NpsReportExport", ServiceRequestType.Post, npsReportRequest, ExtendedTimeout);
		}

		/// <summary>
		/// Gets the NPS monthly report data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS monthly report data
		/// </returns>
		public ICollection<NpsMonthlyReportData> GetNpsMonthlyReportData(NpsReportRequest npsReportRequest)
		{
			return MakeRequest<ICollection<NpsMonthlyReportData>, NpsReportRequest>("GetNpsMonthlyReportData", ServiceRequestType.Post, npsReportRequest, ExtendedTimeout);
		}

		/// <summary>
		/// Gets the NPS driver chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		public NpsReportResponse GetNpsDriverChart(NpsReportRequest npsReportRequest)
		{
			return MakeRequest<NpsReportResponse, NpsReportRequest>("GetNpsDriverChart", ServiceRequestType.Post, npsReportRequest, ExtendedTimeout);
		}

		/// <summary>
		/// Gets the NPS usage type chart.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS usage type report response
		/// </returns>
		public NpsUsageTypeReportResponse GetNpsUsageTypeChart(NpsReportRequest npsReportRequest)
		{
			return MakeRequest<NpsUsageTypeReportResponse, NpsReportRequest>("GetNpsUsageTypeChart", ServiceRequestType.Post, npsReportRequest, ExtendedTimeout);
		}
		
		/// <summary>
		/// Gets the NPS responses chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		public NpsReportResponse GetNpsResponsesReportData(NpsReportRequest npsReportRequest)
		{
			return MakeRequest<NpsReportResponse, NpsReportRequest>("GetNpsResponsesReportData", ServiceRequestType.Post, npsReportRequest, ExtendedTimeout);
		}

		/// <summary>
		/// Gets the NPS response user details.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		public NpsUserMetadata GetNpsResponseUserDetails(int userId)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"userId", userId.ToString(CultureInfo.InvariantCulture)}
			};
			return GetRequest<NpsUserMetadata>("GetNpsResponseUserDetails", queryParam);
		}

		/// <summary>
		/// Saves the export schedule.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns schedule id
		/// </returns>
		public long SaveExportSchedule(ReportExportScheduleData<NpsReportRequest> request)
		{
			return MakeRequest<long, ReportExportScheduleData<NpsReportRequest>>("SaveExportSchedule", ServiceRequestType.Post, request);
		}

		/// <summary>
		/// Gets the export schedules.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="reportCode">The report code.</param>
		/// <param name="scheduleFor">The schedule for.</param>
		/// <returns>
		/// Returns export schedule data
		/// </returns>
		public ICollection<ReportExportScheduleData<NpsReportScheduleResponse>> GetExportSchedules(int userId, string reportCode, string scheduleFor)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"userId", userId.ToString(CultureInfo.InvariantCulture)},
				{"reportCode", reportCode },
				{"scheduleFor", scheduleFor }
			};
			return GetRequest<ICollection<ReportExportScheduleData<NpsReportScheduleResponse>>>("GetExportSchedules", queryParam);
		}

		#endregion
	}
}