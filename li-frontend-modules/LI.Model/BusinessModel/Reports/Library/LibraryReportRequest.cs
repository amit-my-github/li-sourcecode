using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Library
{
    /// <summary>
    /// Library book total usage report request class
    /// </summary>
    public class LibraryReportRequest : LibraryReportRequestModel
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryReportRequest"/> class.
        /// </summary>
        public LibraryReportRequest()
        {
            CustomerSegmentIds = new List<long>();
            CustomerSegmentUnitIds = new List<long>();
            OrderTypes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        public int? ApplicationId { get; set; }

        /// <summary>
        /// Gets the customer segment ids.
        /// </summary>
        /// <value>
        /// The customer segment ids.
        /// </value>
        public ICollection<long> CustomerSegmentIds { get; private set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

        /// <summary>
        /// Gets the customer segment unit ids.
        /// </summary>
        /// <value>
        /// The customer segment unit ids.
        /// </value>
        public ICollection<long> CustomerSegmentUnitIds { get; private set; }

        /// <summary>
        /// Gets the order types.
        /// </summary>
        /// <value>
        /// The order types.
        /// </value>
        public ICollection<string> OrderTypes { get; private set; }

        #endregion
    }
}
