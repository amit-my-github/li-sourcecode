using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Library
{
	/// <summary>
	/// Library shop purchase report request class
	/// </summary>
	/// <seealso cref="LibraryReportRequestModel" />
	public class LibraryShopPurchaseReportRequest : LibraryReportRequestModel
	{
		#region Constructor and Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="LibraryShopPurchaseReportRequest"/> class.
		/// </summary>
		public LibraryShopPurchaseReportRequest()
		{
			CustomerSegmentIds = new List<long>();
			CustomerSegmentUnitIds = new List<long>();
			OrderTypes = new List<string>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets the customer segment ids.
		/// </summary>
		/// <value>
		/// The customer segment ids.
		/// </value>
		public ICollection<long> CustomerSegmentIds { get; private set; }

		/// <summary>
		/// Gets or sets the report option.
		/// </summary>
		/// <value>
		/// The report option.
		/// </value>
		public string ReportOption { get; set; }

		/// <summary>
		/// Gets the customer segment unit ids.
		/// </summary>
		/// <value>
		/// The customer segment unit ids.
		/// </value>
		public ICollection<long> CustomerSegmentUnitIds { get; private set; }

		/// <summary>
		/// Gets the order types.
		/// </summary>
		/// <value>
		/// The order types.
		/// </value>
		public ICollection<string> OrderTypes { get; private set; }

		#endregion
	}
}
