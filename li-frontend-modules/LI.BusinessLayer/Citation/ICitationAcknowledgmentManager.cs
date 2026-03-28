using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Interface for the citation acknowledgment manager.
	/// </summary>
	public interface ICitationAcknowledgmentManager : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Creates the specified request.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>Return citation extraction response</returns>
		CitationExtractionResponse Create(CitationExtractionRequest request);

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
		/// Exports this instance.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns citations export response.
		/// </returns>
		CitationsExportResponse Export(CitationExtractionRequest requestData);

		#endregion
	}
}