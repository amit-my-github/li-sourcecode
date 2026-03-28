using LI.Data.Entity;
using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;
namespace LI.BusinessLayer.Report.ApplicationUsage
{
    /// <summary>
    /// Interface of Excel generator.
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the specified application usage report request.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <param name="exportReportData">The exportreport data.</param>
        /// <param name="searchType">The searchtype.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(ApplicationUsageReportRequest applicationUsageReportRequest, ExportReportData exportReportData, List<SearchType> searchType);
    }
}
