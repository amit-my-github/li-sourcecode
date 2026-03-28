using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Citation;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Test.Citation
{
	/// <summary>
	/// Citation acknowledgment manager test class
	/// </summary>
	[TestClass]
	public class CitationAcknowledgmentManagerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private ICitationAcknowledgmentManager _target;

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
		/// The mock company repository
		/// </summary>
		private Mock<ICompanyRepository> _mockCompanyRepository;

		/// <summary>
		/// The mock web dav request handler
		/// </summary>
		private Mock<IWebDavRequestHandler> _mockWebDavRequestHandler;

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
			_mockCitationAcknowledgmentRepository = new Mock<ICitationAcknowledgmentRepository>();
			_mockDossierDocRepository = new Mock<IDossierDocRepository>();
			_mockAppUserRepository = new Mock<IAppUserRepository>();
			_mockDossierRepository = new Mock<IDossierRepository>();
			_mockCompanyRepository = new Mock<ICompanyRepository>();
			_mockWebDavRequestHandler = new Mock<IWebDavRequestHandler>();
			var mockCitationAcknowledgmentUnitOfWork = new CitationAcknowledgmentUnitOfWork(_mockDossierDocRepository.Object, _mockCitationAcknowledgmentRepository.Object, _mockAppUserRepository.Object, _mockDossierRepository.Object, _mockCompanyRepository.Object);
			_target = new CitationAcknowledgmentManager(SubSiteCode.LegalIntelligence, mockCitationAcknowledgmentUnitOfWork, _mockWebDavRequestHandler.Object)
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

		#region Test Methods

		/// <summary>
		/// Scenario: Test method is verifying dossier max reached condition.
		/// Expectation: Result should return "MaxDossiersReached" as response status.
		/// </summary>
		[TestMethod]
		public void CitationAcknowledgmentMaxDossiersReachedTest()
		{
			//Arrange
			_mockDossierRepository.Setup(x => x.TotalDossiersByUserId(It.IsAny<int>())).Returns(ConfigurationParameter.MaxAllowedDossiers + 1);
			var request = new CitationExtractionRequest
			{
				UserId = 1,
				Guid = Guid.NewGuid().ToString(),
				DossierName = "Citation-X"
			};

			//Act
			var actual = _target.Create(request);

			//Assert
			Assert.AreEqual(ResponseStatus.MaxDossiersReached, actual.Status);

		}

		/// <summary>
		/// Scenario: Test method is verifying dossier duplicate condition.
		/// Expectation: Result should match with expectation
		/// </summary>
		[TestMethod]
		public void CreateCitationAcknowledgmentTest()
		{
			//Arrange
			_mockDossierRepository.Setup(x => x.GetDossierInformationByUserId(It.IsAny<int>())).Returns(UserDossiersInfo);
			_mockCitationAcknowledgmentRepository.Setup(x => x.CreateCitationAcknowledgment(It.IsAny<CitationAcknowledgment>())).Returns(123456);
			var request = new CitationExtractionRequest
			{
				UserId = 1,
				Guid = Guid.NewGuid().ToString(),
				DossierName = "Citation-XY"
			};

			//Act
			var actual = _target.Create(request);

			//Assert
			Assert.AreEqual(ResponseStatus.Success, actual.Status);
		}

		/// <summary>
		/// Scenario: Test method is to validate request.
		/// Expectation: Result should match with expectation
		/// </summary>
		[TestMethod]
		public void ValidateRequestTest()
		{
			//Arrange
			_mockCitationAcknowledgmentRepository.Setup(x=>x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(new CitationAcknowledgment { UserId = 1, UniqueId= "2d87877-8177-4b776-850c-2d0aa027", HighlightedDocumentUploadedOn= DateTime.Now });

			//Act
			var actual = _target.ValidateRequest(1, "2d87877-8177-4b776-850c-2d0aa027");

			//Assert
			Assert.AreEqual(ResponseStatus.Success, actual);
		}

		/// <summary>
		/// Scenario: Test method to validate request for invalid user.
		/// Expectation: Result should match with expectation
		/// </summary>
		[TestMethod]
		public void ValidateRequestForInvalidUserTest()
		{
			//Arrange
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(new CitationAcknowledgment { UserId = 3, UniqueId = "2d87877-8177-4b776-850c-2d0aa027", HighlightedDocumentUploadedOn = DateTime.Now });

			//Act
			var actual = _target.ValidateRequest(1, Guid.NewGuid().ToString());

			//Assert
			Assert.AreEqual(ResponseStatus.NoAccess, actual);
		}

		/// <summary>
		/// Scenario: Test method is to validate request when document is not found.
		/// Expectation: Result should match with expectation
		/// </summary>
		[TestMethod]
		public void ValidateRequestWhenDocumentNotFoundTest()
		{
			//Arrange
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(new CitationAcknowledgment { UserId = 1, UniqueId = "2d87877-8177-4b776-850c-2d0aa027", HighlightedDocumentUploadedOn = DateTime.Now, HighlightedDocumentDeletedOn = DateTime.Now });

			//Act
			var actual = _target.ValidateRequest(1, "2d87877-8177-4b776-850c-2d0aa027");

			//Assert
			Assert.AreEqual(ResponseStatus.DocumentNotFound, actual);
		}

		/// <summary>
		/// Scenario: Test method to validate request when no data.
		/// /// Expectation: Result should match with expectation
		/// </summary>
		[TestMethod]
		public void ValidateRequestWhenNoDataTest()
		{
			//Arrange
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(new CitationAcknowledgment { UserId = 1, UniqueId = "2d87877-8177-4b776-850c-2d0aa027", HighlightedDocumentUploadedOn = DateTime.Now, HighlightedDocumentDeletedOn = DateTime.Now });

			//Act
			var actual = _target.ValidateRequest(0, Guid.NewGuid().ToString());

			//Assert
			Assert.AreEqual(ResponseStatus.Invalid, actual);
		}

		/// <summary>
		/// Scenario: Test method is to validate request for null data.
		/// Expectation: Result should match with expectation
		/// </summary>
		[TestMethod]
		public void ValidateRequestForNullDataTest()
		{
			//Arrange
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns((CitationAcknowledgment)null);

			//Act
			var actual = _target.ValidateRequest(1, "2d87877-8177-4b776-850c-2d0aa027");

			//Assert
			Assert.AreEqual(ResponseStatus.NoAccess, actual);
		}

		/// <summary>
		/// Scenario: Test method to test "export" method. 
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[TestMethod]
		public void ExportTest()
		{
			//Arrange
			var requestData = new CitationExtractionRequest
			{
				Guid = "2d87877-8177-4b776-850c-2d0aa027",
				UserId = 115408
			};
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(new CitationAcknowledgment { UserId = 1, UniqueId = "2d87877-8177-4b776-850c-2d0aa027", HighlightedDocumentUploadedOn = DateTime.Now });
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			var webDavDownloadFileResponse = Task<byte[]>.Factory.StartNew(() => new byte[45678]);
			_mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(3);
			_mockWebDavRequestHandler.Setup(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);

			//Act
			var actual = _target.Export(requestData);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.Success, actual.Status);
			Assert.IsNotNull(actual.FileData);
			_mockWebDavRequestHandler.Verify(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test "export" when not accessible. 
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[TestMethod]
		public void ExportForNoAccessTest()
		{
			//Arrange
			var requestData = new CitationExtractionRequest
			{
				Guid = "2d87877-8177-4b776-850c-2d0aa027",
				UserId = 1
			};
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(new CitationAcknowledgment { UserId = 3, UniqueId = "2d87877444-8177-4b776-850c-2d0aa027", HighlightedDocumentUploadedOn = DateTime.Now, HighlightedDocumentDeletedOn = DateTime.Now });

			//Act
			var actual = _target.Export(requestData);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
		}

		/// <summary>
		/// Scenario: Test method to test "export" when no file data is available. 
		/// Expectation: Result should be match with expected result.
		/// </summary>
		[TestMethod]
		public void ExportWhenNoFileDataTest()
		{
			//Arrange
			var requestData = new CitationExtractionRequest
			{
				Guid = "2d87877-8177-4b776-850c-2d0aa027",
				UserId = 115408
			};
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetAcknowledgmentDetails(It.IsAny<string>(), It.IsAny<int>())).Returns(new CitationAcknowledgment { UserId = 1, UniqueId = "2d87877-8177-4b776-850c-2d0aa027", HighlightedDocumentUploadedOn = DateTime.Now });
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			_mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(3);
			_mockWebDavRequestHandler.Setup(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()));

			//Act
			var actual = _target.Export(requestData);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(ResponseStatus.DocumentNotFound, actual.Status);
		}

		#endregion

		#region Test Data


		/// <summary>
		/// Gets the user dossiers information.
		/// </summary>
		/// <value>
		/// The user dossiers information.
		/// </value>
		private static List<DossierDTO> UserDossiersInfo => new List<DossierDTO> { new DossierDTO { DossierType = DossierType.Dossier, Name = "Citation-X" } };

		#endregion

	}
}
