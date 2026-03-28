using System;
using System.Globalization;

namespace LI.Core.Globalization
{
    /// <summary>
    /// Calendar class
    /// </summary>
    public static class Calendar
    {
        /// <summary>
        /// Weeks the in year.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>
        /// No. of weeks in year
        /// </returns>
        public static int WeekInYear(int year)
        {
            int week = 52;
            if (year > 0)
            {
                var dateNow = new DateTime(year, 12, 31);
                week = CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(dateNow, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            }
            return week;
        }

        /// <summary>
        /// Gets the quarter.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <returns>
        /// Return quarter
        /// </returns>
        public static int GetQuarter(int month)
        {
            var quarter = 1;
            if (month >= 1 && month <= 3)
            {
                quarter = 1;
            }
            else if (month >= 4 && month <= 6)
            {
                quarter = 2;
            }
            else if (month >= 7 && month <= 9)
            {
                quarter = 3;
            }
            else if (month >= 10 && month <= 12)
            {
                quarter = 4;
            }
            return quarter;
        }

        /// <summary>
        /// Gets the week.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="firstDayOfWeek">The first day of week.</param>
        /// <returns>
        /// Return week number
        /// </returns>
        public static int GetWeek(DateTime date, DayOfWeek firstDayOfWeek)
        {
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstDay, firstDayOfWeek);
        }

        /// <summary>
        /// Gets the total months.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns total months.
        /// </returns>
        public static int GetTotalMonths(DateTime startDate, DateTime endDate)
        {
            return startDate.Month < endDate.Month
                ? ((endDate.Year - startDate.Year) * 12) + endDate.Month - startDate.Month
                : ((endDate.Year - startDate.Year - 1) * 12) + endDate.Month - startDate.Month + 12;
        }

        /// <summary>
        /// Gets the total quarters.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns total quarters.
        /// </returns>
        public static int GetTotalQuarters(DateTime startDate, DateTime endDate)
        {
            var firstQuarter = GetQuarterOfDate(startDate);
            var secondQuarter = GetQuarterOfDate(endDate);
            return Math.Abs(firstQuarter - secondQuarter);
        }

        /// <summary>
        /// Gets the quarter of date.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>
        /// Returns Int32
        /// </returns>
        private static int GetQuarterOfDate(DateTime date)
        {
            return (date.Year * 4) + ((date.Month - 1) / 3);
        }
    }
}
