using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Result parser class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class ResultParser : BusinessBase, IResultParser
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ChartResultParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ResultParser(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses this instance.
        /// </summary>
        /// <param name="dataSet">The data set.</param>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <returns>
        /// Returns bookshop report response.
        /// </returns>
        public BookshopReportResponse Parse(DataSet dataSet, BookshopReportDataRequest bookshopReportDataRequest)
        {
            var bookshopReportResponse = new BookshopReportResponse();
            if (bookshopReportDataRequest != null)
            {
                if (!string.IsNullOrWhiteSpace(bookshopReportDataRequest.ReportOption) && string.Equals(bookshopReportDataRequest.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
                {
                    var data = GetChartData(dataSet, bookshopReportDataRequest, true);
                    SetBookshopChartData(data, bookshopReportResponse, true);
                }
                var data1 = GetChartData(dataSet, bookshopReportDataRequest, false);
                SetBookshopChartData(data1, bookshopReportResponse, false);
            }
            return bookshopReportResponse;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="dataSet">The data set.</param>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="isPreviousYearOption">if set to <c>true</c> [is previous year option].</param>
        /// <returns>
        /// Return bookshop chart data
        /// </returns>
        private static IList<Dictionary<string, decimal>> GetChartData(DataSet dataSet, BookshopReportDataRequest bookshopReportDataRequest, bool isPreviousYearOption)
        {
            var dataList = new List<Dictionary<string, decimal>>();
            if (isPreviousYearOption)
            {
                var years = new Collection<string>
                {
                    bookshopReportDataRequest.StartDate.AddYears(-1).Year.ToString(CultureInfo.InvariantCulture)
                };
                if (bookshopReportDataRequest.StartDate.Year != bookshopReportDataRequest.EndDate.Year)
                {
                    years.Add(bookshopReportDataRequest.StartDate.Year.ToString(CultureInfo.InvariantCulture));
                }
                var periodData = ReportUtility.GetPeriodData(bookshopReportDataRequest.StartDate.AddYears(-1), bookshopReportDataRequest.EndDate.AddYears(-1));
                var previousYearDataTable = dataSet.Tables["PreviousYearData"];
                GetEmptyChartData(previousYearDataTable, bookshopReportDataRequest, periodData, dataList, years);
            }
            else if (dataSet.HasData())
            {
                var periodData = ReportUtility.GetPeriodData(bookshopReportDataRequest.StartDate, bookshopReportDataRequest.EndDate);
                var years = new Collection<string>
                {
                    bookshopReportDataRequest.StartDate.Year.ToString(CultureInfo.InvariantCulture)
                };
                if (bookshopReportDataRequest.StartDate.Year != bookshopReportDataRequest.EndDate.Year)
                {
                    years.Add(bookshopReportDataRequest.EndDate.Year.ToString(CultureInfo.InvariantCulture));
                }
                var currentYearDataTable = dataSet.Tables["CurrentYearData"];
                GetEmptyChartData(currentYearDataTable, bookshopReportDataRequest, periodData, dataList, years);
            }
            return dataList;
        }

        /// <summary>
        /// Gets the empty data.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="dataList">The data list.</param>
        /// <param name="years">The years.</param>
        private static void GetEmptyChartData(DataTable dataTable, BookshopReportDataRequest bookshopReportDataRequest, Dictionary<string, int> periodData, IList<Dictionary<string, decimal>> dataList, ICollection<string> years)
        {
            var list = new Dictionary<string, decimal>();
            foreach (var year in years)
            {
                if (string.Equals(bookshopReportDataRequest.ReportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase) || string.Equals(bookshopReportDataRequest.ReportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase) || string.Equals(bookshopReportDataRequest.ReportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
                {
                    var startPoint = 0;
                    var endPoint = 0;
                    switch (bookshopReportDataRequest.ReportPeriod)
                    {
                        case ReportPeriod.Quarter:
                            startPoint = ReportUtility.GetQuarterStartPointEndPoint(Convert.ToInt32(year, CultureInfo.InvariantCulture), periodData, out endPoint);
                            break;
                        case ReportPeriod.Month:
                            startPoint = ReportUtility.GetMonthStartPointEndPoint(Convert.ToInt32(year, CultureInfo.InvariantCulture), periodData, out endPoint);
                            break;
                        case ReportPeriod.Week:
                            startPoint = ReportUtility.GetWeekStartPointEndPoint(Convert.ToInt32(year, CultureInfo.InvariantCulture), periodData, out endPoint);
                            break;
                    }
                    for (var current = startPoint; current <= endPoint; current++)
                    {
                        var compareValue = current;
                        if (dataTable.HasRow())
                        {
                            var totalCount = dataTable.AsEnumerable().FirstOrDefault(x => x.Field<int>("ReportPeriod") == compareValue && x.Field<string>("Year") == year);
                            list.Add(string.Format(CultureInfo.InvariantCulture, "{0}-{1}", year, current.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')), totalCount != null ? Convert.ToDecimal(totalCount[2], CultureInfo.InvariantCulture) : 0.00m);
                        }
                        else
                        {
                            list.Add(string.Format(CultureInfo.InvariantCulture, "{0}-{1}", year, current.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')), 0.00m);
                        }
                    }

                }
                else
                {
                    if (dataTable.HasRow())
                    {
                        var totalCount = dataTable.AsEnumerable().FirstOrDefault(x => x.Field<string>("ReportPeriod") == year);
                        list.Add(year, totalCount != null ? Convert.ToDecimal(totalCount[1], CultureInfo.InvariantCulture) : 0.00m);

                    }
                    else
                    {
                        list.Add(year, 0.00m);
                    }
                }
            }
            dataList.Add(list);
        }

        /// <summary>
        /// Sets the bookshop chart data.
        /// </summary>
        /// <param name="bookshopMetadata">The bookshop metadata.</param>
        /// <param name="bookshopReportResponse">The bookshop report response.</param>
        /// <param name="isPreviousYearOption">Set to true,  if it is previous year option.</param>
        private static void SetBookshopChartData(IList<Dictionary<string, decimal>> bookshopMetadata, BookshopReportResponse bookshopReportResponse, bool isPreviousYearOption)
        {
            if (bookshopMetadata.Count > 0)
            {
                var bookshopChartData = bookshopMetadata[0].Select(item => new BookshopChartData {Name = item.Key, Count = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture)}).ToList();
                if (isPreviousYearOption)
                {
                    bookshopReportResponse.PreviousYearChartData.AddRange(bookshopChartData);
                }
                else
                {
                    bookshopReportResponse.Charts.AddRange(bookshopChartData);
                    bookshopReportResponse.Years.AddRange(bookshopMetadata[0].Select(item => item.Key).ToList());
                }
            }
        }

        #endregion
    }
}
