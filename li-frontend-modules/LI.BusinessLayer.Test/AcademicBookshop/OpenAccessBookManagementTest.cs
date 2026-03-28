using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Open access book management test class
    /// </summary>
    [TestClass]
    public class OpenAccessBookManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IOpenAccessBookManagement _target;

        /// <summary>
        /// The mock open access book repository
        /// </summary>
        private Mock<IOpenAccessBookRepository> _mockOpenAccessBookRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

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
            _mockOpenAccessBookRepository = new Mock<IOpenAccessBookRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _target = new OpenAccessBookManagement(SubSiteCode.LegalIntelligence, _mockOpenAccessBookRepository.Object, _mockSubSiteInformation.Object, _mockLogger.Object, _mockSolrSearcher.Object, _mockPublisherRepository.Object)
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
        /// Scenario: Test Delete method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            // Arrange
            var openAccessBookRequest = new OpenAccessBookDeleteRequest() { Id = 1, UserId = 1 };
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBookById(It.IsAny<long>())).Returns(OpenAccessBook);
            _mockOpenAccessBookRepository.Setup(x => x.GetAccessType(It.IsAny<long>())).Returns(OpenAccessType.All);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));

            //Act
            var actual = _target.Delete(openAccessBookRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Delete method for publisher user.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void DeleteForPublisherUserTest()
        {
            // Arrange
            var openAccessBookRequest = new OpenAccessBookDeleteRequest() { Id = 1, UserId = 1, IsPublisherAdmin = true };
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBookById(It.IsAny<long>())).Returns(OpenAccessBook);
            _mockOpenAccessBookRepository.Setup(x => x.GetAccessType(It.IsAny<long>())).Returns(OpenAccessType.All);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(Publisher);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultForValidIsbn);

            //Act
            var actual = _target.Delete(openAccessBookRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Delete method with no data found.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void DeleteWithNoDataFoundTest()
        {
            // Arrange
            var openAccessBookRequest = new OpenAccessBookDeleteRequest() { Id = 1, UserId = 1 };
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBookById(It.IsAny<long>()));

            //Act
            var actual = _target.Delete(openAccessBookRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.NotFound, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Delete method with null request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void DeleteWithNullTest()
        {
            //Act
            var actual = _target.Delete(null);

            //Assert
            Assert.AreEqual(ResponseStatus.NotFound, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Save method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            // Arrange
            var saveOpenAccessBookRequest = new SaveOpenAccessBookRequest { Id = 1, Isbn = "9789013164213", AccessType = OpenAccessType.All, UserId = 1 };
            _mockOpenAccessBookRepository.Setup(x => x.Save(It.IsAny<Data.Entity.OpenAccessBook>())).Returns(ResponseStatus.Success);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));

            //Act
            var actual = _target.Save(saveOpenAccessBookRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Save method for publisher user.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void SaveForPublisherUserTest()
        {
            // Arrange
            var saveOpenAccessBookRequest = new SaveOpenAccessBookRequest { Id = 1, Isbn = "9789013164213", AccessType = OpenAccessType.All, UserId = 1, IsPublisherAdmin = true };
            _mockOpenAccessBookRepository.Setup(x => x.Save(It.IsAny<Data.Entity.OpenAccessBook>())).Returns(ResponseStatus.Success);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(Publisher);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultForValidIsbn);

            //Act
            var actual = _target.Save(saveOpenAccessBookRequest);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual, "Status are equal");
        }

        /// <summary>
        /// Scenario: Test Save method with null request.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void SaveWithNullTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual, "Status are equal");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the open access book.
        /// </summary>
        /// <value>
        /// The open access book.
        /// </value>
        private static OpenAccessBookDTO OpenAccessBook => new OpenAccessBookDTO
        {
            Isbn = "9789013164213",
            AccessType = OpenAccessType.All
        };

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        private static PublisherDTO Publisher => new PublisherDTO
        {
            Name = "SDU"
        };

        /// <summary>
        /// Gets the solr result for valid isbn.
        /// </summary>
        /// <value>
        /// The solr result for valid isbn.
        /// </value>
        private static SolrResult SolrResultForValidIsbn => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.IsbnIssn, "9789013164213"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Book title1")
                    }
                }
            }
        };

        #endregion
    }
}