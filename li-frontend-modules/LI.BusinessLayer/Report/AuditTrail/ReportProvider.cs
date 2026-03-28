using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Report provider class
    /// </summary>
    public class ReportProvider : BusinessBase, IReportProvider
    {

        #region Member variables

        /// <summary>
        /// The searcher
        /// </summary>
        private readonly ISearcher _searcher;

        /// <summary>
        /// The company
        /// </summary>
        private readonly ICompanyManagement _company;

        /// <summary>
        /// The company statistic repository
        /// </summary>
        private readonly ICompanyStatisticsRepository _companyStatisticRepository;

        /// <summary>
        /// The company detail
        /// </summary>
        private readonly ICompanyDetail _companyDetail;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of ReportProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="searcher">The searcher.</param>
        /// <param name="company">The company.</param>
        /// <param name="companyStatisticRepository">The company statistic repository.</param>
        /// <param name="companyDetail">The company detail.</param>
        public ReportProvider(string subSiteCode, ISearcher searcher, ICompanyManagement company, ICompanyStatisticsRepository companyStatisticRepository, ICompanyDetail companyDetail)
        {
            _searcher = searcher;
            _company = company;
            _companyStatisticRepository = companyStatisticRepository;
            _companyDetail = companyDetail;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the report.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns Audit trail response
        /// </returns>
        public AuditTrailResponse GetReport(AuditTrailRequest auditTrailRequest)
        {
            if (auditTrailRequest == null)
            {
                return null;
            }
            auditTrailRequest.Rows = ConfigurationParameter.PageSizeForAdminModule;
            var result = _searcher.Search(auditTrailRequest);
            var response = ParseDocuments(result);
            response.CompanyName = _company.GetCompanyNameById(auditTrailRequest.CompanyId);
            return response;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns chart data.
        /// </returns>
        public AuditTrailOverviewChartResponse GetChartData(int companyId)
        {
            AuditTrailOverviewChartResponse chartResponse = null;
            var contractData = _companyDetail.GetCompanyContractDetails(companyId);
            var companyStatisticDetail = _companyStatisticRepository.GetCompanyStatistics(companyId, contractData.StartDate, contractData.EndDate);
            if (companyStatisticDetail.Any())
            {
                chartResponse = new AuditTrailOverviewChartResponse { FreeUsers = new List<int>(), MaxUsers = new List<int>(), PaidUsers = new List<int>(), Ranges = new List<string>() };
                foreach (var companyStatisticsDto in companyStatisticDetail)
                {
                    chartResponse.PaidUsers.Add(companyStatisticsDto.TotalPaidUsers);
                    chartResponse.MaxUsers.Add(companyStatisticsDto.MaxUsers);
                    chartResponse.FreeUsers.Add(companyStatisticsDto.TotalFreeUsers);
                    chartResponse.Ranges.Add(companyStatisticsDto.Month.ToString(CultureInfo.InvariantCulture) + "-" + companyStatisticsDto.Year.ToString(CultureInfo.InvariantCulture));
                }
            }
            return chartResponse;
        }

        /// <summary>
        /// Gets the audit trails.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns Audit trail response
        /// </returns>
        public AuditTrailResponse GetAuditTrailsForExport(AuditTrailRequest auditTrailRequest)
        {
            var response = new AuditTrailResponse();
            if (auditTrailRequest == null)
            {
                return null;
            }
            var auditTrails = new List<AuditTrailItem>();
            var start = 0;
            var totalResult = 0;
            var fetchedRecord = 0;
            do
            {
                auditTrailRequest.Rows = ConfigurationParameter.SolrRowsForAuditTrailReport;
                auditTrailRequest.StartOffset = start;
                var result = _searcher.Search(auditTrailRequest);
                if (result == null || result.NumberFound == 0 || result.Documents == null || result.Documents.Count == 0) break;
                if (start == 0)
                {
                    totalResult = result.NumberFound;
                }
                response = ParseDocuments(result);
                var parsedAuditTrails = response.AuditTrails;
                if (parsedAuditTrails != null && parsedAuditTrails.Count > 0)
                {
                    auditTrails.AddRange(parsedAuditTrails);
                }
                start += auditTrailRequest.Rows;
                fetchedRecord += result.Documents.Count;
            } while (totalResult > fetchedRecord);
            response.AuditTrails = auditTrails;
            return response;
        }

        /// <summary>
        /// Parses the documents.
        /// </summary>
        /// <param name="result">The result.</param>
        private static AuditTrailResponse ParseDocuments(SolrResult result)
        {
            var response = new AuditTrailResponse();
            var auditTrailItems = new List<AuditTrailItem>();
            if (result.Documents != null && result.Documents.Count > 0)
            {
                auditTrailItems.AddRange(result.Documents.Select(document => new AuditTrailItem
                {
                    AdminName = document.GetValue<string>(AppUsageIndex.AdminName),
                    AdminCompanyName = document.GetValue<string>(AppUsageIndex.AdminCompanyName),
                    ChangedMade = GetHtmlEncodedValue(document.GetValue<string>(AppUsageIndex.ChangesMade)),
                    Timestamp = document.GetValue<DateTime?>(AppUsageIndex.Timestamp)
                }));
                response.AuditTrails = auditTrailItems;
                response.TotalResult = result.NumberFound;
                response.Status = ResponseStatus.Success;
            }
            else
            {
                response.Status = ResponseStatus.NotFound;
            }
            return response;
        }

        /// <summary>
        /// Gets the HTML encoded value.
        /// </summary>
        /// <param name="changesMade">The changes made.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetHtmlEncodedValue(string changesMade)
        {
            var encodedChangesMade = System.Web.HttpUtility.HtmlEncode(changesMade);
            if (!string.IsNullOrWhiteSpace(changesMade) && !string.IsNullOrWhiteSpace(encodedChangesMade))
            {
                var rxExclude = new Regex(Regex.Escape(System.Web.HttpUtility.HtmlEncode(TextSymbol.Linefeed)), RegexOptions.None, TimeSpan.FromSeconds(60));
                encodedChangesMade = rxExclude.Replace(encodedChangesMade, TextSymbol.LineBreak);
            }
            return encodedChangesMade;
        }

        #endregion

    }
}
