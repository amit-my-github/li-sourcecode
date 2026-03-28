using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// NPS dashboard view model class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsDashboardViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsDashboardViewModel"/> class.
        /// </summary>
        public NpsDashboardViewModel()
        {
            CustomerSegmentItems = new List<SelectListItem>();
            FeedbackPeriods = new List<SelectListItem>();
            UserFeedbackRecordDisplayLimit = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the list of company identifier.
        /// </summary>
        /// <value>
        /// The list of company identifier.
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
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.NpsDashboardEndDate))]
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.NpsDashboardReportPeriod))]
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets the customer segment items.
        /// </summary>
        /// <value>
        /// The customer segment items.
        /// </value>
        public ICollection<SelectListItem> CustomerSegmentItems { get; private set; }

        /// <summary>
        /// Gets or sets the customer segment identifier.
        /// </summary>
        /// <value>
        /// The customer segment identifier.
        /// </value>
        public long? CustomerSegmentId { get; set; }

        /// <summary>
        /// Gets the feedback periods.
        /// </summary>
        /// <value>
        /// The feedback periods.
        /// </value>
        public ICollection<SelectListItem> FeedbackPeriods { get; private set; }

        /// <summary>
        /// Gets the limit.
        /// </summary>
        /// <value>
        /// The limit.
        /// </value>
        public ICollection<SelectListItem> UserFeedbackRecordDisplayLimit { get;}

        #endregion
    }
}