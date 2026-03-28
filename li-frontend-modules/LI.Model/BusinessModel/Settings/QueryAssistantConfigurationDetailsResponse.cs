using System.Collections.Generic;

namespace LI.Model.BusinessModel.Settings
{
	/// <summary>
	/// Query assistant configuration details response class
	/// </summary>
	public class QueryAssistantConfigurationDetailsResponse
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="QueryAssistantConfigurationDetailsResponse"/> class.
		/// </summary>
		public QueryAssistantConfigurationDetailsResponse()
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