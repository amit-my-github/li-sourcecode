using LI.Model.BusinessModel.Reports;
using System;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Source usage report request class
    /// </summary>
    public class SourceUsageReportRequest : IScheduleCriteriaData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportRequest"/> class.
        /// </summary>
        public SourceUsageReportRequest()
        {
            CompanyIds = new List<int>();
            CustomerSegmentIds = new List<long>();
            Publishers = new List<string>();
            PublicationTitles = new List<string>();
            CustomerSegmentUnitIds = new List<long>();
            AccountManagers = new List<string>();
            OtherFilters = new List<string>();
            EmailDomains = new List<string>();
            SourceTypes = new List<string>();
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
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public ICollection<int> CompanyIds { get; }

        /// <summary>
        /// Gets the customer segment ids.
        /// </summary>
        /// <value>
        /// The customer segment ids.
        /// </value>
        public ICollection<long> CustomerSegmentIds { get; }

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
        public ICollection<string> Publishers { get; }

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        public ICollection<string> PublicationTitles { get; }

        /// <summary>
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

        /// <summary>
        /// Gets the other filters.
        /// </summary>
        /// <value>
        /// The other filters.
        /// </value>
        public ICollection<string> OtherFilters { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is apply unique user.
        /// </summary>
        /// <value>
        /// true, if is apply unique user; otherwise, false.
        /// </value>
        public bool IsApplyUniqueUser { get; set; }

        /// <summary>
        /// Gets the customer segment unit ids.
        /// </summary>
        /// <value>
        /// The customer segment unit ids.
        /// </value>
        public ICollection<long> CustomerSegmentUnitIds { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from sales report.
        /// </summary>
        /// <value>
        /// True, if this instance is from sales report; otherwise, False.
        /// </value>
        public bool? IsFromSalesReportPage { get; set; }

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        public ICollection<string> AccountManagers { get; }

        /// <summary>
        /// Gets the email domains.
        /// </summary>
        /// <value>
        /// The email domains.
        /// </value>
        public ICollection<string> EmailDomains { get; private set; }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        public ICollection<string> SourceTypes { get; private set; }

        /// <summary>
        /// Gets or sets the sales report page hash code.
        /// </summary>
        /// <value>
        /// The sales report page hash code.
        /// </value>
        public string SalesReportPageHashCode {  get; set; }

        #endregion

    }
}