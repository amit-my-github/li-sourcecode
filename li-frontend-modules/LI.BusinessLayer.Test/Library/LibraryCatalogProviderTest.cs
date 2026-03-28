using LI.BusinessLayer.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryCatalogProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogProvider _target;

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
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock library catalog law area repository
        /// </summary>
        private Mock<ILibraryCatalogLawAreaRepository> _mockLibraryCatalogLawAreaRepository;

        /// <summary>
        /// The mock library catalog topic repository
        /// </summary>
        private Mock<ILibraryCatalogTopicRepository> _mockLibraryCatalogTopicRepository;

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
            _mockLibraryCatalogRepository = new Mock<ILibraryCatalogRepository>();
            _mockLibraryCatalogAuthorRepository = new Mock<ILibraryCatalogAuthorRepository>();
            _mockLibraryCatalogInformationRepository = new Mock<ILibraryCatalogInformationRepository>();
            _mockLibraryCatalogLogRepository = new Mock<ILibraryCatalogLogRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockLibraryCatalogKeywordRepository = new Mock<ILibraryCatalogKeywordRepository>();
            _mockLibraryCatalogUrlRepository = new Mock<ILibraryCatalogUrlRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockLibraryCatalogLawAreaRepository = new Mock<ILibraryCatalogLawAreaRepository>();
            _mockLibraryCatalogTopicRepository = new Mock<ILibraryCatalogTopicRepository>();
            _target = new LibraryCatalogProvider(SubSiteCode.LegalIntelligence, new LibraryCatalogUnitOfWork(_mockLibraryCatalogRepository.Object, _mockLibraryCatalogAuthorRepository.Object, _mockLibraryCatalogInformationRepository.Object, _mockLibraryCatalogLogRepository.Object, _mockAppUserRepository.Object, _mockLibraryCatalogKeywordRepository.Object, _mockLibraryCatalogUrlRepository.Object, _mockLibraryCatalogLawAreaRepository.Object, _mockLibraryCatalogTopicRepository.Object), _mockSolrSearcher.Object)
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
        /// Scenario: Test "GetLibraryCatalog" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetLibraryCatalogTest()
        {
            //Arrange
            const long id = 1;
            const int companyId = 2;
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>())).Returns(new LibraryCatalogDTO { Id = 1, DocumentId = "1675432", Title = "test" });
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>
            {
                new LibraryCatalogAuthorDTO {Author = "Pronk, E.C.A."}
            });
            _mockLibraryCatalogKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(new List<LibraryCatalogKeywordDTO>
            {
                new LibraryCatalogKeywordDTO {Keyword = "Keyword-1"},
                new LibraryCatalogKeywordDTO {Keyword = "Keyword-2"}
            });
            _mockLibraryCatalogUrlRepository.Setup(x => x.GetUrls(It.IsAny<long>())).Returns(new List<LibraryCatalogUrlDTO>
            {
                new LibraryCatalogUrlDTO {Url = "http://www.google.com", Title = "Google home"},
                new LibraryCatalogUrlDTO {Url = "http://map.google.com"}
            });
            _mockLibraryCatalogLawAreaRepository.Setup(x => x.GetLawAreas(It.IsAny<long>())).Returns(new List<LibraryCatalogLawAreaDTO>
            {
                new LibraryCatalogLawAreaDTO{ Id = 1, LawArea = "Aanbestedingsrecht" },
                new LibraryCatalogLawAreaDTO{ Id = 2, LawArea = "Bouwrecht" },
                new LibraryCatalogLawAreaDTO{ Id = 3, LawArea = "Algemeen" },
                new LibraryCatalogLawAreaDTO{ Id = 4, LawArea = "Bestuursprocesrecht" },
            });
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<long>())).Returns(new List<LibraryCatalogTopicMappingDTO>
            {
                new LibraryCatalogTopicMappingDTO{ Id = 1, Topic = "Topic1", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 2, Topic = "Topic2", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 3, Topic = "Topic3", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 4, Topic = "Topic4", LibraryCatalogId = 10 },
            });
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetBookCodes(It.IsAny<long>())).Returns(new List<string> { "101", "102" });

            //Act
            var actual = _target.GetLibraryCatalog(id, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("test", actual.Title);
            Assert.AreEqual("1675432", actual.DocumentId);
            Assert.AreEqual(1, actual.Authors.Count);
            Assert.AreEqual(2, actual.Keywords.Count);
            Assert.AreEqual(2, actual.LibraryCatalogUrls.Count);
            Assert.AreEqual(4, actual.LawAreas.Count);
            Assert.AreEqual("Aanbestedingsrecht", actual.LawAreas.ElementAt(0));
            Assert.AreEqual("Bouwrecht", actual.LawAreas.ElementAt(1));
            Assert.AreEqual(4, actual.Topics.Count);
            Assert.AreEqual("Topic1", actual.Topics.ElementAt(0));
            Assert.AreEqual("Topic2", actual.Topics.ElementAt(1));
            Assert.AreEqual("101; 102", actual.BookCode);
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalog" method when catalog is not available.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetLibraryCatalogWhenNoCatalogTest()
        {
            //Arrange
            const long id = 1;
            const int companyId = 2;
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>())).Returns((LibraryCatalogDTO)null);

            //Act
            var actual = _target.GetLibraryCatalog(id, companyId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessible" method.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void IsAccessibleTest()
        {
            //Arrange
            const long id = 1;
            const int companyId = 2;
            _mockLibraryCatalogRepository.Setup(x => x.IsAccessible(It.IsAny<long>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsAccessible(id, companyId);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test Library catalogBook availability none status.
        /// Expectation: Result available status. 
        ///</summary>
        [TestMethod]
        public void LibraryCatalogBookAvailabilityStatusNoneTest()
        {
            //Arrange
            _mockLibraryCatalogInformationRepository.Setup(x => x.TotalBorrowedLibraryCatalogBook(It.IsAny<long>())).Returns(5);
            _mockLibraryCatalogInformationRepository.Setup(x => x.TotalLibraryCatalogBook(It.IsAny<long>())).Returns(5);

            //Act
            var actual = _target.LibraryCatalogBookAvailabilityStatus(It.IsAny<long>());

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test Library catalogBook availability partial status.
        /// Expectation: Result available status. 
        ///</summary>
        [TestMethod]
        public void LibraryCatalogBookAvailabilityStatusPartialTest()
        {
            //Arrange
            _mockLibraryCatalogInformationRepository.Setup(x => x.TotalBorrowedLibraryCatalogBook(It.IsAny<long>())).Returns(5);
            _mockLibraryCatalogInformationRepository.Setup(x => x.TotalLibraryCatalogBook(It.IsAny<long>())).Returns(10);

            //Act
            var actual = _target.LibraryCatalogBookAvailabilityStatus(It.IsAny<long>());

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test Library catalogBook availability full status.
        /// Expectation: Result available status. 
        ///</summary>
        [TestMethod]
        public void LibraryCatalogBookAvailabilityStatusFullTest()
        {
            //Arrange
            _mockLibraryCatalogInformationRepository.Setup(x => x.TotalBorrowedLibraryCatalogBook(It.IsAny<long>())).Returns(15);
            _mockLibraryCatalogInformationRepository.Setup(x => x.TotalLibraryCatalogBook(It.IsAny<long>())).Returns(5);

            //Act
            var actual = _target.LibraryCatalogBookAvailabilityStatus(It.IsAny<long>());

            //Assert
            Assert.IsNotNull(actual);
        }


        /// <summary>
        /// Scenario: Test "GetCatalogInformation" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCatalogInformationTest()
        {
            //Arrange
            const long catalogId = 1;
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetCatalogBookInformation(It.IsAny<long>())).Returns(new List<LibraryCatalogInformationDTO>
            {
                new LibraryCatalogInformationDTO
                {
                    Id = 1,
                    PlaceCode = "123",
                    Material = "CD-ROM",
                    Location = "L1"
                }
            });

            //Act
            var actual = _target.GetCatalogInformation(catalogId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalogCoverImage" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetLibraryCatalogCoverImageTest()
        {
            //Arrange
            const long id = 1;
            const string imageName = "testImage.png";
            _mockLibraryCatalogRepository.Setup(x => x.GetCatalogDocumentCoverImageByCatalogId(It.IsAny<long>())).Returns(imageName);

            //Act
            var actual = _target.GetCatalogDocumentCoverImage(id);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(imageName, actual);
        }

        /// <summary>
        /// Scenario: Test method to get document associated catalog identifiers with invalid request.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetDocumentAssociatedCatalogIdsWithoutAnyDocumentsTest()
        {
            //Arrange
            const int companyId = 729;
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetDocumentAssociatedCatalogIds(null, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get document associated catalog identifiers.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetDocumentAssociatedCatalogIdsTest()
        {
            //Arrange
            var documentIds = new List<string> { "1001", "1002" };
            const int companyId = 729;
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new Dictionary<string, long> { { "1001", 45254 }, { "1002", 45255 } });

            //Act
            var actual = _target.GetDocumentAssociatedCatalogIds(documentIds, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(documentIds.Count, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get catalog cover image files name when request has some documents which is unauthorized.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCoverImageFilesNameByDocumentIdsWhenThereAreUnauthorizedDocumentsExistTest()
        {
            //Arrange
            var request = new DeleteCatalogsRequest { UserId = 114907 };
            request.DocumentIds.AddRange(new List<string> { "1001", "2001", "3001" });
            const string expectedFileName = "16d61b7f-12c4-4980-9002-e29cc6409d0f.jpg";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockLibraryCatalogRepository.Setup(x => x.GetCoverImageFilesNameByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new List<string> { "16d61b7f-12c4-4980-9002-e29cc6409d0f.jpg" });

            //Act
            var actual = _target.GetCoverImageFilesNameByDocumentIds(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(expectedFileName, actual.FirstOrDefault());
            _mockAppUserRepository.Verify(x => x.GetCompanyId(It.IsAny<int>()), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.GetCoverImageFilesNameByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get catalog cover image files name.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCoverImageFilesNameByDocumentIdsTest()
        {
            //Arrange
            var request = new DeleteCatalogsRequest { UserId = 114907 };
            request.DocumentIds.AddRange(new List<string> { "1001", "2001", "3001" });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(729);
            _mockLibraryCatalogRepository.Setup(x => x.GetCoverImageFilesNameByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<int>())).Returns(new List<string> { "1001", null, "3001" });

            //Act
            var actual = _target.GetCoverImageFilesNameByDocumentIds(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(request.DocumentIds.Count, actual.Count);
            _mockAppUserRepository.Verify(x => x.GetCompanyId(It.IsAny<int>()), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.GetCoverImageFilesNameByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for testing Get library catalog details method.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetLibraryCatalogDetailsTest()
        {
            //Arrange
            var requestData = new LibraryCatalogExportRequest
            {
                UserId = 12,
                CompanyId = 2,
                SearchText = "Catalog"
            };
            requestData.Filters.AddRange(new List<string> { "Publisher:Kluwer", "LawArea:Arbeids/Sociaal Recht" });

            var authors = new List<LibraryCatalogAuthorDTO>();
            var author1 = new LibraryCatalogAuthorDTO { Author = "test1" };
            var author2 = new LibraryCatalogAuthorDTO { Author = "test2" };
            authors.Add(author1);
            authors.Add(author2);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySolrResult);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogDetails(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(LibraryCatalogDetails);
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(authors);

            //Act
            var actual = _target.GetLibraryCatalogDetails(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("Test", actual.ElementAt(0).Title);
            Assert.AreEqual("Kluwer", actual.ElementAt(0).Publisher);
            Assert.AreEqual("Book", actual.ElementAt(0).DocumentType);
            Assert.AreEqual("1234lk", actual.ElementAt(0).Isbn);
            Assert.AreEqual("11", actual.ElementAt(0).BookCode);
            Assert.AreEqual("L1", actual.ElementAt(0).Location);
            Assert.AreEqual("ABA Publishing", actual.ElementAt(0).OtherPublisher);
            Assert.AreEqual("Test", actual.ElementAt(0).SeriesName);
            Assert.AreEqual("A123", actual.ElementAt(0).SeriesNumber);
            Assert.AreEqual("Amsterdam", actual.ElementAt(0).Place);
            Assert.AreEqual("P246", actual.ElementAt(0).PlaceCode);
            Assert.AreEqual("Library catalog user", actual.ElementAt(0).UserName);
            Assert.AreEqual(false, actual.ElementAt(0).Depot);
        }

        /// <summary>
        /// Scenario: Test "GetUserDataForAutoFillBookCode" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetUserDataForAutoFillBookCodeTest()
        {
            //Arrange
            const int userId = 2;
            _mockAppUserRepository.Setup(x => x.GetAutoFillBookCodeSettings(It.IsAny<int>())).Returns(AutoFillBookCodeSettings);

            //Act
            var actual = _target.GetIsAllowToAutoGenerateBookCode(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserDataForAutoFillBookCode" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetUserDataAutoFillBookCodeTest()
        {
            //Arrange
            const int userId = 2;
            _mockAppUserRepository.Setup(x => x.GetAutoFillBookCodeSettings(It.IsAny<int>())).Returns(AutoFillBookCodeSetting);

            //Act
            var actual = _target.GetIsAllowToAutoGenerateBookCode(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalogDocumentId" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetLibraryCatalogDocumentIdTest()
        {
            //Arrange
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetLibraryCatalogDocumentIdsByBookCode(It.IsAny<string>(), It.IsAny<int>())).Returns(new List<string> { "14526841", "14526842" });

            //Act
            var actual = _target.GetLibraryCatalogDocumentIds("B001", 729);

            //Assert
            Assert.IsNotNull(actual);
            _mockLibraryCatalogInformationRepository.Verify(x => x.GetLibraryCatalogDocumentIdsByBookCode(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalogCoverDetail" method to get catalog cover image information based on document identifier only.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCatalogDetailsWithoutDocumentIdTest()
        {
            //Arrange            
            const int companyId = 729;
            const string documentId = "";

            //Act
            var actual = _target.GetLibraryCatalogCoverDetail(documentId, companyId);

            //Assert
            Assert.IsNull(actual);
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogCoverDetail(It.IsAny<string>(), It.IsAny<int?>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalogCoverDetail" method when requested catalog not found in company.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCatalogDetailsNullTest()
        {
            //Arrange
            const int companyId = 1;
            const string documentId = "9223954";
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogCoverDetail(documentId, companyId)).Returns((LibraryCatalogDTO)null);

            //Act
            var actual = _target.GetLibraryCatalogCoverDetail(documentId, companyId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalogCoverDetail" method catalog document found in company records.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCatalogDetailsTest()
        {
            //Arrange
            const int companyId = 1;
            const string documentId = "9223954";
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogCoverDetail(documentId, companyId)).Returns(new LibraryCatalogDTO { CoverImageFile = "xyz.jpeg", Publisher = "SDU" });

            //Act
            var actual = _target.GetLibraryCatalogCoverDetail(documentId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("SDU", actual.Publisher, "Publisher name should be same");
            Assert.AreEqual("xyz.jpeg", actual.CoverImageFile, "Publisher name should be same");
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalogCoverDetail" method to get catalog cover image information based on document identifier only (To display thumbnail image of library catalog in alert email).
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetCatalogDetailsWithOnlyDocumentIdTest()
        {
            //Arrange            
            const string documentId = "9223954";
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogCoverDetail(documentId, null)).Returns(new LibraryCatalogDTO { CoverImageFile = "xyz.jpeg", Publisher = "SDU" });

            //Act
            var actual = _target.GetLibraryCatalogCoverDetail(documentId, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("SDU", actual.Publisher, "Publisher name should be same");
            Assert.AreEqual("xyz.jpeg", actual.CoverImageFile, "Publisher name should be same");
        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalog" method.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetCatalogNullableTest()
        {

            //Act
            var actual = _target.GetLibraryCatalog(null);

            //Assert
            Assert.IsNull(actual);
        }


        /// <summary>
        /// Scenario: Test "GetLibraryCatalog" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void GetLibraryCatalog1Test()
        {
            //Arrange
            var request = new LibraryCatalogExistingRequest { Title = "Parlementaire geschiedenis van Boek 8 BW", Isbn = "978-90-8974-329-9", Publisher = "Kluwer", CompanyId = 1 };
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalog(request.Title, request.Isbn, request.Publisher, request.CompanyId, request.BibisCode)).Returns(LibraryCatalogDetails.ElementAtOrDefault(0));

            //Act
            var actual = _target.GetLibraryCatalog(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Kluwer", actual.Publisher, "Publisher name should be same");

        }

        /// <summary>
        /// Scenario: Test "GetLibraryCatalog" method.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void GetLibraryCatalogNullTest()
        {
            //Arrange
            var request = new LibraryCatalogExistingRequest { Title = "Parlementaire geschiedenis van Boek 8 BW", Isbn = "978-90-8974-329-9", Publisher = "Kluwer", CompanyId = 1 };
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalog(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>())).Returns((LibraryCatalogDTO)null);

            //Act
            var actual = _target.GetLibraryCatalog(request);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library solr result.
        /// </summary>
        /// <value>
        /// The library solr result.
        /// </value>
        private static SolrResult LibrarySolrResult
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 2,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "1234567")
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <value>
        /// The library catalog details.
        /// </value>
        private static ICollection<LibraryCatalogDTO> LibraryCatalogDetails
        {
            get
            {
                return new List<LibraryCatalogDTO>
                {
                    new LibraryCatalogDTO
                    {
                        Title = "Test",
                        Publisher = "Kluwer",
                        DocumentType = "Book",
                        Isbn = "1234lk",
                        PublicationDate = DateTime.Now,
                        DocumentId = "123",
                        OtherPublisher = "ABA Publishing",
                        SeriesName = "Test",
                        SeriesNumber = "A123",
                        LibraryCatalogInformation = new LibraryCatalogInformationDTO
                        {
                            BorrowedOn = DateTime.Now,
                            BookCode = "11",
                            Location = "L1",
                            BorrowedByUserId = 12,
                            PlaceCode = "P246",
                            Place = "Amsterdam",
                            UserName = "Library catalog user",
                            Depot = false
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the automatic fill book code settings.
        /// </summary>
        /// <value>
        /// The automatic fill book code settings.
        /// </value>
        private static AppUserDTO AutoFillBookCodeSetting => new AppUserDTO
        {
            CompID = 1,
            IsAllowToGenerateAutomaticBookCode = true,
            BookCodeStartValue = 100
        };

        /// <summary>
        /// Gets the automatic fill book code settings.
        /// </summary>
        /// <value>
        /// The automatic fill book code settings.
        /// </value>
        private static AppUserDTO AutoFillBookCodeSettings => new AppUserDTO
        {
            CompID = 1,
            IsAllowToGenerateAutomaticBookCode = false,
            BookCodeStartValue = null
        };

        #endregion

    }
}