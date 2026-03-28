using LI.BusinessLayer.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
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
            _target = new BookMetadataProvider(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object)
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
        /// Scenario: Test "GetBookMetadata" method when parameter is null.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetBookMetadataWithNullRequestTest()
        {
            //act
            var actual = _target.GetBookMetadata(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetBookMetadata" method when parameter is empty.
        /// Expectation: Result should be null. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetBookMetadataWithoutIsbnTest()
        {
            //act
            var actual = _target.GetBookMetadata(string.Empty);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetBookMetadata" method when book match from library books source.
        /// Expectation: Result should match with expectations. 
        ///</summary>
        [TestMethod]
        public void GetBookMetadataFromLibraryBooksSourceTest()
        {
            //Arrange
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData).Returns(ResultTestDataForDocumentId);
            var publicationDate = DateTime.SpecifyKind(new DateTime(2020, 08, 14, 08, 24, 00), DateTimeKind.Utc);

            //act
            var actual = _target.GetBookMetadata("9789041158352");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("MAS-2020 - Directors’ Liability: A Worldwide Review", actual.Title);
            Assert.AreEqual("MAS-2020", actual.PublicationNumber);
            Assert.AreEqual("Kluwer Law International", actual.Publisher);
            Assert.AreEqual("9789041158352", actual.Isbn);
            Assert.AreEqual("<p>This acclaimed reference book for international business lawyers first appeared in 2006, with a second edition in 2010. Now in its third edition, and once again published in conjunction with the International Bar Association, this comparative study of a crucial issue in corporate law gives practitioners a powerful and decisive tool for ascertaining and comparing the law affecting directors’ liability in today’s globalizing economies.</p> <p></p> <p>Covering nearly fifty jurisdictions worldwide (including eight not previously covered), the third edition affords senior lawyers in major firms the opportunity to provide concise, detailed, and easy-to-understand summaries on his or her home law on directors’ liability. Authors whose research appeared in earlier editions have updated their chapters, and the case law summarized and analysed now reflects published cases through the end of March 2016.</p> <p></p> <p>The contributions describe the relevant law in force in each particular jurisdiction, along with an insightful discussion of trends and future prospects. For each of the different jurisdictions the authors detail and explain such factors as the following:</p> <p></p> <ul> <li>- national legal theories of director liabilities;</li> <li>- recent cases dealing with directors’ liability;</li> <li>- corporate governance; and</li> <li>- indemnification and insurance.</li> </ul> <p></p> <p>Where applicable, coverage also includes the legal implications of jurisdictional variations in such matters as judicial review, lawyer directorship, directors’ reliance on outside professionals, and the effect of the European Action Plan. References have been thoroughly updated throughout, and include many new online sources.</p> <p></p> <p>This publication will be of enormous value to legal practitioners, whether in private practice or in the legal department of a globally active company, as a comprehensive and easy means of access to the law of foreign jurisdictions on directors’ liability.</p>", actual.Summary);
            Assert.AreEqual("9789041158352", actual.Isbn);
            CollectionAssert.AreEqual(new[]{ "Loos, A." }, actual.Authors.ToArray());
            CollectionAssert.AreEqual(new[] { "Keyword-1", "Keyword-2", "Keyword-3" }, actual.Keywords.ToArray());
            CollectionAssert.AreEqual(new[] { "Buitenlands Recht/Religieus recht" }, actual.LawAreas.ToArray());
            CollectionAssert.AreEqual(new[] { "Boeken" }, actual.DocumentTypes.ToArray());
            Assert.AreEqual("5", actual.Edition);
            Assert.AreEqual("Topic of MAS-2020", actual.Topics.ElementAt(0));
            Assert.AreEqual(publicationDate.Date, actual.PublicationDate);
            Assert.AreEqual(publicationDate.Year, actual.IssueYear);
            Assert.AreEqual("International Bar Association Series Set", actual.SeriesName);
            Assert.AreEqual("1432", actual.LibraryBookCoverImageDocumentId);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "GetBookMetadata" method when book match from publisher content.
        /// Expectation: Result should match with expectations. 
        ///</summary>
        [TestMethod]
        public void GetBookMetadataFromPublisherContentTest()
        {
            //Arrange
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ZeroResultTestData).Returns(ResultTestData).Returns(ResultTestDataForDocumentId);

            //act
            var actual = _target.GetBookMetadata("9789041158352");

            //Assert
            Assert.IsNotNull(actual);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.Is<QueryBuilder>(y => y.FilterQueries != null && y.FilterQueries.Count == 3)), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test "GetImageDocumentId" method.
        /// Expectation: Result should return image document id. 
        /// </summary>
        [TestMethod]
        public void GetImageDocumentIdTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestDataForDocumentId);

            //Act
            var actual = _target.GetImageDocumentId("9789041158352");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("1432", actual);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.Is<QueryBuilder>(y => y.FilterQueries != null && y.FilterQueries.Count == 2)), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetImageDocumentId" method when result not found.
        /// Expectation: Result should be null. 
        /// </summary>
        [TestMethod]
        public void GetImageDocumentIdNullTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ZeroResultTestData);

            //Act
            var actual = _target.GetImageDocumentId("9789041158352");

            //Assert
            Assert.IsNull(actual);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.Is<QueryBuilder>(y => y.FilterQueries != null && y.FilterQueries.Count == 2)), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetImageDocumentId" method when isbn is null.
        /// Expectation: Result should be null. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetImageDocumentIdIsbnNullTest()
        {
            //Act
            var actual = _target.GetImageDocumentId(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the zero result test data.
        /// </summary>
        /// <value>
        /// The zero result test data.
        /// </value>
        private static SolrResult ZeroResultTestData => new SolrResult { NumberFound = 0 };

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <value>
        /// The result test data.
        /// </value>
        private static SolrResult ResultTestData
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.SourceFc, "1|550_Boeken|250_International Bar Association Series Set (serie) (serie)"),
                                new DocumentField(SearchIndex.IsbnIssn, "9789041158352"),
                                new DocumentField(SearchIndex.Publisher, "Kluwer Law International"),
                                new DocumentField(SearchIndex.LawArea, new[] {"Buitenlands Recht/Religieus recht"}),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2020, 08, 14, 08, 24, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.PublicationNumber, "MAS-2020"),
                                new DocumentField(SearchIndex.Topic, new[]{"Topic of MAS-2020"}),
                                new DocumentField(SearchIndex.DocumentTypes, new[] {"Boeken"}),
                                new DocumentField(SearchIndex.SummaryText, "<p>This acclaimed reference book for international business lawyers first appeared in 2006, with a second edition in 2010. Now in its third edition, and once again published in conjunction with the International Bar Association, this comparative study of a crucial issue in corporate law gives practitioners a powerful and decisive tool for ascertaining and comparing the law affecting directors’ liability in today’s globalizing economies.</p> <p></p> <p>Covering nearly fifty jurisdictions worldwide (including eight not previously covered), the third edition affords senior lawyers in major firms the opportunity to provide concise, detailed, and easy-to-understand summaries on his or her home law on directors’ liability. Authors whose research appeared in earlier editions have updated their chapters, and the case law summarized and analysed now reflects published cases through the end of March 2016.</p> <p></p> <p>The contributions describe the relevant law in force in each particular jurisdiction, along with an insightful discussion of trends and future prospects. For each of the different jurisdictions the authors detail and explain such factors as the following:</p> <p></p> <ul> <li>- national legal theories of director liabilities;</li> <li>- recent cases dealing with directors’ liability;</li> <li>- corporate governance; and</li> <li>- indemnification and insurance.</li> </ul> <p></p> <p>Where applicable, coverage also includes the legal implications of jurisdictional variations in such matters as judicial review, lawyer directorship, directors’ reliance on outside professionals, and the effect of the European Action Plan. References have been thoroughly updated throughout, and include many new online sources.</p> <p></p> <p>This publication will be of enormous value to legal practitioners, whether in private practice or in the legal department of a globally active company, as a comprehensive and easy means of access to the law of foreign jurisdictions on directors’ liability.</p>"),
                                new DocumentField(SearchIndex.Authors, new[] {"Loos, A."}),
                                new DocumentField(SearchIndex.Keyword, new[] {"Keyword-1", "Keyword-2", "Keyword-3"}),
                                new DocumentField(SearchIndex.PrimaryTitle, "MAS-2020 - Directors’ Liability: A Worldwide Review - druk: 5 - 2020")
                            }
                        }
                    }
                };
                return result;
            }
        }

        /// <summary>
        /// Gets the result test data for document identifier.
        /// </summary>
        /// <value>
        /// The result test data for document identifier.
        /// </value>
        private static SolrResult ResultTestDataForDocumentId
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 1,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "1432")
                            }
                        }
                    }
                };
                return result;
            }
        }

        #endregion

    }
}
