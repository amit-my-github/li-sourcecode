using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Nps
{
	/// <summary>
	/// NPS report schedule response class
	/// </summary>
	/// <seealso cref="IScheduleCriteriaData" />
	public class NpsReportScheduleResponse : IScheduleCriteriaData
	{
		#region Constructor and Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="NpsReportScheduleResponse"/> class.
		/// </summary>
		public NpsReportScheduleResponse()
		{
			Customers = new List<string>();
			CustomerSegmentNames = new List<string>();
			CustomerSegmentUnitNames = new List<string>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets the customers.
		/// </summary>
		/// <value>
		/// The customers.
		/// </value>
		public ICollection<string> Customers { get; private set; }

		/// <summary>
		/// Gets or sets the report period.
		/// </summary>
		/// <value>
		/// The report period.
		/// </value>
		public string ReportPeriod { get; set; }

		/// <summary>
		/// Gets or sets the customer segment names.
		/// </summary>
		/// <value>
		/// The customer segment names.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
		public ICollection<string> CustomerSegmentNames { get; private set; }

		/// <summary>
		/// Gets or sets the customer segment unit names.
		/// </summary>
		/// <value>
		/// The customer segment unit names.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
		public ICollection<string> CustomerSegmentUnitNames { get; private set; }

		/// <summary>
		/// Gets or sets the report option.
		/// </summary>
		/// <value>
		/// The report option.
		/// </value>
		public string ReportOption { get; set; }

		#endregion
	}
}