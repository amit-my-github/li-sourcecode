using LI.Model.BusinessModel.Settings;

namespace LI.BusinessLayer.Settings
{
	/// <summary>
	/// Interface for the query assistant configuration provider.
	/// </summary>
	public interface IQueryAssistantConfigurationProvider : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Gets the query assistant configurations.
		/// </summary>
		/// <param name="pageNumber">The page number.</param>
		/// <returns>
		/// Returns collection of configurations.
		/// </returns>
		QueryAssistantConfigurationDetailsResponse GetQueryAssistantConfigurations(int pageNumber);

		/// <summary>
		/// Gets the configuration by identifier.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Query assistant configuration response
		/// </returns>
		QueryAssistantConfigurationResponse GetConfigurationById(long id);

		#endregion
	}
}
