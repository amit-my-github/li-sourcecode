using LI.Model.BusinessModel.Reports.GeneralReport;

namespace LI.BusinessLayer.Report.General
{
    /// <summary>
    /// General report chart provider interface.
    /// </summary>
    public interface IGeneralReportChartProvider: IBusinessBase 
    {
        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        GeneralReportData GetChartData(GeneralReportRequest request);

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        GeneralReportData GetNetPromoterScoreChartData(GeneralReportRequest request);

        /// <summary>
        /// Gets the company details for general report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return company details for general report
        /// </returns>
        GeneralReportData GetCompanyDetailsForGeneralReport(GeneralReportRequest request);

        /// <summary>
        /// Gets the unique user visits chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        GeneralReportData GetUniqueUserVisitsChartData(GeneralReportRequest request);
    }
}
