using LI.Model.BusinessModel.Reports.Nps;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// Interface for the NPS report exporter.
    /// </summary>
    public interface INpsReportExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the NPS score data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS score data to export
        /// </returns>
        byte[] GetNpsScoreDataToExport(NpsReportRequest request);

        /// <summary>
        /// Gets the NPS monthly data to export.
        /// </summary>
        /// <param name="npsMonthlyDataList">The NPS monthly data list.</param>
        /// <returns>
        /// Returns NPS monthly data to export
        /// </returns>
        byte[] GetNpsMonthlyDataToExport(ICollection<NpsMonthlyReportData> npsMonthlyDataList);

        /// <summary>
        /// Gets the NPS driver export data.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns NPS driver data to export
        /// </returns>
        byte[] GetNpsDriversData(NpsDriverExportReportResponse response);

        /// <summary>
        /// Gets the NPS usage type data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS usage type data to export
        /// </returns>
        byte[] GetNpsUsageTypeData(NpsReportRequest request);
		
        /// <summary>
        /// Gets the NPS responses data to export.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns the export data of NPS responses.
        /// </returns>
        byte[] GetNpsResponsesDataToExport(NpsReportResponse response);

        #endregion
    }
}
