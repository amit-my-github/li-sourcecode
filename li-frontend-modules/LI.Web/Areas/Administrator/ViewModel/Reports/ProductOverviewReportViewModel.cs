using LI.Model.BusinessModel.Reports;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
    /// <summary>
    /// Product overview report view model class.
    /// </summary>
    public class ProductOverviewReportViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewReportViewModel"/> class.
        /// </summary>
        public ProductOverviewReportViewModel()
        {
            SubSites = new List<SubSiteInformationViewModel>();
            LawAreaOptions = new List<SelectListItem>();
            SourceTypes = new List<SourceTypeData>();
            AccessType = new List<SelectListItem>();
            Companies = new List<SelectListItem>();
            SourceAccessRightsChangeData = new List<SourceAccessRightChangeReportPeriodViewModel>();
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
        /// Gets the law area.
        /// </summary>
        /// <value>
        /// The law area.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LawArea))]
        public ICollection<SelectListItem> LawAreaOptions { get; private set; }

        /// <summary>
        /// Gets the type of the access.
        /// </summary>
        /// <value>
        /// The type of the access.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AccessType))]
        public ICollection<SelectListItem> AccessType { get; private set; }

        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <value>
        /// The source types.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SourceType))]
        public ICollection<SourceTypeData> SourceTypes { get; private set; }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <value>
        /// The companies.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Customer))]
        public ICollection<SelectListItem> Companies { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is from sales report.
        /// </summary>
        /// <value>
        /// True, if this instance is from sales report; otherwise, False.
        /// </value>
        public bool IsFromSalesReportPage { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the source access rights changes.
        /// </summary>
        /// <value>
        /// The source access rights changes.
        /// </value>
        public ICollection<SourceAccessRightChangeReportPeriodViewModel> SourceAccessRightsChangeData { get; private set; }

        /// <summary>
        /// Gets or sets the sales report page hash code.
        /// </summary>
        /// <value>
        /// The sales report page hash code.
        /// </value>
        public string SalesReportPageHashCode { get; set; }

        #endregion
    }
}