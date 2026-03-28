using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AcademicBookshop
{
    /// <summary>
    /// Bookshop report data request class.
    /// </summary>
    public class BookshopReportDataRequest : ExportScheduleRequest, IScheduleCriteriaData
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportDataRequest"/> class.
        /// </summary>
        public BookshopReportDataRequest()
        {
            CompanyIds = new List<int>();
            Publishers = new List<string>();
            BookTitles = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the exported by.
        /// </summary>
        /// <value>
        /// The exported by.
        /// </value>
        public int ExportedBy { get; set; }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get; private set; }
        
        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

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

        /// <summary>
        /// Gets or sets the type of the report.
        /// </summary>
        /// <value>
        /// The type of the report.
        /// </value>
        public string ReportType { get; set; }

        #endregion

    }
}
