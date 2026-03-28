using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop chart data provider class.
    /// </summary>
    public class BookshopChartDataProvider : BusinessBase, IBookshopChartDataProvider
    {

        #region Member variables

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly IResultParser _resultParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopChartDataProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        /// <param name="resultParser">The result parser.</param>
        public BookshopChartDataProvider(string subSiteCode, IBookshopOrderRepository bookshopOrderRepository, IResultParser resultParser)
        {
            _bookshopOrderRepository = bookshopOrderRepository;
            _resultParser = resultParser;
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
            _resultParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _resultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the shop purchase report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <returns>
        /// Returns shop purchase report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public BookshopReportResponse GetShopPurchaseReportData(BookshopReportDataRequest bookshopReportDataRequest)
        {
            var bookshopReportResponse = new BookshopReportResponse();
            if (bookshopReportDataRequest != null)
            {
                var bookshopPurchaseMetadata = new DataSet { Locale = CultureInfo.InvariantCulture };
                _bookshopOrderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var isPreviousYearReportRequest = string.Equals(SearchReportGroup.PreviousYear, bookshopReportDataRequest.ReportOption, StringComparison.OrdinalIgnoreCase);
                if (isPreviousYearReportRequest)
                {
                    var dataTable = _bookshopOrderRepository.GetBookshopPurchaseStatistics(bookshopReportDataRequest.StartDate.AddYears(-1), bookshopReportDataRequest.EndDate.AddYears(-1), bookshopReportDataRequest.ReportPeriod, bookshopReportDataRequest.Publishers, bookshopReportDataRequest.BookTitles, bookshopReportDataRequest.CompanyIds).Tables[0].Copy();
                    if (dataTable.HasRow())
                    {
                        dataTable.TableName = "PreviousYearData";
                        bookshopPurchaseMetadata.Tables.Add(dataTable);
                    }
                }
                var data = _bookshopOrderRepository.GetBookshopPurchaseStatistics(bookshopReportDataRequest.StartDate, bookshopReportDataRequest.EndDate, bookshopReportDataRequest.ReportPeriod, bookshopReportDataRequest.Publishers, bookshopReportDataRequest.BookTitles, bookshopReportDataRequest.CompanyIds).Tables[0].Copy();
                if (data.HasRow())
                {
                    data.TableName = "CurrentYearData";
                    bookshopPurchaseMetadata.Tables.Add(data);
                }
                bookshopReportResponse = _resultParser.Parse(bookshopPurchaseMetadata, bookshopReportDataRequest);
            }
            return bookshopReportResponse;
        }

        /// <summary>
        /// Gets the shop earning report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <returns>
        /// Returns shop earning report data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public BookshopReportResponse GetShopEarningReportData(BookshopReportDataRequest bookshopReportDataRequest)
        {
            var bookshopReportResponse = new BookshopReportResponse();
            if (bookshopReportDataRequest != null)
            {
                var bookshopEarningStatistics = new DataSet { Locale = CultureInfo.InvariantCulture };
                _bookshopOrderRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var isPreviousYearReportRequest = string.Equals(SearchReportGroup.PreviousYear, bookshopReportDataRequest.ReportOption, StringComparison.OrdinalIgnoreCase);
                if (isPreviousYearReportRequest)
                {
                    var dataTable = _bookshopOrderRepository.GetBookshopEarningStatistics(bookshopReportDataRequest.StartDate.AddYears(-1), bookshopReportDataRequest.EndDate.AddYears(-1), bookshopReportDataRequest.ReportPeriod, bookshopReportDataRequest.Publishers, bookshopReportDataRequest.BookTitles, bookshopReportDataRequest.CompanyIds).Tables[0].Copy();
                    if (dataTable.HasRow())
                    {
                        dataTable.TableName = "PreviousYearData";
                        bookshopEarningStatistics.Tables.Add(dataTable);
                    }
                }
                var data = _bookshopOrderRepository.GetBookshopEarningStatistics(bookshopReportDataRequest.StartDate, bookshopReportDataRequest.EndDate, bookshopReportDataRequest.ReportPeriod, bookshopReportDataRequest.Publishers, bookshopReportDataRequest.BookTitles, bookshopReportDataRequest.CompanyIds).Tables[0].Copy();
                if (data.HasRow())
                {
                    data.TableName = "CurrentYearData";
                    bookshopEarningStatistics.Tables.Add(data);
                }
                bookshopReportResponse = _resultParser.Parse(bookshopEarningStatistics, bookshopReportDataRequest);
            }
            return bookshopReportResponse;
        }

        #endregion

    }
}
