using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Messaging.Communication;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Citation;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Messaging.Communication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Citation
{
	/// <summary>
	/// Citation acknowledgment processor test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class CitationAcknowledgmentProcessorTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private ICitationAcknowledgmentProcessor _target;

		/// <summary>
		/// The mock dossier management
		/// </summary>
		private Mock<IDossierManagement> _mockDossierManagement;

		/// <summary>
		/// The mock citation acknowledgment repository
		/// </summary>
		private Mock<ICitationAcknowledgmentRepository> _mockCitationAcknowledgmentRepository;

		/// <summary>
		/// The mock dossier document repository
		/// </summary>
		private Mock<IDossierDocRepository> _mockDossierDocRepository;

		/// <summary>
		/// The mock application user repository
		/// </summary>
		private Mock<IAppUserRepository> _mockAppUserRepository;

		/// <summary>
		/// The mock dossier repository
		/// </summary>
		private Mock<IDossierRepository> _mockDossierRepository;

		/// <summary>
		/// The mock notification manager
		/// </summary>
		private Mock<INotificationManager> _mockNotificationManager;

		/// <summary>
		/// The mock company repository
		/// </summary>
		private Mock<ICompanyRepository> _mockCompanyRepository;

		/// <summary>
		/// The mock annotated document generator
		/// </summary>
		private Mock<IAnnotatedDocumentGenerator> _mockAnnotatedDocumentGenerator;

		/// <summary>
		/// The mock email sender
		/// </summary>
		private Mock<ICitationEmailSender> _mockCitationEmailSender;

		/// <summary>
		/// The mock citation document cleaner
		/// </summary>
		private Mock<ICitationDocumentCleaner> _mockCitationDocumentCleaner;

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the test context.
		/// </summary>
		/// <value>
		/// The test context.
		/// </value>
		[CLSCompliant(false)]
		public TestContext TestContext { get; set; }

		#endregion

		#region Additional test attributes

		/// <summary>
		/// Initializes the test
		/// </summary>
		[TestInitialize]
		public void MyTestInitialize()
		{
			InitializeTest();
			_mockDossierManagement = new Mock<IDossierManagement>();
			_mockDossierDocRepository = new Mock<IDossierDocRepository>();
			_mockCitationAcknowledgmentRepository = new Mock<ICitationAcknowledgmentRepository>();
			_mockAppUserRepository = new Mock<IAppUserRepository>();
			_mockDossierRepository = new Mock<IDossierRepository>();
			_mockCompanyRepository = new Mock<ICompanyRepository>();
			var mockCitationAcknowledgmentUnitOfWork = new CitationAcknowledgmentUnitOfWork(_mockDossierDocRepository.Object, _mockCitationAcknowledgmentRepository.Object, _mockAppUserRepository.Object, _mockDossierRepository.Object, _mockCompanyRepository.Object);
			_mockCitationEmailSender = new Mock<ICitationEmailSender>();
			_mockCitationEmailSender.SetupAllProperties();
			_mockNotificationManager = new Mock<INotificationManager>();
			_mockAnnotatedDocumentGenerator = new Mock<IAnnotatedDocumentGenerator>();
			_mockCitationDocumentCleaner = new Mock<ICitationDocumentCleaner>();
			_mockCitationDocumentCleaner.SetupAllProperties();
			_target = new CitationAcknowledgmentProcessor(SubSiteCode.LegalIntelligence, _mockDossierManagement.Object, mockCitationAcknowledgmentUnitOfWork, _mockNotificationManager.Object, _mockAnnotatedDocumentGenerator.Object, _mockCitationEmailSender.Object, _mockCitationDocumentCleaner.Object)
			{
				UiCultureCode = CultureCode.DutchNetherlands
			};
		}

		/// <summary>
		/// Clean up the test
		/// </summary>
		[TestCleanup]
		public void MyTestCleanup()
		{
			CleanupTest();
		}

		#endregion

		#region Methods

		/// <summary>
		/// Scenario: Test "ProcessCitations" method with happy flow
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsTest()
		{
			//Arrange
			var actualDossierDocumentIds = new List<string>();
			var actualAcknowledgmentId = 0L;
			long? actualDossierId = null;
			var actualStatus = string.Empty;
			var expectedDossierDocumentIds = new[] { "4775088", "8554526" };
			const string expectedEmailAddress = "manish.solanki@thegatewaydigital.comx";
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns(PendingAcknowledgment);
			_mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 1001, Status = ResponseStatus.Success });
			_mockDossierDocRepository.Setup(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>())).Callback((ICollection<DossierDoc> dossierDocs) =>
			{
				actualDossierDocumentIds.AddRange(dossierDocs.Select(x => x.DocumentID).ToList());
			});
			_mockCitationAcknowledgmentRepository.Setup(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>())).Callback((long acknowledgmentId, long? dossierId, string status) =>
			{
				actualAcknowledgmentId = acknowledgmentId;
				actualDossierId = dossierId;
				actualStatus = status;
			});
			_mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(expectedEmailAddress);
			_mockAnnotatedDocumentGenerator.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<ICollection<Citations>>(), It.IsAny<int>())).Returns(true);
			_mockCitationAcknowledgmentRepository.Setup(x => x.UpdateEmailSentOn(It.IsAny<long>())).Verifiable();
			_mockNotificationManager.Setup(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>())).Verifiable();
			_mockCitationEmailSender.Setup(x => x.SendMail(It.IsAny<CitationAcknowledgment>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>()));

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations);

			//Assert
			Assert.IsNotNull(actualDossierDocumentIds);
			Assert.AreEqual(2, actualDossierDocumentIds.Count);
			CollectionAssert.AreEqual(expectedDossierDocumentIds, actualDossierDocumentIds.ToArray());
			Assert.AreEqual(1, actualAcknowledgmentId);
			Assert.IsNotNull(actualDossierId);
			Assert.AreEqual(1001, actualDossierId.Value);
			Assert.AreEqual(CitationAcknowledgmentStatus.Processed, actualStatus);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method when dossier maximum limit reached.
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsWhenDossierMaximumLimitReachedTest()
		{
			//Arrange
			var actualAcknowledgmentId = 0L;
			var actualStatus = string.Empty;
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns(PendingAcknowledgment);
			_mockCitationAcknowledgmentRepository.Setup(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>())).Callback((long acknowledgmentId, long? dossierId, string status) =>
			{
				actualAcknowledgmentId = acknowledgmentId;
				actualStatus = status;
			});
			_mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { Status = ResponseStatus.MaxDossiersReached });
			_mockAnnotatedDocumentGenerator.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<ICollection<Citations>>(), It.IsAny<int>())).Returns(true);

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations);

			//Assert
			Assert.AreEqual(1, actualAcknowledgmentId);
			Assert.AreEqual(CitationAcknowledgmentStatus.Pending, actualStatus);
			_mockDossierDocRepository.Verify(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
			_mockCitationAcknowledgmentRepository.Verify(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsWhenDossierIsNotCreatedTest()
		{
			//Arrange
			var actualAcknowledgmentId = 0L;
			long? actualDossierId = null;
			var actualStatus = string.Empty;
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns(PendingAcknowledgment);
			_mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns((CreateDossierResponse)null);
			_mockAnnotatedDocumentGenerator.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<ICollection<Citations>>(), It.IsAny<int>())).Returns(true);
			_mockCitationAcknowledgmentRepository.Setup(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>())).Callback((long acknowledgmentId, long? dossierId, string status) =>
			{
				actualAcknowledgmentId = acknowledgmentId;
				actualDossierId = dossierId;
				actualStatus = status;
			});
			_mockCitationEmailSender.Setup(x => x.SendMail(It.IsAny<CitationAcknowledgment>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>()));

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations);

			//Assert
			_mockCitationAcknowledgmentRepository.Verify(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method when no citations found in citation process
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsWhenNoCitationsFoundTest()
		{
			//Arrange
			 MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			_mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(3);
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns(PendingAcknowledgment); _mockCitationEmailSender.Setup(x => x.SendNoCitationsFoundMail(It.IsAny<string>(), It.IsAny<string>()));
			_mockCitationDocumentCleaner.Setup(x => x.IsFileDeleted(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
			_mockCitationAcknowledgmentRepository.Setup(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>())).Verifiable();

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", null);

			//Assert
			_mockDossierManagement.Verify(x => x.CreateDossier(It.IsAny<DossierRequest>()), Times.Never);
			_mockDossierDocRepository.Verify(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
			_mockCitationAcknowledgmentRepository.Verify(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Never);
			_mockCitationAcknowledgmentRepository.Verify(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method when requested pending citation acknowledgment not found
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsWhenAcknowledgmentRequestInformationNotFoundTest()
		{
			//Arrange
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns((CitationAcknowledgment)null);

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations);

			//Assert
			_mockDossierManagement.Verify(x => x.CreateDossier(It.IsAny<DossierRequest>()), Times.Never);
			_mockDossierDocRepository.Verify(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
			_mockCitationAcknowledgmentRepository.Verify(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method with empty unique identifier 
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[TestMethod]
		public void ProcessCitationsWithEmptyUniqueIdentifierTest()
		{
			//Act
			_target.ProcessCitations("", Citations);

			//Assert
			_mockCitationAcknowledgmentRepository.Verify(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
			_mockDossierManagement.Verify(x => x.CreateDossier(It.IsAny<DossierRequest>()), Times.Never);
			_mockDossierDocRepository.Verify(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
			_mockCitationAcknowledgmentRepository.Verify(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Never);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method when user doesn't want to create dossier.
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsWhenDossierNotToBeCreatedTest()
		{
			//Arrange
			var actualAcknowledgmentId = 0L;
			long? actualDossierId = null;
			var actualStatus = string.Empty;
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns(new CitationAcknowledgment { Id = 1, UserId = 114907, UniqueId = "abh2345k-dj45-ju98-y88u-28df0ba06b8e", DossierName = "Citation Dossier", Status = CitationAcknowledgmentStatus.Pending, DateAdded = DateTime.Now, UiCultureCode = CultureCode.EnglishUnitedStates, WantToCreateDossier = false });
			_mockAnnotatedDocumentGenerator.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<ICollection<Citations>>(), It.IsAny<int>())).Returns(true);
			_mockCitationAcknowledgmentRepository.Setup(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>())).Callback((long acknowledgmentId, long? dossierId, string status) =>
			{
				actualAcknowledgmentId = acknowledgmentId;
				actualDossierId = dossierId;
				actualStatus = status;
			});
			_mockCitationEmailSender.Setup(x => x.SendMail(It.IsAny<CitationAcknowledgment>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<long>(), It.IsAny<string>()));

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations);

			//Assert
			Assert.AreEqual(1, actualAcknowledgmentId);
			Assert.IsNull(actualDossierId);
			Assert.AreEqual(CitationAcknowledgmentStatus.Processed, actualStatus);
			_mockDossierDocRepository.Verify(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
			_mockCitationAcknowledgmentRepository.Verify(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method when file not to be uploaded.
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsWhenFileNotToBeUploadedTest()
		{
			//Arrange
			var actualAcknowledgmentId = 0L;
			long? actualDossierId = null;
			var actualStatus = string.Empty;
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns(new CitationAcknowledgment { Id = 1, UserId = 114907, UniqueId = "abh2345k-dj45-ju98-y88u-28df0ba06b8e", DossierName = "Citation Dossier", Status = CitationAcknowledgmentStatus.Pending, DateAdded = DateTime.Now, UiCultureCode = CultureCode.EnglishUnitedStates, WantToCreateDossier = true });
			_mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 1001, Status = ResponseStatus.Success });
			_mockAnnotatedDocumentGenerator.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<ICollection<Citations>>(), It.IsAny<int>())).Returns(false);
			_mockCitationAcknowledgmentRepository.Setup(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>())).Callback((long acknowledgmentId, long? dossierId, string status) =>
			{
				actualAcknowledgmentId = acknowledgmentId;
				actualDossierId = dossierId;
				actualStatus = status;
			});

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations);

			//Assert
			Assert.AreEqual(1, actualAcknowledgmentId);
			Assert.IsNotNull(actualDossierId);
			Assert.AreEqual(CitationAcknowledgmentStatus.Pending, actualStatus);
			_mockDossierDocRepository.Verify(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>()), Times.Once);
			_mockCitationAcknowledgmentRepository.Verify(x => x.Acknowledged(It.IsAny<long>(), It.IsAny<long?>(), It.IsAny<string>()), Times.Once);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test "ProcessCitations" method when file not to be uploaded and dossier is not to be created.
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void ProcessCitationsWhenFileNotToBeUploadedAndDossierNotToBeCreatedTest()
		{
			//Arrange
			var actualAcknowledgmentId = 0L;
			long? actualDossierId = null;
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgment(It.IsAny<string>(), It.IsAny<string>())).Returns(new CitationAcknowledgment { Id = 1, UserId = 114907, UniqueId = "abh2345k-dj45-ju98-y88u-28df0ba06b8e", DossierName = "Citation Dossier", Status = CitationAcknowledgmentStatus.Pending, DateAdded = DateTime.Now, UiCultureCode = CultureCode.EnglishUnitedStates, WantToCreateDossier = false });
			_mockAnnotatedDocumentGenerator.Setup(x => x.Upload(It.IsAny<string>(), It.IsAny<ICollection<Citations>>(), It.IsAny<int>())).Returns(false);

			//Act
			_target.ProcessCitations("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations);

			//Assert
			Assert.AreEqual(0, actualAcknowledgmentId);
			Assert.IsNull(actualDossierId);
			_mockDossierDocRepository.Verify(x => x.AddDossierDocument(It.IsAny<ICollection<DossierDoc>>()), Times.Never);
			_mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
			_mockNotificationManager.Verify(x => x.AddCitationDossierNotification(It.IsAny<int>(), It.IsAny<NotificationData>()), Times.Never);
		}

		#endregion

		#region Test data

		/// <summary>
		/// Gets the pending acknowledgment.
		/// </summary>
		/// <value>
		/// The pending acknowledgment.
		/// </value>
		private static CitationAcknowledgment PendingAcknowledgment => new CitationAcknowledgment
		{
			Id = 1,
			UserId = 114907,
			UniqueId = "abh2345k-dj45-ju98-y88u-28df0ba06b8e",
			DossierName = "Citation Dossier",
			Status = CitationAcknowledgmentStatus.Pending,
			DateAdded = DateTime.Now,
			UiCultureCode = CultureCode.EnglishUnitedStates,
			WantToCreateDossier = true
		};

		/// <summary>
		/// Gets the citations.
		/// </summary>
		/// <value>
		/// The citations.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "artikel")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.Citations.set_Text(System.String)")]
		private static ICollection<Citations> Citations
		{
			get
			{
				var details = new List<Citations>();
				var citation = new Citations
				{
					Citation = "BWBR0014779/6",
					DocumentId = "4775088"
				};
				citation.Text.AddRange(CitationsText);
				details.Add(citation);
				var citations = new Citations
				{
					Citation = "BWBR0014779/5",
					DocumentId = "8554526"
				};
				citations.Text.AddRange(CitationsText);
				details.Add(citations);
				return details;
			}
		}

		/// <summary>
		/// Sets the citation texts.
		/// </summary>
		/// <value>
		/// The citation texts.
		/// </value>
		private static List<string> CitationsText => new List<string>
		{
			{"artikel 3:7"},
			{"ECLI:NL:HR:2014:2901" },
			{"2006/54/EG" },
			{"BNB 2011/219" }
		};

		#endregion
	}
}