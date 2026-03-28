using LI.Model.BusinessModel.Reports;

namespace LI.Web.Areas.Administrator.Models.Report
{
	/// <summary>
	/// Product overview report request.
	/// </summary>
	public class ProductOverviewReportRequest : IScheduleCriteriaData
	{
		#region Properties

		/// <summary>
		/// Gets or sets the sub site identifier.
		/// </summary>
		/// <value>
		/// The sub site identifier.
		/// </value>
		public int? SubSiteId { get; set; }

		/// <summary>
		/// Gets or sets the law area.
		/// </summary>
		/// <value>
		/// The law area.
		/// </value>
		public string LawArea { get; set; }

		/// <summary>
		/// Gets the type of the source.
		/// </summary>
		/// <value>
		/// The type of the source.
		/// </value>
		public string SourceType { get; set; }

		/// <summary>
		/// Gets or sets the company identifier.
		/// </summary>
		/// <value>
		/// The company identifier.
		/// </value>
		public int CompanyId { get; set; }

		/// <summary>
		/// Gets or sets the type of the access.
		/// </summary>
		/// <value>
		/// The type of the access.
		/// </value>
		public string AccessType { get; set; }

		/// <summary>
		/// Gets or sets the size of the page.
		/// </summary>
		/// <value>
		/// The size of the page.
		/// </value>
		public int PageSize { get; set; }

		/// <summary>
		/// Gets or sets the start offset.
		/// </summary>
		/// <value>
		/// The start offset.
		/// </value>
		public int StartOffset { get; set; }

		/// <summary>
		/// Gets or sets the exported by.
		/// </summary>
		/// <value>
		/// The exported by.
		/// </value>
		public int ExportedBy { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is from sales report.
		/// </summary>
		/// <value>
		/// True, if this instance is from sales report; otherwise, False.
		/// </value>
		public bool? IsFromSalesReportPage { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether it is company administrator or nor.
		/// </summary>
		/// <value>
		/// True, if it is company administrator; otherwise false.
		/// </value>
		public bool IsCompanyAdmin { get; set; }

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