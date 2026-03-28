using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Citation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Test.Citation
{
	/// <summary>
	/// Citation document cleaner test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class CitationDocumentCleanerTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private ICitationDocumentCleaner _target;

		/// <summary>
		/// The mock citation acknowledgment repository
		/// </summary>
		private Mock<ICitationAcknowledgmentRepository> _mockCitationAcknowledgmentRepository;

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
			_mockWebDavRequestHandler = new Mock<IWebDavRequestHandler>();
			_target = new CitationDocumentCleaner(SubSiteCode.LegalIntelligence, _mockCitationAcknowledgmentRepository.Object, _mockWebDavRequestHandler.Object)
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
		/// Scenario: Test "Cleanup" method with happy flow
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void CleanupCitationExtractionPdfTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetHighlightedCitations(It.IsAny<int>())).Returns(CitationAcknowledgmentDetails);
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<int>(It.IsAny<string>(), ConfigKeys.CleanupCitationDocumentsBeforeHours, It.IsAny<string>())).Returns(72);
			var webDavDownloadFileResponse = Task<bool>.Factory.StartNew(() => true);
			_mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);

			//Act
			_target.Cleanup();

			//Assert
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(5));
		}

		/// <summary>
		/// Scenario: Test "Cleanup" method when file not found for deletion.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void CleanupCitationExtractionPdfWhenFileNotFoundForDeletionTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetHighlightedCitations(It.IsAny<int>())).Returns(CitationAcknowledgmentDetails);
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<int>(It.IsAny<string>(), ConfigKeys.CleanupCitationDocumentsBeforeHours, It.IsAny<string>())).Returns(72);
			var webDavDownloadFileResponse = Task<bool>.Factory.StartNew(() => false);
			_mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);

			//Act
			_target.Cleanup();

			//Assert
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(5));
		}

		/// <summary>
		/// Scenario: Test "Cleanup" method when no data available for cleanup.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void CleanupCitationExtractionPdfForNoDataForCleanupTest()
		{
			//Arrange
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetHighlightedCitations(It.IsAny<int>()));
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<int>(It.IsAny<string>(), ConfigKeys.CleanupCitationDocumentsBeforeHours, It.IsAny<string>())).Returns(72);

			//Act
			_target.Cleanup();

			//Assert
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test "Cleanup" method when exception is thrown for deleting the file
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void CleanupCitationExtractionPdfExceptionThrownWhileDeletingFileTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			_mockCitationAcknowledgmentRepository.Setup(x => x.GetHighlightedCitations(It.IsAny<int>())).Returns(CitationAcknowledgmentDetails);
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<int>(It.IsAny<string>(), ConfigKeys.CleanupCitationDocumentsBeforeHours, It.IsAny<string>())).Returns(72);
			_mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new WebDavException("Invalid"));

			//Act
			_target.Cleanup();

			//Assert
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(5));
		}

		/// <summary>
		/// Scenario: Test "IsFileDeleted" method 
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void IsFileDeletedTest()
		{
			//Arrange
			var baseUrl = "https://files.legal.comx/remote.php/dav/files/TST_FE_UPLOAD/832/Citations";
			var fileName = "3c9995db-09b4-4d74-8ed5-07d97ab2e97b.pdf";
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			var webDavDownloadFileResponse = Task<bool>.Factory.StartNew(() => true);
			_mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);

			//Act
			var actual = _target.IsFileDeleted("2d87877-8177-4b776-850c-2d0aa027", $"{baseUrl}/{fileName}", baseUrl);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsTrue(actual);
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test "IsFileDeleted" method when no file is deleted.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void IsFileDeletedWhenNoFileDeletedTest()
		{
			//Arrange
			var baseUrl = "https://files.legal.comx/remote.php/dav/files/TST_FE_UPLOAD/832/Citations";
			var fileName = "3c9995db-09b4-4d74-8ed5-07d97ab2e97b.pdf";
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			var webDavDownloadFileResponse = Task<bool>.Factory.StartNew(() => false);
			_mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);

			//Act
			var actual = _target.IsFileDeleted("2d87877-8177-4b776-850c-2d0aa027", $"{baseUrl}/{fileName}", baseUrl);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual);
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test "IsFileDeleted" method when exception is aroused.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[TestMethod]
		public void IsFileDeletedWhenExceptionArisesTest()
		{
			//Arrange
			var baseUrl = "https://files.legal.comx/remote.php/dav/files/TST_FE_UPLOAD/832/Citations";
			var fileName = "3c9995db-09b4-4d74-8ed5-07d97ab2e97b.pdf";
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			_mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new WebDavException("Invalid"));

			//Act
			var actual = _target.IsFileDeleted("2d87877-8177-4b776-850c-2d0aa027", $"{baseUrl}/{fileName}", baseUrl);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual);
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		#endregion

		#region Test data

		/// <summary>
		/// Gets the citation acknowledgment details.
		/// </summary>
		/// <value>
		/// The citation acknowledgment details.
		/// </value>
		public static ICollection<CitationAcknowledgmentDto> CitationAcknowledgmentDetails => new List<CitationAcknowledgmentDto>()
		{
			new CitationAcknowledgmentDto
			{
				Id = 1,
				UserId = 115467,
				CompanyId = 45,
				UniqueId = "2d87877-8177-4b776-850c-2d0aa027"
			},
			new CitationAcknowledgmentDto
			{
				Id = 3,
				UserId = 115435,
				CompanyId = 5,
				UniqueId = "5daf9eda-5669-66bf-b38e-245b6e6f"
			},
			new CitationAcknowledgmentDto
			{
				Id = 5,
				UserId = 115675,
				CompanyId = 875,
				UniqueId = "778jhhfy-8798-889r-op55e-r5545ggy"
			},
			new CitationAcknowledgmentDto
			{
				Id = 3,
				UserId = 115435,
				CompanyId = 5,
				UniqueId = "5daf9eda-5669-66bf-bx38e-245b6e6f"
			},
			new CitationAcknowledgmentDto
			{
				Id = 9,
				UserId = 134575,
				CompanyId = 75,
				UniqueId = "12kgktr-6543-123t-yu99c-097gft48"
			}
		};

		#endregion

	}
}
