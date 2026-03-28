using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Publisher.Request
{
	/// <summary>
	/// Library book sales statistics report request class
	/// </summary>
	public class LibraryBookSalesStatisticsReportRequest
	{
		#region Constructor and Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="LibraryBookSalesStatisticsReportRequest"/> class.
		/// </summary>
		public LibraryBookSalesStatisticsReportRequest()
		{
			CompanyIds = new List<int>();
			Publishers = new List<string>();
			PublicationTitles = new List<string>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the start offset.
		/// </summary>
		/// <value>
		/// The start offset.
		/// </value>
		public int StartOffset { get; set; }

		/// <summary>
		/// Gets the company ids.
		/// </summary>
		/// <value>
		/// The company ids.
		/// </value>
		public ICollection<int> CompanyIds { get; private set; }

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
		/// Gets the publishers.
		/// </summary>
		/// <value>
		/// The publishers.
		/// </value>
		public ICollection<string> Publishers { get; private set; }

		/// <summary>
		/// Gets the publication titles.
		/// </summary>
		/// <value>
		/// The publication titles.
		/// </value>
		public ICollection<string> PublicationTitles { get; private set; }

		#endregion
	}
}
