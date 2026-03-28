using LI.Model.BusinessModel.Reports.AutoComplete;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Interface for the excel generator.
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="reportType">Type of the report.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(AutoCompleteReportRequest request, AutoCompleteReportData exportReportData, string reportType);

        #endregion
    }
}
