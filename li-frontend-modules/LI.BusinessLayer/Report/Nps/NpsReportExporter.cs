using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.Nps;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS report exporter class
    /// </summary>
    public class NpsReportExporter : BusinessBase, INpsReportExporter
    {
        #region Member variables

        /// <summary>
        /// The NPS report chart
        /// </summary>
        private readonly INpsReportChart _npsReportChart;

        /// <summary>
        /// The NPS report excel generator
        /// </summary>
        private readonly INpsReportExcelGenerator _npsReportExcelGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportExporter"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsReportChart">The NPS report chart.</param>
        /// <param name="npsReportExcelGenerator">The NPS report excel generator.</param>
        public NpsReportExporter(string subSiteCode, INpsReportChart npsReportChart, INpsReportExcelGenerator npsReportExcelGenerator)
        {
            _npsReportExcelGenerator = npsReportExcelGenerator;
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
            _npsReportExcelGenerator.SubSiteCode = subSiteCode;
            _npsReportChart.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _npsReportExcelGenerator.UiCultureCode = uiCultureCode;
            _npsReportChart.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the NPS score data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS score data to export
        /// </returns>
        public byte[] GetNpsScoreDataToExport(NpsReportRequest request)
        {
            if (request != null)
            {
                var isCompanyExist = _npsReportChart.SetCompanyIdsAndReportPeriod(request);
                if (isCompanyExist)
                {
                    var response = _npsReportChart.GetNpsScoreChartData(request);
                    if (response != null && (response.NpsScore.Any(x => x.Score > 0) || response.PreviousYearNpsScore.Any(x => x.Score > 0)))
                    {
                        return _npsReportExcelGenerator.Export(request, response);
                    }
                }
            }
            return new byte[0];
        }

        /// <summary>
        /// Gets the NPS monthly data to export.
        /// </summary>
        /// <param name="npsMonthlyDataList">The NPS monthly data list.</param>
        /// <returns>
        /// Returns NPS monthly data to export
        /// </returns>
        public byte[] GetNpsMonthlyDataToExport(ICollection<NpsMonthlyReportData> npsMonthlyDataList)
        {
            return npsMonthlyDataList.HasItem() ? _npsReportExcelGenerator.ExportMonthlyData(npsMonthlyDataList) : (new byte[0]);
        }

        /// <summary>
        /// Gets the NPS driver export data.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns NPS driver data to export
        /// </returns>
        public byte[] GetNpsDriversData(NpsDriverExportReportResponse response)
        {
            return response != null ? _npsReportExcelGenerator.ExportDriversData(response) : new byte[0];
        }

        /// <summary>
        /// Gets the NPS usage type data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS usage type data to export
        /// </returns>
        public byte[] GetNpsUsageTypeData(NpsReportRequest request)
        {
            if (request != null)
            {
                var isCompanyExist = _npsReportChart.SetCompanyIdsAndReportPeriod(request);
                if (isCompanyExist)
                {
                    var response = _npsReportChart.GetNpsUsageTypeChart(request);
                    if (response != null && (response.NpsUsageType.Any(x => x.Count > 0) || response.PreviousYearNpsUsageType.Any(x => x.Count > 0)))
                    {
                        return _npsReportExcelGenerator.ExportUsageTypeData(request, response);
                    }
                }
            }
            return new byte[0];
        }

        /// <summary>
        /// Gets the NPS responses data to export.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <returns>
        /// Returns the export data of NPS responses.
        /// </returns>
        public byte[] GetNpsResponsesDataToExport(NpsReportResponse response)
        {
            return response != null ? _npsReportExcelGenerator.ExportNpsResponsesData(response) : (new byte[0]);
        }

        #endregion
    }
}

