using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog helper test class
    /// </summary>
    [TestClass]
    public class LibraryCatalogHelperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogHelper _target;

        /// <summary>
        /// The mock library catalog repository
        /// </summary>
        private Mock<ILibraryCatalogRepository> _mockLibraryCatalogRepository;

        /// <summary>
        /// The mock library catalog author repository
        /// </summary>
        private Mock<ILibraryCatalogAuthorRepository> _mockLibraryCatalogAuthorRepository;

        /// <summary>
        /// The mock library catalog information repository
        /// </summary>
        private Mock<ILibraryCatalogInformationRepository> _mockLibraryCatalogInformationRepository;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock library catalog log repository
        /// </summary>
        private Mock<ILibraryCatalogLogRepository> _mockLibraryCatalogLogRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock library catalog keyword repository
        /// </summary>
        private Mock<ILibraryCatalogKeywordRepository> _mockLibraryCatalogKeywordRepository;

        /// <summary>
        /// The mock library catalog URL repository
        /// </summary>
        private Mock<ILibraryCatalogUrlRepository> _mockLibraryCatalogUrlRepository;

        /// <summary>
        /// The mock library catalog law area repository
        /// </summary>
        private Mock<ILibraryCatalogLawAreaRepository> _mockLibraryCatalogLawAreaRepository;

        /// <summary>
        /// The mock library catalog topic repository
        /// </summary>
        private Mock<ILibraryCatalogTopicRepository> _mockLibraryCatalogTopicRepository;

        /// <summary>
        /// The mock web dav request handler
        /// </summary>
        private Mock<IWebDavRequestHandler> _mockWebDavRequestHandler;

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
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockLibraryCatalogInformationRepository = new Mock<ILibraryCatalogInformationRepository>();
            _mockLibraryCatalogRepository = new Mock<ILibraryCatalogRepository>();
            _mockLibraryCatalogLogRepository = new Mock<ILibraryCatalogLogRepository>();
            _mockLibraryCatalogAuthorRepository = new Mock<ILibraryCatalogAuthorRepository>();
            _mockLibraryCatalogInformationRepository = new Mock<ILibraryCatalogInformationRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockLibraryCatalogKeywordRepository = new Mock<ILibraryCatalogKeywordRepository>();
            _mockLibraryCatalogUrlRepository = new Mock<ILibraryCatalogUrlRepository>();
            _mockLibraryCatalogLawAreaRepository = new Mock<ILibraryCatalogLawAreaRepository>();
            _mockIndexer = new Mock<IIndexer>();
            _mockLibraryCatalogTopicRepository = new Mock<ILibraryCatalogTopicRepository>();
            _mockWebDavRequestHandler = new Mock<IWebDavRequestHandler>();
            _target = new LibraryCatalogHelper(SubSiteCode.LegalIntelligence, new LibraryCatalogUnitOfWork(_mockLibraryCatalogRepository.Object, _mockLibraryCatalogAuthorRepository.Object, _mockLibraryCatalogInformationRepository.Object, _mockLibraryCatalogLogRepository.Object, _mockAppUserRepository.Object, _mockLibraryCatalogKeywordRepository.Object, _mockLibraryCatalogUrlRepository.Object, _mockLibraryCatalogLawAreaRepository.Object, _mockLibraryCatalogTopicRepository.Object), _mockIndexer.Object, _mockWebDavRequestHandler.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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

        #region Methods

        /// <summary>
        /// Scenario: Test the upload document method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void UploadDocumentTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest 
            { 
                Id = 101,
                Title = "Test document", 
                CoverImageFile = "1.png", 
                Action = LibraryCatalogOperation.Add, 
                ActionByUserId = 1, 
                CompanyId = 2,
                Publisher = "Ars Aequi",
                DocumentType = "Boeken",
                BookCode = "10",
                UserEmail = "test@catalog.comx",
                CompanyName = "Test company",
                UniqueId = "08d3ddbf-eac5-4e2e-946e-bc061ef0d42e",
                Edition = "1",
                Isbn = "5444785468924",
                PublicationDate = new DateTime(2019, 12, 23),
                OtherPublisher = "Tjeenk Willink",
                Summary = "test1"
            };
            request.Authors.Add("Pronk, E.C.A.");
            request.Keywords.Add("Keyword-1");
            request.LawAreas.Add("Aanbestedingsrecht");
            request.Topics.Add("BTW");
            
            var response = new LibraryCatalogSaveResponse
            {
                CatalogId = 101,
                AccessCode = "LICATALOG_2_NW",
                DocumentUrl = "https://test.legalintelligence.comx/catalogs/101"
            };
            
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>())).Returns(new LibraryCatalogDTO 
            { 
                Id = 101, 
                DocumentId = "1"
            });
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns("1");
            _mockLibraryCatalogRepository.Setup(x => x.UpdateUploadStatus(It.IsAny<Data.Entity.LibraryCatalog>())).Verifiable();

            //Act
            _target.UploadDocument(response, request);

            //Assert
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>()), Times.Once());
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Once());
            _mockLibraryCatalogRepository.Verify(x => x.UpdateUploadStatus(It.IsAny<Data.Entity.LibraryCatalog>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test the delete file method.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void DeleteFileTest()
        {
            //Arrange
            var webDavDeleteFileResponse = Task<bool>.Factory.StartNew(() => true);
            var request = new RemoveFileRequest { CatalogId = 1, CompanyId = 1, FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" };
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
            _mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDeleteFileResponse);

            //Act
            var actual = _target.DeleteFile(request);

            //Assert
            Assert.IsTrue(actual);
            _mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the delete file method when file location is empty.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void DeleteFileWithEmptyFileLocationTest()
        {
            //Arrange
            var request = new RemoveFileRequest { CatalogId = 1, CompanyId = 1, FileLocation = string.Empty };

            //Act
            var actual = _target.DeleteFile(request);

            //Assert
            Assert.IsFalse(actual);
            _mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test the delete file method.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void DeleteFileFailureTest()
        {
            //Arrange
            var webDavDeleteFileResponse = Task<bool>.Factory.StartNew(() => false);
            var request = new RemoveFileRequest { CatalogId = 1, CompanyId = 1, FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" };
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD");
            _mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Returns(webDavDeleteFileResponse);

            //Act
            var actual = _target.DeleteFile(request);

            //Assert
            Assert.IsFalse(actual);
            _mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the upload document method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void UploadDocumentFailureTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest
            {
                Id = 101,
                Title = "Test document",
                CoverImageFile = "1.png",
                Action = LibraryCatalogOperation.Add,
                ActionByUserId = 1,
                CompanyId = 2,
                Publisher = "Ars Aequi",
                DocumentType = "Boeken",
                BookCode = "10",
                UserEmail = "test@catalog.comx",
                CompanyName = "Test company",
                UniqueId = "08d3ddbf-eac5-4e2e-946e-bc061ef0d42e",
                Edition = "1",
                Isbn = "5444785468924",
                PublicationDate = new DateTime(2019, 12, 23),
                OtherPublisher = "Tjeenk Willink",
                Summary = "test1"
            };
            request.Authors.Add("Pronk, E.C.A.");
            request.Keywords.Add("Keyword-1");
            request.LawAreas.Add("Aanbestedingsrecht");
            request.Topics.Add("BTW");

            var response = new LibraryCatalogSaveResponse
            {
                CatalogId = 101,
                AccessCode = "LICATALOG_2_NW",
                DocumentUrl = "https://test.legalintelligence.comx/catalogs/101"
            };

            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>())).Returns(new LibraryCatalogDTO
            {
                Id = 101
            });
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(string.Empty);

            //Act
            _target.UploadDocument(response, request);

            //Assert
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>()), Times.Once());
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Once());
            _mockLibraryCatalogRepository.Verify(x => x.UpdateUploadStatus(It.IsAny<Data.Entity.LibraryCatalog>()), Times.Never());
        }

        #endregion
    }
}