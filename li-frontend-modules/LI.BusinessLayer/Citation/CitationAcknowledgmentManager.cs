using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Data.Entity;
using LI.Data.Repository.Dossier;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Globalization;
using System.Net;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Citation acknowledgment manager class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="ICitationAcknowledgmentManager" />
	public class CitationAcknowledgmentManager : BusinessBase, ICitationAcknowledgmentManager
	{
		#region Member variables

		/// <summary>
		/// The citation acknowledgment unit of work
		/// </summary>
		private readonly ICitationAcknowledgmentUnitOfWork _citationAcknowledgmentUnitOfWork;

		/// <summary>
		/// The web dav request handler;
		/// </summary>
		private readonly IWebDavRequestHandler _webDavRequestHandler;

		#endregion

		#region Constructor and Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CitationAcknowledgmentManager" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="citationAcknowledgmentUnitOfWork">The citation acknowledgment unit of work.</param>
		/// <param name="webDavRequestHandler">The web dav request handler.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
		public CitationAcknowledgmentManager(string subSiteCode, ICitationAcknowledgmentUnitOfWork citationAcknowledgmentUnitOfWork, IWebDavRequestHandler webDavRequestHandler)
		{
			_citationAcknowledgmentUnitOfWork = citationAcknowledgmentUnitOfWork;
			_webDavRequestHandler = webDavRequestHandler;
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Creates the specified request.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <returns>Return citation extraction response</returns>
		public CitationExtractionResponse Create(CitationExtractionRequest request)
		{
			var response = new CitationExtractionResponse();
			if (request != null)
			{
				_citationAcknowledgmentUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
				var totalDossiers = _citationAcknowledgmentUnitOfWork.DossierRepository.TotalDossiersByUserId(request.UserId);
				if (totalDossiers > ConfigurationParameter.MaxAllowedDossiers)
				{
					response.Status = ResponseStatus.MaxDossiersReached;
				}

				if (string.IsNullOrWhiteSpace(response.Status))
				{
					var citation = GetCitationAcknowledgmentRequest(request);
					var ackId = _citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.CreateCitationAcknowledgment(citation);
					if (ackId > 0)
					{
						response.InternalContentAccessCode = AccessCodeProvider.GetInternalContentAccessCode(request.CompanyId, SubSiteCode);
						response.Status = ResponseStatus.Success;
					}
				}
			}
			return response;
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
			if (userId > 0 && !string.IsNullOrWhiteSpace(uniqueId)) 
			{
				var acknowledgmentDetails = _citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.GetAcknowledgmentDetails(uniqueId, userId);
				if (acknowledgmentDetails != null)
				{
					if (acknowledgmentDetails.UserId != userId && !string.Equals(acknowledgmentDetails.UniqueId, uniqueId, StringComparison.OrdinalIgnoreCase))
					{
						return ResponseStatus.NoAccess;
					}
					if (acknowledgmentDetails.HighlightedDocumentUploadedOn.HasValue && acknowledgmentDetails.HighlightedDocumentDeletedOn.HasValue)
					{
						return ResponseStatus.DocumentNotFound;
					}
					return ResponseStatus.Success;
				}
				else
				{
					return ResponseStatus.NoAccess;
				}
			} 
			return ResponseStatus.Invalid;
		}

		/// <summary>
		/// Exports this instance.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns citations export response.
		/// </returns>
		public CitationsExportResponse Export(CitationExtractionRequest requestData)
		{
			var citationsExportResponse = new CitationsExportResponse
			{
				Status = ResponseStatus.NoAccess
			};
			if (requestData.UserId > 0 && !string.IsNullOrWhiteSpace(requestData.Guid))
			{
				var acknowledgmentDetails = _citationAcknowledgmentUnitOfWork.CitationAcknowledgmentRepository.GetAcknowledgmentDetails(requestData.Guid, requestData.UserId);
				if (acknowledgmentDetails.UserId != requestData.UserId && !string.Equals(acknowledgmentDetails.UniqueId, requestData.Guid, StringComparison.OrdinalIgnoreCase))
				{
					return citationsExportResponse;
				}
				var companyId = _citationAcknowledgmentUnitOfWork.CompanyRepository.GetCompanyId(requestData.UserId);
				var fileName = AnnotatedFileHelper.GetAnnotatedFileName(requestData.Guid);
				var baseUrl = AnnotatedFileHelper.GetBaseUrl(companyId, SubSiteCode);
				var clientConnection = new WebDavClientConnection { Credentials = new NetworkCredential { UserName = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudUserNameForFileUpload, SubSiteCode, string.Empty), Password = ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPasswordForFileUpload, SubSiteCode, string.Empty) }, Timeout = new TimeSpan(0, 0, 30, 0), BaseAddress = new Uri(baseUrl) };
				Task.Run(async () => { citationsExportResponse.FileData = await _webDavRequestHandler.DownloadFile(clientConnection, baseUrl, fileName); }).Wait();
				citationsExportResponse.Status = ResponseStatus.Success;
				if (citationsExportResponse.FileData.Length <= 0)
				{
					citationsExportResponse.Status = ResponseStatus.DocumentNotFound;
					ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "File is empty so couldn't download it. [FileName]: {0}", fileName));
				}
			}
			return citationsExportResponse;
		}

		/// <summary>
		/// Gets the citation acknowledgment.
		/// </summary>
		/// <param name="requestData">The request data.</param>
		/// <returns>
		/// Returns Citation acknowledgment
		/// </returns>
		private CitationAcknowledgment GetCitationAcknowledgmentRequest(CitationExtractionRequest requestData)
		{
			var citation = new CitationAcknowledgment
			{
				UserId = requestData.UserId,
				DossierName = requestData.DossierName,
				DateAdded = DateTime.Now,
				Status = CitationAcknowledgmentStatus.Pending,
				UniqueId = requestData.Guid,
				UiCultureCode = UiCultureCode,
				WantToCreateDossier = requestData.WantToCreateDossier
			};
			return citation;
		}

		#endregion

	}
}
