using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.Nps
{
	/// <summary>
	/// NPS report request class
	/// </summary>
	public class NpsReportRequest : ExportScheduleRequest, IScheduleCriteriaData
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="NpsReportRequest"/> class.
		/// </summary>
		public NpsReportRequest()
		{
			CompanyIds = new List<int>();
			CustomerSegmentIds = new List<long>();
			CustomerSegmentUnitIds = new List<long>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the user identifier.
		/// </summary>
		/// <value>
		/// The user identifier.
		/// </value>
		public int UserId { get; set; }

		/// <summary>
		/// Gets or sets the report period.
		/// </summary>
		/// <value>
		/// The report period.
		/// </value>
		public string ReportPeriod { get; set; }


		/// <summary>
		/// Gets or sets the report option.
		/// </summary>
		/// <value>
		/// The report option.
		/// </value>
		public string ReportOption { get; set; }

		/// <summary>
		/// Gets or sets the start date.
		/// </summary>
		/// <value>
		/// The start date.
		/// </value>
		public DateTime StartDate { get; set; }

		/// <summary>
		/// Gets or sets the end date.
		/// </summary>
		/// <value>
		/// The end date.
		/// </value>
		public DateTime EndDate { get; set; }

		/// <summary>
		/// Gets the company ids.
		/// </summary>
		/// <value>
		/// The company ids.
		/// </value>
		public ICollection<int> CompanyIds { get; private set; }

		/// <summary>
		/// Gets the customer segment ids.
		/// </summary>
		/// <value>
		/// The customer segment ids.
		/// </value>
		public ICollection<long> CustomerSegmentIds { get; private set; }

		/// <summary>
		/// Gets the customer segment unit ids.
		/// </summary>
		/// <value>
		/// The customer segment unit ids.
		/// </value>
		public ICollection<long> CustomerSegmentUnitIds { get; private set; }

		/// <summary>
		/// Gets or sets the type of the usage.
		/// </summary>
		/// <value>
		/// The type of the usage.
		/// </value>
		public string UsageType { get; set; }

		/// <summary>
		/// Gets or sets the type of the user.
		/// </summary>
		/// <value>
		/// The type of the user.
		/// </value>
		public string UserType { get; set; }
		
		/// <summary>
		/// Gets or sets the report year.
		/// </summary>
		/// <value>
		/// The report year.
		/// </value>
		public int ReportYear { get; set; }

		/// <summary>
		/// Gets or sets the name of the report.
		/// </summary>
		/// <value>
		/// The name of the report.
		/// </value>
		public string ReportName { get; set; }

		/// <summary>
		/// Gets or sets the start offset.
		/// </summary>
		/// <value>
		/// The start offset.
		/// </value>
		public int StartOffset { get; set; }

		/// <summary>
		/// Gets or sets the size of the page.
		/// </summary>
		/// <value>
		/// The size of the page.
		/// </value>
		public int PageSize { get; set; }

		#endregion
	}
}
