using LI.Model.BusinessModel.Settings;

namespace LI.ServiceProxy.Settings
{
	/// <summary>
	/// Interface for the query assistant service proxy.
	/// </summary>
	/// <seealso cref="IServiceProxyBase" />
	public interface IQueryAssistantServiceProxy : IServiceProxyBase
	{
		#region Methods

		/// <summary>
		/// Gets the configurations.
		/// </summary>
		/// <param name="pageNumber">The page number.</param>
		/// <returns>
		/// Returns collection of configurations.
		/// </returns>
		QueryAssistantConfigurationDetailsResponse GetConfigurations(int pageNumber);

		/// <summary>
		/// Gets the configuration by identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Query assistant configuration response
		/// </returns>
		QueryAssistantConfigurationResponse GetConfigurationById(long id);

		/// <summary>
		/// Saves the specified request data.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns the status.
		/// </returns>
		string Save(QueryAssistantConfigurationRequest requestData);

		/// <summary>
		/// Changes the status.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns the status.
		/// </returns>
		string ChangeStatus(QueryAssistantStatusUpdateRequest requestData);

		#endregion
	}
}
