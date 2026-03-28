using LI.Services.DataContracts;
using System.ServiceModel;
using System.ServiceModel.Web;


namespace LI.Services.ServiceContracts
{
	/// <summary>
	/// Interface for the batch operation service.
	/// </summary>
	[ServiceContract]
	public interface IBatchOperationService
	{
		#region Methods

		/// <summary>
		/// Cleanups the companies.
		/// </summary>
		/// <param name="mode">The mode.</param>
		/// <returns></returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "CleanupCompanies?mode={mode}")]
		string CleanupCompanies(string mode);

		/// <summary>
		/// Sends the purchased book report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "SendPurchasedBookReport?month={month}&year={year}")]
		string SendPurchasedBookReport(int month, int year);

		/// <summary>
		/// Cleanups the logs.
		/// </summary>
		/// <returns>
		/// Return status of cleanup log process.
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "CleanupLogs")]
		string CleanupLogs();

		/// <summary>
		/// Applies the book contract.
		/// </summary>
		/// <returns>
		/// Returns status.
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "ApplyBookContract")]
		string ApplyBookContract();

		/// <summary>
		/// Applies the publisher contract.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "ApplyPublisherContract")]
		string ApplyPublisherContract();

		/// <summary>
		/// Deactivates the knowhow.
		/// </summary>
		/// <returns>
		/// Returns Knowhow Company response
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "DeactivateKnowhow")]
		DeactivatedKnowhowCustomersResponse DeactivateKnowhow();

		/// <summary>
		/// Deactivates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Deactivated user account
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "DeactivateUserAccounts")]
		DeactivatedUserResponse DeactivateUserAccounts();

		/// <summary>
		/// Activates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Activate user response
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "ActivateUserAccounts")]
		ActivatedUserResponse ActivateUserAccounts();

		/// <summary>
		/// Pilot customer expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Pilot customer expiry report
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "PilotCustomerExpiryReport?days={days}")]
		string PilotCustomerExpiryReport(int days);

		/// <summary>
		/// Gets the pilot user mailing response.
		/// </summary>
		/// <returns>
		/// Returns Pilot user mailing response
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "PilotUserMailing")]
		PilotUserMailingResponse PilotUserMailing();

		/// <summary>
		/// Customers expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Customers expiry report
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "CustomerExpiryReport?days={days}")]
		string CustomerExpiryReport(int days);

		/// <summary>
		/// Source access rights change report.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "SourceAccessRightsChangeReport")]
		string SourceAccessRightsChangeReport();


		/// <summary>
		/// Finds the library book data mismatch.
		/// </summary>
		/// <returns>
		/// Return status of missing library books report.
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "FindLibraryBookDataMismatch")]
		string FindLibraryBookDataMismatch();

		/// <summary>
		/// Updates the document ids.
		/// </summary>
		/// <param name="request">The request.</param>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
		void UpdateDocumentIds(DocumentIdUpdateRequest request);

		/// <summary>
		/// Wolters the kluwer access rights deviation.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="mode">The mode.</param>
		/// <returns>
		/// Return status
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		[OperationContract]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "WoltersKluwerAccessRightsDeviation?companyId={companyId}&mode={mode}")]
		string WoltersKluwerAccessRightsDeviation(int companyId = 0, string mode = "");

		/// <summary>
		/// Sdu publication titles information report.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SDU")]
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "SDUPublicationTitlesInformationReport")]
		// ReSharper disable once InconsistentNaming
		string SDUPublicationTitlesInformationReport();

		/// <summary>
		/// Processes the dossier note.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "ProcessDossierNote")]
		string ProcessDossierNote();

		/// <summary>
		/// Uploads the academic bookshop metadata.
		/// </summary>
		/// <returns>Returns response status.</returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "UploadAcademicBookshopMetadata")]
		string UploadAcademicBookshopMetadata();

		/// <summary>
		/// Cleanups the archive dossiers.
		/// </summary>
		/// <returns>Returns response status.</returns>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "CleanupArchiveDossiers")]
		string CleanupArchiveDossiers();

		/// <summary>
		/// Uploads the NPS results.
		/// </summary>
		/// <param name="from">From.</param>
		/// <param name="to">To.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "To")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "NPS")]
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebGet(UriTemplate = "UploadNPSResults?from={from}&to={to}")]
		// ReSharper disable once InconsistentNaming
		string UploadNPSResults(string from, string to);

		/// <summary>
		/// Updates the bookshop order status.
		/// </summary>
		/// <param name="bookshopOrderIds">The bookshop order ids.</param>
		/// <returns>
		/// Return response status
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "UpdateBookshopOrderStatus?bookshopOrderIds={bookshopOrderIds}")]
		string UpdateBookshopOrderStatus(string bookshopOrderIds);

		/// <summary>
		/// Sends the academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>Returns response status.</returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "SendAcademicBookPurchasedReport?month={month}&year={year}")]
		string SendAcademicBookPurchasedReport(int month, int year);

		/// <summary>
		/// Sends the internal academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>Returns response status.</returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "SendInternalAcademicBookPurchasedReport?month={month}&year={year}")]
		string SendInternalAcademicBookPurchasedReport(int month, int year);

		/// <summary>
		/// Acknowledgment of citation process complete
		/// </summary>
		/// <param name="request">The request.</param>
		[OperationContract]
		[FaultContract((typeof(ApplicationFault)))]
		[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Bare, RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
		void CitationAcknowledgment(CitationAcknowledgmentRequest request);

		/// <summary>
		/// Cleanups the notifications.
		/// </summary>
		/// <returns>
		/// Returns cleanup notifications response.
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "CleanupNotifications")]
		string CleanupNotifications();

		/// <summary>
		/// Processes the move to alumni company queue.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "ProcessMoveToAlumniCompanyQueue")]
		string ProcessMoveToAlumniCompanyQueue();

		/// <summary>
		/// Updates the library catalog document ids.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "UpdateLibraryCatalogDocumentIds?companyId={companyId}")]
		string UpdateLibraryCatalogDocumentIds(int companyId);

		/// <summary>
		/// Sends the NPS feedback.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "SendNpsFeedback")]
		string SendNpsFeedback();

		/// <summary>
		/// Sends the scheduled reports.
		/// </summary>
		/// <param name="scheduleType">Type of the schedule.</param>
		/// <param name="triggerDate">The trigger date.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "SendScheduledReports?scheduleType={scheduleType}&triggerDate={triggerDate}")]
		string SendScheduledReports(string scheduleType, string triggerDate);

		/// <summary>
		/// Cleanups the citation extraction PDF.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		[OperationContract]
		[FaultContract(typeof(ApplicationFault))]
		[WebGet(UriTemplate = "CleanupCitationExtractionPdf")]
		string CleanupCitationExtractionPdf();

		#endregion
	}
}
