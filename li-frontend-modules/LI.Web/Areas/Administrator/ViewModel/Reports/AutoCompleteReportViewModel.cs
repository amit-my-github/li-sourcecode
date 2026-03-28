using LI.Model.BusinessModel.SubSite;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// Automatic complete report view model class
    /// </summary>
    public class AutoCompleteReportViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteReportViewModel"/> class.
        /// </summary>
        public AutoCompleteReportViewModel()
        {
            SubSites = new List<SubSiteInformation>();
            ReportPeriods = new List<SelectListItem>();
            CustomerSegments = new List<SelectListItem>();
            CustomerSegmentNames = new List<string>();
            CompanyIds = new List<int>();
            Companies = new List<SelectListItem>();
            CustomerSegmentUnits = new List<SelectListItem>();
            CustomerSegmentUnitNames = new List<string>();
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
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<SubSiteInformation> SubSites { get; private set; }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <value>
        /// The customer segments.
        /// </value>
        public ICollection<SelectListItem> CustomerSegments { get; private set; }

        /// <summary>
        /// Gets or sets the customer segment names.
        /// </summary>
        /// <value>
        /// The customer segment names.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> CustomerSegmentNames { get; set; }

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
        public ICollection<SelectListItem> ReportPeriods { get; private set; }

        /// <summary>
        /// Gets or sets the report option.
        /// </summary>
        /// <value>
        /// The report option.
        /// </value>
        public string ReportOption { get; set; }

        /// <summary>
        /// Gets or sets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Customer))]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<int> CompanyIds { get; set; }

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
        public ICollection<SelectListItem> CustomerSegmentUnits { get; }

        /// <summary>
        /// Gets or sets the customer segment unit names.
        /// </summary>
        /// <value>
        /// The customer segment unit names.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<string> CustomerSegmentUnitNames { get; set; }

        /// <summary>
        /// Gets or sets the name of the report.
        /// </summary>
        /// <value>
        /// The name of the report.
        /// </value>
        public string ReportName { get; set; }

        #endregion
    }
}