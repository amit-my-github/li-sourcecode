using LI.Core.Security;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// Source usage report view model class
    /// </summary>
    public class SourceUsageReportViewModel
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceUsageReportViewModel"/> class.
        /// </summary>
        public SourceUsageReportViewModel()
        {
            SubSites = new List<SubSiteInformationViewModel>();
            Applications = new List<ApplicationViewModel>();
            Companies = new List<SelectListItem>();
            CustomerSegments = new List<SelectListItem>();
            ReportPeriods = new List<SelectListItem>();
            Publishers = new List<string>();
            CustomerSegmentUnits = new List<SelectListItem>();
            AccountManagers = new List<SelectListItem>();
            OtherFilters = new List<SelectListItem>();
            SourceTypesDisplay = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Website))]
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public IList<SubSiteInformationViewModel> SubSites { get; }

        /// <summary>
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminApplicationUsageApplicationType))]
        public int ApplicationId { get; set; }

        /// <summary>
        /// Gets or sets the applications.
        /// </summary>
        /// <value>
        /// The applications.
        /// </value>
        public ICollection<ApplicationViewModel> Applications { get; }


        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<SelectListItem> Companies { get; }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <value>
        /// The customer segments.
        /// </value>
        public ICollection<SelectListItem> CustomerSegments { get; }


        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.StartDate))]
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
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
        /// Gets the report periods.
        /// </summary>
        /// <value>
        /// The report periods.
        /// </value>
        public ICollection<SelectListItem> ReportPeriods { get; }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; }

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <value>
        /// The customer segment units.
        /// </value>
        public ICollection<SelectListItem> CustomerSegmentUnits { get; }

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
        public string Publisher { get; }

        /// <summary>
        /// Gets the account managers.
        /// </summary>
        /// <value>
        /// The account managers.
        /// </value>
        public ICollection<SelectListItem> AccountManagers { get; }

        /// <summary>
        /// Gets the other filters.
        /// </summary>
        /// <value>
        /// The other filters.
        /// </value>
        public ICollection<SelectListItem> OtherFilters { get; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Customer))]
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the company name.
        /// </summary>
        /// <value>
        /// The company name.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets the type of the source.
        /// </summary>
        /// <value>
        /// The type of the source.
        /// </value>
        public ICollection<SelectListItem> SourceTypesDisplay { get; }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        public ICollection<string> SourceTypes { get; set; }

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