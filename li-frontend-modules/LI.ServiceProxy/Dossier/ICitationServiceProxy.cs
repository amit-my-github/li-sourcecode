using LI.Model.BusinessModel.Dossier;

namespace LI.ServiceProxy.Dossier
{
	/// <summary>
	/// Interface for the citation service proxy.
	/// </summary>
	public interface ICitationServiceProxy : IServiceProxyBase
	{
		#region Methods

		/// <summary>
		/// Creates the citation acknowledgment.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns response
		/// </returns>
		CitationExtractionResponse CreateCitationAcknowledgment(CitationExtractionRequest requestData);

		/// <summary>
		/// Validates the request.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <returns>
		/// Returns the status
		/// </returns>
		string ValidateRequest(int userId, string uniqueId);

		/// <summary>
		/// Exports the specified user identifier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns the citations export response.
		/// </returns>
		CitationsExportResponse Export(CitationExtractionRequest requestData);

		#endregion
	}
}
