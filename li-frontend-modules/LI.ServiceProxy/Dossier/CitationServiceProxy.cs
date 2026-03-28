using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Dossier
{
	/// <summary>
	/// Citation service proxy class
	/// </summary>
	public class CitationServiceProxy : ServiceProxyBase, ICitationServiceProxy
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="DossierManagementServiceProxy"/> class.
		/// </summary>
		/// <param name="siteCode">The site code.</param>
		public CitationServiceProxy(string siteCode)
		{
			ServiceUrlPrefix = "api/Dossier/Citation/";
			SubSiteCode = siteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Creates the citation acknowledgment.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		public CitationExtractionResponse CreateCitationAcknowledgment(CitationExtractionRequest requestData)
		{
			return MakeRequest<CitationExtractionResponse, CitationExtractionRequest>("CreateCitationAcknowledgment", ServiceRequestType.Post, requestData);
		}

		/// <summary>
		/// Validates the request.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <returns>
		/// Returns the status
		/// </returns>
		public string ValidateRequest(int userId, string uniqueId)
		{
			var queryParam = new Dictionary<string, string>
			{
				{"userId", userId.ToString(CultureInfo.InvariantCulture)},
				{"uniqueId", uniqueId}
			};
			return GetRequest<string>("ValidateRequest", queryParam);
		}

		/// <summary>
		/// Exports the specified user identifier.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns the citations export response.
		/// </returns>
		public CitationsExportResponse Export(CitationExtractionRequest requestData)
		{
			return MakeRequest<CitationsExportResponse, CitationExtractionRequest>("Export", ServiceRequestType.Post, requestData);
		}

		#endregion
	}
}
