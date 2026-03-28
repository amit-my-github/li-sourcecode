using LI.Model.BusinessModel.Reports.Nps;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS report chart provider class
    /// </summary>
    public class NpsReportChartProvider : BusinessBase, INpsReportChartProvider
    {
        #region Member variables

        /// <summary>
        /// The NPS report chart
        /// </summary>
        private readonly INpsReportChart _npsReportChart;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportChartProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsReportChart">The NPS report chart.</param>
        public NpsReportChartProvider(string subSiteCode, INpsReportChart npsReportChart)
        {
            _npsReportChart = npsReportChart;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _npsReportChart.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _npsReportChart.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the NPS score chart data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsReportResponse GetNpsScoreChartData(NpsReportRequest request)
        {
            if (request != null)
            {
                var isCompanyExist = _npsReportChart.SetCompanyIdsAndReportPeriod(request);
                return isCompanyExist ? _npsReportChart.GetNpsScoreChartData(request) : null;
            }
            return null;
        }

        /// <summary>
        /// Gets the NPS driver chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsReportResponse GetNpsDriversChart(NpsReportRequest request)
        {
            if(request != null)
            {
                var isCompanyExist = _npsReportChart.SetCompanyIdsAndReportPeriod(request);
                return isCompanyExist ? _npsReportChart.GetNpsDriversChart(request) : null;
            }
            return null;
        }

        /// <summary>
        /// Gets the NPS usage type chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsUsageTypeReportResponse GetNpsUsageTypeChart(NpsReportRequest request)
        {
            if (request != null)
            {
                var isCompanyExist = _npsReportChart.SetCompanyIdsAndReportPeriod(request);
                return isCompanyExist ? _npsReportChart.GetNpsUsageTypeChart(request) : null;
            }
            return null;
        }

        #endregion
    }
}
