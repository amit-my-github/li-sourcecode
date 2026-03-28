using LI.Model.BusinessModel.Reports;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel.Reports
{
	/// <summary>
	/// Wolters kluwer collections report view model class
	/// </summary>
	public class WoltersKluwerCollectionsReportViewModel
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="WoltersKluwerCollectionsReportViewModel"/> class.
		/// </summary>
		public WoltersKluwerCollectionsReportViewModel()
		{
			SubSites = new List<SubSiteInformationViewModel>();
			LawAreaOptions = new List<SelectListItem>();
			SourceTypes = new List<SourceTypeData>();
			Collections = new List<SelectListItem>();
			Companies = new List<SelectListItem>();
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
		/// Gets the law area.
		/// </summary>
		/// <value>
		/// The law area.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LawArea))]
		public ICollection<SelectListItem> LawAreaOptions { get; private set; }

		/// <summary>
		/// Gets the source types.
		/// </summary>
		/// <value>
		/// The source types.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.SourceType))]
		public ICollection<SourceTypeData> SourceTypes { get; private set; }

		/// <summary>
		/// Gets the collections.
		/// </summary>
		/// <value>
		/// The collections.
		/// </value>

		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CollectionLabel))]
		public ICollection<SelectListItem> Collections { get; private set; }

		/// <summary>
		/// Gets the companies.
		/// </summary>
		/// <value>
		/// The companies.
		/// </value>
		[Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Customer))]
		public ICollection<SelectListItem> Companies { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether it is from sales report.
		/// </summary>
		/// <value>
		/// True, if it is from sales report; otherwise, False.
		/// </value>
		public bool IsFromSalesReportPage { get; set; }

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