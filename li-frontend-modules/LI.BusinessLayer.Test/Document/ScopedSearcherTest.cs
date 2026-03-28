using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Scoped search test class
    /// </summary>
    [TestClass]
    public class ScopedSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IScopedSearcher _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new ScopedSearcher(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockAccessCodeFilterProvider.Object, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: When user search for documents
        /// Expectation: Result should not be null and return the list of documents. 
        /// </summary>
        [TestMethod]
        public void ExecuteTest()
        {
            //Arrange
            var scopedSearchRequest = new ScopedSearcherRequest
            {
                UserId = 1,
                SearchText = "druk",
                Source = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017",
                SearchFrom = ScopedSearch.LILibrary
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserBasicInformation);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SearchFcTestData()).Returns(ResultTestData()).Returns(SecondResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Execute(scopedSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Count);
            var documents = (List<ScopedSearcherResult>)actual;
            Assert.AreEqual("14340721", documents[0].DocumentId);
            Assert.AreEqual(1, documents[0].PageNo);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover", documents[0].TitleText);
            Assert.AreEqual("14340722", documents[1].DocumentId);
            Assert.AreEqual(8, documents[1].PageNo);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave", documents[1].TitleText);
            Assert.AreEqual("14340723", documents[2].DocumentId);
            Assert.AreEqual(342, documents[2].PageNo);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - 11 Slothoofdstuk", documents[2].TitleText);
        }

        /// <summary>
        /// Scenario: When user search for documents
        /// Expectation: Result should be null. 
        /// </summary>
        [TestMethod]
        public void ExecuteWithNullResultTest()
        {
            //Arrange
            var scopedSearchRequest = new ScopedSearcherRequest
            {
                UserId = 1,
                SearchText = "druk",
                Source = "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017",
                SearchFrom = ScopedSearch.LILibrary
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserBasicInformation);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SearchFcTestData()).Returns((SolrResult)null);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Execute(scopedSearchRequest);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user search for documents with null request.
        /// Expectation: Result should be null. 
        /// </summary>
        [TestMethod]
        public void ExecuteWithNullRequestTest()
        {
            //Act
            var actual = _target.Execute(null);

            //Assert
            Assert.IsNull(actual);
            _mockAppUserRepository.Verify(x => x.GetBasicInformation(It.IsAny<int>()), Times.Never);
            _mockAccessCodeFilterProvider.Verify(x => x.GetExcludedSourcesSolrFilter(), Times.Never);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockAccessCodeFilterProvider.Verify(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user search for documents from law browser.
        /// Expectation: Result should not be null and return the list of documents. 
        /// </summary>
        [TestMethod]
        public void ExecuteForLawBrowserTest()
        {
            //Arrange
            var scopedSearchRequest = new ScopedSearcherRequest
            {
                UserId = 1,
                SearchText = "druk",
                LawId = "BWBR0001840",
                SearchFrom = ScopedSearch.LawBrowser
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserBasicInformation);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SecondResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Execute(scopedSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            var documents = (List<ScopedSearcherResult>)actual;
            Assert.AreEqual("14340721", documents[0].DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover", documents[0].TitleText);
            Assert.AreEqual("14340722", documents[1].DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave", documents[1].TitleText);
            Assert.AreEqual("14340723", documents[2].DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - 11 Slothoofdstuk", documents[2].TitleText);
        }

        /// <summary>
        /// Scenario: When user search for documents from local presentation.
        /// Expectation: Result should not be null and return the list of documents. 
        /// </summary>
        [TestMethod]
        public void ExecuteForLocalPresentationTest()
        {
            //Arrange
            var scopedSearchRequest = new ScopedSearcherRequest
            {
                UserId = 1,
                SearchText = "druk",
                DocumentId = "1",
                SearchFrom = ScopedSearch.LocalPresentation
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserBasicInformation);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SecondResultTestData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Execute(scopedSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
            var documents = (List<ScopedSearcherResult>)actual;
            Assert.AreEqual("14340721", documents[0].DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover", documents[0].TitleText);
            Assert.AreEqual("14340722", documents[1].DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave", documents[1].TitleText);
            Assert.AreEqual("14340723", documents[2].DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - 11 Slothoofdstuk", documents[2].TitleText);
        }

        /// <summary>
        /// Scenario: When user search by source name for documents
        /// Expectation: Result should not be null and return the list of documents. 
        /// </summary>
        [TestMethod]
        public void ExecuteWithSourceNameTest()
        {
            //Arrange
            var scopedSearchRequest = new ScopedSearcherRequest
            {
                UserId = 1,
                SearchText = "Aansprakelijkheid voor het nucleaire risico",
                Source = "Aansprakelijkheid voor het nucleaire risico - Druk: 1 - 1993",
                SearchFrom = ScopedSearch.LILibrary
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserBasicInformation);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.Execute(scopedSearchRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.Count);
            var documents = (List<ScopedSearcherResult>)actual;
            Assert.AreEqual("3579039", documents[0].DocumentId);
            Assert.AreEqual(1, documents[0].PageNo);
            Assert.AreEqual("Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Cover", documents[0].TitleText);
            Assert.AreEqual("3579041", documents[1].DocumentId);
            Assert.AreEqual(5, documents[1].PageNo);
            Assert.AreEqual("Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Woord vooraf", documents[1].TitleText);
            Assert.AreEqual("3579043", documents[2].DocumentId);
            Assert.AreEqual(8, documents[2].PageNo);
            Assert.AreEqual("Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Inhoud", documents[2].TitleText);
        }

        /// <summary>
        /// Scenario: Test GetReferenceDocuments method.
        /// Expectation: Result should not be null and returns the list of documents. 
        /// </summary>
        [TestMethod]
        public void GetReferenceDocumentsTest()
        {
            //Arrange
            var request = new ReferenceSearchRequest
            {
                UserId = 1,
                DocumentId = "1252362"
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserBasicInformation);
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(EcliSearchFcTestData()).Returns(ResultEcliData());
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.GetReferenceDocuments(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("14340721", actual.ElementAt(0).DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover", actual.ElementAt(0).Title);
            Assert.AreEqual("14340722", actual.ElementAt(1).DocumentId);
            Assert.AreEqual("De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave", actual.ElementAt(1).Title);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentSearchFcFilter" method with invalid document identifier.
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetDocumentSearchFcFilterWitInvalidDocumentIdValueTest()
        {
            //Act
            var actual = _target.GetDocumentSearchFcFilter("");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentSearchFcFilter" method when solr document doesn't have requested value.
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetDocumentSearchFcFilterWhenDocumentDoesNotHaveValueTest()
        {
            //Assert
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultDocumentWithoutEcliSearchFcTestData());

            //Act
            var actual = _target.GetDocumentSearchFcFilter("1252362");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetDocumentSearchFcFilter" method.
        /// Expectation: Result should match with expectations. 
        /// </summary>
        [TestMethod]
        public void GetDocumentSearchFcFilterTest()
        {
            //Assert
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(EcliSearchFcTestData());

            //Act
            var actual = _target.GetDocumentSearchFcFilter("1252362");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Search2_FC:ECLI#ECLI\\:NL\\:HR\\:2015\\:39", actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the user basic information.
        /// </summary>
        /// <value>
        /// The user basic information.
        /// </value>
        private static AppUserDTO UserBasicInformation => new AppUserDTO
        {
            CompID = 1,
            FullName = "test"
        };

        /// <summary>
        /// Searches the fc test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult SearchFcTestData()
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
                            new DocumentField(SearchIndex.Search2Fc, "BOOK#De geneeskundige behandelingsovereenkomst - druk: 1 - 2017")
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Eclis the search fc test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult EcliSearchFcTestData()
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
                            new DocumentField(SearchIndex.Id, "1252362"),
                            new DocumentField(SearchIndex.Search2Fc, "ECLI#ECLI:NL:HR:2015:39")
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Solrs the result document without ecli search fc test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult SolrResultDocumentWithoutEcliSearchFcTestData()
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
                            new DocumentField(SearchIndex.Id, "1252362")
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 6,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340721"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=1"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340722"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=8"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340723"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=342"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - 11 Slothoofdstuk"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340724"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=350"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Samenvatting"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340725"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=354"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Summary"),
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult SecondResultTestData()
        {
            var result = new SolrResult
            {
                NumberFound = 5,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340721"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=1000"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340722"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=800"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340723"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=342"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - 11 Slothoofdstuk"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340724"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=350"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Samenvatting"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340725"),
                            new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/digibieb/Kluwer/9789013117202%20ONTWIKKELINGEN.pdf?Page=354"),
                            new DocumentField(SearchIndex.TitleText, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Summary"),
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Solr the result data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult SolrResultData()
        {
            var result = new SolrResult
            {
                NumberFound = 13,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579039"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=1"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Cover"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579041"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=5"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Woord vooraf"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579043"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=8"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Inhoud"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579045"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=15"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Overzicht van auteurs"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579047"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=17"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - De civielrechtelijke aansprakelijkheid voor kernongeval¬len naar Nederlands recht"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579049"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=34"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - De civielrechtelijke aansprakelijkheid voor kernongeval¬len naar Belgisch recht"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579051"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=62"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Strafrechtelijke problemen in verband met kerncentrales"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579053"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=86"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - De strafrechtelijke aansprakelijkheid voor het transportvan nucleair materiaal naar Belgisch"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579054"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=116"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Besluitvorming rond de lokalisatie van kerncentrales"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579056"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=138"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Naar een nieuw model van vergoeding van nucleaireschade"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579058"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=173"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Economische aspecten van ernstige nucleaire ongevallen"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579060"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=204"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Economische en positief-wetenschappelijke aspecten vande behandeling van radioactieve"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "3579062"),
                            new DocumentField(SearchIndex.Url, "https://web.tst.legalintelligence.com/documents/digibieb/LibraryConverter_QA/9789062154005/9789062154005.pdf?Page=235"),
                            new DocumentField(SearchIndex.TitleText, "Aansprakelijkheid voor het nucleaire risico - druk: 1 - 1993 - Back Cover"),
                        }
                    }
                }
            };
            return result;
        }

        /// <summary>
        /// Results the ecli data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultEcliData()
        {
            var result = new SolrResult
            {
                NumberFound = 2,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340721"),
                            new DocumentField(SearchIndex.PrimaryTitle, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Cover"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Id, "14340722"),
                            new DocumentField(SearchIndex.PrimaryTitle, "De geneeskundige behandelingsovereenkomst - druk: 1 - 2017 - Inhoudsopgave"),
                        }
                    }
                }
            };
            return result;
        }

        #endregion
    }
}
