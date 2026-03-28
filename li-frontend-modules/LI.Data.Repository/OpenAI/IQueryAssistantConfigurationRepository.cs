using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.OpenAI
{
	/// <summary>
	/// Interface for the query assistant configuration repository.
	/// </summary>
	public interface IQueryAssistantConfigurationRepository
	{
		#region Methods

		/// <summary>
		/// Gets the active configuration.
		/// </summary>
		/// <returns>
		/// Returns Query assistant configuration
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		QueryAssistantConfiguration GetActiveConfiguration();

		/// <summary>
		/// Gets the configurations.
		/// </summary>
		/// <param name="startOffset">The start offset.</param>
		/// <param name="pageSize">Size of the page.</param>
		/// <returns>
		/// Returns collection of configurations.
		/// </returns>
		ICollection<QueryAssistantConfiguration> GetConfigurations(int startOffset, int pageSize);

		/// <summary>
		/// Saves the specified configuration.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		void Save(QueryAssistantConfiguration configuration);

		/// <summary>
		/// Changes the status.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="status">Status set to true when configuration is active.</param>
		/// <param name="userId">The user identifier.</param>
		void ChangeStatus(long id, bool status, int userId);

		/// <summary>
		/// Gets the configuration details.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <returns>
		/// Returns Query assistant configuration
		/// </returns>
		QueryAssistantConfiguration GetConfigurationDetails(long id);

		/// <summary>
		/// Updates the status.
		/// </summary>
		void UpdateStatus();

		/// <summary>
		/// Gets the total configurations.
		/// </summary>
		/// <returns>
		/// Returns total count of configurations.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		int GetTotalConfigurations();

		#endregion
	}
}
