namespace LI.Model.BusinessModel.Reports.ProductOverview
{
	/// <summary>
	/// Product overview report request class.
	/// </summary>
	public class ProductOverviewReportRequest : ExportScheduleRequest, IScheduleCriteriaData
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
		/// Gets the law areas.
		/// </summary>
		/// <value>
		/// The law areas.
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
		/// Gets the type of the access.
		/// </summary>
		/// <value>
		/// The type of the access.
		/// </value>
		public string AccessType { get; set; }

		/// <summary>
		/// Gets or sets the company identifier.
		/// </summary>
		/// <value>
		/// The company identifier.
		/// </value>
		public int CompanyId { get; set; }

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
		/// Gets or sets a value indicating whether this instance is export report.
		/// </summary>
		/// <value>
		/// True, if this instance is export report; otherwise, False.
		/// </value>
		public bool IsExportReport { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is company admin.
		/// </summary>
		/// <value>
		/// True, if this instance is company admin; otherwise, False.
		/// </value>
		public bool IsCompanyAdmin { get; set; }

		#endregion
	}
}
