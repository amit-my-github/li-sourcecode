using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Library;
using LI.BusinessLayer.Library.Request;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using LibraryCatalogInformation = LI.Model.BusinessModel.Library.LibraryCatalogInformation;
using LibraryCatalogUrl = LI.Data.Entity.LibraryCatalogUrl;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog managemerTest
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class LibraryCatalogManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogManager _target;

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
        /// The mock library catalog law area repository
        /// </summary>
        private Mock<ILibraryCatalogLawAreaRepository> _mockLibraryCatalogLawAreaRepository;

        /// <summary>
        /// The mock library catalog topic repository
        /// </summary>
        private Mock<ILibraryCatalogTopicRepository> _mockLibraryCatalogTopicRepository;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock library catalog provider
        /// </summary>
        private Mock<ILibraryCatalogProvider> _mockLibraryCatalogProvider;

        /// <summary>
        /// The mock library catalog helper
        /// </summary>
        private Mock<ILibraryCatalogHelper> _mockLibraryCatalogHelper;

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
            _mockLibraryCatalogTopicRepository = new Mock<ILibraryCatalogTopicRepository>();
            _mockIndexer = new Mock<IIndexer>();
            _mockLibraryCatalogProvider = new Mock<ILibraryCatalogProvider>();
            _mockLibraryCatalogHelper = new Mock<ILibraryCatalogHelper>();
            _target = new LibraryCatalogManager(SubSiteCode.LegalIntelligence, new LibraryCatalogUnitOfWork(_mockLibraryCatalogRepository.Object, _mockLibraryCatalogAuthorRepository.Object, _mockLibraryCatalogInformationRepository.Object, _mockLibraryCatalogLogRepository.Object, _mockAppUserRepository.Object, _mockLibraryCatalogKeywordRepository.Object, _mockLibraryCatalogUrlRepository.Object, _mockLibraryCatalogLawAreaRepository.Object, _mockLibraryCatalogTopicRepository.Object), _mockIndexer.Object, _mockLibraryCatalogProvider.Object, _mockLibraryCatalogHelper.Object)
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
        /// Scenario: Test "Save" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest { Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Add, ActionByUserId = 1, CompanyId = 2 };
            request.Authors.Add("Pronk, E.C.A.");
            _mockLibraryCatalogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalog>())).Returns(10);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>());
            _mockLibraryCatalogAuthorRepository.Setup(x => x.Delete(It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogAuthor>>()));
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveWithEditModeTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Add, ActionByUserId = 1, CompanyId = 2 };
            request.Authors.Add("Pronk, E.C.A.");
            request.Authors.Add("Kampen van, E.K.W.");
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>
            {
                new LibraryCatalogAuthorDTO
                {
                    Author = "Pronk, E.C.A."
                },
                new LibraryCatalogAuthorDTO
                {
                    Author = "Wind de, E."
                }
            });
            _mockLibraryCatalogAuthorRepository.Setup(x => x.Delete(It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogAuthor>>()));
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode and empty author.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveWithEditModeAndEmptyAuthorTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Add, ActionByUserId = 1, CompanyId = 2 };
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>
            {
                new LibraryCatalogAuthorDTO
                {
                    Author = "Pronk, E.C.A."
                },
                new LibraryCatalogAuthorDTO
                {
                    Author = "Wind de, E."
                }
            });
            _mockLibraryCatalogAuthorRepository.Setup(x => x.Delete(It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogAuthor>>()));
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Save" method with null request.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveWithNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode and no access on catalog.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveWithEditModeAndNoAccessOnCatalogTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest { Id = 1, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Add, ActionByUserId = 1, CompanyId = 2 };
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(false);

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Never);
        }


        /// <summary>
        /// Scenario: Test "SaveLibraryCatalogInformation" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCatalogInformationTest()
        {
            //Arrange
            var request = new LibraryCatalogInformationSaveRequest { CatalogId = 10, ModifiedByUserId = 1 };
            request.LibraryCatalogInformation.AddRange(new List<LibraryCatalogInformation>
            {
                new LibraryCatalogInformation
                {
                    Id = 1,
                    PlaceCode = "L1",
                    Material = "Book",
                    Location = "G1.5"
                },
                new LibraryCatalogInformation
                {
                    PlaceCode = "L2",
                    Material = "Book",
                    Location = "G1.6"
                }
            });

            _mockLibraryCatalogInformationRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Update(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Add(It.IsAny<Data.Entity.LibraryCatalogInformation>()));

            //Act
            var actual = _target.SaveLibraryCatalogInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "SaveLibraryCatalogInformation" method when no data.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCatalogInformationWhenNoDataTest()
        {
            //Arrange
            var request = new LibraryCatalogInformationSaveRequest { CatalogId = 10, ModifiedByUserId = 1 };

            _mockLibraryCatalogInformationRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<ICollection<long>>()));

            //Act
            var actual = _target.SaveLibraryCatalogInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "SaveLibraryCatalogInformation" method when null request.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCatalogInformationWhenNullRequestTest()
        {
            //Act
            var actual = _target.SaveLibraryCatalogInformation(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode and empty author.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithEditModeUpdateExistingKeywordAndUrlRecordsTest()
        {
            //Arrange
            ICollection<LibraryCatalogKeyword> newKeywords = null;
            ICollection<LibraryCatalogUrl> newUrls = null;
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Update, ActionByUserId = 1, CompanyId = 2 };
            request.Keywords.AddRange(new List<string> { "Keyword-1", "Keyword-2", "Keyword-3", "Keyword-5", "Keyword-6" });
            request.LibraryCatalogUrls.AddRange(new List<Model.BusinessModel.Library.LibraryCatalogUrl>
            {
                new Model.BusinessModel.Library.LibraryCatalogUrl{Url = "https://map.google.com", Title = "Google Map"},
                new Model.BusinessModel.Library.LibraryCatalogUrl{Url = "https://dev.google.com", Title = "Google Dev"},
                new Model.BusinessModel.Library.LibraryCatalogUrl()
            });
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>());
            _mockLibraryCatalogKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(new List<LibraryCatalogKeywordDTO>
            {
                new LibraryCatalogKeywordDTO{Id = 1, Keyword = "Keyword-1", LibraryCatalogId = 10},
                new LibraryCatalogKeywordDTO{Id = 2, Keyword = "Keyword-2", LibraryCatalogId = 10},
                new LibraryCatalogKeywordDTO{Id = 3, Keyword = "Keyword-3", LibraryCatalogId = 10},
                new LibraryCatalogKeywordDTO{Id = 4, Keyword = "Keyword-4", LibraryCatalogId = 10}
            });
            _mockLibraryCatalogUrlRepository.Setup(x => x.GetUrls(It.IsAny<long>())).Returns(new List<LibraryCatalogUrlDTO>
            {
                new LibraryCatalogUrlDTO{Id = 1, Title = "Google Map", Url = "https://map.google.com", LibraryCatalogId = 10},
                new LibraryCatalogUrlDTO{Id = 2, Title = "Google Drive", Url = "https://drive.google.com", LibraryCatalogId = 10}
            });
            _mockLibraryCatalogKeywordRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogKeyword>>())).Callback((ICollection<LibraryCatalogKeyword> keywords) => { newKeywords = keywords; });
            _mockLibraryCatalogUrlRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogUrl>>())).Callback((ICollection<LibraryCatalogUrl> urls) => { newUrls = urls; });
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.GetKeywords(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.Delete(new List<long> { 4 }), Times.Once);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogKeyword>>()), Times.Once);
            Assert.IsNotNull(newKeywords);
            Assert.AreEqual(2, newKeywords.Count);
            _mockLibraryCatalogUrlRepository.Verify(x => x.Delete(new List<long> { 2 }), Times.Once);
            _mockLibraryCatalogUrlRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogUrl>>()), Times.Once);
            Assert.IsNotNull(newUrls);
            Assert.AreEqual(1, newUrls.Count);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode and empty author.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithEditModeRemoveAllKeywordsAndUrlDataTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Update, ActionByUserId = 1, CompanyId = 2 };
            request.Keywords.Clear();
            request.LibraryCatalogUrls.Clear();
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>());
            _mockLibraryCatalogKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(new List<LibraryCatalogKeywordDTO>
            {
                new LibraryCatalogKeywordDTO{Id = 1, Keyword = "Keyword-1", LibraryCatalogId = 10},
                new LibraryCatalogKeywordDTO{Id = 2, Keyword = "Keyword-2", LibraryCatalogId = 10},
                new LibraryCatalogKeywordDTO{Id = 3, Keyword = "Keyword-3", LibraryCatalogId = 10},
                new LibraryCatalogKeywordDTO{Id = 4, Keyword = "Keyword-4", LibraryCatalogId = 10}
            });
            _mockLibraryCatalogUrlRepository.Setup(x => x.GetUrls(It.IsAny<long>())).Returns(new List<LibraryCatalogUrlDTO>
            {
                new LibraryCatalogUrlDTO{Id = 1, Title = "Google Map", Url = "https://map.google.com", LibraryCatalogId = 10},
                new LibraryCatalogUrlDTO{Id = 2, Title = "Google Drive", Url = "https://drive.google.com", LibraryCatalogId = 10}
            });
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.GetKeywords(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.Delete(new List<long> { 1, 2, 3, 4 }), Times.Once);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogKeyword>>()), Times.Never);
            _mockLibraryCatalogUrlRepository.Verify(x => x.Delete(new List<long> { 1, 2 }), Times.Once);
            _mockLibraryCatalogUrlRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogUrl>>()), Times.Never);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode and empty author.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithEditModeWhenNoDataExistInDatabaseTest()
        {
            //Arrange
            ICollection<LibraryCatalogKeyword> newKeywords = null;
            ICollection<LibraryCatalogUrl> newUrls = null;
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Update, ActionByUserId = 1, CompanyId = 2 };
            request.Keywords.AddRange(new List<string> { "Keyword-1", "Keyword-2", "Keyword-3", "Keyword-4", "Keyword-5" });
            request.LibraryCatalogUrls.AddRange(new List<Model.BusinessModel.Library.LibraryCatalogUrl>
            {
                new Model.BusinessModel.Library.LibraryCatalogUrl{Url = "https://map.google.com", Title = "Google Map"},
                new Model.BusinessModel.Library.LibraryCatalogUrl{Url = "https://dev.google.com", Title = "Google Dev"}
            });
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>());
            _mockLibraryCatalogKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(new List<LibraryCatalogKeywordDTO>());
            _mockLibraryCatalogUrlRepository.Setup(x => x.GetUrls(It.IsAny<long>())).Returns(new List<LibraryCatalogUrlDTO>());
            _mockLibraryCatalogKeywordRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogKeyword>>())).Callback((ICollection<LibraryCatalogKeyword> keywords) => { newKeywords = keywords; });
            _mockLibraryCatalogUrlRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogUrl>>())).Callback((ICollection<LibraryCatalogUrl> urls) => { newUrls = urls; });
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.GetKeywords(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Never);
            _mockLibraryCatalogKeywordRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogKeyword>>()), Times.Once);
            Assert.IsNotNull(newKeywords);
            Assert.AreEqual(5, newKeywords.Count);
            _mockLibraryCatalogUrlRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Never);
            _mockLibraryCatalogUrlRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogUrl>>()), Times.Once);
            Assert.IsNotNull(newUrls);
            Assert.AreEqual(2, newUrls.Count);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "SaveLibraryCatalogInformation" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCatalogInformationForAutoGenerationOfBookCodeTest()
        {
            //Arrange
            var request = new LibraryCatalogInformationSaveRequest { CatalogId = 10, ModifiedByUserId = 1 };
            request.LibraryCatalogInformation.AddRange(new List<LibraryCatalogInformation>
            {
                new LibraryCatalogInformation
                {
                    Id = 1,
                    PlaceCode = "L1",
                    Material = "Book",
                    Location = "G1.5"
                },
                new LibraryCatalogInformation
                {
                    PlaceCode = "L2",
                    Material = "Book",
                    Location = "G1.6"
                }
            });

            _mockLibraryCatalogInformationRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Update(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Add(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockAppUserRepository.Setup(x => x.GetAutoFillBookCodeSettings(It.IsAny<int>())).Returns(AutoFillBookCodeSettings);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogsIds(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<long> { 5, 10 });
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetMaximumBookCode(It.IsAny<int>())).Returns(101);

            //Act
            var actual = _target.SaveLibraryCatalogInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "SaveLibraryCatalogInformation" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCatalogInformationForNoAutoGenerationOfBookCodeTest()
        {
            //Arrange
            var request = new LibraryCatalogInformationSaveRequest { CatalogId = 10, ModifiedByUserId = 1 };
            request.LibraryCatalogInformation.AddRange(new List<LibraryCatalogInformation>
            {
                new LibraryCatalogInformation
                {
                    Id = 1,
                    BookCode = "10",
                    PlaceCode = "L1",
                    Material = "Book",
                    Location = "G1.5"
                },
                new LibraryCatalogInformation
                {
                    PlaceCode = "L2",
                    Material = "Book",
                    Location = "G1.6",
                    BookCode = "11"
                }
            });

            _mockLibraryCatalogInformationRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Update(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Add(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockAppUserRepository.Setup(x => x.GetAutoFillBookCodeSettings(It.IsAny<int>())).Returns(AutoFillBookCodeSetting);

            //Act
            var actual = _target.SaveLibraryCatalogInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            _mockLibraryCatalogInformationRepository.Verify(x => x.GetMaximumBookCode(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "SaveLibraryCatalogInformation" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SaveLibraryCatalogInformationForMinimumBookCodeTest()
        {
            //Arrange
            var request = new LibraryCatalogInformationSaveRequest { CatalogId = 10, ModifiedByUserId = 1 };
            request.LibraryCatalogInformation.AddRange(new List<LibraryCatalogInformation>
            {
                new LibraryCatalogInformation
                {
                    Id = 1,
                    BookCode = "10",
                    PlaceCode = "L1",
                    Material = "Book",
                    Location = "G1.5"
                },
                new LibraryCatalogInformation
                {
                    PlaceCode = "L2",
                    Material = "Book",
                    Location = "G1.6",
                    BookCode = "11"
                }
            });

            _mockLibraryCatalogInformationRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Update(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Add(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockAppUserRepository.Setup(x => x.GetAutoFillBookCodeSettings(It.IsAny<int>())).Returns(AutoFillBookCodeSettings);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogsIds(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<long> { 5, 10 });
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetMaximumBookCode(It.IsAny<int>())).Returns(99);

            //Act
            var actual = _target.SaveLibraryCatalogInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "SaveLibraryCatalogInformation" method.
        /// Expectation: Result should be success status.
        ///</summary>
        [TestMethod]

        public void SaveLibraryCatalogInformationForBookCodeTest()
        {
            //Arrange
            var request = new LibraryCatalogInformationSaveRequest { CatalogId = 10, ModifiedByUserId = 1 };
            request.LibraryCatalogInformation.AddRange(new List<LibraryCatalogInformation>
            {
                new LibraryCatalogInformation
                {
                    Id = 1,
                    BookCode = "10",
                    PlaceCode = "L1",
                    Material = "Book",
                    Location = "G1.5"
                },
                new LibraryCatalogInformation
                {
                    PlaceCode = "L2",
                    Material = "Book",
                    Location = "G1.6",
                    BookCode = "11"
                }
            });

            _mockLibraryCatalogInformationRepository.Setup(x => x.Delete(It.IsAny<long>(), It.IsAny<ICollection<long>>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Update(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockLibraryCatalogInformationRepository.Setup(x => x.Add(It.IsAny<Data.Entity.LibraryCatalogInformation>()));
            _mockAppUserRepository.Setup(x => x.GetAutoFillBookCodeSettings(It.IsAny<int>())).Returns(AutoFillBookCodeSettings);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogsIds(It.IsAny<long>(), It.IsAny<int>())).Returns(new List<long> { 5, 10 });
            _mockLibraryCatalogInformationRepository.Setup(x => x.GetMaximumBookCode(It.IsAny<int>())).Returns(0);

            //Act
            var actual = _target.SaveLibraryCatalogInformation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithEditModeWithLawAreasAndTopicsTest()
        {
            //Arrange
            ICollection<LibraryCatalogLawArea> newLawAreas = null;
            ICollection<LibraryCatalogTopicMapping> newTopics = null;
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Update, ActionByUserId = 1, CompanyId = 2 };
            request.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" });
            request.Topics.AddRange(new List<string> { "Topic1", "Topic5" });
            _mockLibraryCatalogLawAreaRepository.Setup(x => x.GetLawAreas(It.IsAny<long>())).Returns(new List<LibraryCatalogLawAreaDTO>
            {
                new LibraryCatalogLawAreaDTO{ Id = 1, LawArea = "Aanbestedingsrecht", LibraryCatalogId = 10 },
                new LibraryCatalogLawAreaDTO{ Id = 2, LawArea = "Bouwrecht", LibraryCatalogId = 10 },
                new LibraryCatalogLawAreaDTO{ Id = 3, LawArea = "Algemeen", LibraryCatalogId = 10 },
                new LibraryCatalogLawAreaDTO{ Id = 4, LawArea = "Bestuursprocesrecht", LibraryCatalogId = 10 },
            });
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<long>())).Returns(new List<LibraryCatalogTopicMappingDTO>
            {
                new LibraryCatalogTopicMappingDTO{ Id = 1, Topic = "Topic1", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 2, Topic = "Topic2", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 3, Topic = "Topic3", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 4, Topic = "Topic4", LibraryCatalogId = 10 },
            });
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>());
            _mockLibraryCatalogKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(new List<LibraryCatalogKeywordDTO>());
            _mockLibraryCatalogUrlRepository.Setup(x => x.GetUrls(It.IsAny<long>())).Returns(new List<LibraryCatalogUrlDTO>());
            _mockLibraryCatalogLawAreaRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogLawArea>>())).Callback((ICollection<LibraryCatalogLawArea> lawAreas) => { newLawAreas = lawAreas; });
            _mockLibraryCatalogTopicRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogTopicMapping>>())).Callback((ICollection<LibraryCatalogTopicMapping> topics) => { newTopics = topics; });
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.GetLawAreas(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.Delete(new List<long> { 4 }), Times.Once);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogLawArea>>()), Times.Once);
            Assert.IsNotNull(newLawAreas);
            Assert.AreEqual(2, newLawAreas.Count);
            Assert.AreEqual("Bank- en effectenrecht", newLawAreas.ElementAt(0).LawArea);
            Assert.AreEqual("Arbeidsrecht", newLawAreas.ElementAt(1).LawArea);
            _mockLibraryCatalogTopicRepository.Verify(x => x.GetTopics(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Delete(new List<long> { 2, 3, 4 }), Times.Once);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogTopicMapping>>()), Times.Once);
            Assert.IsNotNull(newTopics);
            Assert.AreEqual(1, newTopics.Count);
            Assert.AreEqual("Topic5", newTopics.ElementAt(0).Topic);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithEditModeRemoveAllLawAreasAndTopicsTest()
        {
            //Arrange
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Update, ActionByUserId = 1, CompanyId = 2 };
            request.LawAreas.Clear();
            request.Topics.Clear();
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>());
            _mockLibraryCatalogKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(new List<LibraryCatalogKeywordDTO>());
            _mockLibraryCatalogUrlRepository.Setup(x => x.GetUrls(It.IsAny<long>())).Returns(new List<LibraryCatalogUrlDTO>());
            _mockLibraryCatalogLawAreaRepository.Setup(x => x.GetLawAreas(It.IsAny<long>())).Returns(new List<LibraryCatalogLawAreaDTO>
            {
                new LibraryCatalogLawAreaDTO{ Id = 1, LawArea = "Aanbestedingsrecht", LibraryCatalogId = 10 },
                new LibraryCatalogLawAreaDTO{ Id = 2, LawArea = "Bouwrecht", LibraryCatalogId = 10 },
                new LibraryCatalogLawAreaDTO{ Id = 3, LawArea = "Algemeen", LibraryCatalogId = 10 },
                new LibraryCatalogLawAreaDTO{ Id = 4, LawArea = "Bestuursprocesrecht", LibraryCatalogId = 10 },
            });
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<long>())).Returns(new List<LibraryCatalogTopicMappingDTO>
            {
                new LibraryCatalogTopicMappingDTO{ Id = 1, Topic = "Topic1", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 2, Topic = "Topic2", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 3, Topic = "Topic3", LibraryCatalogId = 10 },
                new LibraryCatalogTopicMappingDTO{ Id = 4, Topic = "Topic4", LibraryCatalogId = 10 },
            });
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.GetLawAreas(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.Delete(new List<long> { 1, 2, 3, 4 }), Times.Once);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogLawArea>>()), Times.Never);
            _mockLibraryCatalogTopicRepository.Verify(x => x.GetTopics(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Delete(new List<long> { 1, 2, 3, 4 }), Times.Once);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogTopicMapping>>()), Times.Never);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Save" method with edit mode.
        /// Expectation: Result should be success status.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithEditModeWhenNoDataExistForLawAreaAndTopicInDatabaseForCatalogTest()
        {
            //Arrange
            ICollection<LibraryCatalogLawArea> newLawAreas = null;
            ICollection<LibraryCatalogTopicMapping> newTopics = null;
            var request = new LibraryCatalogSaveRequest { Id = 10, Title = "test", CoverImageFile = "1.png", Action = LibraryCatalogOperation.Update, ActionByUserId = 1, CompanyId = 2 };
            request.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht", "Algemeen", "Bank- en effectenrecht", "Arbeidsrecht" });
            request.Topics.AddRange(new List<string> { "Topic1", "Topic5" });
            _mockLibraryCatalogRepository.Setup(x => x.Update(It.IsAny<LibraryCatalog>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.UpdateCoverImage(It.IsAny<LibraryCatalog>()));
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>()));
            _mockLibraryCatalogAuthorRepository.Setup(x => x.GetAuthors(It.IsAny<long>())).Returns(new List<LibraryCatalogAuthorDTO>());
            _mockLibraryCatalogKeywordRepository.Setup(x => x.GetKeywords(It.IsAny<long>())).Returns(new List<LibraryCatalogKeywordDTO>());
            _mockLibraryCatalogUrlRepository.Setup(x => x.GetUrls(It.IsAny<long>())).Returns(new List<LibraryCatalogUrlDTO>());
            _mockLibraryCatalogLawAreaRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogLawArea>>())).Callback((ICollection<LibraryCatalogLawArea> lawAreas) => { newLawAreas = lawAreas; });
            _mockLibraryCatalogTopicRepository.Setup(x => x.Add(It.IsAny<ICollection<LibraryCatalogTopicMapping>>())).Callback((ICollection<LibraryCatalogTopicMapping> topics) => { newTopics = topics; });
            _mockLibraryCatalogHelper.Setup(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>())).Verifiable();

            //Act
            var actual = _target.Save(request);

            //Assert
            Assert.AreEqual("LICATALOG_2_NW", actual.AccessCode);
            Assert.AreEqual("https://test.legalintelligence.com/catalogs/10", actual.DocumentUrl);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.GetLawAreas(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Never);
            _mockLibraryCatalogLawAreaRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogLawArea>>()), Times.Once);
            Assert.IsNotNull(newLawAreas);
            Assert.AreEqual(5, newLawAreas.Count);
            Assert.AreEqual("Aanbestedingsrecht", newLawAreas.ElementAt(0).LawArea);
            Assert.AreEqual("Bouwrecht", newLawAreas.ElementAt(1).LawArea);
            _mockLibraryCatalogTopicRepository.Verify(x => x.GetTopics(It.IsAny<long>()), Times.Once);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Delete(It.IsAny<ICollection<long>>()), Times.Never);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Add(It.IsAny<ICollection<LibraryCatalogTopicMapping>>()), Times.Once);
            Assert.IsNotNull(newTopics);
            Assert.AreEqual(2, newTopics.Count);
            Assert.AreEqual("Topic1", newTopics.ElementAt(0).Topic);
            Assert.AreEqual("Topic5", newTopics.ElementAt(1).Topic);
            _mockLibraryCatalogHelper.Verify(x => x.UploadDocument(It.IsAny<LibraryCatalogSaveResponse>(), It.IsAny<LibraryCatalogSaveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the delete catalogs.
        /// Expectation: Result should not null and match with expectations.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            var request = new DeleteCatalogsRequest { UserId = 114907 };
            const int companyId = 729;
            request.DocumentIds.AddRange(new List<string> { "1" });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogDetailsByDocumentId(It.IsAny<string>(), It.IsAny<int>())).Returns(new LibraryCatalogDTO { Id = 1, FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" });
            _mockLibraryCatalogHelper.Setup(x => x.DeleteFile(It.IsAny<RemoveFileRequest>())).Returns(true);
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(ResponseStatus.Success);

            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual("1", actual.ElementAt(0));
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogDetailsByDocumentId(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
            _mockLibraryCatalogHelper.Verify(x => x.DeleteFile(It.IsAny<RemoveFileRequest>()), Times.Once);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the delete catalogs method when it throws exception.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void DeleteWhenExceptionTest()
        {
            //Arrange
            var request = new DeleteCatalogsRequest { UserId = 114907 };
            const int companyId = 729;
            request.DocumentIds.AddRange(new List<string> { "1", "2" });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogDetailsByDocumentId(It.IsAny<string>(), It.IsAny<int>())).Returns(new LibraryCatalogDTO { Id = 1, FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" });
            _mockLibraryCatalogHelper.SetupSequence(x => x.DeleteFile(It.IsAny<RemoveFileRequest>())).Returns(true).Throws(new AggregateException());
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(ResponseStatus.Failure);

            //Act
            var actual = _target.Delete(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogDetailsByDocumentId(It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(2));
            _mockLibraryCatalogHelper.Verify(x => x.DeleteFile(It.IsAny<RemoveFileRequest>()), Times.Exactly(2));
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<ICollection<string>>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the remove catalog documents method.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void RemoveCatalogDocumentsTest()
        {
            //Arrange
            var request = new DeleteCatalogsRequest { UserId = 114907 };
            const int companyId = 729;
            request.DocumentIds.AddRange(new List<string> { "1" });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(companyId);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogDetailsByDocumentId(It.IsAny<string>(), It.IsAny<int>())).Returns(new LibraryCatalogDTO { Id = 1, FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" });
            _mockLibraryCatalogRepository.Setup(x => x.DeleteByDocumentId(It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            _mockLibraryCatalogLogRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogLog>())).Verifiable();

            //Act
            _target.RemoveCatalogDocuments(request);

            //Assert
            _mockLibraryCatalogRepository.Verify(x => x.GetLibraryCatalogDetailsByDocumentId(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.DeleteByDocumentId(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
            _mockLibraryCatalogLogRepository.Verify(x => x.Add(It.IsAny<LibraryCatalogLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the remove file method.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void RemoveFileTest()
        {
            //Arrange
            var request = new RemoveFileRequest { CatalogId = 1, CompanyId = 1, FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" };
            _mockLibraryCatalogHelper.Setup(x => x.DeleteFile(It.IsAny<RemoveFileRequest>())).Returns(true);
            _mockLibraryCatalogRepository.Setup(x => x.RemoveFile(It.IsAny<LibraryCatalog>())).Verifiable();

            //Act
            var actual = _target.RemoveFile(request);

            //Assert
            Assert.IsTrue(actual);
            _mockLibraryCatalogHelper.Verify(x => x.DeleteFile(It.IsAny<RemoveFileRequest>()), Times.Once);
            _mockLibraryCatalogRepository.Verify(x => x.RemoveFile(It.IsAny<LibraryCatalog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the remove file method when file location is empty.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void RemoveFileWithEmptyFileLocationTest()
        {
            //Arrange
            var request = new RemoveFileRequest { CatalogId = 1, CompanyId = 1, FileLocation = string.Empty };

            //Act
            var actual = _target.RemoveFile(request);

            //Assert
            Assert.IsFalse(actual);
            _mockLibraryCatalogHelper.Verify(x => x.DeleteFile(It.IsAny<RemoveFileRequest>()), Times.Never);
            _mockLibraryCatalogRepository.Verify(x => x.RemoveFile(It.IsAny<LibraryCatalog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test the remove file method when it throws exception.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(AggregateException))]
        public void RemoveFileWhenExceptionTest()
        {
            //Arrange
            var request = new RemoveFileRequest { CatalogId = 1, CompanyId = 1, FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf" };
            _mockLibraryCatalogHelper.Setup(x => x.DeleteFile(It.IsAny<RemoveFileRequest>())).Throws(new AggregateException());

            //Act
            var actual = _target.RemoveFile(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockLibraryCatalogRepository.Verify(x => x.RemoveFile(It.IsAny<LibraryCatalog>()), Times.Never);
            _mockLibraryCatalogHelper.Verify(x => x.DeleteFile(It.IsAny<RemoveFileRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test the SendCrabRequest method.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void SendCrabRequestTest()
        {
            //Arrange
            var request = new LibraryCatalogCrabRequest { CatalogId = 101, CompanyId = 729, UserId = 11, CompanyName = "Test company", UserEmail = "test@catalog.comx" };
            _mockLibraryCatalogProvider.Setup(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>())).Returns(LibraryCatalogDetails);
            _mockLibraryCatalogHelper.Setup(x => x.SendCrabRequest(It.IsAny<LibraryCatalogUploadRequest>())).Returns("1");

            //Act
            _target.SendCrabRequest(request);

            //Assert
            _mockLibraryCatalogProvider.Verify(x => x.GetLibraryCatalog(It.IsAny<long>(), It.IsAny<int>()), Times.Once);
            _mockLibraryCatalogHelper.Verify(x => x.SendCrabRequest(It.IsAny<LibraryCatalogUploadRequest>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the automatic fill book code settings.
        /// </summary>
        /// <value>
        /// The automatic fill book code settings.
        /// </value>
        private static AppUserDTO AutoFillBookCodeSettings => new AppUserDTO
        {
            CompID = 1,
            IsAllowToGenerateAutomaticBookCode = true,
            BookCodeStartValue = 100
        };

        /// <summary>
        /// Gets the automatic fill book code setting.
        /// </summary>
        /// <value>
        /// The automatic fill book code setting.
        /// </value>
        private static AppUserDTO AutoFillBookCodeSetting => new AppUserDTO
        {
            CompID = 1,
            IsAllowToGenerateAutomaticBookCode = false,
            BookCodeStartValue = null
        };

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <value>
        /// The library catalog details.
        /// </value>
        private static LibraryCatalogDetail LibraryCatalogDetails
        {
            get
            {
                var response = new LibraryCatalogDetail
                {
                    Id = 101,
                    DocumentId = "5754548",
                    Title = "test1",
                    DocumentType = "Website",
                    Edition = "1",
                    Isbn = "5444785468924",
                    PublicationDate = new DateTime(2019, 12, 23),
                    Publisher = "Kluwer",
                    UniqueId = "3a079094-2de6-4f61-a6d5-ba6ba378e78d",
                    Summary = "test1",
                    SeriesName = "Series name",
                    IssueYear = 2020,
                    PublicationNumber = "PUB001",
                    Annotation = "Dissertation: RU Utrecht. - als bijlage de algemene vervoercondities 1950",
                    OtherPublisher = "Tjeenk Willink",
                    FileLocation = "https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Catalog/3a079094-2de6-4f61-a6d5-ba6ba378e78d.pdf",
                    BookCode = "101"
                };
                response.Authors.Add("Pronk, E.C.A.");
                response.Keywords.AddRange(new List<string> { "Keyword-1", "Keyword-2" });
                response.LawAreas.AddRange(new List<string> { "Aanbestedingsrecht", "Bouwrecht" });
                response.Topics.Add("BTW");
                return response;
            }
        }
    }

    #endregion
}