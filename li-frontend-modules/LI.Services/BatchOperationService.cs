using LI.Core.Common.Constants;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.ServiceContracts;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LI.Services
{
	/// <summary>
	/// Batch operation service class
	/// </summary>
	/// <seealso cref="IBatchOperationService" />
	public class BatchOperationService : IBatchOperationService
	{
		#region Member variables

		/// <summary>
		/// The batch operation manager
		/// </summary>
		private readonly IBatchOperationManager _batchOperationManager;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="BatchOperationService"/> class.
		/// </summary>
		[ExcludeFromCodeCoverage]
		public BatchOperationService()
			: this(ObjectFactory.Container.GetInstance<IBatchOperationManager>())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="BatchOperationService"/> class.
		/// </summary>
		/// <param name="batchOperationManager">The batch operation manager.</param>
		public BatchOperationService(IBatchOperationManager batchOperationManager)
		{
			_batchOperationManager = batchOperationManager;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Cleanups the companies.
		/// </summary>
		/// <param name="mode">The mode.</param>
		/// <returns>
		/// Return the status.
		/// </returns>
		public string CleanupCompanies(string mode)
		{
			try
			{
				return _batchOperationManager.CleanupCompanies(mode);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Sends the purchased book report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>
		/// Returns Status
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string SendPurchasedBookReport(int month, int year)
		{
			try
			{
				return _batchOperationManager.SendPurchasedBookReport(month, year);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Cleanups the logs.
		/// </summary>
		/// <returns>
		/// Return status of cleanup log process.
		/// </returns>
		public string CleanupLogs()
		{
			try
			{
				return _batchOperationManager.CleanupLogs();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Applies the book contract.
		/// </summary>
		/// <returns>
		/// Returns status.
		/// </returns>
		public string ApplyBookContract()
		{
			try
			{
				return _batchOperationManager.ApplyBookContract();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Applies the publisher contract.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		public string ApplyPublisherContract()
		{
			try
			{
				return _batchOperationManager.ApplyPublisherContract();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Deactivates the knowhow.
		/// </summary>
		/// <returns>
		/// Returns Company response
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public DeactivatedKnowhowCustomersResponse DeactivateKnowhow()
		{
			try
			{
				return _batchOperationManager.DeactivateKnowhowCustomers();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception e)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(e);
				throw new FaultException<ApplicationFault>(new ApplicationFault(e.Message) { FaultDetail = e.ToString() }, e.Message);
			}
		}

		/// <summary>
		/// Deactivates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Deactivated user account
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public DeactivatedUserResponse DeactivateUserAccounts()
		{
			try
			{
				return _batchOperationManager.DeactivateUserAccounts();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Activates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Activate user response
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public ActivatedUserResponse ActivateUserAccounts()
		{
			try
			{
				return _batchOperationManager.ActivateUserAccounts();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Pilots the customer expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Pilot customer expiry report.
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string PilotCustomerExpiryReport(int days)
		{
			try
			{
				return _batchOperationManager.PilotCustomerExpiryReport(days);

			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Gets the pilot user mailing response.
		/// </summary>
		/// <returns>
		/// Returns Pilot user mailing response
		/// </returns>
		public PilotUserMailingResponse PilotUserMailing()
		{
			try
			{
				return _batchOperationManager.GetPilotUserMailingResponse();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Customers  expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Customers expiry report
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string CustomerExpiryReport(int days)
		{
			try
			{
				return _batchOperationManager.CustomerExpiryReport(days);

			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Source access rights change report.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string SourceAccessRightsChangeReport()
		{
			try
			{
				return _batchOperationManager.SourceAccessRightsChangeReport();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Finds the library book data mismatch.
		/// </summary>
		/// <returns>
		/// Return response status.
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string FindLibraryBookDataMismatch()
		{
			try
			{
				return _batchOperationManager.FindLibraryBookDataMismatch();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Updates the document ids.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <exception cref="WebFaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Services.DataContracts.ApplicationFault.#ctor(System.String)")]
		public void UpdateDocumentIds(DocumentIdUpdateRequest request)
		{
			try
			{
				if (request != null && request.DocumentIdMappings != null && request.DocumentIdMappings.Count > 0 && !request.DocumentIdMappings.Any(x => string.IsNullOrWhiteSpace(x.OldId)) && !request.DocumentIdMappings.Any(x => string.IsNullOrWhiteSpace(x.NewId)))
				{
					_batchOperationManager.UpdateDocumentIds(request);
				}
				else
				{
					throw new WebFaultException<ApplicationFault>(new ApplicationFault("No document in request to update."), HttpStatusCode.BadRequest);
				}
			}
			catch (WebFaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new WebFaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, HttpStatusCode.InternalServerError);
			}
		}

		/// <summary>
		/// Wolters the kluwer access rights deviation.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="mode">The mode.</param>
		/// <returns>
		/// Return status
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public string WoltersKluwerAccessRightsDeviation(int companyId = 0, string mode = "")
		{
			try
			{
				return _batchOperationManager.WoltersKluwerAccessRightsDeviation(companyId > 0 ? companyId : (int?)null, string.IsNullOrWhiteSpace(mode) ? ExecutionMode.ReadOnly : mode);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}
		/// <summary>
		/// Sdu publication titles information report.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string SDUPublicationTitlesInformationReport()
		{
			try
			{
				return _batchOperationManager.SDUPublicationTitlesInformationReport();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Processes the dossier note.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string ProcessDossierNote()
		{
			try
			{
				return _batchOperationManager.ProcessDossierNote();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Uploads the academic bookshop metadata.
		/// </summary>
		/// <returns>Returns response status.</returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string UploadAcademicBookshopMetadata()
		{
			try
			{
				return _batchOperationManager.UploadAcademicBookshopMetadata();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Cleanups the archive dossiers.
		/// </summary>
		/// <returns>Returns response status.</returns>
		/// <exception cref="FaultException&lt;ApplicationFault&gt;"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string CleanupArchiveDossiers()
		{
			try
			{
				return _batchOperationManager.CleanupArchiveDossiers();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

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
		public string UploadNPSResults(string from, string to)
		{
			try
			{
				return _batchOperationManager.UploadNpsFeedbackCampaignData(from, to);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Updates the bookshop order status.
		/// </summary>
		/// <param name="bookshopOrderIds">The bookshop order ids.</param>
		/// <returns>
		/// Return response status
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string UpdateBookshopOrderStatus(string bookshopOrderIds)
		{
			try
			{
				return _batchOperationManager.UpdateBookshopOrderStatus(bookshopOrderIds);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Sends the academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>Returns response status.</returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string SendAcademicBookPurchasedReport(int month, int year)
		{
			try
			{
				return _batchOperationManager.SendAcademicBookPurchasedReport(month, year);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Sends the internal academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		/// <exception cref="FaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string SendInternalAcademicBookPurchasedReport(int month, int year)
		{
			try
			{
				return _batchOperationManager.SendInternalAcademicBookPurchasedReport(month, year);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>      
		/// Acknowledgment of citation process complete
		/// </summary>
		/// <param name="request">The request.</param>
		/// <exception cref="WebFaultException{ApplicationFault}"></exception>
		/// <exception cref="ApplicationFault"></exception>
		[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Services.DataContracts.ApplicationFault.#ctor(System.String)")]
		public void CitationAcknowledgment(CitationAcknowledgmentRequest request)
		{
			try
			{
				if (request != null && !string.IsNullOrWhiteSpace(request.UniqueId))
				{
					_batchOperationManager.CitationAcknowledgment(request);
				}
				else
				{
					throw new WebFaultException<ApplicationFault>(new ApplicationFault("Invalid request."), HttpStatusCode.BadRequest);
				}
			}
			catch (WebFaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Cleanups the notifications.
		/// </summary>
		/// <returns>
		/// Returns cleanup notifications response.
		/// </returns>
		public string CleanupNotifications()
		{
			try
			{
				return _batchOperationManager.CleanupNotifications();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Processes the move to alumni company queue.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>        
		public string ProcessMoveToAlumniCompanyQueue()
		{
			try
			{
				return _batchOperationManager.ProcessMoveToAlumniCompanyQueue();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Updates the library catalog document ids.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string UpdateLibraryCatalogDocumentIds(int companyId)
		{
			try
			{
				return _batchOperationManager.UpdateLibraryCatalogDocumentIds(companyId);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Sends the NPS feedback.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>        
		public string SendNpsFeedback()
		{
			try
			{
				return _batchOperationManager.SendNpsFeedback();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Sends the scheduled reports.
		/// </summary>
		/// <param name="scheduleType">Type of the schedule.</param>
		/// <param name="triggerDate">The trigger date.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string SendScheduledReports(string scheduleType, string triggerDate)
		{
			try
			{
				return _batchOperationManager.SendScheduledReports(scheduleType, triggerDate);
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		/// <summary>
		/// Cleanups the citation extraction PDF.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		/// <exception cref="FaultException&lt;ApplicationFault&gt;"></exception>
		/// <exception cref="ApplicationFault"></exception>
		public string CleanupCitationExtractionPdf()
		{
			try
			{
				return _batchOperationManager.CleanupCitationExtractionPdf();
			}
			catch (FaultException<ApplicationFault>)
			{
				throw;
			}
			catch (Exception ex)
			{
				Logging.Log4NetLogger.ApplicationLogManager.Logger.Error(ex);
				throw new FaultException<ApplicationFault>(new ApplicationFault(ex.Message) { FaultDetail = ex.ToString() }, ex.Message);
			}
		}

		#endregion
	}
}
