using LI.BusinessLayer.AcademicBookshop;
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
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Open access books provider test class
    /// </summary>
    [TestClass]
    public class OpenAccessBooksProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IOpenAccessBooksProvider _target;

        /// <summary>
        /// The mock open access book repository
        /// </summary>
        private Mock<IOpenAccessBookRepository> _mockOpenAccessBookRepository;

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
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _target = new OpenAccessBooksProvider(SubSiteCode.LegalIntelligence, _mockOpenAccessBookRepository.Object, _mockSolrSearcher.Object, _mockPublisherRepository.Object)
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
        /// Scenario: Test GetOpenAccessBooks method.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetOpenAccessBooksTest()
        {
            //Arrange
            var request = new OpenAccessBookRequest { StartOffset = 0 };
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks()).Returns(OpenAccessBooks);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetOpenAccessBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var totalCount = actual.TotalResult;
            Assert.AreEqual(2, totalCount, "Total count is not equal");
            var openAccessBooks = actual.OpenAccessBooks.ToList();
            Assert.AreEqual(2, openAccessBooks.Count, "Open access books count is not equal");
            Assert.AreEqual(1, openAccessBooks[0].Id, "Id is not equal");
            Assert.AreEqual("9789013164213", openAccessBooks[0].Isbn, "Isbn is not equal");
            Assert.AreEqual("Book title1", openAccessBooks[0].BookTitle, "Book title is not equal");
            Assert.AreEqual(OpenAccessType.All, openAccessBooks[0].AccessType, "Access type is not equal");
            Assert.AreEqual(2, openAccessBooks[1].Id, "Id is not equal");
            Assert.AreEqual("9789012397162", openAccessBooks[1].Isbn, "Isbn is not equal");
            Assert.AreEqual("Book title2", openAccessBooks[1].BookTitle, "Book title is not equal");
            Assert.AreEqual(OpenAccessType.Student, openAccessBooks[1].AccessType, "Access type is not equal");
        }

        /// <summary>
        /// Scenario: Test GetOpenAccessBooks method with search text.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetOpenAccessBooksSearchForPublisherUserTest()
        {
            //Arrange
            var request = new OpenAccessBookRequest { StartOffset = 0, SearchText = "9789013164213", IsPublisherAdmin = true };
            _mockOpenAccessBookRepository.Setup(x => x.GetOpenAccessBooks()).Returns(OpenAccessBooksSearchResponse);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultForSearch);
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(Publisher);

            //Act
            var actual = _target.GetOpenAccessBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var totalCount = actual.TotalResult;
            Assert.AreEqual(1, totalCount, "Total count is not equal");
            var openAccessBooks = actual.OpenAccessBooks.ToList();
            Assert.AreEqual(1, openAccessBooks.Count, "Open access books count is not equal");
            Assert.AreEqual(1, openAccessBooks[0].Id, "Id is not equal");
            Assert.AreEqual("9789013164213", openAccessBooks[0].Isbn, "Isbn is not equal");
            Assert.AreEqual("Book title1", openAccessBooks[0].BookTitle, "Book title is not equal");
            Assert.AreEqual(OpenAccessType.All, openAccessBooks[0].AccessType, "Access type is not equal");
        }

        /// <summary>
        /// Scenario: Test GetOpenAccessBooks method with no result.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetOpenAccessBooksWithNullTest()
        {
            //Arrange
            var request = new OpenAccessBookRequest { StartOffset = 0 };

            //Act
            var actual = _target.GetOpenAccessBooks(request);

            //Assert
            Assert.IsNotNull(actual);
            var totalCount = actual.TotalResult;
            Assert.AreEqual(0, totalCount, "Total count is not equal");
            var openAccessBooks = actual.OpenAccessBooks.ToList();
            Assert.AreEqual(0, openAccessBooks.Count, "Open access books count is not equal");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the open access books.
        /// </summary>
        /// <value>
        /// The open access books.
        /// </value>
        private static ICollection<OpenAccessBookDTO> OpenAccessBooks => new List<OpenAccessBookDTO>
        {
            new OpenAccessBookDTO
            {
                Id = 1,
                Isbn = "9789013164213",
                AccessType = OpenAccessType.All
            },
            new OpenAccessBookDTO
            {
                Id = 2,
                Isbn = "9789012397162",
                AccessType = OpenAccessType.Student
            }
        };
        
        /// <summary>
        /// Gets the open access books search response.
        /// </summary>
        /// <value>
        /// The open access books search response.
        /// </value>
        private static ICollection<OpenAccessBookDTO> OpenAccessBooksSearchResponse => new List<OpenAccessBookDTO>
        {
            new OpenAccessBookDTO
            {
                Id = 1,
                Isbn = "9789013164213",
                AccessType = OpenAccessType.All
            }
        };
        
        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult => new SolrResult
        {
            NumberFound = 2,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.IsbnIssn, "9789013164213"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Book title1")
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.IsbnIssn, "9789012397162"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Book title2")
                    }
                }
            }
        };

        /// <summary>
        /// Gets the solr result for search.
        /// </summary>
        /// <value>
        /// The solr result for search.
        /// </value>
        private static SolrResult SolrResultForSearch => new SolrResult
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

        #endregion
    }
}