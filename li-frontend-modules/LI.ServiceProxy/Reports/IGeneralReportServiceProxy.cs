using LI.Model.BusinessModel.Reports.GeneralReport;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// General report service proxy
    /// </summary>
    public interface IGeneralReportServiceProxy: IServiceProxyBase
    {

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        GeneralReportData GetChartData(GeneralReportRequest generalReportRequest);

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        GeneralReportData GetNetPromoterScoreChartData(GeneralReportRequest generalReportRequest);

        /// <summary>
        /// Gets the company details for general report.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Return company details for general report
        /// </returns>
        GeneralReportData GetCompanyDetailsForGeneralReport(GeneralReportRequest generalReportRequest);

        /// <summary>
        /// Gets the unique user visits chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>Return the unique user visits chart data.</returns>
        GeneralReportData GetUniqueUserVisitsChartData(GeneralReportRequest generalReportRequest); 

    }
}
