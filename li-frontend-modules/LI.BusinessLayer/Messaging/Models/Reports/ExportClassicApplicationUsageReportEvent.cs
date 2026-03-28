using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Messaging.Models.Reports
{
    /// <summary>
    /// Export classic application usage report event
    /// </summary>
    public class ExportClassicApplicationUsageReportEvent
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ExportClassicApplicationUsageReportEvent"/> class.
        /// </summary>
        public ExportClassicApplicationUsageReportEvent()
        {
            CompanyIds = new List<int>();
            Sites = new List<int>();
            FilterQueryData = new List<string>();
            SearchTypeIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public ICollection<int> CompanyIds { get; private set; }

        /// <summary>
        /// Gets or sets the sites.
        /// </summary>
        /// <value>
        /// The sites.
        /// </value>
        public ICollection<int> Sites { get; private set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the name of the department.
        /// </summary>
        /// <value>
        /// The name of the department.
        /// </value>
        public string DepartmentName { get; set; }

        /// <summary>
        /// Gets or sets the name of the function.
        /// </summary>
        /// <value>
        /// The name of the function.
        /// </value>
        public string FunctionName { get; set; }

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
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        public int? ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets or sets the filter query data.
        /// </summary>
        /// <value>
        /// The filter query data.
        /// </value>
        public ICollection<string> FilterQueryData { get; private set; }

        /// <summary>
        /// Gets or sets the search type ids.
        /// </summary>s
        /// <value>
        /// The search type ids.
        /// </value>
        public ICollection<string> SearchTypeIds { get; private set; }

        /// <summary>
        /// Gets or sets the name of the search type.
        /// </summary>
        /// <value>
        /// The name of the search type.
        /// </value>
        public string SearchTypeName { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion
    }
}
