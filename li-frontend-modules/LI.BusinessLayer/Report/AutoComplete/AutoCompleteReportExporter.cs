using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.AutoComplete;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete report exporter class
    /// </summary>
    public class AutoCompleteReportExporter : BusinessBase, IAutoCompleteReportExporter
    {
        #region Member variables

        /// <summary>
        /// The automatic complete report chart provider
        /// </summary>
        private readonly IAutoCompleteReportChartProvider _autoCompleteReportChartProvider;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The excel generator
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportExporter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="autoCompleteReportChartProvider">The automatic complete report chart provider.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        public AutoCompleteReportExporter(string subSiteCode, IAutoCompleteReportChartProvider autoCompleteReportChartProvider, ICompanyRepository companyRepository, IExcelGenerator excelGenerator)
        {
            _autoCompleteReportChartProvider = autoCompleteReportChartProvider;
            _companyRepository = companyRepository;
            _excelGenerator = excelGenerator;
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
            _autoCompleteReportChartProvider.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _autoCompleteReportChartProvider.UiCultureCode = uiCultureCode;
            _excelGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Totals the clicks export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] TotalClicksExport(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new byte[0];
            }
            SetCompanyIdsAndReportPeriod(request);
            var chartData = _autoCompleteReportChartProvider.GetChartData(request);
            if (chartData != null && chartData.ChartData?.Count > 0)
            {
                var isPreviousYearOption = !string.IsNullOrWhiteSpace(request.ReportOption) && request.ReportOption.Equals(SearchReportGroup.PreviousYear);
                SetExportReportData(chartData, isPreviousYearOption);
                return _excelGenerator.Export(request, chartData, AutoCompleteReportType.TotalClicks);
            }
            return new byte[0];
        }

        /// <summary>
        /// Positions the clicked histogram export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] PositionClickedHistogramExport(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new byte[0];
            }
            SetCompanyIdsAndReportPeriod(request);
            var chartData = _autoCompleteReportChartProvider.GetPositionClickedHistogramChartData(request);
            return chartData != null && chartData.ChartData?.Count > 0
                ? _excelGenerator.Export(request, chartData, AutoCompleteReportType.PositionClickedHistogram)
                : new byte[0];
        }

        /// <summary>
        /// Exports the unique users.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        public byte[] ExportUniqueUsers(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new byte[0];
            }
            SetCompanyIdsAndReportPeriod(request);
            var chartData = _autoCompleteReportChartProvider.GetUniqueUsersReport(request);
            if (chartData != null && chartData.ChartData?.Count > 0)
            {
                var isPreviousYearOption = !string.IsNullOrWhiteSpace(request.ReportOption) && request.ReportOption.Equals(SearchReportGroup.PreviousYear);
                SetExportReportData(chartData, isPreviousYearOption);
                return _excelGenerator.Export(request, chartData, AutoCompleteReportType.UniqueUsers);
            }
            return new byte[0];
        }

        /// <summary>
        /// Exports the total keystrokes saved.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return export data
        /// </returns>
        public byte[] ExportTotalKeystrokesSaved(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new byte[0];
            }
            SetCompanyIdsAndReportPeriod(request);
            var chartData = _autoCompleteReportChartProvider.GetTotalKeystrokesSavedChartData(request);
            return chartData != null && chartData.ChartData?.Count > 0
                ? _excelGenerator.Export(request, chartData, AutoCompleteReportType.TotalKeystrokesSaved)
                : new byte[0];
        }

        /// <summary>
        /// Sets the export report data.
        /// </summary>
        /// <param name="exportReportData">The export report data.</param>
        /// <param name="isPreviousYearOption">Set to true if is previous year option.</param>
        private static void SetExportReportData(AutoCompleteReportData exportReportData, bool isPreviousYearOption)
        {
            var exportData = new List<TotalClicksReportData>();
            SetExportData(exportReportData.Categories, exportReportData.Years, exportReportData.ChartData, exportData, false);
            if (exportData.HasItem())
            {
                exportReportData.ChartData.Clear();
                exportReportData.ChartData.AddRange(exportData);
            }
            if (isPreviousYearOption)
            {
                exportData.Clear();
                SetExportData(exportReportData.Categories, exportReportData.Years, exportReportData.PreviousYearChartData, exportData, true);
                if (exportData.HasItem())
                {
                    exportReportData.PreviousYearChartData.Clear();
                    exportReportData.PreviousYearChartData.AddRange(exportData);
                }
            }
        }

        /// <summary>
        /// Sets the export data.
        /// </summary>
        /// <param name="autoCompleteTypeData">The automatic complete type data.</param>
        /// <param name="years">The years.</param>
        /// <param name="chartData">The chart data.</param>
        /// <param name="exportData">The export data.</param>
        /// <param name="isPreviousYearOption">Set to true if is previous year option.</param>
        private static void SetExportData(ICollection<string> autoCompleteTypeData, ICollection<string> years, ICollection<TotalClicksReportData> chartData, ICollection<TotalClicksReportData> exportData, bool isPreviousYearOption)
        {
            foreach (var year in years)
            {
                var yearPeriod = year.Split('-');
                var selectedYear = isPreviousYearOption ? Convert.ToString(Convert.ToInt32(yearPeriod[0], CultureInfo.InvariantCulture) - 1, CultureInfo.InvariantCulture) : yearPeriod[0];
                var period = yearPeriod.Length > 1 ? yearPeriod[1] : selectedYear;
                foreach (var item in autoCompleteTypeData)
                {
                    var totalCount = chartData.FirstOrDefault(i => item == i.Name && period == i.Period)?.TotalCount;
                    exportData.Add(new TotalClicksReportData
                    {
                        Year = selectedYear,
                        Period = period,
                        Name = item,
                        TotalCount = totalCount ?? 0
                    });
                }
            }

        }

        /// <summary>
        /// Sets the company ids and report period.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCompanyIdsAndReportPeriod(AutoCompleteReportRequest request)
        {
            request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
            if (!request.CompanyIds.HasItem())
            {
                var companyData = _companyRepository.GetCompaniesByName(string.Empty, 0, false);
                if (companyData.HasItem())
                {
                    request.CompanyIds.AddRange(companyData.Select(item => item.CompID).ToList());
                }
            }
        }

        #endregion
    }
}
