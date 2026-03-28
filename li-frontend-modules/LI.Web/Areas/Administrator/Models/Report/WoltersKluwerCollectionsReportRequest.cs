using LI.Model.BusinessModel.Reports;

namespace LI.Web.Areas.Administrator.Models.Report
{
	/// <summary>
	/// Wolters kluwer collections report request class
	/// </summary>
	public class WoltersKluwerCollectionsReportRequest : IScheduleCriteriaData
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
		/// Gets or sets the page number.
		/// </summary>
		/// <value>
		/// The page number.
		/// </value>
		public int PageNumber { get; set; }

		/// <summary>
		/// Gets or sets the publication title identifier.
		/// </summary>
		/// <value>
		/// The publication title identifier.
		/// </value>
		public int PublicationTitleId { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether it is from sales report.
		/// </summary>
		/// <value>
		/// True, if it is from sales report; otherwise, false.
		/// </value>
		public bool IsFromSalesReportPage { get; set; }

		/// <summary>
		/// Gets or sets the company identifier.
		/// </summary>
		/// <value>
		/// The company identifier.
		/// </value>
		public int CompanyId { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is company administrator.
		/// </summary>
		/// <value>
		///   <c>true</c> if this instance is company administrator; otherwise, <c>false</c>.
		/// </value>
		public bool IsCompanyAdministrator { get; set; }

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