using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;

namespace LI.BusinessLayer.Settings
{
	/// <summary>
	/// Interface for the query assistant configuration management.
	/// </summary>
	/// <seealso cref="IBusinessBase" />
	public interface IQueryAssistantConfigurationManagement : IBusinessBase
	{
		#region Methods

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
		/// <param name="request">The request.</param>
		/// <returns>
		/// Returns the status.
		/// </returns>
		string ChangeStatus(QueryAssistantStatusUpdateRequest request);

		#endregion
	}
}
