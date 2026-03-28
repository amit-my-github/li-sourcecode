using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.AutoComplete;
using System.Linq;

namespace LI.BusinessLayer.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete report provider class
    /// </summary>
    public class AutoCompleteReportProvider : BusinessBase, IAutoCompleteReportProvider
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="autoCompleteReportChartProvider">The automatic complete report chart provider.</param>
        /// <param name="companyRepository">The company repository.</param>
        public AutoCompleteReportProvider(string subSiteCode, IAutoCompleteReportChartProvider autoCompleteReportChartProvider, ICompanyRepository companyRepository)
        {
            _autoCompleteReportChartProvider = autoCompleteReportChartProvider;
            _companyRepository = companyRepository;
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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _autoCompleteReportChartProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the total clicks report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetTotalClicksReport(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new AutoCompleteReportData();
            }
            SetCompanyIdsAndReportPeriod(request);
            return _autoCompleteReportChartProvider.GetChartData(request);
        }

        /// <summary>
        /// Gets the position clicked histogram report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetPositionClickedHistogramReport(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new AutoCompleteReportData();
            }
            SetCompanyIdsAndReportPeriod(request);
            return _autoCompleteReportChartProvider.GetPositionClickedHistogramChartData(request);
        }

        /// <summary>
        /// Gets the unique users report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetUniqueUsersReport(AutoCompleteReportRequest request)
        {
            if (request == null)
            {
                return new AutoCompleteReportData();
            }
            SetCompanyIdsAndReportPeriod(request);
            return _autoCompleteReportChartProvider.GetUniqueUsersReport(request);
        }

        /// <summary>
        /// Gets the total keystrokes saved report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic complete report data
        /// </returns>
        public AutoCompleteReportData GetTotalKeystrokesSavedReportData(AutoCompleteReportRequest request)
        {
            AutoCompleteReportData autoCompleteReportData = null;
            if (request != null)
            {
                SetCompanyIdsAndReportPeriod(request);
                autoCompleteReportData = _autoCompleteReportChartProvider.GetTotalKeystrokesSavedChartData(request);
            }
            return autoCompleteReportData;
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
