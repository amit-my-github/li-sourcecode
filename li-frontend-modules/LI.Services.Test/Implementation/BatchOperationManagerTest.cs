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
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using ActivateUserResponse = LI.Model.BusinessModel.User.ActivateUserResponse;
using DeactivatedKnowhowCustomer = LI.Model.BusinessModel.Company.DeactivatedKnowhowCustomer;
using DeactivatedKnowhowCustomersResponse = LI.Model.BusinessModel.Company.DeactivatedKnowhowCustomersResponse;
using DeactivatedUser = LI.Model.BusinessModel.User.DeactivatedUser;
using DeactivatedUserResponse = LI.Model.BusinessModel.User.DeactivatedUserResponse;
using PilotUserMailingResponse = LI.Model.BusinessModel.User.PilotUserMailingResponse;

namespace LI.Services.Test.Implementation
{
	/// <summary>
	/// Batch operation manager test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
	[TestClass]
	public class BatchOperationManagerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The company unit of work
		/// </summary>
		private Mock<ICleanupCompanies> _mockCompanyManagement;

		/// <summary>
		/// The mock digibieb book purchased reporter
		/// </summary>
		private Mock<IDigibiebBookPurchasedReporter> _mockDigibiebBookPurchasedReporter;

		/// <summary>
		/// The mock book contract management
		/// </summary>
		private Mock<IBookContractManagement> _mockBookContractManagement;

		/// <summary>
		/// The mock log cleaner
		/// </summary>
		private Mock<ILogCleaner> _mockLogCleaner;

		/// <summary>
		/// The target
		/// </summary>
		private IBatchOperationManager _target;

		/// <summary>
		/// The mock publisher contract handler
		/// </summary>
		private Mock<IPublisherContractHandler> _mockPublisherContractHandler;

		/// <summary>
		/// The mock activate user account
		/// </summary>
		private Mock<IActivateUserAccount> _mockActivateUserAccount;

		/// <summary>
		/// The mock deactivate user account
		/// </summary>
		private Mock<IDeactivateUserAccount> _mockDeactivateUserAccount;

		/// <summary>
		/// The mock pilot user mailing
		/// </summary>
		private Mock<IPilotUserMailing> _mockPilotUserMailing;

		/// <summary>
		/// The mock deactivate knowhow
		/// </summary>
		private Mock<IKnowhowCustomerIntegrationManagement> _mockDeactivateKnowhow;

		/// <summary>
		/// The mock company expiry report sender
		/// </summary>
		private Mock<ICompanyExpiryReportSender> _mockCompanyExpiryReportSender;

		/// <summary>
		/// The mock source access right change report mailing
		/// </summary>
		private Mock<ISourceAccessRightChangeReportMailing> _mockSourceAccessRightChangeReportMailing;

		/// <summary>
		/// The mock library book mismatch provider
		/// </summary>
		private Mock<ILibraryBookMismatchDataProvider> _mockILibraryBookMismatchProvider;

		/// <summary>
		/// The mock document identifier updater
		/// </summary>
		private Mock<IDocumentIdUpdater> _mockDocumentIdUpdater;

		/// <summary>
		/// The mock wolters kluwer access right synchronizer
		/// </summary>
		private Mock<IWoltersKluwerAccessRightSynchronizer> _mockWoltersKluwerAccessRightSynchronizer;

		/// <summary>
		/// The mock publication titles report sender
		/// </summary>
		private Mock<IPublicationTitlesReportSender> _mockPublicationTitlesReportSender;

		/// <summary>
		/// The mock dossier note processor
		/// </summary>
		private Mock<IDossierNoteProcessor> _mockDossierNoteProcessor;

		/// <summary>
		/// The metadata uploader
		/// </summary>
		private Mock<IMetadataUploader> _metadataUploader;

		/// <summary>
		/// The mock archive dossier cleaner
		/// </summary>
		private Mock<IArchiveDossierCleaner> _mockArchiveDossierCleaner;

		/// <summary>
		/// The mock NPS feedback campaign report uploader
		/// </summary>
		private Mock<INpsFeedbackCampaignReportUploader> _mockNpsFeedbackCampaignReportUploader;

		/// <summary>
		/// The mock order manager
		/// </summary>
		private Mock<IOrderManager> _mockOrderManager;

		/// <summary>
		/// The mock book purchased reporter
		/// </summary>
		private Mock<IBookPurchasedReporter> _mockBookPurchasedReporter;

		/// <summary>
		/// The mock internal book purchased reporter
		/// </summary>
		private Mock<IInternalBookPurchasedReporter> _mockInternalBookPurchasedReporter;

		/// <summary>
		/// The mock cleanup notifications
		/// </summary>
		private Mock<ICleanupNotifications> _mockCleanupNotifications;

		/// <summary>
		/// The mock citation acknowledgment processor
		/// </summary>
		private Mock<ICitationAcknowledgmentProcessor> _mockCitationAcknowledgmentProcessor;

		/// <summary>
		/// The mock batch job provider
		/// </summary>
		private Mock<IBatchJobProvider> _mockBatchJobProvider;

		/// <summary>
		/// The mock batch job manager
		/// </summary>
		private Mock<IBatchJobManager> _mockBatchJobManager;

		/// <summary>
		/// The mock alumni user move queue manager
		/// </summary>
		private Mock<IAlumniUserMoveQueueManager> _mockAlumniUserMoveQueueManager;

		/// <summary>
		/// The mock library catalog document identifier updater
		/// </summary>
		private Mock<ILibraryCatalogDocumentIdUpdater> _mockLibraryCatalogDocumentIdUpdater;

		/// <summary>
		/// The mock NPS feedback campaign manager
		/// </summary>
		private Mock<INpsFeedbackCampaignManager> _mockNpsFeedbackCampaignManager;

		/// <summary>
		/// The mock scheduled report sender
		/// </summary>
		private Mock<IScheduledReportSender> _mockScheduledReportSender;

		/// <summary>
		/// The mock citation extraction document cleaner
		/// </summary>
		private Mock<ICitationDocumentCleaner> _mockCitationExtractionDocumentCleaner;

		#endregion

		#region Properties

		/// <summary>
		///Gets or sets the test context which provides
		///information about and functionality for the current test run.
		///</summary>
		[CLSCompliant(false)]
		public TestContext TestContext { get; set; }

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Use TestInitialize to run code before running each test
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockCompanyManagement = new Mock<ICleanupCompanies>();
			_mockDigibiebBookPurchasedReporter = new Mock<IDigibiebBookPurchasedReporter>();
			_mockLogCleaner = new Mock<ILogCleaner>();
			_mockBookContractManagement = new Mock<IBookContractManagement>();
			_mockPublisherContractHandler = new Mock<IPublisherContractHandler>();
			_mockDeactivateUserAccount = new Mock<IDeactivateUserAccount>();
			_mockActivateUserAccount = new Mock<IActivateUserAccount>();
			_mockPilotUserMailing = new Mock<IPilotUserMailing>();
			_mockDeactivateKnowhow = new Mock<IKnowhowCustomerIntegrationManagement>();
			_mockCompanyExpiryReportSender = new Mock<ICompanyExpiryReportSender>();
			_mockSourceAccessRightChangeReportMailing = new Mock<ISourceAccessRightChangeReportMailing>();
			_mockILibraryBookMismatchProvider = new Mock<ILibraryBookMismatchDataProvider>();
			_mockDocumentIdUpdater = new Mock<IDocumentIdUpdater>();
			_mockWoltersKluwerAccessRightSynchronizer = new Mock<IWoltersKluwerAccessRightSynchronizer>();
			_mockPublicationTitlesReportSender = new Mock<IPublicationTitlesReportSender>();
			_metadataUploader = new Mock<IMetadataUploader>();
			_mockArchiveDossierCleaner = new Mock<IArchiveDossierCleaner>();
			_mockDossierNoteProcessor = new Mock<IDossierNoteProcessor>();
			_mockNpsFeedbackCampaignReportUploader = new Mock<INpsFeedbackCampaignReportUploader>();
			_mockOrderManager = new Mock<IOrderManager>();
			_mockBookPurchasedReporter = new Mock<IBookPurchasedReporter>();
			_mockInternalBookPurchasedReporter = new Mock<IInternalBookPurchasedReporter>();
			_mockCleanupNotifications = new Mock<ICleanupNotifications>();
			_mockCitationAcknowledgmentProcessor = new Mock<ICitationAcknowledgmentProcessor>();
			_mockBatchJobProvider = new Mock<IBatchJobProvider>();
			_mockBatchJobManager = new Mock<IBatchJobManager>();
			_mockAlumniUserMoveQueueManager = new Mock<IAlumniUserMoveQueueManager>();
			_mockLibraryCatalogDocumentIdUpdater = new Mock<ILibraryCatalogDocumentIdUpdater>();
			_mockNpsFeedbackCampaignManager = new Mock<INpsFeedbackCampaignManager>();
			_mockScheduledReportSender = new Mock<IScheduledReportSender>();
			_mockCitationExtractionDocumentCleaner = new Mock<ICitationDocumentCleaner>();
			_target = new BatchOperationManager(_mockCompanyManagement.Object, _mockDigibiebBookPurchasedReporter.Object, _mockLogCleaner.Object, _mockBookContractManagement.Object, _mockPublisherContractHandler.Object, _mockActivateUserAccount.Object, _mockDeactivateKnowhow.Object, _mockDeactivateUserAccount.Object, _mockCompanyExpiryReportSender.Object, _mockPilotUserMailing.Object, _mockSourceAccessRightChangeReportMailing.Object, _mockILibraryBookMismatchProvider.Object, _mockDocumentIdUpdater.Object, _mockWoltersKluwerAccessRightSynchronizer.Object, _mockPublicationTitlesReportSender.Object, _metadataUploader.Object, _mockArchiveDossierCleaner.Object, _mockDossierNoteProcessor.Object, _mockNpsFeedbackCampaignReportUploader.Object, _mockOrderManager.Object, _mockBookPurchasedReporter.Object, _mockInternalBookPurchasedReporter.Object, _mockCleanupNotifications.Object, _mockCitationAcknowledgmentProcessor.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object, _mockAlumniUserMoveQueueManager.Object, _mockLibraryCatalogDocumentIdUpdater.Object, _mockNpsFeedbackCampaignManager.Object, _mockScheduledReportSender.Object, _mockCitationExtractionDocumentCleaner.Object);
		}

		/// <summary>
		/// Use TestCleanup to run code after running each test
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Test methods

		/// <summary>
		/// Scenario: Request to check clean up company service success.
		/// Expectation: The company clean up successfully process completed.
		/// </summary>
		[TestMethod]
		public void CompanyCleanupSuccessTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockCompanyManagement.Setup(x => x.CleanupCompany(CleanupMode.Process)).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.CleanupCompanies(CleanupMode.Process);

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Request to check clean up company service failure.
		/// Expectation: The company clean up failed process to complete.
		/// </summary>
		[TestMethod]
		public void CompanyCleanupFailureTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Failure;
			_mockCompanyManagement.Setup(x => x.CleanupCompany(CleanupMode.Process)).Returns(ResponseStatus.Failure);

			//Act
			var actual = _target.CleanupCompanies(CleanupMode.Process);

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Request to check clean up company service success.
		/// Expectation: The company clean up successfully process completed.
		/// </summary>
		[TestMethod]
		public void SendPurchasedBookReportTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockDigibiebBookPurchasedReporter.Setup(x => x.SendToPublisher(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.SendPurchasedBookReport(0, 0);

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Request to cleanup logs.
		/// Expectation: Cleanup logs process should complete.
		/// </summary>
		[TestMethod]
		public void CleanupLogsTest()
		{
			//Arrange
			_mockLogCleaner.Setup(x => x.Cleanup()).Returns(ResponseStatus.Success);

			//Act
			var actualStatus = _target.CleanupLogs();

			//Assert
			Assert.IsNotNull(actualStatus);
			Assert.AreEqual(ResponseStatus.Success, actualStatus);
			_mockLogCleaner.Verify(x => x.Cleanup(), Times.Once);

		}

		/// <summary>
		/// Scenario: Method for applying book contract.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void ApplyBookContractTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBookContractManagement.Setup(x => x.ApplyBookContract()).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.ApplyBookContract();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Test "ApplyPublisherContract" Method for applying publisher contract.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void ApplyPublisherContractTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockPublisherContractHandler.Setup(x => x.ApplyPublisherContract()).Returns(expectedStatus);

			//Act
			var actual = _target.ApplyPublisherContract();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Test "ApplyPublisherContract" Method for applying publisher contract when batch job is not active.
		/// Expectation: Respond status should be batch job is not active.
		/// </summary>
		[TestMethod]
		public void ApplyPublisherContractForInactiveBatchJobTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.BatchJobNotActive;
			_mockPublisherContractHandler.Setup(x => x.ApplyPublisherContract()).Returns(expectedStatus);

			//Act
			var actual = _target.ApplyPublisherContract();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
		}

		/// <summary>
		/// Scenario: Test "DeactivateUserAccounts" Method for Deactivate User Accounts.
		/// Expectation: Deactivate User Accounts.
		/// </summary>
		[TestMethod]
		public void DeactivateUserAccountsTest()
		{
			//Arrange
			var response = DeactivatedUsers();
			_mockDeactivateUserAccount.Setup(x => x.GetDeactivatedUserResponse()).Returns(response);

			//Act
			var actual = _target.DeactivateUserAccounts();

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual.DeactivatedUsers.Count > 0);
			Assert.AreEqual(response.DeactivatedUsers.Count, actual.DeactivatedUsers.Count);
		}

		/// <summary>
		/// Scenario: Activate user account if future user found.
		/// Expectation: Activate user accounts.
		/// </summary>
		[TestMethod]
		public void ActivateUserAccountsTest()
		{
			//Arrange
			var expected = ActivateUserData();
			_mockActivateUserAccount.Setup(x => x.GetActivateUserAccounts()).Returns(expected);

			//Act
			var actual = _target.ActivateUserAccounts();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected.Message, actual.Message);
			Assert.IsTrue(actual.ActivateUsers.Count > 0);
			Assert.AreEqual(expected.ActivateUsers.Count, actual.ActivateUsers.Count);
		}

		/// <summary>
		/// Gets the pilot user mailing response test.
		/// </summary>
		[TestMethod]
		public void GetPilotUserMailingResponseTest()
		{
			//Arrange
			var pilotUserMailingResponse = PilotUserMailingResponse();
			_mockPilotUserMailing.Setup(x => x.GetPilotUserMailingResponse()).Returns(pilotUserMailingResponse);

			//Act
			var actual = _target.GetPilotUserMailingResponse();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual.Status);
			Assert.AreEqual(1, actual.SuccessCount);
			Assert.AreEqual(0, actual.FailureCount);
		}

		/// <summary>
		/// Scenario: Tests whether deactivated Knowhow customers are there
		/// Expectation:Gives the deactivated Knowhow customers
		/// </summary>
		[TestMethod]
		public void DeactivateKnowhowCustomersTest()
		{
			//Arrange
			var expected = DeactivateKnowhowCustomersData();
			_mockDeactivateKnowhow.Setup(x => x.GetDeactivatedKnowhowCustomers()).Returns(expected);

			//Act
			var actual = _target.DeactivateKnowhowCustomers();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected.Message, actual.Message);
		}

		/// <summary>
		/// Scenario:Tests whether any pilot customers expired or not.
		/// Expectation:Returns the success status.
		/// </summary>
		[TestMethod]
		public void PilotCustomerExpiryReportTest()
		{
			//Arrange
			var expected = ResponseStatus.Success;
			const int days = 6;
			_mockCompanyExpiryReportSender.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.PilotCustomerExpiryReport(days);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario:Tests whether any customers expired or not.
		/// Expectation:Returns the success status.
		/// </summary>
		[TestMethod]
		public void CustomerExpiryReport()
		{
			//Arrange
			var expected = ResponseStatus.Success;
			const int days = 7;
			_mockCompanyExpiryReportSender.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.CustomerExpiryReport(days);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario:Tests Source Access Rights Change Report.
		/// Expectation:Returns the success status.
		/// </summary>
		[TestMethod]
		public void SourceAccessRightsChangeReport()
		{
			//Arrange
			var expected = ResponseStatus.Success;
			_mockSourceAccessRightChangeReportMailing.Setup(x => x.Process()).Returns(expected);

			//Act
			var actual = _target.SourceAccessRightsChangeReport();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Method is verifying the return status of LibraryBookDataMismatch service.
		/// Expectation: Expected status should be successful.
		/// </summary>
		[TestMethod]
		public void FindLibraryBookDataMismatchTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockILibraryBookMismatchProvider.Setup(x => x.Find()).Returns(expected);

			//Act
			var actual = _target.FindLibraryBookDataMismatch();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Method is verifying the return status of LibraryBookDataMismatch service.
		/// Expectation: Expected status should be BatchJobNotActive.
		/// </summary>
		[TestMethod]
		public void FindLibraryBookDataMismatchJobNotActiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockILibraryBookMismatchProvider.Setup(x => x.Find()).Returns(expected);

			//Act
			var actual = _target.FindLibraryBookDataMismatch();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method for testing Updates the document ids method.
		/// Expectation: Should update the document ids.
		/// </summary>
		[TestMethod]
		public void UpdateDocumentIdsTest()
		{
			//Arrange
			var request = new DocumentIdUpdateRequest
			{
				DocumentIdMappings =
				{
					new DocumentIdMapping
					{
						NewId = "123",
						OldId = "456"
					}
				}
			};
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateDocumentIdsService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockDocumentIdUpdater.Setup(x => x.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>())).Verifiable();

			//Act
			_target.UpdateDocumentIds(request);

			//Assert
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockDocumentIdUpdater.Verify(x => x.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method for testing Updates the document ids method with null request.
		/// Expectation: Should update the document ids.
		/// </summary>
		[TestMethod]
		public void UpdateDocumentIdsWithNullRequestTest()
		{
			//Arrange
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateDocumentIdsService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockDocumentIdUpdater.Setup(x => x.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>())).Verifiable();

			//Act
			_target.UpdateDocumentIds(null);

			//Assert
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockDocumentIdUpdater.Verify(x => x.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>()), Times.Never);

		}

		/// <summary>
		/// Scenario: Test UpdateDocumentIds when batch job is inactive.
		/// Expectation: Call will exist without update.
		/// </summary>
		[TestMethod]
		public void UpdateDocumentIdsWhenBatchJobIsInactiveTest()
		{
			//Arrange
			var request = new DocumentIdUpdateRequest
			{
				DocumentIdMappings =
				{
					new DocumentIdMapping
					{
						NewId = "123",
						OldId = "456"
					}
				}
			};
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateDocumentIdsService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockDocumentIdUpdater.Setup(x => x.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>())).Verifiable();

			//Act
			_target.UpdateDocumentIds(request);

			//Assert
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockDocumentIdUpdater.Verify(x => x.UpdateDocumentId(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
		}

		/// <summary>
		/// Scenario:Tests wolters kluwer access-rights deviation report when batch job service is inactive.
		/// Expectation:Returns the success status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		[TestMethod]
		public void WoltersKluwerAccessRightsDeviationWhenBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockWoltersKluwerAccessRightSynchronizer.Setup(x => x.IsBachJobActive()).Returns(false);

			//Act
			var actual = _target.WoltersKluwerAccessRightsDeviation(0, "Readonly");

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockWoltersKluwerAccessRightSynchronizer.Verify(x => x.Synchronize(It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>()), Times.Never);
		}

		/// <summary>
		/// Scenario:Tests wolters kluwer access-rights deviation report when batch job service is active.
		/// Expectation:Returns the success status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
		[TestMethod]
		public void WoltersKluwerAccessRightsDeviationTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockWoltersKluwerAccessRightSynchronizer.Setup(x => x.IsBachJobActive()).Returns(true);
			_mockWoltersKluwerAccessRightSynchronizer.Setup(x => x.Synchronize(It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>())).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.WoltersKluwerAccessRightsDeviation(0, "Readonly");

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockWoltersKluwerAccessRightSynchronizer.Verify(x => x.Synchronize(It.IsAny<WoltersKluwerAccessRightSynchronizeRequest>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test Sdu publication titles information report method.
		/// Expectation: Returns success status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
		[TestMethod]
		public void SduPublicationTitlesInformationReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockPublicationTitlesReportSender.Setup(x => x.Send()).Returns(expected);

			//Act
			var actual = _target.SDUPublicationTitlesInformationReport();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario:Test method to test process dossier pending note method when batch job is inactive.
		/// Expectation:Returns batch job not active status.
		/// </summary>
		[TestMethod]

		public void ProcessDossierNoteWhenBatchJobIsInactiveTest()
		{
			//Arrange
			_mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.ProcessDossierNote();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test process dossier pending note method.
		/// Expectation: Returns success status.
		/// </summary>
		[TestMethod]

		public void ProcessDossierNoteTest()
		{
			//Arrange
			_mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockDossierNoteProcessor.Setup(x => x.ProcessDossierNote()).Returns(ResponseStatus.Success);
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.ProcessDossierNote();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
		}

		/// <summary>
		/// Scenario: Test method to test upload academic bookshop metadata method.
		/// Expectation: Returns success status.
		/// </summary>
		[TestMethod]
		public void UploadAcademicBookshopMetadataTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_metadataUploader.Setup(x => x.Upload()).Returns(expected);

			//Act
			var actual = _target.UploadAcademicBookshopMetadata();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test "CleanupArchiveDossiers" Method for clean-up the archive dossiers.
		/// Expectation: Respond status should be successful.
		/// </summary>
		[TestMethod]
		public void CleanupArchiveDossiersTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.Success;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.CleanupArchiveDossiersService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockArchiveDossierCleaner.Setup(x => x.Cleanup()).Returns(expectedStatus);

			//Act
			var actual = _target.CleanupArchiveDossiers();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test "CleanupArchiveDossiers" Method for clean-up the archive dossiers when batch job is not active.
		/// Expectation: Respond status should be batch job is not active.
		/// </summary>
		[TestMethod]
		public void CleanupArchiveDossiersForInactiveBatchJobTest()
		{
			//Arrange
			const string expectedStatus = ResponseStatus.BatchJobNotActive;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.NotificationCleanupService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockArchiveDossierCleaner.Setup(x => x.Cleanup()).Returns(expectedStatus);

			//Act
			var actual = _target.CleanupArchiveDossiers();

			//Assert
			Assert.AreEqual(expectedStatus, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario:Test method to test upload nps feedback campaign data method when batch job is inactive.
		/// Expectation:Returns batch job not active status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void UploadNpsFeedbackCampaignDataWhenBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.IsBatchJobActive()).Returns(false);
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UploadNpsFeedbackCampaignData(string.Empty, string.Empty);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario:Test method to test upload nps feedback campaign data method when invalid start date.
		/// Expectation:Returns invalid start date status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void UploadNpsFeedbackCampaignDataWhenInvalidStartDateTest()
		{
			//Arrange
			const string expected = ResponseStatus.InvalidStartDate;
			const string fromDate = "2019";
			const string toDate = "20210107";
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.IsBatchJobActive()).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<string>())).Returns(expected);
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UploadNpsFeedbackCampaignData(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario:Test method to test upload nps feedback campaign data method when invalid end date.
		/// Expectation:Returns invalid end date status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void UploadNpsFeedbackCampaignDataWhenInvalidEndDateTest()
		{
			//Arrange
			const string expected = ResponseStatus.InvalidEndDate;
			const string fromDate = "20201019";
			const string toDate = "2021";
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.IsBatchJobActive()).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<string>())).Returns(expected);
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UploadNpsFeedbackCampaignData(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario:Test method to test upload nps feedback campaign data method when no data found.
		/// Expectation:Returns no data found status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void UploadNpsFeedbackCampaignDataWhenNoDataFoundTest()
		{
			//Arrange
			const string expected = ResponseStatus.NoDataFound;
			var fromDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2021, 04, 18, 14, 17, 04, DateTimeKind.Unspecified));
			var toDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2022, 04, 20, 14, 17, 04, DateTimeKind.Unspecified));
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.IsBatchJobActive()).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<string>())).Returns(expected);
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UploadNpsFeedbackCampaignData(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario:Test method to test upload nps feedback campaign data method when no file has been found for uploading.
		/// Expectation:Returns not found status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void UploadNpsFeedbackCampaignDataWhenNotFoundTest()
		{
			//Arrange
			const string expected = ResponseStatus.NotFound;
			var fromDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2021, 04, 18, 14, 17, 04, DateTimeKind.Unspecified));
			var toDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2022, 04, 20, 14, 17, 04, DateTimeKind.Unspecified));
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.IsBatchJobActive()).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<string>())).Returns(expected);
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UploadNpsFeedbackCampaignData(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test upload nps feedback campaign data method.
		/// Expectation: Returns success status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void UploadNpsFeedbackCampaignDataTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			var fromDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2015, 04, 18, 14, 17, 04, DateTimeKind.Unspecified));
			var toDate = CultureHelper.GetShortDate(CultureCode.DutchNetherlands, new DateTime(2017, 04, 20, 14, 17, 04, DateTimeKind.Unspecified));
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.IsBatchJobActive()).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignReportUploader.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<string>())).Returns(expected);
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UploadNpsFeedbackCampaignData(fromDate, toDate);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test update bookshop order status when batch job is active.
		/// Expectation: Result should match with expectations.
		/// </summary>
		[TestMethod]
		public void UpdateBookshopOrderStatusBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateBookshopOrderStatusService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UpdateBookshopOrderStatus("1,2,3");

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test update bookshop order status when batch job is active.
		/// Expectation: Result should match with expectations.
		/// </summary>
		[TestMethod]
		public void UpdateBookshopOrderStatusTest()
		{
			//Arrange
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateBookshopOrderStatusService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockOrderManager.Setup(x => x.UpdateOrderStatus(It.IsAny<ICollection<long>>())).Returns(ResponseStatus.Success);
			//Act
			var actual = _target.UpdateBookshopOrderStatus("1,2,3");

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test SendAcademicBookPurchasedReport method when batch job is inactive.
		/// Expectation: Returns batch job not active status.
		/// </summary>
		[TestMethod]
		public void SendAcademicBookPurchasedReportWhenBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBookPurchasedReporter.Setup(x => x.Send(It.IsAny<int>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.SendAcademicBookPurchasedReport(0, 0);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test SendAcademicBookPurchasedReport method.
		/// Expectation: Returns success status.
		/// </summary>
		[TestMethod]
		public void SendAcademicBookPurchasedReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBookPurchasedReporter.Setup(x => x.Send(It.IsAny<int>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.SendAcademicBookPurchasedReport(0, 0);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test SendInternalAcademicBookPurchasedReport method when batch job is inactive.
		/// Expectation: Returns batch job not active status.
		/// </summary>
		[TestMethod]
		public void SendInternalAcademicBookPurchasedReportWhenBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockInternalBookPurchasedReporter.Setup(x => x.Send(It.IsAny<int>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.SendInternalAcademicBookPurchasedReport(0, 0);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>
		/// Scenario: Test method to test SendInternalAcademicBookPurchasedReport method.
		/// Expectation: Returns success status.
		/// </summary>
		[TestMethod]
		public void SendInternalAcademicBookPurchasedReportTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockInternalBookPurchasedReporter.Setup(x => x.Send(It.IsAny<int>(), It.IsAny<int>())).Returns(expected);

			//Act
			var actual = _target.SendInternalAcademicBookPurchasedReport(0, 0);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
		}

		/// <summary>        
		/// Scenario: Test method to test CleanupNotifications method when batch job is inactive.
		/// Expectation: Returns batch job not active status.
		/// </summary>
		[TestMethod]
		public void CleanupNotificationsBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.NotificationCleanupService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.CleanupNotifications();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test CleanupNotifications method.
		/// Expectation: Returns success status.
		/// </summary>
		[TestMethod]
		public void CleanupNotificationsSuccessTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.NotificationCleanupService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockCleanupNotifications.Setup(x => x.Cleanup());

			//Act
			var actual = _target.CleanupNotifications();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment method when request is null.
		/// Expectation: Result should match with all expectation.
		/// </summary>
		[TestMethod]
		public void CitationAcknowledgmentWithNullRequestTest()
		{
			//Act
			_target.CitationAcknowledgment(null);

			//Assert
			_mockCitationAcknowledgmentProcessor.Verify(x => x.ProcessCitations(It.IsAny<string>(), It.IsAny<ICollection<Model.BusinessModel.Dossier.Citations>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment method when requesting with invalid unique identifier.
		/// Expectation: Result should match with all expectation.
		/// </summary>
		[TestMethod]
		public void CitationAcknowledgmentWithInvalidUniqueIdentifierTest()
		{
			//Act
			_target.CitationAcknowledgment(new CitationAcknowledgmentRequest { UniqueId = string.Empty });

			//Assert
			_mockCitationAcknowledgmentProcessor.Verify(x => x.ProcessCitations(It.IsAny<string>(), It.IsAny<ICollection<Model.BusinessModel.Dossier.Citations>>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to test CitationAcknowledgment method.
		/// Expectation: Result should match with all expectation.
		/// </summary>
		[TestMethod]
		public void CitationAcknowledgmentTest()
		{
			//Act
			_target.CitationAcknowledgment(CitationAcknowledgmentRequest());

			//Assert
			_mockCitationAcknowledgmentProcessor.Verify(x => x.ProcessCitations(It.IsAny<string>(), It.IsAny<ICollection<Model.BusinessModel.Dossier.Citations>>()), Times.Once);
		}

		/// <summary>        
		/// Scenario: Test method for ProcessMoveToAlumniCompanyQueue method when batch job is inactive.
		/// Expectation: Returns batch job not active status.
		/// </summary>
		[TestMethod]
		public void ProcessMoveToAlumniCompanyQueueBatchJobIsInactiveTest()
		{
			//Arrange            
			_mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.ProcessMoveToAlumniCompanyQueue();

			//Assert            
			Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>        
		/// Scenario: Test method for ProcessMoveToAlumniCompanyQueue method.
		/// Expectation: Returns Success status.
		/// </summary>
		[TestMethod]
		public void ProcessMoveToAlumniCompanyQueueTest()
		{
			//Arrange            
			_mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockAlumniUserMoveQueueManager.Setup(x => x.ProcessMoveToAlumniCompanyQueue()).Returns(new MoveToAlumniCompanyQueueProcessResponse { Status = ResponseStatus.Success, IsReportFileUploaded = true, ReportFileName = "12334455_1323456.csv" });

			//Act
			var actual = _target.ProcessMoveToAlumniCompanyQueue();

			//Assert
			Assert.AreEqual(ResponseStatus.Success, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>        
		/// Scenario: Test method for ProcessMoveToAlumniCompanyQueue method when process fail.
		/// Expectation: Returns Fail status.
		/// </summary>
		[TestMethod]
		public void ProcessMoveToAlumniCompanyQueueWhenFailTest()
		{
			//Arrange            
			_mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockAlumniUserMoveQueueManager.Setup(x => x.ProcessMoveToAlumniCompanyQueue()).Returns<MoveToAlumniCompanyQueueProcessResponse>(null);

			//Act
			var actual = _target.ProcessMoveToAlumniCompanyQueue();

			//Assert
			Assert.AreEqual(ResponseStatus.Fail, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>        
		/// Scenario: Test method for ProcessMoveToAlumniCompanyQueue method when no data found for processing.
		/// Expectation: Returns NoDataFound status.
		/// </summary>
		[TestMethod]
		public void ProcessMoveToAlumniCompanyQueueWhenNoDataFoundTest()
		{
			//Arrange            
			_mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockAlumniUserMoveQueueManager.Setup(x => x.ProcessMoveToAlumniCompanyQueue()).Returns(new MoveToAlumniCompanyQueueProcessResponse { Status = ResponseStatus.NoDataFound });

			//Act
			var actual = _target.ProcessMoveToAlumniCompanyQueue();

			//Assert
			Assert.AreEqual(ResponseStatus.NoDataFound, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>        
		/// Scenario: Test method to test UpdateLibraryCatalogDocumentIds method when batch job is inactive.
		/// Expectation: Result should be batch job inactive status.
		/// </summary>
		[TestMethod]
		public void UpdateLibraryCatalogDocumentIdsBatchJobInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateLibraryCatalogDocumentIdsService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.UpdateLibraryCatalogDocumentIds(1);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test UpdateLibraryCatalogDocumentIds method.
		/// Expectation: Result should be success status.
		/// </summary>
		[TestMethod]
		public void UpdateLibraryCatalogDocumentIdsTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateLibraryCatalogDocumentIdsService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockLibraryCatalogDocumentIdUpdater.Setup(x => x.UpdateLibraryCatalogDocumentIds(It.IsAny<int>())).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.UpdateLibraryCatalogDocumentIds(1);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test UpdateLibraryCatalogDocumentIds method when no data found.
		/// Expectation: Result should be success status.
		/// </summary>
		[TestMethod]
		public void UpdateLibraryCatalogDocumentIdsWhenNoDataFoundTest()
		{
			//Arrange
			const string expected = ResponseStatus.NoDataFound;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.UpdateLibraryCatalogDocumentIdsService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockLibraryCatalogDocumentIdUpdater.Setup(x => x.UpdateLibraryCatalogDocumentIds(It.IsAny<int>())).Returns(ResponseStatus.NoDataFound);

			//Act
			var actual = _target.UpdateLibraryCatalogDocumentIds(1);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test SendNpsFeedback method when batch job is inactive.
		/// Expectation: Returns batch job not active status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void SendNpsFeedbackBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SendNpsFeedbackService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.SendNpsFeedback();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test SendNpsFeedback method.
		/// Expectation: Returns success status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void SendNpsFeedbackSuccessTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SendNpsFeedbackService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignManager.Setup(x => x.SendNpsFeedbackMail()).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.SendNpsFeedback();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test SendNpsFeedback method when no data found.
		/// Expectation: Returns no data found status.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		[TestMethod]
		public void SendNpsFeedbackNoDataFoundTest()
		{
			//Arrange
			const string expected = ResponseStatus.NoDataFound;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SendNpsFeedbackService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockNpsFeedbackCampaignManager.Setup(x => x.SendNpsFeedbackMail()).Returns(ResponseStatus.NoDataFound);

			//Act
			var actual = _target.SendNpsFeedback();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>        
		/// Scenario: Test method to test SendScheduledReports method when batch job is inactive.
		/// Expectation: Result should be batch job inactive status.
		/// </summary>
		[TestMethod]
		public void SendScheduledReportsBatchJobInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.ScheduledReportSenderService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.SendScheduledReports(ReportScheduleType.Weekly, null);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test SendScheduledReports method.
		/// Expectation: Result should be success status.
		/// </summary>
		[TestMethod]
		public void SendScheduledReportsTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.ScheduledReportSenderService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockScheduledReportSender.Setup(x => x.SendScheduledReports(It.IsAny<string>(), It.IsAny<string>())).Returns(ResponseStatus.Success);

			//Act
			var actual = _target.SendScheduledReports(ReportScheduleType.Monthly, "23-05-2023");

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>        
		/// Scenario: Test method to test CleanupCitationExtractionPdf method when batch job is inactive.
		/// Expectation: Returns batch job not active status.
		/// </summary>
		[TestMethod]
		public void CleanupCitationExtractionPdfBatchJobIsInactiveTest()
		{
			//Arrange
			const string expected = ResponseStatus.BatchJobNotActive;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.CitationExtractionPdfCleanupService)).Returns(false);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

			//Act
			var actual = _target.CleanupCitationExtractionPdf();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test CleanupCitationExtractionPdf method.
		/// Expectation: Returns success status.
		/// </summary>
		[TestMethod]
		public void CleanupCitationExtractionPdfSuccessTest()
		{
			//Arrange
			const string expected = ResponseStatus.Success;
			_mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.CitationExtractionPdfCleanupService)).Returns(true);
			_mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
			_mockCitationExtractionDocumentCleaner.Setup(x => x.Cleanup());

			//Act
			var actual = _target.CleanupCitationExtractionPdf();

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(expected, actual);
			_mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
			_mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
		}

		#endregion

		#region Test Data

		/// <summary>
		/// Deactivated the user list.
		/// </summary>
		/// <returns>
		/// Returns Deactivated user list.
		/// </returns>
		public static DeactivatedUserResponse DeactivatedUsers()
		{
			var deactivatedUserResponse = new DeactivatedUserResponse();
			var deactivateUser = new DeactivatedUser
			{
				CompanyName = "xyz company",
				Email = "xyz@xyzcompanysso.com"
			};
			deactivatedUserResponse.Message = null;
			deactivatedUserResponse.DeactivatedUsers.Add(deactivateUser);
			return deactivatedUserResponse;
		}

		/// <summary>
		/// Activates the user data.
		/// </summary>
		/// <returns>
		/// Returns Activate user response
		/// </returns>
		private static ActivateUserResponse ActivateUserData()
		{
			var activateUserResponse = new ActivateUserResponse();
			var activateUser = new ActivatedUserAccount
			{
				Email = "user@user.comx",
				CompanyName = "P Company",
				EmailStatus = "SUCCESS"
			};
			activateUserResponse.Message = null;
			activateUserResponse.ActivateUsers.Add(activateUser);
			return activateUserResponse;
		}

		/// <summary>
		/// Deactivates the knowhow data.
		/// </summary>
		/// <returns>
		/// Returns Deactivated knowhow customers response
		/// </returns>
		private static DeactivatedKnowhowCustomersResponse DeactivateKnowhowCustomersData()
		{
			var deactivateKnowhow = new DeactivatedKnowhowCustomersResponse();
			deactivateKnowhow.DeactivatedKnowhowCustomers.Add(new DeactivatedKnowhowCustomer
			{
				CompanyName = "ABC",
				CompanyId = 7
			});
			return deactivateKnowhow;
		}

		/// <summary>
		/// Pilots the user mailing response.
		/// </summary>
		/// <returns>
		/// Returns Pilot user mailing response
		/// </returns>
		private static PilotUserMailingResponse PilotUserMailingResponse()
		{
			return new PilotUserMailingResponse
			{
				Status = ResponseStatus.Success,
				SuccessCount = 1,
				FailureCount = 0
			};
		}

		/// <summary>
		/// Citations the acknowledgment request.
		/// </summary>
		/// <returns>
		/// Returns Citation acknowledgment request
		/// </returns>
		private static CitationAcknowledgmentRequest CitationAcknowledgmentRequest()
		{
			var request = new CitationAcknowledgmentRequest
			{
				UniqueId = "5380b726-9d7e-4393-8d61-4fb70a9429ec"
			};
			request.Citations.AddRange(Citations);
			return request;
		}

		/// <summary>
		/// Gets the citations.
		/// </summary>
		/// <value>
		/// The citations.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "artikel")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Services.DataContracts.Citations.set_Text(System.String)")]
		private static ICollection<Citations> Citations => new List<Citations>
		{
			new Citations
			{
				Citation = "BWBR0014779/6",
				Text = new List<string>{"artikel 3:7", "artikel 3:8" },
				DocumentId = "4775088"
			},
			new Citations
			{
				Citation = "BWBR0014779/5",
				Text =  new List<string>{"ECLI:NL:HR:2014:2901" },
				DocumentId = "8554526"
			},
			new Citations
			{
				Citation = "BWBR0014789/8",
				Text =  new List<string>{"2006/54/EG", "BNB 2011/219"},
				DocumentId = "8744913"
			}
		};

		#endregion

	}
}