using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Report
{
    /// <summary>
    /// Publisher and Publication title list provider test class.
    /// </summary>
    [TestClass]
    public class PublisherAndPublicationTitleListProviderTest : TestBase
    {
        #region Member Variables
        /// <summary>
        /// The target.
        /// </summary>
        private PublisherAndPublicationListProvider _target;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock source provider
        /// </summary>
        private Mock<ISourceProvider> _mockSourceProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();

            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPublisherRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSourceProvider = new Mock<ISourceProvider>();
            _target = new PublisherAndPublicationListProvider("LI", _mockSolrSearcher.Object, _mockPublisherRepository.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object, _mockSourceProvider.Object)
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
        /// Scenario: Test get publication titles with null request data
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublicationTitles);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);

            //Act
            var actual = _target.GetPublicationTitles(PublisherAndPublicationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Maandblad voor Ondernemingsrecht (MvO)", actual["Maandblad voor Ondernemingsrecht (MvO)"]);
            Assert.AreEqual("Arbeidsrechtelijke themata - druk: 7 - 2020", actual["Arbeidsrechtelijke themata - druk: 7 - 2020"]);
            Assert.AreEqual("Justitiële Verkenningen (JusVer)", actual["Justitiële Verkenningen (JusVer)"]);
        }

        /// <summary>
        /// Scenario: Test get publication titles with publisher user
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesForPublisherUserTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublicationTitles);
            _mockSourceProvider.Setup(x => x.GetSources(It.IsAny<string>(), It.IsAny<int>())).Returns(Sources);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);
            _mockAppUserRepository.Setup(x => x.IsPublisherUser(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetPublicationTitles(PublisherAndPublicationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Maandblad voor Ondernemingsrecht (MvO)", actual["Maandblad voor Ondernemingsrecht (MvO)"]);
            Assert.AreEqual("Arbeidsrechtelijke themata - druk: 7 - 2020", actual["Arbeidsrechtelijke themata - druk: 7 - 2020"]);
            Assert.AreEqual("Justitiële Verkenningen (JusVer)", actual["Justitiële Verkenningen (JusVer)"]);
        }

        /// <summary>
        /// Scenario: Test get publication titles with filter data
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesWithFilterTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublicationTitles);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);

            //Act
            var actual = _target.GetPublicationTitles(PublisherAndPublicationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Maandblad voor Ondernemingsrecht (MvO)", actual["Maandblad voor Ondernemingsrecht (MvO)"]);
            Assert.AreEqual("Justitiële Verkenningen (JusVer)", actual["Justitiële Verkenningen (JusVer)"]);
        }

        /// <summary>
        /// Scenario: Test get publication titles when publisher logon
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesWithPublisherLogOnTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublicationTitles);
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherDto);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDtoList);

            //Act
            var actual = _target.GetPublicationTitles(PublisherAndPublicationRequestForPublisherLogon);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Maandblad voor Ondernemingsrecht (MvO)", actual["Maandblad voor Ondernemingsrecht (MvO)"]);
            Assert.AreEqual("Justitiële Verkenningen (JusVer)", actual["Justitiële Verkenningen (JusVer)"]);
        }

        /// <summary>
        /// Scenario: Test get publication titles when publisher logon
        /// Expectation: Response will be null.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesWithPublisherLogOnNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublicationTitles);
            _mockPublisherRepository.Setup(x => x.GetPublisherByUserId(It.IsAny<int>())).Returns(PublisherDto);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);
            _mockCompanyRepository.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyDtoWithoutData);

            //Act
            var actual = _target.GetPublicationTitles(PublisherAndPublicationRequestForPublisherLogon);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publication titles with null request data
        /// Expectation: Response will be null
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesNullResponseTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublicationTitlesNullResponse);

            //Act
            var actual = _target.GetPublicationTitles(PublisherAndPublicationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publication titles with null keys test.
        /// Expectation: Result should be empty dictionary.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesForNullRequestTest()
        {
            //Act
            var actual = _target.GetPublicationTitles((PublisherAndPublicationRequest)null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publisher.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublisherTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherData);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);

            //Act
            var actual = _target.GetPublishers(PublisherAndPublicationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Accounts", actual[0]);
            Assert.AreEqual("ITew", actual[1]);
            Assert.AreEqual("NINTec", actual[2]);
        }

        /// <summary>
        /// Scenario: Test get publisher with no publisher filter.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublisherWithoutPublisherFilterTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherData);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtosNullTest);

            //Act
            var actual = _target.GetPublishers(PublisherAndPublicationRequestWithoutPublisherFilter);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("ITew", actual[1]);
            Assert.AreEqual("NINTec", actual[2]);
        }

        /// <summary>
        /// Scenario: Test get publisher with publisher filter
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublisherWithFilterTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherData);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);

            //Act
            var actual = _target.GetPublishers(PublisherAndPublicationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Accounts", actual[0]);
            Assert.AreEqual("ITew", actual[1]);
        }

        /// <summary>
        /// Scenario: Test  get publisher null response test. 
        /// Expectation: Response will be not null
        /// </summary>
        [TestMethod]
        public void GetPublisherNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherNullResponse);

            //Act
            var actual = _target.GetPublishers(PublisherAndPublicationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publication with null keys test.
        /// Expectation: Result should be empty list.
        /// </summary>
        [TestMethod]
        public void GetPublishersForNullRequestTest()
        {
            //Act
            var actual = _target.GetPublishers(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publisher and other source data.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublishersAndDocumentSourceDataFromSolrTest()
        {
            //Arrange
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllPublisherAndDocumentSources);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);

            //Act
            var actual = _target.GetPublisherWithTitle();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Arbeidsrechtelijke themata - druk: 7 - 2020", actual.ElementAt(0).DisplayCode);
            Assert.AreEqual(0, actual.ElementAt(0).Id);
            Assert.AreEqual("Arbeidsrechtelijke themata - druk: 7 - 2020", actual.ElementAt(0).PublicationTitle);
            Assert.AreEqual("Wolters Kluwer", actual.ElementAt(0).PublisherName);
            Assert.AreEqual("9789013150991", actual.ElementAt(0).Isbn);
            Assert.AreEqual("DIGIBIEB", actual.ElementAt(0).SourceType);
        }

        /// <summary>
        /// Scenario: Test get publisher and document source.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublishersAndDocumentSourceFromSolrNullTest()
        {
            //Arrange
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllPublisherAndDocumentSourcesNullResult);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtos);

            //Act
            var actual = _target.GetPublisherWithTitle();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publication title from publisher test..
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void PublicationTitlesForPublisherReportTest()
        {
            //Arrange
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllPublisherAndDocumentSources);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtosNullTest);

            //Act
            var actual = _target.GetPublisherWithTitle();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get all publication title from publisher test..
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void AllPublicationTitlesForPublisherReportTest()
        {
            //Arrange
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllPublisherAndDocumentSources);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtosNullTest);

            //Act
            var actual = _target.GetPublisherWithTitle();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get all publication title from publisher test for all publisher..
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void AllPublicationTitlesForAllPublisherReportTest()
        {
            //Arrange
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllPublisherAndDocumentSources);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitleDtosNullTest);

            //Act
            var actual = _target.GetPublisherWithTitle();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publishers of company when no companies found in request parameter.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublishersOfCompaniesWithNullRequestTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllPublisherData);

            //Act
            var actual = _target.GetPublishersOfCompanies(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(8, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publishers of company when no companies found in request parameter.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublishersOfCompaniesTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) => { actualQueryBuilder = query; }).Returns(AllPublisherData);

            //Act
            var actual = _target.GetPublishersOfCompanies(new List<int> { 1, 2 });

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.Query);
            var actualCompaniesInRequest = (SolrMultipleValueFieldQuery)actualQueryBuilder.Query;
            Assert.IsTrue(string.Equals(AppUsageIndex.CompanyId, actualCompaniesInRequest.FieldName, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(actualCompaniesInRequest.FieldValues.Any());
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(8, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publication titles when request does not have any publisher.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetPublicationTitlesWithNullRequestTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AllPublisherData);

            //Act
            var actual = _target.GetPublicationTitles((PublicationRequest)null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.HasItem());
        }

        /// <summary>
        /// Scenario: Test get publication titles when request does not have any publisher.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPublicationTitlesByPublishersTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var request = new PublicationRequest();
            request.CompanyIds.AddRange(new List<int> { 1, 2 });
            request.Publishers.AddRange(new List<string> { "Diversen", "Kluwer" });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder query) => { actualQueryBuilder = query; }).Returns(PublicationTitlesOfPublishers);
            _mockPublisherRepository.Setup(x => x.GetPublicationTitles()).Returns(PublicationTitlesOfPublishersData);

            //Act
            var actual = _target.GetPublicationTitles(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.Query);
            var actualCompaniesInRequest = (SolrMultipleValueFieldQuery)actualQueryBuilder.Query;
            Assert.IsTrue(string.Equals(AppUsageIndex.CompanyId, actualCompaniesInRequest.FieldName, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(actualCompaniesInRequest.FieldValues.Any());
            Assert.AreEqual(2, actualCompaniesInRequest.FieldValues.Count());
            var actualPublishersInRequest = (SolrMultipleValueFieldQuery)actualQueryBuilder.FilterQueries.FirstOrDefault();
            Assert.IsNotNull(actualPublishersInRequest);
            Assert.IsTrue(string.Equals(AppUsageIndex.PublisherSearch, actualPublishersInRequest.FieldName, StringComparison.OrdinalIgnoreCase));
            Assert.IsTrue(actualPublishersInRequest.FieldValues.Any());
            Assert.AreEqual(2, actualPublishersInRequest.FieldValues.Count());
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(5, actual.Count);
        }

        /// <summary>
        /// Scenario: Test get publisher.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetPublishersTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherData);

            //Act
            var actual = _target.GetPublishers();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Accounts", actual.ElementAt(0));
            Assert.AreEqual("ITew", actual.ElementAt(1));
            Assert.AreEqual("NINTec", actual.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test get the source type data.
        /// Expectation: Response will be not null.
        /// </summary>
        [TestMethod]
        public void GetSourceTypeDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SourceTypeData);

            //Act
            var actual = _target.GetSourceTypes();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.Count);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the publisher response data.
        /// </summary>
        /// <value>
        /// The publisher response data.
        /// </value>
        private static SolrResult AllPublisherData => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    "Publisher", new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("Adlib", 52),
                        new KeyValuePair<string, int>("Ars Aequi",20),
                        new KeyValuePair<string, int>("Bibis",20),
                        new KeyValuePair<string, int>("BJU",20),
                        new KeyValuePair<string, int>("CROW", 83),
                        new KeyValuePair<string, int>("deLex", 83),
                        new KeyValuePair<string, int>("Diversen",20),
                        new KeyValuePair<string, int>("Kluwer",20)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the publication titles of publishers.
        /// </summary>
        /// <value>
        /// The publication titles of publishers.
        /// </value>
        private static SolrResult PublicationTitlesOfPublishers => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    "DocumentSource", new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("Data Juridica", 52),
                        new KeyValuePair<string, int>("European Banking Authority",20),
                        new KeyValuePair<string, int>("Bouwrecht",50),
                        new KeyValuePair<string, int>("Journaal Ondernemingsrecht",10),
                        new KeyValuePair<string, int>("Nederlands Juristenblad",20)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the publication titles of publishers data.
        /// </summary>
        /// <value>
        /// The publication titles of publishers data.
        /// </value>
        private static List<PublicationTitleDTO> PublicationTitlesOfPublishersData => new List<PublicationTitleDTO>
        {
            new PublicationTitleDTO {Name = "Data Juridica", PublisherName = "Diversen", Displaycode = "DJ"},
            new PublicationTitleDTO {Name = "European Banking Authority", PublisherName = "Diversen", Displaycode = "EBA"},
            new PublicationTitleDTO {Name = "Bouwrecht", PublisherName = "Kluwer", Displaycode = "BR"},
            new PublicationTitleDTO {Name = "Journaal Ondernemingsrecht", PublisherName = "Kluwer", Displaycode = "JONDR"},
            new PublicationTitleDTO {Name = "Nederlands Juristenblad", PublisherName = "Kluwer", Displaycode = "NJB"}
        };

        /// <summary>
        /// Gets the publisher response data.
        /// </summary>
        /// <value>
        /// The publisher response data.
        /// </value>
        private static SolrResult PublisherData => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                            {
                                {
                                    "Publisher", new List<KeyValuePair<string, int>>
                                        {
                                            new KeyValuePair<string, int>("NINTec", 52),
                                            new KeyValuePair<string, int>("ITew", 83),
                                            new KeyValuePair<string, int>("Accounts",20)
                                        }
                                }
                            }
        };

        /// <summary>
        /// Gets the publisher response data.
        /// </summary>
        /// <value>
        /// The publisher response data.
        /// </value>
        private static SolrResult PublicationTitles => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                            {
                                {
                                    "DocumentSource", new List<KeyValuePair<string, int>>
                                        {
                                            new KeyValuePair<string, int>("Maandblad voor Ondernemingsrecht (MvO)", 52),
                                            new KeyValuePair<string, int>("Arbeidsrechtelijke themata - druk: 7 - 2020", 83),
                                            new KeyValuePair<string, int>("Justitiële Verkenningen (JusVer)",20)
                                        }
                                }
                            }
        };

        /// <summary>
        /// Gets all publisher and document sources.
        /// </summary>
        /// <value>
        /// All publisher and document sources.
        /// </value>
        private static SolrResult AllPublisherAndDocumentSources => new SolrResult
        {
            FacetPivots = new Dictionary<string, IList<Pivot>>
            {
                {
                    "Publisher,DocumentSource,SourceType,ISBNISSN", new List<Pivot>
                    {
                        new Pivot {Field = "Publisher", ChildPivots = Pivots, Value = "Wolters Kluwer"},
                        new Pivot {Field = "Publisher", ChildPivots = Pivots, Value = "BJu"},
                        new Pivot {Field = "Publisher", Value = "Ars Aequi"}
                    }
                }
            }
        };

        /// <summary>
        /// Gets all publisher and document sources null result.
        /// </summary>
        /// <value>
        /// All publisher and document sources null result.
        /// </value>
        private static SolrResult AllPublisherAndDocumentSourcesNullResult => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                            {
                                {
                                    "DocumentSource", new List<KeyValuePair<string, int>>
                                        {
                                            new KeyValuePair<string, int>("Maandblad voor Ondernemingsrecht (MvO)", 52),
                                            new KeyValuePair<string, int>("Arbeidsrechtelijke themata - druk: 7 - 2020", 83),
                                            new KeyValuePair<string, int>("Justitiële Verkenningen (JusVer)",20)
                                        }
                                }
                            }
        };

        /// <summary>
        /// Gets the pivots.
        /// </summary>
        /// <value>
        /// The pivots.
        /// </value>
        private static IList<Pivot> Pivots => new List<Pivot>
        {
            new Pivot
            {
                Count = 2, Field = "DocumentSource", HasChildPivots = true, Value = "Arbeidsrechtelijke themata - druk: 7 - 2020", ChildPivots = new List<Pivot>
                {
                    new Pivot
                    {
                        Count = 2, Field = "SourceType", HasChildPivots = true, Value = "DIGIBIEB", ChildPivots = new List<Pivot>
                        {
                            new Pivot {Count = 2, Field = "ISBNISSN", HasChildPivots = true, Value = "9789013150991"}
                        }
                    }
                }
            },
            new Pivot {Count = 2, Field = "DocumentSource", HasChildPivots = false, Value = "Maandblad voor Ondernemingsrecht (MvO)"},
            new Pivot {Count = 2, Field = "DocumentSource", HasChildPivots = false, Value = "Justitiële Verkenningen (JusVer)"}
        };

        /// <summary>
        /// Gets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        private static List<PublicationTitleDTO> PublicationTitleDtos => new List<PublicationTitleDTO>
                    {
                        new PublicationTitleDTO {Name = "Arbeidsrechtelijke themata - druk: 7 - 2020", PublisherName = "Wolters Kluwer", Displaycode = "Arbeidsrechtelijke themata - druk: 7 - 2020"},
                        new PublicationTitleDTO {Name = "Detentie", PublisherName = "Kluwer", Displaycode = "Detentie"},
                        new PublicationTitleDTO {Name = "Justitiële Verkenningen (JusVer)", PublisherName = "BJu", Displaycode = "Justitiële Verkenningen (JusVer)"},
                        new PublicationTitleDTO {Name = "Maandblad voor Ondernemingsrecht (MvO)", PublisherName = "Ars Aequi", Displaycode = "Maandblad voor Ondernemingsrecht (MvO)"}
                    };

        /// <summary>
        /// Gets the publication title null test.
        /// </summary>
        /// <value>
        /// The publication title null test.
        /// </value>
        private static List<PublicationTitleDTO> PublicationTitleDtosNullTest => null;

        /// <summary>
        /// Gets the publication titles null response data.
        /// </summary>
        /// <value>
        /// The publication titles null response data.
        /// </value>
        private static SolrResult PublicationTitlesNullResponse => null;

        /// <summary>
        /// Gets the publisher null response.
        /// </summary>
        /// <value>
        /// The publisher null response.
        /// </value>
        private static SolrResult PublisherNullResponse => null;

        /// <summary>
        /// Gets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        private static PublisherAndPublicationRequest PublisherAndPublicationRequest => new PublisherAndPublicationRequest
        {
            CompanyIds = new List<int> { 1 },
            Publisher = "new publisher",
            PublicationTitle = "new"
        };

        /// <summary>
        /// Gets the publisher and publication request without publisher filter.
        /// </summary>
        /// <value>
        /// The publisher and publication request without publisher filter.
        /// </value>
        private static PublisherAndPublicationRequest PublisherAndPublicationRequestWithoutPublisherFilter => new PublisherAndPublicationRequest
        {
            CompanyIds = new List<int> { 1 },
            Publisher = "",
            PublicationTitle = "new"
        };

        /// <summary>
        /// Gets the publisher and publication request for publisher logon.
        /// </summary>
        /// <value>
        /// The publisher and publication request for publisher logon.
        /// </value>
        private static PublisherAndPublicationRequest PublisherAndPublicationRequestForPublisherLogon => new PublisherAndPublicationRequest
        {
            CompanyIds = new List<int> { 1 },
            Publisher = "new publisher",
            PublicationTitle = "new",
            LoggedInUserId = 3
        };

        /// <summary>
        /// Gets the publisher dto.
        /// </summary>
        /// <value>
        /// The publisher dto.
        /// </value>
        private static PublisherDTO PublisherDto => new PublisherDTO
        {
            Name = "Kluwer"
        };

        /// <summary>
        /// Gets the company DTO list.
        /// </summary>
        /// <value>
        /// The company DTO list.
        /// </value>
        private static List<CompanyDTO> CompanyDtoList
        {
            get
            {
                var companyDataList = new List<CompanyDTO>();
                var companyData = new CompanyDTO { CompID = 1, Name = "test company" };
                companyDataList.Add(companyData);
                companyData = new CompanyDTO { CompID = 2, Name = "test company 2" };
                companyDataList.Add(companyData);
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the company dto without data.
        /// </summary>
        /// <value>
        /// The company dto without data.
        /// </value>
        private static List<CompanyDTO> CompanyDtoWithoutData => new List<CompanyDTO>();

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources list.
        /// </value>
        private static List<string> Sources
        {
            get
            {
                var sourceList = new List<string>
                {
                    "test1",
                    "test2"
                };
                return sourceList;
            }
        }

        /// <summary>
        /// Gets the source type data.
        /// </summary>
        /// <value>
        /// The source type data.
        /// </value>
        private static SolrResult SourceTypeData => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    "SourceType", new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("GOVMNT", 1594433),
                        new KeyValuePair<string, int>("JOURNAL", 100071),
                        new KeyValuePair<string, int>("INTERNAL",100071),
                        new KeyValuePair<string, int>("NEWSLETTER", 100071),
                        new KeyValuePair<string, int>("COMMENT", 100071),
                        new KeyValuePair<string, int>("BOOK", 100071),
                        new KeyValuePair<string, int>("TOOL", 100071),
                        new KeyValuePair<string, int>("DIGIBIEB", 100071),
                        new KeyValuePair<string, int>("MODEL", 100071),
                        new KeyValuePair<string, int>("BLOG", 100071),
                        new KeyValuePair<string, int>("OTHER", 100071),
                        new KeyValuePair<string, int>("BOOK_KIOSK", 100071),
                        new KeyValuePair<string, int>("WEBSITE", 100071)
                    }
                }
            }
        };

        #endregion
    }
}
