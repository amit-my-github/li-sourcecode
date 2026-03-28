using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.Users;
using System.Linq;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Users report chart provider class
    /// </summary>
    public class UsersReportChartProvider : BusinessBase, IUsersReportChartProvider
    {
        #region Member variables

        /// <summary>
        /// The users report chart
        /// </summary>
        private readonly IUsersReportChart _usersReportChart;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportChartProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="usersReportChart">The users report chart.</param>
        /// <param name="companyRepository">The company repository.</param>
        public UsersReportChartProvider(string subSiteCode, IUsersReportChart usersReportChart, ICompanyRepository companyRepository)
        {
            _usersReportChart = usersReportChart;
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
            _usersReportChart.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _usersReportChart.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Users report response
        /// </returns>
        public UsersReportResponse GetChart(UsersReportRequest request)
        {
            if (request == null) { return new UsersReportResponse(); }
            SetCompanyIdsAndReportPeriod(request);
            var response = _usersReportChart.GetChartData(request);
            return response;
        }

        /// <summary>
        /// Sets the company ids and report period.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCompanyIdsAndReportPeriod(UsersReportRequest request)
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
