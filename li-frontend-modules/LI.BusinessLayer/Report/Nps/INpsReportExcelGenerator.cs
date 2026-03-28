using LI.Model.BusinessModel.Reports.Nps;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// Interface for the NPS report excel generator.
    /// </summary>
    public interface INpsReportExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(NpsReportRequest request, NpsReportResponse exportReportData);

        /// <summary>
        /// Exports the driver data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data of drivers.
        /// </returns>
        byte[] ExportDriversData(NpsDriverExportReportResponse exportReportData);
		
        /// <summary>
        /// Exports the monthly data.
        /// </summary>
        /// <param name="npsMonthlyDataList">The NPS monthly data list.</param>
        /// <returns>
        /// Returns the export data of monthly data
        /// </returns>
        byte[] ExportMonthlyData(ICollection<NpsMonthlyReportData> npsMonthlyDataList);

        /// <summary>
        /// Exports the usage type data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data of usage types.
        /// </returns>
        byte[] ExportUsageTypeData(NpsReportRequest request, NpsUsageTypeReportResponse exportReportData);
		
        /// <summary>
        /// Exports the NPS responses data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data of NPS responses.
        /// </returns>
        byte[] ExportNpsResponsesData(NpsReportResponse exportReportData);

        #endregion
    }
}
