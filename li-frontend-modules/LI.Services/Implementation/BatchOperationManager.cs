using AutoMapper;
using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.AccessRights.Data;
using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.Nps;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Source;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using LI.Services.DataContracts;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using ActivatedUser = LI.Services.DataContracts.ActivatedUser;
using ActivatedUserResponse = LI.Services.DataContracts.ActivatedUserResponse;

namespace LI.Services.Implementation
{
	/// <summary>
	/// Batch operation manager class
	/// </summary>
	/// <seealso cref="IBatchOperationManager" />
	public class BatchOperationManager : IBatchOperationManager
	{
		#region Member variables

		/// <summary>
		/// The company unit of work
		/// </summary>
		private readonly ICleanupCompanies _companyManagement;

		/// <summary>
		/// The digibieb book purchased reporter
		/// </summary>
		private readonly IDigibiebBookPurchasedReporter _digibiebBookPurchasedReporter;

		/// <summary>
		/// The book contract management
		/// </summary>
		private readonly IBookContractManagement _bookContractManagement;

		/// <summary>
		/// The log cleaner
		/// </summary>
		private readonly ILogCleaner _logCleaner;

		/// <summary>
		/// The publisher contract handler
		/// </summary>
		private readonly IPublisherContractHandler _publisherContractHandler;

		/// <summary>
		/// The deactivate user account
		/// </summary>
		private readonly IDeactivateUserAccount _deactivateUserAccountHandler;

		/// <summary>
		/// The deactivate knowhow customer integration management
		/// </summary>
		private readonly IKnowhowCustomerIntegrationManagement _deactivateKnowhowCustomerIntegrationManagement;

		/// <summary>
		/// The activate user account
		/// </summary>
		private readonly IActivateUserAccount _activateUserAccount;

		/// <summary>
		/// The company expiry report sender
		/// </summary>
		private readonly ICompanyExpiryReportSender _companyExpiryReportSender;

		/// <summary>
		/// The pilot user mailing handler
		/// </summary>
		private readonly IPilotUserMailing _pilotUserMailingHandler;

		/// <summary>
		/// The source access right change report mailing
		/// </summary>
		private readonly ISourceAccessRightChangeReportMailing _sourceAccessRightChangeReportMailingHandler;

		/// <summary>
		/// The library book mismatch provider
		/// </summary>
		private readonly ILibraryBookMismatchDataProvider _libraryBookMismatchProvider;

		/// <summary>
		/// The document identifier updater
		/// </summary>
		private readonly IDocumentIdUpdater _documentIdUpdater;

		/// <summary>
		/// The wolters kluwer access right synchronizer
		/// </summary>
		private readonly IWoltersKluwerAccessRightSynchronizer _woltersKluwerAccessRightSynchronizer;

		/// <summary>
		/// The publication titles report sender
		/// </summary>
		private readonly IPublicationTitlesReportSender _publicationTitlesReportSender;

		/// <summary>
		/// The dossier note processor
		/// </summary>
		private readonly IDossierNoteProcessor _dossierNoteProcessor;

		/// <summary>
		/// The metadata uploader
		/// </summary>
		private readonly IMetadataUploader _metadataUploader;

		/// <summary>
		/// The archive dossier cleaner
		/// </summary>
		private readonly IArchiveDossierCleaner _archiveDossierCleaner;

		/// <summary>
		/// The NPS feedback campaign report uploader
		/// </summary>
		private readonly INpsFeedbackCampaignReportUploader _npsFeedbackCampaignReportUploader;

		/// <summary>
		/// The order manager
		/// </summary>
		private readonly IOrderManager _orderManager;

		/// <summary>
		/// The book purchased reporter
		/// </summary>
		private readonly IBookPurchasedReporter _bookPurchasedReporter;

		/// <summary>
		/// The internal book purchased reporter
		/// </summary>
		private readonly IInternalBookPurchasedReporter _internalBookPurchasedReporter;

		/// <summary>
		/// The cleanup notifications
		/// </summary>
		private readonly ICleanupNotifications _cleanupNotifications;

		/// <summary>
		/// The citation acknowledgment processor
		/// </summary>
		private readonly ICitationAcknowledgmentProcessor _citationAcknowledgmentProcessor;

		/// <summary>
		/// The batch job provider
		/// </summary>
		private readonly IBatchJobProvider _batchJobProvider;

		/// <summary>
		/// The batch job manager
		/// </summary>
		private readonly IBatchJobManager _batchJobManager;

		/// <summary>
		/// The alumni user move queue manager
		/// </summary>
		private readonly IAlumniUserMoveQueueManager _alumniUserMoveQueueManager;

		/// <summary>
		/// The library catalog document identifier updater
		/// </summary>
		private readonly ILibraryCatalogDocumentIdUpdater _libraryCatalogDocumentIdUpdater;

		/// <summary>
		/// The NPS feedback campaign manager
		/// </summary>
		private readonly INpsFeedbackCampaignManager _npsFeedbackCampaignManager;

		/// <summary>
		/// The scheduled report sender
		/// </summary>
		private readonly IScheduledReportSender _scheduledReportSender;

		/// <summary>
		/// The citation document cleaner
		/// </summary>
		private readonly ICitationDocumentCleaner _citationDocumentCleaner;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="BatchOperationManager"/> class.
		/// </summary>
		[ExcludeFromCodeCoverage]
		public BatchOperationManager() : this(ObjectFactory.Container.GetInstance<ICleanupCompanies>(), ObjectFactory.Container.GetInstance<IDigibiebBookPurchasedReporter>(), ObjectFactory.Container.GetInstance<ILogCleaner>(), ObjectFactory.Container.GetInstance<IBookContractManagement>(), ObjectFactory.Container.GetInstance<IPublisherContractHandler>(), ObjectFactory.Container.GetInstance<IActivateUserAccount>(), ObjectFactory.Container.GetInstance<IKnowhowCustomerIntegrationManagement>(), ObjectFactory.Container.GetInstance<IDeactivateUserAccount>(), ObjectFactory.Container.GetInstance<ICompanyExpiryReportSender>(), ObjectFactory.Container.GetInstance<IPilotUserMailing>(), ObjectFactory.Container.GetInstance<ISourceAccessRightChangeReportMailing>(), ObjectFactory.Container.GetInstance<ILibraryBookMismatchDataProvider>(), ObjectFactory.Container.GetInstance<IDocumentIdUpdater>(), ObjectFactory.Container.GetInstance<IWoltersKluwerAccessRightSynchronizer>(), ObjectFactory.Container.GetInstance<IPublicationTitlesReportSender>(), ObjectFactory.Container.GetInstance<IMetadataUploader>(), ObjectFactory.Container.GetInstance<IArchiveDossierCleaner>(), ObjectFactory.Container.GetInstance<IDossierNoteProcessor>(), ObjectFactory.Container.GetInstance<INpsFeedbackCampaignReportUploader>(), ObjectFactory.Container.GetInstance<IOrderManager>(), ObjectFactory.Container.GetInstance<IBookPurchasedReporter>(), ObjectFactory.Container.GetInstance<IInternalBookPurchasedReporter>(), ObjectFactory.Container.GetInstance<ICleanupNotifications>(), ObjectFactory.Container.GetInstance<ICitationAcknowledgmentProcessor>(), ObjectFactory.Container.GetInstance<IBatchJobProvider>(), ObjectFactory.Container.GetInstance<IBatchJobManager>(), ObjectFactory.Container.GetInstance<IAlumniUserMoveQueueManager>(), ObjectFactory.Container.GetInstance<ILibraryCatalogDocumentIdUpdater>(), ObjectFactory.Container.GetInstance<INpsFeedbackCampaignManager>(), ObjectFactory.Container.GetInstance<IScheduledReportSender>(), ObjectFactory.Container.GetInstance<ICitationDocumentCleaner>()) { }

		/// <summary>
		/// Initializes a new instance of the <see cref="BatchOperationManager" /> class.
		/// </summary>
		/// <param name="companyManagement">The company management.</param>
		/// <param name="digibiebBookPurchasedReporter">The digibieb book purchased reporter.</param>
		/// <param name="logCleaner">The log cleaner.</param>
		/// <param name="bookContractManagement">The book contract management.</param>
		/// <param name="publisherContractHandler">The publisher contract handler.</param>
		/// <param name="activateUserAccount">The activate user account.</param>
		/// <param name="deactivateKnowhowCustomerIntegrationManagement">The deactivate knowhow customer integration management.</param>
		/// <param name="deactivateUserAccount">The deactivate user account.</param>
		/// <param name="companyExpiryReportSender">The company expiry report sender.</param>
		/// <param name="pilotUserMailing">The pilot user mailing.</param>
		/// <param name="sourceAccessRightChangeReportMailing">The source access right change report mailing.</param>
		/// <param name="libraryBookDataMismatchProvider">The library book data mismatch provider.</param>
		/// <param name="documentIdUpdater">The document identifier updater.</param>
		/// <param name="woltersKluwerAccessRightSynchronizer">The wolters kluwer access right synchronizer.</param>
		/// <param name="publicationTitlesReportSender">The publication titles report sender.</param>
		/// <param name="metadataUploader">The metadata uploader.</param>
		/// <param name="archiveDossierCleaner">The archive dossier cleaner.</param>
		/// <param name="dossierNoteProcessor">The dossier note processor.</param>
		/// <param name="npsFeedbackCampaignReportUploader">The NPS feedback campaign report uploader.</param>
		/// <param name="orderManager">The order manager.</param>
		/// <param name="bookPurchasedReporter">The book purchased reporter.</param>
		/// <param name="internalBookPurchasedReporter">The internal book purchased reporter.</param>
		/// <param name="cleanupNotifications">The cleanup notifications.</param>
		/// <param name="citationAcknowledgmentProcessor">The citation acknowledgment processor.</param>
		/// <param name="batchJobProvider">The batch job provider.</param>
		/// <param name="batchJobManager">The batch job manager.</param>
		/// <param name="alumniUserMoveQueueManager">The alumni user move queue manager.</param>
		/// <param name="libraryCatalogDocumentIdUpdater">The library catalog document identifier updater.</param>
		/// <param name="npsFeedbackCampaignManager">The NPS feedback campaign manager.</param>
		/// <param name="scheduledReportSender">The scheduled report sender.</param>
		/// <param name="citationDocumentCleaner">The citation document cleaner.</param>
		[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wolters")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "digibieb")]
#pragma warning disable S107 // Methods should not have too many parameters
		public BatchOperationManager(ICleanupCompanies companyManagement, IDigibiebBookPurchasedReporter digibiebBookPurchasedReporter, ILogCleaner logCleaner, IBookContractManagement bookContractManagement, IPublisherContractHandler publisherContractHandler, IActivateUserAccount activateUserAccount, IKnowhowCustomerIntegrationManagement deactivateKnowhowCustomerIntegrationManagement, IDeactivateUserAccount deactivateUserAccount, ICompanyExpiryReportSender companyExpiryReportSender, IPilotUserMailing pilotUserMailing, ISourceAccessRightChangeReportMailing sourceAccessRightChangeReportMailing, ILibraryBookMismatchDataProvider libraryBookDataMismatchProvider, IDocumentIdUpdater documentIdUpdater, IWoltersKluwerAccessRightSynchronizer woltersKluwerAccessRightSynchronizer, IPublicationTitlesReportSender publicationTitlesReportSender, IMetadataUploader metadataUploader, IArchiveDossierCleaner archiveDossierCleaner, IDossierNoteProcessor dossierNoteProcessor, INpsFeedbackCampaignReportUploader npsFeedbackCampaignReportUploader, IOrderManager orderManager, IBookPurchasedReporter bookPurchasedReporter, IInternalBookPurchasedReporter internalBookPurchasedReporter, ICleanupNotifications cleanupNotifications, ICitationAcknowledgmentProcessor citationAcknowledgmentProcessor, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IAlumniUserMoveQueueManager alumniUserMoveQueueManager, ILibraryCatalogDocumentIdUpdater libraryCatalogDocumentIdUpdater, INpsFeedbackCampaignManager npsFeedbackCampaignManager, IScheduledReportSender scheduledReportSender, ICitationDocumentCleaner citationDocumentCleaner)
#pragma warning restore S107 // Methods should not have too many parameters
		{
			_companyManagement = companyManagement;
			_digibiebBookPurchasedReporter = digibiebBookPurchasedReporter;
			_logCleaner = logCleaner;
			_bookContractManagement = bookContractManagement;
			_publisherContractHandler = publisherContractHandler;
			_deactivateKnowhowCustomerIntegrationManagement = deactivateKnowhowCustomerIntegrationManagement;
			_deactivateUserAccountHandler = deactivateUserAccount;
			_activateUserAccount = activateUserAccount;
			_companyExpiryReportSender = companyExpiryReportSender;
			_pilotUserMailingHandler = pilotUserMailing;
			_sourceAccessRightChangeReportMailingHandler = sourceAccessRightChangeReportMailing;
			_libraryBookMismatchProvider = libraryBookDataMismatchProvider;
			_documentIdUpdater = documentIdUpdater;
			_woltersKluwerAccessRightSynchronizer = woltersKluwerAccessRightSynchronizer;
			_publicationTitlesReportSender = publicationTitlesReportSender;
			_dossierNoteProcessor = dossierNoteProcessor;
			_metadataUploader = metadataUploader;
			_archiveDossierCleaner = archiveDossierCleaner;
			_npsFeedbackCampaignReportUploader = npsFeedbackCampaignReportUploader;
			_orderManager = orderManager;
			_bookPurchasedReporter = bookPurchasedReporter;
			_internalBookPurchasedReporter = internalBookPurchasedReporter;
			_cleanupNotifications = cleanupNotifications;
			_citationAcknowledgmentProcessor = citationAcknowledgmentProcessor;
			_batchJobProvider = batchJobProvider;
			_batchJobManager = batchJobManager;
			_alumniUserMoveQueueManager = alumniUserMoveQueueManager;
			_libraryCatalogDocumentIdUpdater = libraryCatalogDocumentIdUpdater;
			_npsFeedbackCampaignManager = npsFeedbackCampaignManager;
			_scheduledReportSender = scheduledReportSender;
			_citationDocumentCleaner = citationDocumentCleaner;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Cleanups the companies.
		/// </summary>
		/// <param name="mode">The mode.</param>
		/// <returns>
		/// Return the status
		/// </returns>
		public string CleanupCompanies(string mode)
		{
			return _companyManagement.CleanupCompany(mode);
		}

		/// <summary>
		/// Sends the purchased book report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>
		/// Returns status
		/// </returns>
		public string SendPurchasedBookReport(int month, int year)
		{
			return _digibiebBookPurchasedReporter.SendToPublisher(month, year);
		}

		/// <summary>
		/// Cleanups the logs.
		/// </summary>
		/// <returns>
		/// Return status of cleanup log process.
		/// </returns>
		public string CleanupLogs()
		{
			return _logCleaner.Cleanup();
		}

		/// <summary>
		/// Applies the book contract.
		/// </summary>
		/// <returns>
		/// Returns status.
		/// </returns>
		public string ApplyBookContract()
		{
			ApplicationLogManager.Logger.Info("Apply book contract service has been started.");
			var status = _bookContractManagement.ApplyBookContract();
			ApplicationLogManager.Logger.Info("Apply book contract service has been completed.");
			return status;
		}

		/// <summary>
		/// Applies the publisher contract.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		public string ApplyPublisherContract()
		{
			return _publisherContractHandler.ApplyPublisherContract();
		}

		/// <summary>
		/// Deactivates the knowhow customers.
		/// </summary>
		/// <returns>
		/// Returns Deactivated knowhow customers response
		/// </returns>
		public DeactivatedKnowhowCustomersResponse DeactivateKnowhowCustomers()
		{
			var deactivatedKnowhowCustomers = _deactivateKnowhowCustomerIntegrationManagement.GetDeactivatedKnowhowCustomers();
			var deactivatedKnowhowCustomersResponse = new DeactivatedKnowhowCustomersResponse
			{
				Message = deactivatedKnowhowCustomers.Message
			};
			if (deactivatedKnowhowCustomers.DeactivatedKnowhowCustomers.Any())
			{
				deactivatedKnowhowCustomersResponse.DeactivatedKnowhowCustomers.AddRange(deactivatedKnowhowCustomers.DeactivatedKnowhowCustomers.Select(x => new DeactivatedKnowhowCustomer
				{
					CompanyName = x.CompanyName,
					CompanyId = x.CompanyId
				}).ToList());
			}

			return deactivatedKnowhowCustomersResponse;
		}

		/// <summary>
		/// Deactivates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Deactivated user account
		/// </returns>
		public DeactivatedUserResponse DeactivateUserAccounts()
		{
			var deactivateUserAccountResponse = _deactivateUserAccountHandler.GetDeactivatedUserResponse();
			var deactivateUserResponse = new DeactivatedUserResponse
			{
				Message = deactivateUserAccountResponse.Message
			};
			if (deactivateUserAccountResponse.DeactivatedUsers.Any())
			{
				deactivateUserResponse.DeactivatedUsers.AddRange(deactivateUserAccountResponse.DeactivatedUsers.Select(x => new DeactivatedUser
				{
					Email = x.Email,
					CompanyName = x.CompanyName
				}).ToList());
			}
			return deactivateUserResponse;
		}

		/// <summary>
		/// Activates the user accounts.
		/// </summary>
		/// <returns>
		/// Returns Activate user response
		/// </returns>
		public ActivatedUserResponse ActivateUserAccounts()
		{
			var activateUserAccounts = _activateUserAccount.GetActivateUserAccounts();
			var activateUserResponse = new ActivatedUserResponse
			{
				Message = activateUserAccounts.Message
			};
			if (activateUserAccounts.ActivateUsers.Any())
			{
				activateUserResponse.ActivateUsers.AddRange(activateUserAccounts.ActivateUsers.Select(x => new ActivatedUser
				{
					CompanyName = x.CompanyName,
					Email = x.Email,
					EmailStatus = x.EmailStatus
				}).ToList());
			}
			return activateUserResponse;
		}

		/// <summary>
		/// Pilot customer expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Pilot customer expiry report
		/// </returns>
		public string PilotCustomerExpiryReport(int days)
		{
			ApplicationLogManager.Logger.Info("Pilot customer expiry report service has been started.");
			var status = _companyExpiryReportSender.Send(CompanyType.Pilot, days);
			ApplicationLogManager.Logger.Info("Pilot customer expiry report service has been completed.");
			return status;
		}

		/// <summary>
		/// Gets the pilot user mailing response.
		/// </summary>
		/// <returns>
		/// Returns Pilot user mailing response
		/// </returns>
		public PilotUserMailingResponse GetPilotUserMailingResponse()
		{
			ApplicationLogManager.Logger.Info("Pilot user mailing service has been started.");
			var userMailingResponse = _pilotUserMailingHandler.GetPilotUserMailingResponse();
			ApplicationLogManager.Logger.Info("Pilot user mailing service has been completed.");
			return new PilotUserMailingResponse
			{
				Status = userMailingResponse.Status,
				SuccessCount = userMailingResponse.SuccessCount,
				FailureCount = userMailingResponse.FailureCount
			};
		}

		/// <summary>
		/// Customers expiry report.
		/// </summary>
		/// <param name="days">The days.</param>
		/// <returns>
		/// Returns Status of Customers expiry report.
		/// </returns>
		/// <exception cref="NotImplementedException"></exception>
		public string CustomerExpiryReport(int days)
		{
			ApplicationLogManager.Logger.Info("Customer expiry report service has been started.");
			var status = _companyExpiryReportSender.Send(CompanyType.Regular, days);
			ApplicationLogManager.Logger.Info("Customer expiry report service has been completed.");
			return status;
		}

		/// <summary>
		/// Source access rights change report.
		/// </summary>
		/// <returns>
		/// Returns String
		/// </returns>
		public string SourceAccessRightsChangeReport()
		{
			return _sourceAccessRightChangeReportMailingHandler.Process();
		}

		/// <summary>
		/// Finds the library book data mismatch.
		/// </summary>
		/// <returns>
		/// Return response status.
		/// </returns>
		public string FindLibraryBookDataMismatch()
		{
			return _libraryBookMismatchProvider.Find();
		}

		/// <summary>
		/// Updates the document ids.
		/// </summary>
		/// <param name="request">The request.</param>
		public void UpdateDocumentIds(DocumentIdUpdateRequest request)
		{
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.UpdateDocumentIdsService);
			if (_batchJobProvider.GetStatus(BatchJobCodes.UpdateDocumentIdsService))
			{
				ApplicationLogManager.Logger.Info("UpdateDocumentIds service has been started.");
				if (request != null && request.DocumentIdMappings.Count > 0)
				{
					ApplicationLogManager.Logger.Info("UpdateDocumentIds service - Mapping to update: " + request.DocumentIdMappings.Count.ToString(CultureInfo.InvariantCulture));
					foreach (var documentIdMapping in request.DocumentIdMappings)
					{
						_documentIdUpdater.UpdateDocumentId(documentIdMapping.OldId, documentIdMapping.NewId);
					}
				}
				else
				{
					ApplicationLogManager.Logger.Info("UpdateDocumentIds service - Empty request.");
				}
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Success);
				ApplicationLogManager.Logger.Info("UpdateDocumentIds service has been completed.");
			}
			else
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("UpdateDocumentIds service is not active.");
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
		public string WoltersKluwerAccessRightsDeviation(int? companyId, string mode)
		{
			string status;
			_woltersKluwerAccessRightSynchronizer.UiCultureCode = CultureCode.DutchNetherlands;
			if (_woltersKluwerAccessRightSynchronizer.IsBachJobActive())
			{
				ApplicationLogManager.Logger.Info("Wolters kluwer access-rights synchronization service has been started.");
				var batchJobRunData = new BatchJobRunData
				{
					StartTime = DateTime.Now,
					BatchJobCode = BatchJobCodes.KluwerAccessRightsDeviationReportService
				};
				batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
				status = _woltersKluwerAccessRightSynchronizer.Synchronize(new WoltersKluwerAccessRightSynchronizeRequest { CompanyId = companyId, Mode = mode, BatchJobRunId = batchJobRunData.Id });
				ApplicationLogManager.Logger.Info("Wolters kluwer access-rights synchronization service has been completed.");
			}
			else
			{
				var batchJobRunData = new BatchJobRunData
				{
					StartTime = DateTime.Now,
					BatchJobCode = BatchJobCodes.KluwerAccessRightsDeviationReportService,
					Status = BatchJobExecutionStatus.Inactive,
					EndTime = DateTime.Now
				};
				_batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
				status = ResponseStatus.BatchJobNotActive;
				ApplicationLogManager.Logger.Info("Wolters kluwer access-rights synchronization service is not active.");
			}
			return status;
		}

		/// <summary>
		/// Sdu publication titles information report.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string SDUPublicationTitlesInformationReport()
		{
			return _publicationTitlesReportSender.Send();
		}

		/// <summary>
		/// Processes the dossier note.
		/// </summary>
		/// <returns>
		/// Returns response status
		/// </returns>
		public string ProcessDossierNote()
		{
			string status;
			ApplicationLogManager.Logger.Info("Dossier note processing service has been started");
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.ProcessDossierNoteService);
			if (_batchJobProvider.GetStatus(BatchJobCodes.ProcessDossierNoteService))
			{
				status = _dossierNoteProcessor.ProcessDossierNote();
				var batchJobRunDetailStatus = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase)
					? BatchJobExecutionStatus.Success
					: BatchJobExecutionStatus.Failed;
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, batchJobRunDetailStatus);
			}
			else
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				status = ResponseStatus.BatchJobNotActive;
			}
			ApplicationLogManager.Logger.Info("Dossier note processing service has been completed");
			return status;
		}

		/// <summary>
		/// Uploads the academic bookshop metadata.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string UploadAcademicBookshopMetadata()
		{
			return _metadataUploader.Upload();
		}

		/// <summary>
		/// Cleanups the archive dossiers.
		/// </summary>
		/// <returns>Returns response status.</returns>
		public string CleanupArchiveDossiers()
		{
			var status = ResponseStatus.BatchJobNotActive;
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.CleanupArchiveDossiersService);
			if (_batchJobProvider.GetStatus(BatchJobCodes.CleanupArchiveDossiersService))
			{
				ApplicationLogManager.Logger.Info("The clean-up archive dossiers service has been started.");
				status = _archiveDossierCleaner.Cleanup();
				var batchJobRunDetailStatus = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase)
					? BatchJobExecutionStatus.Success
					: BatchJobExecutionStatus.Failed;
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, batchJobRunDetailStatus);
				ApplicationLogManager.Logger.Info("The clean-up archive dossiers service has been completed.");
			}
			else
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("The clean-up archive dossiers service is not active.");
			}
			return status;
		}

		/// <summary>
		/// Uploads the NPS feedback campaign data.
		/// </summary>
		/// <param name="from">From.</param>
		/// <param name="to">To.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string UploadNpsFeedbackCampaignData(string from, string to)
		{
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.NpsResultsUploadService);
			if (_npsFeedbackCampaignReportUploader.IsBatchJobActive())
			{
				ApplicationLogManager.Logger.Info("Nps results upload service process has been started");
				var status = _npsFeedbackCampaignReportUploader.Upload(@from, to);
				var batchJobRunDetailStatus = string.Equals(status, ResponseStatus.InvalidStartDate, StringComparison.OrdinalIgnoreCase)
											  || string.Equals(status, ResponseStatus.InvalidEndDate, StringComparison.OrdinalIgnoreCase)
											  || string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase) ? BatchJobExecutionStatus.Failed : BatchJobExecutionStatus.Success;
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, batchJobRunDetailStatus);
				ApplicationLogManager.Logger.Info("Nps results upload service process has been completed");
				return status;
			}
			ApplicationLogManager.Logger.Info("Nps results upload service is not active.");
			UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
			return ResponseStatus.BatchJobNotActive;
		}

		/// <summary>
		/// Updates the bookshop orders status.
		/// </summary>
		/// <param name="bookshopOrderIds">The bookshop order ids.</param>
		/// <returns>
		/// Return status of updating bookshop orders status
		/// </returns>
		public string UpdateBookshopOrderStatus(string bookshopOrderIds)
		{
			var status = ResponseStatus.BatchJobNotActive;
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.UpdateBookshopOrderStatusService);
			if (_batchJobProvider.GetStatus(BatchJobCodes.UpdateBookshopOrderStatusService))
			{
				ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Update academic bookshop orders status service process has been started. BookshopIds parameter value is {0}", bookshopOrderIds));
				var orderIds = new List<long>();
				if (!string.IsNullOrWhiteSpace(bookshopOrderIds))
				{
					var ids = bookshopOrderIds.ToUniqueList<long>(",") as List<long>;
					if (ids?.Count > 0)
					{
						orderIds.AddRange(ids);
					}
				}
				status = _orderManager.UpdateOrderStatus(orderIds);
				ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Update academic bookshop orders status service process status: {0}", status));
				var batchJobRunDetailStatus = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase)
					? BatchJobExecutionStatus.Success
					: BatchJobExecutionStatus.Failed;
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, batchJobRunDetailStatus);
				ApplicationLogManager.Logger.Info("Update academic bookshop orders status service process has been completed.");
			}
			else
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("Update academic bookshop orders status service is not active.");
			}
			return status;
		}

		/// <summary>
		/// Sends the academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string SendAcademicBookPurchasedReport(int month, int year)
		{
			return _bookPurchasedReporter.Send(month, year);
		}

		/// <summary>
		/// Sends the internal academic book purchased report.
		/// </summary>
		/// <param name="month">The month.</param>
		/// <param name="year">The year.</param>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string SendInternalAcademicBookPurchasedReport(int month, int year)
		{
			return _internalBookPurchasedReporter.Send(month, year);
		}

		/// <summary>
		/// Cleanups the notifications.
		/// </summary>
		/// <returns>
		/// Returns status of cleanup notification process.
		/// </returns>
		public string CleanupNotifications()
		{
			string status;
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.NotificationCleanupService);
			if (!_batchJobProvider.GetStatus(BatchJobCodes.NotificationCleanupService))
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("Notification cleanup service is not active.");
				status = ResponseStatus.BatchJobNotActive;
			}
			else
			{
				ApplicationLogManager.Logger.Info("Notification cleanup service has been started.");
				_cleanupNotifications.Cleanup();
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Success);
				ApplicationLogManager.Logger.Info("Notification cleanup service has been completed.");
				status = ResponseStatus.Success;
			}
			return status;
		}

		/// <summary>       
		/// Citations the acknowledgment.
		/// </summary>
		/// <param name="request">The request.</param>
		public void CitationAcknowledgment(CitationAcknowledgmentRequest request)
		{
			ApplicationLogManager.Logger.Info("Citation acknowledgment process has been started.");
			if (request != null && !string.IsNullOrWhiteSpace(request.UniqueId))
			{
				var citationRequest = Mapper.Map<ICollection<Citations>, ICollection<Model.BusinessModel.Dossier.Citations>>(request.Citations);
				ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Request: {{ \"UniqueId\":\"{0}\"}}", request.UniqueId));
				_citationAcknowledgmentProcessor.ProcessCitations(request.UniqueId, citationRequest);
			}
			else
			{
				ApplicationLogManager.Logger.Info("Invalid request of citation acknowledgment.");
			}
			ApplicationLogManager.Logger.Info("Citation acknowledgment process has been completed.");
		}

		/// <summary>
		/// Processes the move to alumni company queue.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string ProcessMoveToAlumniCompanyQueue()
		{
			string status;
			ApplicationLogManager.Logger.Info("Processing of move to alumni company queue has been started.");
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.MoveToAlumniCompanyQueueProcessingService);
			if (_batchJobProvider.GetStatus(BatchJobCodes.MoveToAlumniCompanyQueueProcessingService))
			{
				var response = _alumniUserMoveQueueManager.ProcessMoveToAlumniCompanyQueue();
				var batchJobRunData = new BatchJobRunData
				{
					Id = batchJobRunDetailId,
					BatchJobCode = BatchJobCodes.MoveToAlumniCompanyQueueProcessingService
				};
				if (response != null)
				{
					status = response.Status;
					batchJobRunData.Status = string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(response.Status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase)
						? BatchJobExecutionStatus.Success : BatchJobExecutionStatus.Failed;
					if (response.IsReportFileUploaded)
					{
						batchJobRunData.IsFileUploaded = true;
						batchJobRunData.FileName = response.ReportFileName;
					}
				}
				else
				{
					status = ResponseStatus.Fail;
					batchJobRunData.Status = BatchJobExecutionStatus.Failed;
				}
				UpdateBatchJobExecutionDetails(batchJobRunData);
			}
			else
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				status = ResponseStatus.BatchJobNotActive;
			}
			ApplicationLogManager.Logger.Info($"Processing of move to alumni company queue has been completed. Status={status}");
			return status;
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
			string status;
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.UpdateLibraryCatalogDocumentIdsService);
			if (!_batchJobProvider.GetStatus(BatchJobCodes.UpdateLibraryCatalogDocumentIdsService))
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("Update library catalog document ids service is not active.");
				status = ResponseStatus.BatchJobNotActive;
			}
			else
			{
				ApplicationLogManager.Logger.Info("Update library catalog document ids service has been started.");
				status = _libraryCatalogDocumentIdUpdater.UpdateLibraryCatalogDocumentIds(companyId);
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Success);
				ApplicationLogManager.Logger.Info("Update library catalog document ids service has been completed.");
			}
			return status;
		}

		/// <summary>
		/// Sends the NPS feedback.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string SendNpsFeedback()
		{
			string status;
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.SendNpsFeedbackService);
			if (!_batchJobProvider.GetStatus(BatchJobCodes.SendNpsFeedbackService))
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("Send NPS feedback service is not active.");
				status = ResponseStatus.BatchJobNotActive;
			}
			else
			{
				ApplicationLogManager.Logger.Info("Send NPS feedback service has been started.");
				status = _npsFeedbackCampaignManager.SendNpsFeedbackMail();
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Success);
				ApplicationLogManager.Logger.Info("Send NPS feedback service has been completed.");
			}
			return status;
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
			string status;
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.ScheduledReportSenderService);
			if (!_batchJobProvider.GetStatus(BatchJobCodes.ScheduledReportSenderService))
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("Scheduled report sender service is not active.");
				status = ResponseStatus.BatchJobNotActive;
			}
			else
			{
				ApplicationLogManager.Logger.Info("Scheduled report sender service has been started.");
				status = _scheduledReportSender.SendScheduledReports(scheduleType, triggerDate);
				var batchJobExecutionStatus = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? BatchJobExecutionStatus.Success : BatchJobExecutionStatus.Failed;
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, batchJobExecutionStatus);
				ApplicationLogManager.Logger.Info("Scheduled report sender service has been completed.");
			}
			return status;
		}

		/// <summary>
		/// Cleanups the citation extraction PDF.
		/// </summary>
		/// <returns>
		/// Returns response status.
		/// </returns>
		public string CleanupCitationExtractionPdf()
		{
			string status;
			var batchJobRunDetailId = AddBatchJobExecutionDetails(BatchJobCodes.CitationExtractionPdfCleanupService);
			if (!_batchJobProvider.GetStatus(BatchJobCodes.CitationExtractionPdfCleanupService))
			{
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Inactive);
				ApplicationLogManager.Logger.Info("Citation Extraction pdf cleanup service is inactive");
				status = ResponseStatus.BatchJobNotActive;
			}
			else
			{
				ApplicationLogManager.Logger.Info("Citation Extraction pdf cleanup service has been started.");
				_citationDocumentCleaner.Cleanup();
				UpdateBatchJobExecutionDetails(batchJobRunDetailId, BatchJobExecutionStatus.Success);
				ApplicationLogManager.Logger.Info("Citation Extraction pdf cleanup service  has been completed.");
				status = ResponseStatus.Success;
			}
			return status;
		}

		/// <summary>
		/// Adds the batch job execution details.
		/// </summary>
		/// <param name="batchJobCode">The batch job code.</param>
		/// <returns>
		/// Returns batch job run detail id.
		/// </returns>
		private long AddBatchJobExecutionDetails(string batchJobCode)
		{
			var batchJobRunData = new BatchJobRunData
			{
				StartTime = DateTime.Now,
				BatchJobCode = batchJobCode
			};
			return _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
		}

		/// <summary>
		/// Updates the batch job execution details.
		/// </summary>
		/// <param name="id">The identifier.</param>
		/// <param name="status">The status.</param>
		private void UpdateBatchJobExecutionDetails(long id, string status)
		{
			var batchJobRunData = new BatchJobRunData
			{
				Id = id,
				Status = status,
				EndTime = DateTime.Now
			};
			_batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
		}

		/// <summary>
		/// Updates the batch job execution details.
		/// </summary>
		/// <param name="batchJobRunData">The batch job run data.</param>
		private void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData)
		{
			batchJobRunData.EndTime = DateTime.Now;
			_batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
		}

		#endregion
	}
}
