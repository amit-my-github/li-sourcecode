using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System.Web.Mvc;

namespace LI.Web.Model
{
	/// <summary>
	/// Alert list request class
	/// </summary>
	[ModelBinder(typeof(AliasModelBinder))]
	public class AlertListRequest
	{
		#region Properties

		/// <summary>
		/// Gets or sets the is navigate to personal filter.
		/// </summary>
		/// <value>
		/// The is navigate to personal filter.
		/// </value>
		public bool IsNavigateToPersonalFilter { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is NPS triggered manually.
		/// </summary>
		/// <value>
		/// True, if NPS is triggered manually; otherwise false.
		/// </value>
		[BindAlias("nps")]
		public bool IsNpsTriggeredManually { get; set; }

		/// <summary>
		/// Gets or sets the type of the usage.
		/// </summary>
		/// <value>
		/// The type of the usage.
		/// </value>
		[BindAlias("usagetype")]
		public string NpsUsageType { get; set; }

		/// <summary>
		/// Gets or sets the sort by.
		/// </summary>
		/// <value>
		/// The sort by.
		/// </value>
		[BindAlias("sort")]
		public string SortBy { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether NPS data is stored or not.
		/// </summary>
		/// <value>
		/// True, if NPS data is stored; otherwise false.
		/// </value>
		[BindAlias("storenps")]
		public bool IsNpsStored { get; set; }

		#endregion

	}
}