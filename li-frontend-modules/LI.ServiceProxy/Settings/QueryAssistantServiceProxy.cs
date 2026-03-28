using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Settings
{
	/// <summary>
	/// Query assistant service proxy class
	/// </summary>
	/// <seealso cref="ServiceProxyBase" />
	/// <seealso cref="IQueryAssistantServiceProxy" />
	public class QueryAssistantServiceProxy : ServiceProxyBase, IQueryAssistantServiceProxy
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="BatchJobServiceProxy"/> class.
		/// </summary>
		/// <param name="siteCode">The site code.</param>
		public QueryAssistantServiceProxy(string siteCode)
		{
			ServiceUrlPrefix = "api/Settings/QueryAssistant/";
			SubSiteCode = siteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the configurations.
		/// </summary>
		/// <param name="pageNumber">The page number.</param>
		/// <returns>
		/// Returns collection of configurations.
		/// </returns>
		public QueryAssistantConfigurationDetailsResponse GetConfigurations(int pageNumber)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"pageNumber", pageNumber.ToString(CultureInfo.InvariantCulture)}
			};
			return GetRequest<QueryAssistantConfigurationDetailsResponse>("GetConfigurations", queryParam);
		}

		/// <summary>
		/// Gets the configuration by identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Query assistant configuration response
		/// </returns>
		public QueryAssistantConfigurationResponse GetConfigurationById(long id)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"id", id.ToString(CultureInfo.InvariantCulture)}
			};
			return GetRequest<QueryAssistantConfigurationResponse>("GetConfigurationById", queryParam);
		}

		/// <summary>
		/// Saves the specified request data.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns the status.
		/// </returns>
		public string Save(QueryAssistantConfigurationRequest requestData)
		{
			return MakeRequest<string, QueryAssistantConfigurationRequest>("Save", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Changes the status.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns the status.
		/// </returns>
		public string ChangeStatus(QueryAssistantStatusUpdateRequest requestData)
		{
			return MakeRequest<string, QueryAssistantStatusUpdateRequest>("ChangeStatus", ServiceRequestType.Post, requestData);
		}

		#endregion

	}
}
