using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Model.BusinessModel.Nps;
using System;
using System.Collections.Generic;
using System.Globalization;
using static System.FormattableString;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS query generator class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsQueryGenerator : BusinessBase, INpsQueryGenerator
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsQueryGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public NpsQueryGenerator(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the report period.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the report period list.
        /// </returns>
        public ICollection<DatePeriod> GenerateReportPeriod(DateTime startDate, DateTime endDate, string reportPeriod)
        {
            if (!string.IsNullOrWhiteSpace(reportPeriod))
            {
                if (string.Equals(reportPeriod, ReportPeriod.Year))
                {
                    return GenerateYearlyReportPeriod(startDate, endDate);
                }
                if (string.Equals(reportPeriod, ReportPeriod.Month))
                {
                    return MonthParsePeriod(startDate, endDate);
                }
                if (string.Equals(reportPeriod, ReportPeriod.Quarter))
                {
                    return QuarterParsePeriod(startDate, endDate);
                }
            }
            return new List<DatePeriod>();
        }

        /// <summary>
        /// Months the parse period.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns report period collection
        /// </returns>
        private static ICollection<DatePeriod> MonthParsePeriod(DateTime startDate, DateTime endDate)
        {
            var totalMonths = Core.Globalization.Calendar.GetTotalMonths(startDate, endDate);
            var datePeriods = new List<DatePeriod>();
            if (totalMonths == 0)
            {
                datePeriods.Add(new DatePeriod { EndDate = endDate, StartDate = startDate, DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{startDate.Month.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
            }
            else
            {
                for (var date = 0; date <= totalMonths; date++)
                {
                    if (date == 0)
                    {
                        datePeriods.Add(new DatePeriod { StartDate = startDate, EndDate = GetLastDayOfMonth(startDate.Year, startDate.Month), DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{startDate.Month.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
                    }
                    else if (date == totalMonths)
                    {
                        datePeriods.Add(new DatePeriod { StartDate = FirstDayOfMonth(startDate.Year, startDate.Month), EndDate = endDate, DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{startDate.Month.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
                    }
                    else
                    {
                        datePeriods.Add(new DatePeriod { StartDate = FirstDayOfMonth(startDate.Year, startDate.Month), EndDate = GetLastDayOfMonth(startDate.Year, startDate.Month), DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{startDate.Month.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
                    }
                    startDate = startDate.AddMonths(1);
                }
            }
            return datePeriods;
        }

        /// <summary>
        /// Quarters the parse period.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns report period collection
        /// </returns>
        private static ICollection<DatePeriod> QuarterParsePeriod(DateTime startDate, DateTime endDate)
        {
            var totalQuarters = Core.Globalization.Calendar.GetTotalQuarters(startDate, endDate);
            var datePeriods = new List<DatePeriod>();

            if (totalQuarters == 0)
            {
                var quarter = Core.Globalization.Calendar.GetQuarter(startDate.Month);
                datePeriods.Add(new DatePeriod { EndDate = endDate, StartDate = startDate, DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
            }
            else
            {
                for (var date = 0; date <= totalQuarters; date++)
                {
                    var quarter = Core.Globalization.Calendar.GetQuarter(startDate.Month);
                    if (date == 0)
                    {
                        datePeriods.Add(new DatePeriod { StartDate = startDate, EndDate = DayOfQuarter(startDate.Year, quarter, false), DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
                    }
                    else if (date == totalQuarters)
                    {
                        datePeriods.Add(new DatePeriod { StartDate = DayOfQuarter(startDate.Year, quarter, true), EndDate = endDate, DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
                    }
                    else
                    {
                        datePeriods.Add(new DatePeriod { StartDate = DayOfQuarter(startDate.Year, quarter, true), EndDate = DayOfQuarter(startDate.Year, quarter, false), DisplayReportPeriod = Invariant($"{startDate.Year.ToString(CultureInfo.InvariantCulture)}{NpsDashboard.Hyphen}{quarter.ToString(CultureInfo.InvariantCulture).PadLeft(2, NpsDashboard.Zero)}") });
                    }
                    startDate = startDate.AddMonths(3);
                }
            }
            return datePeriods;
        }

        /// <summary>
        /// Generates the yearly report period.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns report period collection
        /// </returns>
        private static ICollection<DatePeriod> GenerateYearlyReportPeriod(DateTime startDate, DateTime endDate)
        {
            var startPoint = startDate.Date.Year;
            var endPoint = endDate.Date.Year;
            var datePeriods = new List<DatePeriod>();
            if (startPoint == endPoint)
            {
                datePeriods.Add(new DatePeriod { StartDate = startDate, EndDate = endDate, DisplayReportPeriod = startPoint.ToString(CultureInfo.InvariantCulture) });
            }
            else
            {
                for (var i = startPoint; i <= endPoint; i++)
                {
                    datePeriods.Add(new DatePeriod { StartDate = i == endPoint ? FirstDayOfYear(i) : startDate, EndDate = i == endPoint ? endDate : GetLastDayOfMonth(i, 12), DisplayReportPeriod = i.ToString(CultureInfo.InvariantCulture) });
                }
            }
            return datePeriods;
        }

        /// <summary>
        /// Gets the day of quarter.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="quarter">The quarter.</param>
        /// <param name="isStartMonth">if set to true is start month.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private static DateTime DayOfQuarter(int year, int quarter, bool isStartMonth)
        {
            var getMonth = GetMonthOfQuarter(quarter, isStartMonth);
            return isStartMonth ? FirstDayOfMonth(year, getMonth) : GetLastDayOfMonth(year, getMonth);
        }

        /// <summary>
        /// Gets the last day of month.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="month">The month.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private static DateTime GetLastDayOfMonth(int year, int month)
        {
            var firstDay = new DateTime(year, month, 1);
            return new DateTime(firstDay.Year, firstDay.Month, DateTime.DaysInMonth(firstDay.Year, firstDay.Month));
        }

        /// <summary>
        /// Gets the month of quarter.
        /// </summary>
        /// <param name="quarter">The quarter.</param>
        /// <param name="isStartMonth">if set to true is start month.</param>
        /// <returns>
        /// Returns the month of quarter.
        /// </returns>
        private static int GetMonthOfQuarter(int quarter, bool isStartMonth)
        {
            switch (quarter)
            {
                case 4:
                    return isStartMonth ? 10 : 12;
                case 3:
                    return isStartMonth ? 7 : 9;
                case 2:
                    return isStartMonth ? 4 : 6;
                default:
                    return isStartMonth ? 1 : 3;
            }
        }

        /// <summary>
        /// Firsts the day of year.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private static DateTime FirstDayOfYear(int year)
        {
            return new DateTime(year, 1, 1);
        }

        /// <summary>
        /// Firsts the day of month.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="month">The month.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private static DateTime FirstDayOfMonth(int year, int month)
        {
            return new DateTime(year, month, 1);
        }

        #endregion
    }
}
