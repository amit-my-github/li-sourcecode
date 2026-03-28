using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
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
    /// Book metadata provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BookMetadataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookMetadataProvider _target;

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
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _target = new BookMetadataProvider(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object, _mockPublisherRepository.Object)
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
        /// Scenario: Test "GetBooksInformation" to get books metadata from solr when parameters not supplied.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBooksInformationWhenParametersNotSuppliedTest()
        {
            //Act
            var actual = _target.GetBooksInformation(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockPublisherRepository.Verify(x => x.GetPublishersForAcademicBookshop(), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetBooksInformation" to get books metadata from solr but publishers are not assigned for bookshop.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBooksInformationWhenPublisherNotAssignedForBookshopTest()
        {
            //Arrange
            var productIds = new List<string> { "9789027131423", "9789027131843", "9789027131546" };
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string>());

            //Act
            var actual = _target.GetBooksInformation(productIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetBooksInformation" to get books metadata from solr based on ISBN numbers as product ids.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBooksInformationTest()
        {
            //Arrange
            var productIds = new List<string> { "9789027131423", "9789027131843", "9789027131546" };
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(BookMetadata);

            //Act
            var actual = _target.GetBooksInformation(productIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            var actualBookMetadata = actual.ElementAt(0);
            Assert.IsNotNull(actualBookMetadata);
            Assert.AreEqual("8178369", actualBookMetadata.DocumentId);
            Assert.AreEqual("Tuchtrechtspraak voor advocaten - druk: 1 - 1990", actualBookMetadata.PrimaryTitle);
            Assert.AreEqual("Wolters Kluwer", actualBookMetadata.Publisher);
            Assert.AreEqual("Mols, G.P.M.F., Malherbe, V.", actualBookMetadata.Authors);
            Assert.AreEqual("9789027131423", actualBookMetadata.Isbn);
            Assert.AreEqual(57.34m, actualBookMetadata.Price);
        }

        /// <summary>
        /// Scenario: Test "GetBooksInformation" to get books metadata from solr based on ISBN numbers as product ids.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBooksInformationForOpenAccessTest()
        {
            //Arrange
            var productIds = new List<string> { "9789027131423" };
            _mockPublisherRepository.Setup(x => x.GetPublishersForAcademicBookshop()).Returns(new List<string> { "Wolters Kluwer", "SDU" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(FreeBookMetadata);
            _target.IsOpenAccessBook = true;

            //Act
            var actual = _target.GetBooksInformation(productIds);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            var actualBookMetadata = actual.ElementAt(0);
            Assert.IsNotNull(actualBookMetadata);
            Assert.AreEqual("8178369", actualBookMetadata.DocumentId);
            Assert.AreEqual("Tuchtrechtspraak voor advocaten - druk: 1 - 1990", actualBookMetadata.PrimaryTitle);
            Assert.AreEqual("Wolters Kluwer", actualBookMetadata.Publisher);
            Assert.AreEqual("Mols, G.P.M.F., Malherbe, V.", actualBookMetadata.Authors);
            Assert.AreEqual("9789027131423", actualBookMetadata.Isbn);
            Assert.AreEqual(0.01m, actualBookMetadata.Price);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the book metadata.
        /// </summary>
        /// <value>
        /// The book metadata.
        /// </value>
        public static SolrResult BookMetadata => new SolrResult
        {
            NumberFound = 3,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178369"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Tuchtrechtspraak voor advocaten - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Mols, G.P.M.F.", "Malherbe, V."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131423"),
                        new DocumentField(SearchIndex.BookPrice, 57.34f)
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178371"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Vries de, F.J."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131843"),
                        new DocumentField(SearchIndex.BookPrice, 100.87f)
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178372"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Vertegenwoordiging van privaatrechtelijke organisatievormen - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Baggerman, L.", "Mulder, S.J.A."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131546"),
                        new DocumentField(SearchIndex.BookPrice, 39f)
                    }
                }
            }
        };


        /// <summary>
        /// Gets the free book metadata.
        /// </summary>
        /// <value>
        /// The free book metadata.
        /// </value>
        public static SolrResult FreeBookMetadata => new SolrResult
        {
            NumberFound = 3,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.Id, "8178369"),
                        new DocumentField(SearchIndex.PrimaryTitle, "Tuchtrechtspraak voor advocaten - druk: 1 - 1990"),
                        new DocumentField(SearchIndex.Publisher, "Wolters Kluwer"),
                        new DocumentField(SearchIndex.Authors, new[] {"Mols, G.P.M.F.", "Malherbe, V."}),
                        new DocumentField(SearchIndex.IsbnIssn, "9789027131423"),
                        new DocumentField(SearchIndex.BookPrice, 0.01f)
                    }
                },
            }
        };

        #endregion

    }
}
