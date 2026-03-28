using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the wolters kluwer collections reports service proxy.
    /// </summary>
    public interface IWoltersKluwerCollectionsReportsServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the wolters kluwer collections details.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        /// <returns>
        /// Returns Wolters kluwer collections report response
        /// </returns>
        WoltersKluwerCollectionsReportResponse GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest);

        /// <summary>
        /// Exports the specified wolters kluwer collections report request.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        void Export(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest);

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        long SaveExportSchedule(ReportExportScheduleData<WoltersKluwerCollectionsReportRequest> request);

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedule data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<ReportExportScheduleData<WoltersKluwerCollectionsReportData>> GetExportSchedules(int userId, string reportCode, string scheduledFor);

        #endregion
    }
}
