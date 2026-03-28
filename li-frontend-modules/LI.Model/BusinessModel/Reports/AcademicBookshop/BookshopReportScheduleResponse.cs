using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AcademicBookshop
{
    /// <summary>
    /// Bookshop report schedule response class
    /// </summary>
    public class BookshopReportScheduleResponse : IScheduleCriteriaData
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportScheduleResponse"/> class.
        /// </summary>
        public BookshopReportScheduleResponse()
        {
            Customers = new List<string>();
            Publishers = new List<string>();
            BookTitles = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<string> Customers { get; private set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; private set; }

        /// <summary>
        /// Gets the book titles.
        /// </summary>
        /// <value>
        /// The book titles.
        /// </value>
        public ICollection<string> BookTitles { get; private set; }

        /// <summary>
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

        #endregion

    }
}
