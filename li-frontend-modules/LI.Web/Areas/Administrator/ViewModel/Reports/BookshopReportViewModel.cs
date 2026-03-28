using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using LI.Web.Core.Resources;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// Bookshop report view model
    /// </summary>
    public class BookshopReportViewModel
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportViewModel"/> class.
        /// </summary>
        public BookshopReportViewModel()
        {
            Companies = new List<SelectListItem>();
            Publishers = new List<string>();
            ReportPeriods = new List<SelectListItem>();
            Statuses = new List<SelectListItem>();
        }
        #endregion

        #region Properties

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
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        public ICollection<SelectListItem> Companies { get; private set; }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; private set; }

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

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
        /// Gets the statuses.
        /// </summary>
        /// <value>
        /// The statuses.
        /// </value>
        public ICollection<SelectListItem> Statuses { get; private set; }

        #endregion

    }
}