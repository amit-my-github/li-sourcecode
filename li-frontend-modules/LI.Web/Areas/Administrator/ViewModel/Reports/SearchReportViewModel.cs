using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using LI.Core.Security;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Core.Resources;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// Search report view model class
    /// </summary>
    public class SearchReportViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportViewModel"/> class.
        /// </summary>
        public SearchReportViewModel()
        {
            ReportPeriods = new List<SelectListItem>();
            SubSites = new List<SubSiteInformation>();
            Applications = new List<Application>();
            CustomerSegments = new List<SelectListItem>();
            DisplayLimit = new List<SelectListItem>();
            Companies = new List<SelectListItem>();
            CustomerSegmentUnits = new List<SelectListItem>();
            AccountManagers = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Department))]
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Website))]
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminApplicationUsageApplicationType))]
        public int ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.StartDate))]
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminApplicationUsageEndDate))]
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Period))]
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <value>
        /// The report periods.
        /// </value>
        public ICollection<SelectListItem> ReportPeriods { get; private set; }

        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<SubSiteInformation> SubSites { get; private set; }

        /// <summary>
        /// Gets or sets the applications.
        /// </summary>
        /// <value>
        /// The applications.
        /// </value>
        public ICollection<Application> Applications { get; private set; }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <value>
        /// The customer segments.
        /// </value>
        public ICollection<SelectListItem> CustomerSegments { get; private set; }

        /// <summary>
        /// Gets the display limit.
        /// </summary>
        /// <value>
        /// The display limit.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.DisplayLimit))]
        public ICollection<SelectListItem> DisplayLimit { get; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<SelectListItem> Companies { get; }

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <value>
        /// The customer segment units.
        /// </value>
        public ICollection<SelectListItem> CustomerSegmentUnits { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from sales report.
        /// </summary>
        /// <value>
        /// True, if this instance is from sales report; otherwise, False.
        /// </value>
        public bool IsFromSalesReportPage { get; set; }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        public ICollection<SelectListItem> AccountManagers { get; }

        /// <summary>
        /// Gets the sales report page hash code.
        /// </summary>
        /// <value>
        /// The sales report page hash code.
        /// </value>
        public string SalesReportPageHashCode => DataValidator.GetHash(IsFromSalesReportPage.ToString());

        #endregion
    }
}