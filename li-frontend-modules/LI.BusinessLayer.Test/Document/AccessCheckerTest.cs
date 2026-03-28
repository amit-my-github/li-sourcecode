using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Access checker test class
    /// </summary>
    [TestClass]
    public class AccessCheckerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessChecker _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock content API whitelisted ip address repository
        /// </summary>
        private Mock<IContentApiWhitelistedIpAddressRepository> _mockContentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The mock content API publisher access repository
        /// </summary>
        private Mock<IContentApiPublisherAccessRepository> _mockContentApiPublisherAccessRepository;

        /// <summary>
        /// The access check unit of work
        /// </summary>
        private IAccessCheckUnitOfWork _accessCheckUnitOfWork;

        /// <summary>
        /// The source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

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
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockAccessCodeFilterProvider.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockContentApiWhitelistedIpAddressRepository = new Mock<IContentApiWhitelistedIpAddressRepository>();
            _mockContentApiPublisherAccessRepository = new Mock<IContentApiPublisherAccessRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSourceInformationProvider.SetupAllProperties();

            _accessCheckUnitOfWork = new AccessCheckUnitOfWork(_mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockContentApiWhitelistedIpAddressRepository.Object, _mockContentApiPublisherAccessRepository.Object, new Mock<ICompanySiteAccessRepository>().Object, new Mock<UserPreferencesRepository>().Object);
            _target = new AccessChecker(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object, _accessCheckUnitOfWork, _mockSourceInformationProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test HasAccess method.
        /// Expectation: It should return true.
        /// </summary>
        [TestMethod]
        public void HasAccessTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actual = _target.HasAccess("11372637", 1);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test HasAccess method when no access.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void HasNoAccessTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(NoResultTestData);

            //Act
            var actual = _target.HasAccess("11372637", 1);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test  user has access to document api.
        /// Expectation: It should return true.
        /// </summary>
        [TestMethod]
        public void IsAllowToUseDocumentApiTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsAllowToUseDocumentApi(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsAllowToUseDocumentApi(115430);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test user has access to document api.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsAllowToUseDocumentApiFalseTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsAllowToUseDocumentApi(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsAllowToUseDocumentApi(115430);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsAllowToUseContentApi method.
        /// Expectation: It should return true.
        /// </summary>
        [TestMethod]
        public void IsAllowToUseContentApiTest()
        {
            //Arrange
            const int userId = 1;
            const string clientIpAddress = "192.168.10.1";
            _mockCompanyRepository.Setup(x => x.IsAllowAccessToContentApi(It.IsAny<int>())).Returns(true);
            _mockContentApiWhitelistedIpAddressRepository.Setup(x => x.IsWhitelisted(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsAllowToUseContentApi(userId, clientIpAddress);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsAllowToUseContentApi method when IP address is not whitelisted.
        /// Expectation: It should return false.
        /// </summary>
        [TestMethod]
        public void IsAllowToUseContentApiWhenIpAddressIsNotWhitelistedTest()
        {
            //Arrange
            const int userId = 1;
            const string clientIpAddress = "192.168.10.1";
            _mockCompanyRepository.Setup(x => x.IsAllowAccessToContentApi(It.IsAny<int>())).Returns(true);
            _mockContentApiWhitelistedIpAddressRepository.Setup(x => x.IsWhitelisted(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.IsAllowToUseContentApi(userId, clientIpAddress);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsAccessibleViaContentApi method.
        /// Expectation: It should return true.
        /// </summary>
        [TestMethod]
        public void IsAccessibleViaContentApiTest()
        {
            //Arrange
            const int userId = 1;
            const string documentId = "11372637";
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(UserData);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);
            _mockContentApiPublisherAccessRepository.Setup(x => x.GetPublisherAccessByUserId(It.IsAny<int>())).Returns(new List<string> { "Kluwer", "SDU" });

            //Act
            var actual = _target.IsAccessibleViaContentApi(documentId, userId);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method for testing the Gets the document with access check method for null request.
        /// Expectation: Response should not be null
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckForNullRequestTest()
        {
            //Act
            var actual = _target.GetDocumentWithAccessCheck(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for testing the Gets the document with access check method For Anonymous User.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckForAnonymousUserTest()
        {
            //Arrange
            var requestData = new DocumentAccessCheckRequest
            {
                CompanyId = 1,
                UserId = 1,
                DocumentId = "457891",
                Publisher = "Test",
                CheckAccessOfUrl = false,
                IsAnonymousUser = true
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetDocumentWithAccessCheck(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DocumentNotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for testing the Gets the document with access check method.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckTest()
        {
            //Arrange
            var documentAccessCheckRequest = new DocumentAccessCheckRequest
            {
                CompanyId = 1,
                UserId = 1,
                DocumentId = "457891",
                Publisher = "Test",
                CheckAccessOfUrl = false,
                IsAnonymousUser = false
            };
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetDocumentWithAccessCheck(documentAccessCheckRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual("456781", actual.DocumentData.Id);
            Assert.AreEqual("Kluwer", actual.DocumentData.Publisher);
            Assert.AreEqual("DEFAULT", actual.DocumentData.DocumentVisibility);
            Assert.AreEqual(LawDocumentType.NLLaw, actual.DocumentData.LawDocumentType);
            Assert.AreEqual("123", actual.DocumentData.LawId);
        }

        /// <summary>
        /// Scenario: Test method for testing the Gets the document with access check method with URL.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckWithUrlTest()
        {
            //Arrange
            var documentAccessCheckRequest = new DocumentAccessCheckRequest
            {
                CompanyId = 1,
                UserId = 1,
                Publisher = "Kluwer",
                CheckAccessOfUrl = true,
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl"
            };
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetDocumentWithAccessCheck(documentAccessCheckRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual("456781", actual.DocumentData.Id);
            Assert.AreEqual("Kluwer", actual.DocumentData.Publisher);
            Assert.AreEqual("DEFAULT", actual.DocumentData.DocumentVisibility);
            Assert.AreEqual(LawDocumentType.NLLaw, actual.DocumentData.LawDocumentType);
            Assert.AreEqual("123", actual.DocumentData.LawId);
        }

        /// <summary>
        /// Scenario: Test method for testing the Gets the document with access check method with solr result.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckWithSolrResultTest()
        {
            //Arrange
            var documentAccessCheckRequest = new DocumentAccessCheckRequest
            {
                CompanyId = 1,
                UserId = 1,
                Publisher = "Kluwer",
                CheckAccessOfUrl = true,
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl"
            };
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetDocumentWithAccessCheck(documentAccessCheckRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for testing the Gets the document with access check method for null document.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckForNullDocumentTest()
        {
            //Arrange
            var documentAccessCheckRequest = new DocumentAccessCheckRequest
            {
                CompanyId = 1,
                UserId = 1,
                Publisher = "Kluwer",
                CheckAccessOfUrl = true,
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl",
                Source = "Test"
            };
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);
            _mockSourceInformationProvider.Setup(x => x.GetSourceByCodeOrPublisher(It.IsAny<string>(), It.IsAny<string>())).Returns(new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Publisher, "Kluwer"),
                    new DocumentField(SearchIndex.AccessCode, new[] {"\"_FREE_\""}),
                    new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"})
                }
            });

            //Act
            var actual = _target.GetDocumentWithAccessCheck(documentAccessCheckRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DocumentNotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for testing the Gets the document with access check method when access on url is not there.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckForAccessOfUrlTest()
        {
            //Arrange
            var documentAccessCheckRequest = new DocumentAccessCheckRequest
            {
                CompanyId = 1,
                UserId = 1,
                Publisher = "Kluwer",
                CheckAccessOfUrl = false,
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl",
                Source = "Test"
            };
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);
            _mockSourceInformationProvider.Setup(x => x.GetSourceByCodeOrPublisher(It.IsAny<string>(), It.IsAny<string>())).Returns(new SolrDocument
            {
                Fields = new List<DocumentField>
                {
                    new DocumentField(SearchIndex.Publisher, "Kluwer"),
                    new DocumentField(SearchIndex.AccessCode, new[] {"\"_FREE_\""}),
                    new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"})
                }
            });

            //Act
            var actual = _target.GetDocumentWithAccessCheck(documentAccessCheckRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual("Kluwer", actual.DocumentData.Publisher);
        }

        /// <summary>
        /// Scenario:Test method for testing Get the document with access check method for null user identifier.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithAccessCheckForNullUserIdTest()
        {
            //Arrange
            var documentAccessCheckRequest = new DocumentAccessCheckRequest
            {
                CompanyId = 1,
                Publisher = "Test",
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl"
            };

            //Act
            var actual = _target.GetDocumentWithAccessCheck(documentAccessCheckRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the document by URL with access check method.
        /// Expectation: Response should be success
        /// </summary>
        [TestMethod]
        public void GetDocumentByUrlWithAccessCheck()
        {
            //Arrange            
            var document = new DocumentByUrlWithAccessCheckRequest
            {
                DocumentUrl = "https://wetten.overheid.nl",
                UserId = 1,
                CompanyId = 1
            };
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetDocumentByUrlWithAccessCheck(document);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.AccessStatus);
            Assert.AreEqual("456781", actual.DocumentId);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static AppUserDTO UserData => new AppUserDTO { UserID = 1, FullName = "Test", Email = "test@li.comx", CompanyName = "test", CompID = 526 };

        /// <summary>
        /// Gets the result test data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult ResultTestData()
        {
            return new SolrResult
            {
                NumberFound = 1
            };
        }

        /// <summary>
        /// No result test data.
        /// </summary>
        /// <returns></returns>
        private static SolrResult NoResultTestData()
        {
            return new SolrResult
            {
                NumberFound = 0
            };
        }

        /// <summary>
        /// Gets the solr result.
        /// </summary>
        /// <value>
        /// The solr result.
        /// </value>
        private static SolrResult SolrResult =>
            new SolrResult
            {
                NumberFound = 1,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "Kluwer"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"\"_FREE_\""}),
                            new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                            new DocumentField(SearchIndex.DocumentVisibility, new []{"DEFAULT"}),
                            new DocumentField(SearchIndex.Id,"456781"),
                            new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                            new DocumentField(SearchIndex.LawId,"123"),
                            new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00, DateTimeKind.Unspecified), DateTimeKind.Utc), typeof(DateTime?)),
                        }
                    }
                }
            };

        #endregion
    }
}
