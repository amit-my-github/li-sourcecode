using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// NPS report view model class
    /// </summary>
    public class NpsReportViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportViewModel"/> class.
        /// </summary>
        public NpsReportViewModel()
        {
            SubSites = new List<SubSiteInformationViewModel>();
            Companies = new List<SelectListItem>();
            CustomerSegments = new List<SelectListItem>();
            ReportPeriods = new List<SelectListItem>();
            CustomerSegmentUnits = new List<SelectListItem>();
            Years = new List<SelectListItem>();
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
        public IList<SubSiteInformationViewModel> SubSites { get; private set; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<SelectListItem> Companies { get; private set; }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <value>
        /// The customer segments.
        /// </value>
        public ICollection<SelectListItem> CustomerSegments { get; private set; }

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
        public ICollection<SelectListItem> ReportPeriods { get; private set; }

        /// <summary>
        /// Gets the customer segment units.
        /// </summary>
        /// <value>
        /// The customer segment units.
        /// </value>
        public ICollection<SelectListItem> CustomerSegmentUnits { get; private set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Customer))]
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the type of the usage.
        /// </summary>
        /// <value>
        /// The type of the usage.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.NpsUsageType))]
        public string UsageType { get; set; }

        /// <summary>
        /// Gets or sets the type of the user.
        /// </summary>
        /// <value>
        /// The type of the user.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.NpsUserType))]
        public string UserType { get; set; }

        /// <summary>
        /// Gets or sets the report year.
        /// </summary>
        /// <value>
        /// The report year.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ReportYear))]
        public string ReportYear { get; set; }

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        public ICollection<SelectListItem> Years { get; private set; }

        #endregion
    }
}