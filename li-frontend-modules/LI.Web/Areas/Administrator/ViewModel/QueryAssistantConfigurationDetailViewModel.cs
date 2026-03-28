using LI.Web.Areas.Administrator.Models;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
	/// <summary>
	/// Query assistant configuration detail view model class
	/// </summary>
	public class QueryAssistantConfigurationDetailViewModel
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="QueryAssistantConfigurationDetailViewModel"/> class.
		/// </summary>
		public QueryAssistantConfigurationDetailViewModel()
		{
			QueryAssistantConfigurationData = new List<QueryAssistantConfigurationData>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets the query assistant configuration data.
		/// </summary>
		/// <value>
		/// The query assistant configuration data.
		/// </value>
		public ICollection<QueryAssistantConfigurationData> QueryAssistantConfigurationData { get; private set; }

		/// <summary>
		/// Gets or sets the total result.
		/// </summary>
		/// <value>
		/// The total result.
		/// </value>
		public int TotalResult { get; set; }

		#endregion
	}
}