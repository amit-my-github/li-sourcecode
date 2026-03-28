namespace LI.Model.BusinessModel.Reports.WoltersKluwerCollections
{
	/// <summary>
	/// Wolters kluwer collections report data class
	/// </summary>
	public class WoltersKluwerCollectionsReportData : IScheduleCriteriaData
	{
		#region Properties

		/// <summary>
		/// Gets or sets the publication.
		/// </summary>
		/// <value>
		/// The publication.
		/// </value>
		public string Publication { get; set; }

		/// <summary>
		/// Gets or sets the name of the collection.
		/// </summary>
		/// <value>
		/// The name of the collection.
		/// </value>
		public string CollectionName { get; set; }

		/// <summary>
		/// Gets or sets the type of the source.
		/// </summary>
		/// <value>
		/// The type of the source.
		/// </value>
		public string SourceType { get; set; }

		/// <summary>
		/// Gets or sets the law area.
		/// </summary>
		/// <value>
		/// The law area.
		/// </value>
		public string LawArea { get; set; }

		/// <summary>
		/// Gets or sets the sub site.
		/// </summary>
		/// <value>
		/// The sub site.
		/// </value>
		public string SubSite { get; set; }

		/// <summary>
		/// Gets or sets the customer.
		/// </summary>
		/// <value>
		/// The customer.
		/// </value>
		public string Customer { get; set; }

		#endregion
	}
}
