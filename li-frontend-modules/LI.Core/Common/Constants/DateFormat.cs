namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Date format class
    /// </summary>
    public static class DateFormat
    {
        #region Constants

        /// <summary>
        /// The input date format
        /// </summary>
        public const string InputDateFormat = "dd-MM-yyyy";

        /// <summary>
        /// The input date format without mandatory zero prefix. Valid: 06-04-2019, 6-4-2019
        /// </summary>
        public const string InputDateFormatWithoutMandatoryZeroPrefix = "d-M-yyyy";

        /// <summary>
        /// The application default short date
        /// </summary>
        public const string ApplicationDefaultShortDate = "dd-MM-yyyy";

        /// <summary>
        /// The application default short date reverse
        /// </summary>
        public const string ApplicationDefaultShortDateReverse = "yyyy-MM-dd";

        /// <summary>
        /// The timestamp for file
        /// </summary>
        public const string TimestampForFile = "yyyyMMdd_HHmmssfff";

        /// <summary>
        /// The solr date concept
        /// </summary>
        public const string SolrDateConcept = "dd-MM-yyyy";

        /// <summary>
        /// The UTC
        /// </summary>
        public const string Utc = "yyyy-MM-ddTHH:mm:ss.fffZ";

        /// <summary>
        /// The UTC without millisecond
        /// </summary>
        public const string UtcWithoutMillisecond = "yyyy-MM-ddTHH:mm:ssZ";

        /// <summary>
        /// The year month day
        /// </summary>
        public const string YearMonthDay = "yyyyMMdd";

        /// <summary>
        /// The application general short date time
        /// </summary>
        public const string ApplicationGeneralShortDateTime = "dd-MM-yyyy HH:mm";

        /// <summary>
        /// The application date time without second
        /// </summary>
        public const string ApplicationDateTimeWithoutSecond = "yyyyMMddHHmm";

        /// <summary>
        /// The application date time
        /// </summary>
        public const string ApplicationDateTime = "yyyyMMddHHmmss";

        /// <summary>
        /// The year month day hour minute with space
        /// </summary>
        public const string YearMonthDayHourMinuteWithSpace = "yyyy MM dd hh:mm";

        /// <summary>
        /// The application long date
        /// </summary>
        public const string ApplicationLongDate = "DD MMMM YYYY";

        /// <summary>
        /// The date time with milliseconds
        /// </summary>
        public const string DateTimeWithMilliseconds = "yyyy-MM-dd hh:mm:ss.fff";

        #endregion
    }
}
