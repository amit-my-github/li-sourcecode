using LI.Services.DataContracts;

namespace LI.Services.Implementation
{
	/// <summary>
	/// Interface for the batch operation manager.
	/// </summary>
	public interface IBatchOperationManager
	{
		#region Methods

		/// <summary>
		/// Cleanups the companies.
		/// </summary>
		/// <param name="mode">The mode.</param>
		/// <returns></returns>
		string CleanupCompanies(string mode);

		/// <summary>
		/// Sends the purchased book report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		string SendPurchasedBookReport(int month, int year);

		/// <summary>
		/// Cleanups the logs.
		/// </summary>
		/// <returns>
		/// Return status of cleanup log process.
		/// </returns>
		string CleanupLogs();

		/// <summary>
		/// Applies the book contract.
		/// </summary>
		/// <returns>
		/// Returns status.
		/// </returns>
		string ApplyBookContract();

		/// <summary>
		/// Applies the publisher contract.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		string ApplyPublisherContract();

		/// <summary>
		/// Deactivates the knowhow customers.
		/// </summary>
		/// <returns>
		/// Returns Deactivated knowhow customers response
		/// </returns>
		DeactivatedKnowhowCustomersResponse DeactivateKnowhowCustomers();

		/// <summary>
		/// Deactivates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Deactivated user account
		/// </returns>
		DeactivatedUserResponse DeactivateUserAccounts();

		/// <summary>
		/// Activates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Activate user response
		/// </returns>
		ActivatedUserResponse ActivateUserAccounts();

		/// <summary>
		/// Pilot customer expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Pilot customer expiry report.
		/// </returns>
		string PilotCustomerExpiryReport(int days);

		/// <summary>
		/// Gets the pilot user mailing response.
		/// </summary>
		/// <returns>
		/// Returns Pilot user mailing response
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		PilotUserMailingResponse GetPilotUserMailingResponse();

		/// <summary>
		/// Customers expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Customers expiry report.
		/// </returns>
		string CustomerExpiryReport(int days);

		/// <summary>
		/// Source access rights change report.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		string SourceAccessRightsChangeReport();

		/// <summary>
		/// Finds the library book data mismatch.
		/// </summary>
		/// <returns>
		/// Return response status. 
		/// </returns>
		string FindLibraryBookDataMismatch();

		/// <summary>
		/// Updates the document ids.
		/// </summary>
		/// <param name="request">The request.</param>
		void UpdateDocumentIds(DocumentIdUpdateRequest request);

		/// <summary>
		/// Wolters the kluwer access rights deviation.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="mode">The mode.</param>
		/// <returns>
		/// Return status
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		string WoltersKluwerAccessRightsDeviation(int? companyId, string mode);

		/// <summary>
		/// Sdu publication titles information report.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "SDU")]
		// ReSharper disable once InconsistentNaming
		string SDUPublicationTitlesInformationReport();

		/// <summary>
		/// Processes the dossier note.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		string ProcessDossierNote();

		/// <summary>
		/// Uploads the academic bookshop metadata.
		/// </summary>
		/// <returns>Returns response status.</returns>
		string UploadAcademicBookshopMetadata();

		/// <summary>
		/// Cleanups the archive dossiers.
		/// </summary>
		/// <returns>Returns response status.</returns>
		string CleanupArchiveDossiers();

		/// <summary>
		/// Uploads the NPS feedback campaign data.
		/// </summary>
		/// <param name="from">From.</param>
		/// <param name="to">To.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "To")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		string UploadNpsFeedbackCampaignData(string from, string to);

		/// <summary>
		/// Updates the bookshop orders status.
		/// </summary>
		/// <param name="bookshopOrderIds">The bookshop order ids.</param>
		/// <returns>
		/// Return status of updating bookshop orders status
		/// </returns>
		string UpdateBookshopOrderStatus(string bookshopOrderIds);

		/// <summary>
		/// Sends the academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>Returns response status.</returns>
		string SendAcademicBookPurchasedReport(int month, int year);

		/// <summary>
		/// Sends the internal academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>Returns response status.</returns>
		string SendInternalAcademicBookPurchasedReport(int month, int year);

		/// <summary>
		/// Citations the acknowledgment.
		/// </summary>
		/// <param name="request">The request.</param>
		void CitationAcknowledgment(CitationAcknowledgmentRequest request);

		/// <summary>
		/// Cleanups the notifications.
		/// </summary>
		/// <returns>
		/// Returns status of cleanup notification process.
		/// </returns>
		string CleanupNotifications();

		/// <summary>
		/// Processes the move to alumni company queue.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		string ProcessMoveToAlumniCompanyQueue();

		/// <summary>
		/// Updates the library catalog document ids.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		string UpdateLibraryCatalogDocumentIds(int companyId);

		/// <summary>
		/// Sends the NPS feedback.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		string SendNpsFeedback();

		/// <summary>
		/// Sends the scheduled reports.
		/// </summary>
		/// <param name="scheduleType">Type of the schedule.</param>
		/// <param name="triggerDate">The trigger date.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		string SendScheduledReports(string scheduleType, string triggerDate);

		/// <summary>
		/// Cleanups the citation extraction PDF.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		string CleanupCitationExtractionPdf();

		#endregion
	}
}
