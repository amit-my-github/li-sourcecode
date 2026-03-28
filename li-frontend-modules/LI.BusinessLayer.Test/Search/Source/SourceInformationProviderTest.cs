using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Exceptions;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Source
{
    /// <summary>
    /// Source information provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SourceInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISourceInformationProvider _target;

        /// <summary>
        /// The searcher
        /// </summary>
        private ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The result parser
        /// </summary>
        private IResultParser _resultParser;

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

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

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
            const string subSiteCode = "LI";
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSourceProvider = new Mock<ISourceProvider>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _solrIndexSearcher = new SolrIndexSearcher(subSiteCode, MockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _resultParser = new ResultParser(subSiteCode, new NavigationParser(subSiteCode, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            }, _mockFeatureAccessProvider.Object, _mockSourceProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _target = new SourceInformationProvider(subSiteCode, _solrIndexSearcher, _resultParser, _mockAppUserRepository.Object, _mockAccessCodeFilterProvider.Object, _mockSolrSearcher.Object)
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
        /// Scenario: Test "GetSourceInformationTest" without company id.
        /// Expectation: Method must throw exception. 
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(MissingDataException))]
        public void GetSourceInformationWithoutUserIdTest()
        {
            //Act
            _target.GetSourceInformation();
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" without company id.
        /// Expectation: Method must throw exception. 
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(MissingDataException))]
        public void GetSourceInformationWithoutCompanyIdTest()
        {
            //Act
            _target.UserId = 11109;
            _target.GetSourceInformation();
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" without source info.
        /// Expectation: Method must throw exception. 
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(MissingDataException))]
        public void GetSourceInformationWithoutSourceTest()
        {
            //Arrange
            _target.UserId = 11109;
            _target.CompanyId = 1;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("_FREE");

            //Act
            _target.GetSourceInformation();
        }


        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" without source and publication title ids
        /// Expectation: Method must throw exception. 
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(MissingDataException))]
        public void GetSourceInformationWithoutSourceAndPublicationTitleIdsTest()
        {
            //Arrange
            _target.UserId = 11109;
            _target.CompanyId = 1;
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");

            //Act
            _target.GetSourceInformation();
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" with sources.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSourceInformationWithSourceTest()
        {
            //Arrange
            _target.UserId = 11109;
            _target.Sources.Clear();
            _target.Sources.AddRange(new List<string> { "AA", "Rechtspraak & Regelgeving - Aanbestedingsrecht", "BJu boeken - Financieel recht", "Algemene voorwaarden" });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.GetSourceInformation();

            //Assert
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" with sources extern special feature support.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSourceInformationWithSourceExternSpecialFeatureTest()
        {
            //Arrange
            _target.UserId = 11109;
            _target.Sources.Clear();
            _target.Sources.AddRange(new List<string> { "AA", "Rechtspraak & Regelgeving - Aanbestedingsrecht", "BJu boeken - Financieel recht", "Algemene voorwaarden" });
            var actualQueryFields = new List<string>();
            var sourceDocuments = ResultTestData();
            AddKluwerSourceExternDocument(sourceDocuments);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) =>
            {
                actualQueryFields.AddRange(query.Fields);
            }).Returns(sourceDocuments);
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.GetSourceInformation();

            //Assert
            Assert.AreEqual(5, actual.Count);
            Assert.AreEqual(22, actualQueryFields.Count);
            var sourceExternDocument = actual.Find(x => string.Equals(x.PublisherName, "Kluwer", StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(sourceExternDocument);
            Assert.IsTrue(sourceExternDocument.ShowDocument.HasValue && sourceExternDocument.ShowDocument.Value);
            Assert.IsNull(sourceExternDocument.AllowSearch);
        }

        /// <summary>
        /// Scenario: Test "GetSourceInformationTest" with PublicationTitleIds.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetSourceInformationWithPublicationTitleIdsTest()
        {
            //Arrange
            _target.UserId = 11109;
            _target.PublicationTitleIds.Clear();
            _target.PublicationTitleIds.AddRange(new List<int> { 28, 1393, 3268, 2008 });
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData());
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAppUserRepository.Setup(x => x.GetCompanyNameByUser(It.IsAny<int>())).Returns("Test Company");
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");

            //Act
            var actual = _target.GetSourceInformation();

            //Assert
            Assert.AreEqual(4, actual.Count);
        }
        
        /// <summary>
        /// Scenario: Test "GetSourceId" without source.
        /// Expectation: Method must throw exception. 
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(MissingDataException))]
        public void GetSourceIdWithEmptySourceTest()
        {
            //Arrange
            _target.UserId = 11109;
            _target.CompanyId = 1;

            //Act
            _target.GetSourceId();
        }

        /// <summary>
        /// Scenario: Test "GetSourceId" 
        /// Expectation: method should return source id
        /// </summary>
        [TestMethod]
        public void GetSourceIdTest()
        {
            //Arrange 
            _target.UserId = 11109;
            _target.CompanyId = 1;
            _target.Sources.Clear();
            _target.Sources.Add("AA");
            _target.PreventAccessCodeFilter = true;
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultSourceIdTestData());

            //Act
            var actual = _target.GetSourceId();

            //Assert
            Assert.AreEqual(28, actual);
        }

        /// <summary>
        /// Scenario: When we want to get sources by access rights but passes null as argument.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetSourcesByAccessRightsNullTest()
        {
            //Act
            var actual = _target.GetSourcesByAccessRights(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: When we want to get sources by access rights and passes valid data.
        /// Expectation: Result should not be null and returns source codes which user has access.
        /// </summary>
        [TestMethod]
        public void GetSourcesByAccessRightsTest()
        {
            //Arrange
            var sourceAccessRequest = new SourceAccessRequest
            {
                UserId = 114754
            };
            sourceAccessRequest.Sources.AddRange(new List<string> { "Nj", "FTV", "JOR" });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("Source:(\"Aanhangige\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Sources);

            //Act
            var actual = _target.GetSourcesByAccessRights(sourceAccessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            Assert.IsTrue(actual.Any(x => x == "FTV"));
            Assert.IsTrue(actual.Any(x => x == "NJ"));
        }

        /// <summary>
        /// Scenario: When we want to get sources by access rights, passes valid data and user have no access to any passed source.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetSourcesByAccessRightsWhenNoSourceFoundTest()
        {
            //Arrange
            var sourceAccessRequest = new SourceAccessRequest
            {
                UserId = 114754
            };
            sourceAccessRequest.Sources.AddRange(new List<string> { "Nj", "FTV", "JOR" });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>())).Returns("Source:(\"Aanhangige\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetSourcesByAccessRights(sourceAccessRequest);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetSourceByCodeOrPublisher" method with invalid input.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetDocumentWithInvalidInputTest()
        {
            //Act
            var actual = _target.GetSourceByCodeOrPublisher(string.Empty, string.Empty);

            //Assert
            Assert.IsNull(actual);
            _mockAppUserRepository.Verify(x => x.GetBasicInformation(It.IsAny<int>()), Times.Never);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetSourceByCodeOrPublisher" method with valid input.
        /// Expectation: Result should be same as expected. 
        ///</summary>
        [TestMethod]
        public void GetDocumentTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Document);

            //Act
            var actual = _target.GetSourceByCodeOrPublisher("9789462905719 - 999e druk, 2018", string.Empty);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("9789462905719", actual.GetValue<string>(SearchIndex.IsbnIssn));
        }

        /// <summary>
        /// Scenario: Test "GetSourceByCodeOrPublisher" method.
        /// Expectation: Result should be null. 
        ///</summary>
        [TestMethod]
        public void GetSourceByCodeOrPublisherTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetSourceByCodeOrPublisher(string.Empty, "BJU");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method GetSourcesByAccessRights when company id is invalid.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetSourcesByAccessRightsWithInvalidCompanyTest()
        {
            //Arrange
            var sourceAccessRequest = new SourceAccessRequest
            {
                UserId = 114754
            };
            sourceAccessRequest.Sources.AddRange(new List<string> { "Nj", "FTV", "JOR" });
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns((AppUserDTO)null);

            //Act
            var actual = _target.GetSourcesByAccessRights(sourceAccessRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockAccessCodeFilterProvider.Verify(x => x.GetAllSubSiteFilterByCompany(It.IsAny<int>()), Times.Never);
            _mockAccessCodeFilterProvider.Verify(x => x.GetExcludedSourcesSolrFilter(), Times.Never);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult ResultTestData()
        {
            return new SolrResult
            {
                NumberFound = 4,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 28),
                            new DocumentField(SearchIndex.PrimaryTitle, "Ars Aequi Maandblad - AA"),
                            new DocumentField(SearchIndex.Source, new[] {"AA"}),
                            new DocumentField(SearchIndex.Publisher, "Ars Aequi"),
                            new DocumentField(SearchIndex.SourceType, "JOURNAL"),
                            new DocumentField(SearchIndex.IssueNumber, "AA/2013/000013"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2013, 12, 20, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|200_Tijdschriften", "1|200_Tijdschriften|250_AA"}),
                            new DocumentField(SearchIndex.Url, "/search?fq=Source_HF:1|200_Tijdschriften|250_AA")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 1393),
                            new DocumentField(SearchIndex.PrimaryTitle, "Rechtspraak & Regelgeving - Aanbestedingsrecht"),
                            new DocumentField(SearchIndex.Source, new[] {"Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                            new DocumentField(SearchIndex.Publisher, "Berghauser Pont"),
                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_Rechtspraak & Regelgeving - Aanbestedingsrecht"}),
                            new DocumentField(SearchIndex.Url, "http://www.legalintelligence.com/ProtectedContent/Literature/BerghauserPont/Wettenbundels/Rechtspraak & Regelgeving Aanbestedingsrecht.pdf")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 3268),
                            new DocumentField(SearchIndex.PrimaryTitle, "BJu boeken - Financieel recht"),
                            new DocumentField(SearchIndex.Source, new[] {"BJu boeken - Financieel recht"}),
                            new DocumentField(SearchIndex.Publisher, "BJu"),
                            new DocumentField(SearchIndex.SourceType, "BOOK"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|600_Boeken", "1|600_Boeken|250_BJu boeken - Financieel recht"}),
                            new DocumentField(SearchIndex.Url, "/sources?fq=Source_HF:2|600_Boeken|250_BJu boeken - Financieel recht|*")
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.SourceId, 2008),
                            new DocumentField(SearchIndex.PrimaryTitle, "Algemene voorwaarden"),
                            new DocumentField(SearchIndex.Source, new[] {"Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Publisher, "Berkeley Bridge"),
                            new DocumentField(SearchIndex.SourceType, "REF_GUIDE"),
                            new DocumentField(SearchIndex.SourceHf, new[] {"0|500_Naslagwerken", "1|500_Naslagwerken|250_Algemene voorwaarden"}),
                            new DocumentField(SearchIndex.Url, "https://bridge-to-knowledge.nl/li/inlog.html")
                        }
                    }
                }
            };
        }


        /// <summary>
        /// Adds the kluwer source extern document.
        /// </summary>
        /// <param name="result">The result.</param>
        public static void AddKluwerSourceExternDocument(SolrResult result)
        {
            result.Documents.Add(new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.SourceId, 2485),
                    new DocumentField(SearchIndex.PrimaryTitle, "Koop en verkoop van onroerende zaken"),
                    new DocumentField(SearchIndex.Source, new[] {"Koop en verkoop van onroerende zaken"}),
                    new DocumentField(SearchIndex.Publisher, "Kluwer"),
                    new DocumentField(SearchIndex.SourceType, "BOOK"),
                    new DocumentField(SearchIndex.SourceHf, new[] {"0|550_Boeken", "1|550_Boeken|250_Monografieën Privaatrecht", "2|550_Boeken|250_Monografieën Privaatrecht|250_Koop en verkoop van onroerende zaken"}),
                    new DocumentField(SearchIndex.Url, "/search?fq=Source_HF%3A2%7C550_Boeken%7C250_Monografie%C3%ABn%20Privaatrecht%7C250_Koop%20en%20verkoop%20van%20onroerende%20zaken"),
                    new DocumentField(SearchIndex.SpecialFeatures, new[] {"SOURCE_EXTERN|link=https://www.navigator.nl/#/publication/WKNL_CSL_1280"})
                }
            });
        }

        /// <summary>
        /// Results the source identifier test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultSourceIdTestData()
        {
            return new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                        {
                            new SolrDocument
                                {
                                    Fields = new List<DocumentField>
                                        {
                                            new DocumentField(SearchIndex.SourceId, 28),
                                        }
                                },
                        }
            };
        }


        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        private static SolrResult Sources => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Source",
                        new JsonFacet
                        {
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket {Value = "FTV"},
                                new JsonFacetBucket {Value = "NJ"}
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        private static SolrResult Document => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.IsbnIssn, "9789462905719")
                    }
                }
            }
        };

        #endregion
    }
}