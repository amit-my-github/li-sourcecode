using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Nps;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
	/// <summary>
	/// Interface for the NPS report service proxy.
	/// </summary>
	public interface INpsReportServiceProxy : IServiceProxyBase
	{
		#region Methods

		/// <summary>
		/// Gets the NPS score chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		NpsReportResponse GetNpsScoreChartData(NpsReportRequest npsReportRequest);

		/// <summary>
		/// Gets the NPS responses report data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		NpsReportResponse GetNpsResponsesReportData(NpsReportRequest npsReportRequest);

		/// <summary>
		/// Sends the chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		void NpsReportExport(NpsReportRequest npsReportRequest);

		/// <summary>
		/// Gets the NPS monthly report data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS monthly report data
		/// </returns>
		ICollection<NpsMonthlyReportData> GetNpsMonthlyReportData(NpsReportRequest npsReportRequest);

		/// <summary>
		/// Gets the NPS driver chart data.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		NpsReportResponse GetNpsDriverChart(NpsReportRequest npsReportRequest);

		/// <summary>
		/// Gets the NPS usage type chart.
		/// </summary>
		/// <param name="npsReportRequest">The NPS report request.</param>
		/// <returns>
		/// Returns NPS usage type report response
		/// </returns>
		NpsUsageTypeReportResponse GetNpsUsageTypeChart(NpsReportRequest npsReportRequest);

		/// <summary>
		/// Gets the NPS response user details.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns NPS report response
		/// </returns>
		NpsUserMetadata GetNpsResponseUserDetails(int userId);

		/// <summary>
		/// Saves the export schedule.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns schedule id
		/// </returns>
		long SaveExportSchedule(ReportExportScheduleData<NpsReportRequest> request);

		/// <summary>
		/// Gets the export schedules.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="reportCode">The report code.</param>
		/// <param name="scheduleFor">The schedule for.</param>
		/// <returns>
		/// Returns export schedule data
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		ICollection<ReportExportScheduleData<NpsReportScheduleResponse>> GetExportSchedules(int userId, string reportCode, string scheduleFor);

		#endregion
	}
}