using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// Catalog usage report view model class
    /// </summary>
    public class CatalogUsageReportViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogUsageReportViewModel"/> class.
        /// </summary>
        public CatalogUsageReportViewModel()
        {
            SubSites = new List<SubSiteInformationViewModel>();
            Applications = new List<ApplicationViewModel>();
            Companies = new List<SelectListItem>();
            CustomerSegments = new List<SelectListItem>();
            CustomerSegmentUnits = new List<SelectListItem>();
            ReportPeriods = new List<SelectListItem>();
            Publishers = new List<string>();
            CatalogTransactionTypes = new List<SelectListItem>();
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
        public ICollection<ApplicationViewModel> Applications { get; private set; }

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
        /// Gets the customer segment units.
        /// </summary>
        /// <value>
        /// The customer segment units.
        /// </value>
        public ICollection<SelectListItem> CustomerSegmentUnits { get; private set; }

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
        /// Gets or sets the catalog transaction types.
        /// </summary>
        /// <value>
        /// The catalog transaction types.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CatalogTransactionTypes))]
        public string CatalogTransactionType { get; set; }

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <value>
        /// The report periods.
        /// </value>
        public ICollection<SelectListItem> ReportPeriods { get; private set; }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; private set; }

        /// <summary>
        /// Gets the catalog transaction types.
        /// </summary>
        /// <value>
        /// The transaction types.
        /// </value>
        public ICollection<SelectListItem> CatalogTransactionTypes { get; private set; }

        #endregion
    }
}