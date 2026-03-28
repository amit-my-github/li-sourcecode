using LI.BusinessLayer.Citation;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.IO.Data;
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
	/// Annotated document generator test class
	/// </summary>
	/// <seealso cref="TestBase" />
	[TestClass]
	public class AnnotatedDocumentGeneratorTest : TestBase
	{
		#region Member variables

		/// <summary>
		/// The target
		/// </summary>
		private IAnnotatedDocumentGenerator _target;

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

		/// <summary>
		/// The mock citation acknowledgment highlighted PDF generator
		/// </summary>
		private Mock<IPdfAnnotator> _mockPdfAnnotator;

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
			_mockDossierDocRepository = new Mock<IDossierDocRepository>();
			_mockCitationAcknowledgmentRepository = new Mock<ICitationAcknowledgmentRepository>();
			_mockAppUserRepository = new Mock<IAppUserRepository>();
			_mockDossierRepository = new Mock<IDossierRepository>();
			_mockCompanyRepository = new Mock<ICompanyRepository>();
			var mockCitationAcknowledgmentUnitOfWork = new CitationAcknowledgmentUnitOfWork(_mockDossierDocRepository.Object, _mockCitationAcknowledgmentRepository.Object, _mockAppUserRepository.Object, _mockDossierRepository.Object, _mockCompanyRepository.Object);
			_mockWebDavRequestHandler = new Mock<IWebDavRequestHandler>();
			_mockWebDavRequestHandler.SetupAllProperties();
			_mockPdfAnnotator = new Mock<IPdfAnnotator>();
			_mockPdfAnnotator.SetupAllProperties();
			_mockCitationDocumentCleaner = new Mock<ICitationDocumentCleaner>();
			_mockCitationDocumentCleaner.SetupAllProperties();
			_target = new AnnotatedDocumentGenerator(SubSiteCode.LegalIntelligence, mockCitationAcknowledgmentUnitOfWork, _mockWebDavRequestHandler.Object, _mockPdfAnnotator.Object, _mockCitationDocumentCleaner.Object)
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
		/// Scenario: Test method to test "Upload" method with happy flow
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UploadTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.AprysePDFNetLicense, It.IsAny<string>(), It.IsAny<string>())).Returns("Test");
			var webDavDownloadFileResponse = Task<byte[]>.Factory.StartNew(() => new byte[45678]);
			var webDavFileResponse = Task<bool>.Factory.StartNew(() => true);
			_mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(3);
			_mockWebDavRequestHandler.Setup(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);
			_mockPdfAnnotator.Setup(x => x.GenerateHighlightedTextPdf(It.IsAny<ICollection<Citations>>(), It.IsAny<byte[]>())).Returns(new byte[45678]);
			_mockWebDavRequestHandler.Setup(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavFileResponse);
			_mockWebDavRequestHandler.Setup(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>())).Returns(webDavFileResponse);
			_mockCitationDocumentCleaner.Setup(x => x.IsFileDeleted(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
			_mockCitationAcknowledgmentRepository.Setup(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>())).Verifiable();

			//Act
			var actual = _target.Upload("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations, 115408);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(true, actual);
			_mockWebDavRequestHandler.Verify(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
			_mockWebDavRequestHandler.Verify(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
			_mockWebDavRequestHandler.Verify(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>()), Times.Once);
			_mockCitationAcknowledgmentRepository.Verify(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test "Upload" method when no file is available.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UploadWhenNoFileAvailableTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			var webDavDownloadFileResponse = Task<byte[]>.Factory.StartNew(() => new byte[0]);
			_mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(3);
			_mockWebDavRequestHandler.Setup(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);

			//Act
			var actual = _target.Upload("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations, 115408);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual);
			_mockWebDavRequestHandler.Verify(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
		}

		/// <summary>
		/// Scenario: Test method to test "Upload" method when original file is not deleted.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UploadWhenOriginalFileNotDeletedTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			var webDavDownloadFileResponse = Task<byte[]>.Factory.StartNew(() => new byte[45678]);
			var webDavUploadFileResponse = Task<bool>.Factory.StartNew(() => true);
			_mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(3);
			_mockWebDavRequestHandler.Setup(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);
			_mockPdfAnnotator.Setup(x => x.GenerateHighlightedTextPdf(It.IsAny<ICollection<Citations>>(), It.IsAny<byte[]>())).Returns(new byte[45678]);
			_mockWebDavRequestHandler.Setup(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);
			_mockWebDavRequestHandler.Setup(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);
			_mockCitationDocumentCleaner.Setup(x => x.IsFileDeleted(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);
			_mockCitationAcknowledgmentRepository.Setup(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>())).Verifiable();

			//Act
			var actual = _target.Upload("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations, 115408);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(true, actual);
			_mockWebDavRequestHandler.Verify(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
			_mockWebDavRequestHandler.Verify(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
			_mockWebDavRequestHandler.Verify(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>()), Times.Once);
			_mockCitationAcknowledgmentRepository.Verify(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>()), Times.Never);
		}

		/// <summary>
		/// Scenario: Test method to test "Upload" method with empty unique id.
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "artikel")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.Dossier.Citations.set_Text(System.String)")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		public void UploadWithEmptyUniqueIdTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");

			//Act
			var actual = _target.Upload(string.Empty, Citations, 115408);

			//Assert
			Assert.IsNotNull(actual);
			Assert.IsFalse(actual);
		}

		/// <summary>
		/// Scenario: Test method to test "Upload" method when exception is thrown while uploading file
		/// Expectation: Result should be match with expected result. 
		///</summary>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
		[TestMethod]
		[ExpectedException(typeof(AggregateException))]
		public void UploadExceptionThrownWhileUploadingFileTest()
		{
			//Arrange
			MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
			var webDavDownloadFileResponse = Task<byte[]>.Factory.StartNew(() => new byte[45678]);
			var webDavUploadFileResponse = Task<bool>.Factory.StartNew(() => true);
			var webDavDeleteFileResponse = Task<bool>.Factory.StartNew(() => false);
			_mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(3);
			_mockWebDavRequestHandler.Setup(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDownloadFileResponse);
			_mockPdfAnnotator.Setup(x => x.GenerateHighlightedTextPdf(It.IsAny<ICollection<Citations>>(), It.IsAny<byte[]>())).Returns(new byte[45678]);
			_mockWebDavRequestHandler.Setup(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavUploadFileResponse);
			_mockWebDavRequestHandler.Setup(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>())).Throws(new WebDavException("Invalid"));
			_mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDeleteFileResponse);
			_mockCitationAcknowledgmentRepository.Setup(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>())).Verifiable();

			//Act
			var actual = _target.Upload("abh2345k-dj45-ju98-y88u-28df0ba06b8e", Citations, 115408);

			//Assert
			Assert.IsNotNull(actual);
			Assert.AreEqual(true, actual);
			_mockWebDavRequestHandler.Verify(x => x.DownloadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
			_mockWebDavRequestHandler.Verify(x => x.CreateDirectory(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
			_mockWebDavRequestHandler.Verify(x => x.UploadFile(It.IsAny<WebDavClientConnection>(), It.IsAny<WebDavRequestData>(), It.IsAny<string>()), Times.Once);
			_mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
			_mockCitationAcknowledgmentRepository.Verify(x => x.UpdateOriginalDocumentDeletedOn(It.IsAny<string>()), Times.Never);
		}

		#endregion

		#region Test data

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