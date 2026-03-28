using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.SubSite;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// User visit view model
    /// </summary>
    public class UserVisitReportViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="UserVisitReportViewModel"/> class.
        /// </summary>
        public UserVisitReportViewModel()
        {
            TotalTimeLimit = new List<SelectListItem>();
            SubSites = new List<SubSiteInformation>();
            Applications = new List<Application>();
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
        /// Gets or sets the name of the segment.
        /// </summary>
        /// <value>
        /// The name of the segment.
        /// </value>
        public string SegmentName { get; set; }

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
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Site))]
        public int? SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the application identifier.
        /// </summary>
        /// <value>
        /// The application identifier.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminSourceUsageApplicationType))]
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
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminSourceUsageEndDate))]
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the report period.
        /// </summary>
        /// <value>
        /// The report period.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminSourceUsageReportPeriod))]
        public string ReportPeriod { get; set; }

        /// <summary>
        /// Gets or sets the function.
        /// </summary>
        /// <value>
        /// The function.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Function))]
        public string Function { get; set; }

        /// <summary>
        /// Gets or Sets the totals of report data.
        /// </summary>
        public ICollection<SelectListItem> TotalTimeLimit { get; private set; }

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
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}