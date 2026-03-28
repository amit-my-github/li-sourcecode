using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Library;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Catalog widget manager test class
    /// </summary>
    [TestClass]
    public class CatalogWidgetManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICatalogWidgetManager _target;

        /// <summary>
        /// The mock homepage library catalog repository
        /// </summary>
        private Mock<IHomepageLibraryCatalogRepository> _mockHomepageLibraryCatalogRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock library catalog repository
        /// </summary>
        private Mock<ILibraryCatalogRepository> _mockLibraryCatalogRepository;

        /// <summary>
        /// The mock catalog widget unit of work
        /// </summary>
        private ICatalogWidgetUnitOfWork _catalogWidgetUnitOfWork;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageLibraryCatalogRepository = new Mock<IHomepageLibraryCatalogRepository>();
            _mockHomepageLibraryCatalogRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockLibraryCatalogRepository = new Mock<ILibraryCatalogRepository>();
            _mockLibraryCatalogRepository.SetupAllProperties();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _catalogWidgetUnitOfWork = new CatalogWidgetUnitOfWork(_mockHomepageLibraryCatalogRepository.Object, _mockLibraryCatalogRepository.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object);
            _target = new CatalogWidgetManager(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockSubSiteInformation.Object, _catalogWidgetUnitOfWork, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario:Test method to test Checks the catalog add on homepage for maximum limit reached .
        /// Expectation: Response should be maximum limit reached.
        /// </summary>
        [TestMethod]
        public void CheckCatalogAddOnHomepageForMaximumLimitReachedTest()
        {
            //Arrange
            var request = new HomepageCatalogRequest
            {
                UserId = 1,
                CompanyId = 1,
                Department = "IT",
                DocumentId = "345611",
                FunctionArea = "Test",
                IsDeleted = true,
                IsPinned = true
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetAddedCatalogOnHomepageCount(It.IsAny<int>())).Returns(26);


            //Act
            var actual = _target.CheckCatalogAddOnHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual.Status);
        }

        /// <summary>
        /// Scenario:Test method to test Checks the catalog add on homepage for maximum limit reach method .
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void CheckCatalogAddOnHomepageTest()
        {
            //Arrange
            var request = new HomepageCatalogRequest
            {
                UserId = 1,
                CompanyId = 1,
                Department = "IT",
                DocumentId = "345611",
                FunctionArea = "Test",
                IsDeleted = true,
                IsPinned = true
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetAddedCatalogOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockLibraryCatalogRepository.Setup(x => x.GetLibraryCatalogByDocumentId(It.IsAny<string>(), It.IsAny<int>())).Returns(LibraryCatalogDetails);

            //Act
            var actual = _target.CheckCatalogAddOnHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(345611, actual.IsCatalogAddedOnHomepages.Id);
            Assert.AreEqual(ResponseStatus.Confirm, actual.IsCatalogAddedOnHomepages.Status);
            Assert.AreEqual("Catalog", actual.IsCatalogAddedOnHomepages.Name);
        }

        /// <summary>
        /// Scenario:Test method for testing the Saves the catalog on homepage for null request method.
        /// Expectation: Response should be Invalid
        /// </summary>
        [TestMethod]
        public void SaveCatalogOnHomepageForNullRequestTest()
        {
            //Act
            var actual = _target.SaveCatalogOnHomepage(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario:Test method for testing Saves the catalog on homepage for maximum limit reached method.
        /// Expectation: Response should be already exists.
        /// </summary>
        [TestMethod]
        public void SaveCatalogOnHomepageForMaxLimitReachedTest()
        {
            //Arrange
            var request = new HomepageCatalogRequest
            {
                UserId = 1,
                CompanyId = 1,
                Department = "IT",
                DocumentId = "345611",
                FunctionArea = "Test",
                IsDeleted = true,
                IsPinned = true
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetAddedCatalogOnHomepageCount(It.IsAny<int>())).Returns(26);

            //Act
            var actual = _target.SaveCatalogOnHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario:Test method for testing Saves the catalog on homepage method.
        /// Expectation: Response should be already exists.
        /// </summary>
        [TestMethod]
        public void SaveCatalogOnHomepageTest()
        {
            //Arrange
            var request = new HomepageCatalogRequest
            {
                UserId = 1,
                CompanyId = 1,
                Department = "IT",
                DocumentId = "345611",
                FunctionArea = "Test",
                IsDeleted = true,
                IsPinned = true
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetAddedCatalogOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageLibraryCatalogRepository.Setup(x=>x.AddCatalogOnHomepage(It.IsAny<HomepageLibraryCatalog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            
            //Act
            var actual = _target.SaveCatalogOnHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockHomepageLibraryCatalogRepository.Verify(x=>x.AddCatalogOnHomepage(It.IsAny<HomepageLibraryCatalog>()), Times.Once);
            _mockLogger.Verify(x=>x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method for testing Gets the homepage catalogs method.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetHomepageCatalogsTest()
        {
            //Arrange
            var request = new HomepageCatalogRequest
            {
                UserId = 1
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(123);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetHomepageCatalogDocumentIds(It.IsAny<int>())).Returns(new List<string> { "123456", "4567823" });
            _mockLibraryCatalogRepository.Setup(x => x.GetHomepageCatalogDetails(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(LibraryCatalog);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibrarySolrResult);

            //Act
            var actual = _target.GetHomepageCatalogs(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.ElementAt(0).IsPinned);
            Assert.AreEqual("345611", actual.ElementAt(0).DocumentId);
            Assert.AreEqual("Catalog", actual.ElementAt(0).Title);
            Assert.AreEqual("Boeken", actual.ElementAt(0).DocumentType);
            Assert.AreEqual("Test", actual.ElementAt(0).Publisher);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario:Test method for testing Gets the homepage catalogs method without php suggestion.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetHomepageCatalogsWithoutPhpSuggestionTest()
        {
            //Arrange
            var request = new HomepageCatalogRequest
            {
                UserId = 1
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetHomepageCatalogs(It.IsAny<int>())).Returns(HomepageCatalog);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(123);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetHomepageCatalogDocumentIds(It.IsAny<int>())).Returns(new List<string> { "123456", "4567823" });
            _mockLibraryCatalogRepository.Setup(x => x.GetHomepageCatalogDetails(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(LibraryCatalog);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.GetHomepageCatalogs(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.ElementAt(0).IsPinned);
            Assert.AreEqual("345611", actual.ElementAt(0).DocumentId);
            Assert.AreEqual("Catalog", actual.ElementAt(0).Title);
            Assert.AreEqual("Boeken", actual.ElementAt(0).DocumentType);
            Assert.AreEqual("Test", actual.ElementAt(0).Publisher);
        }

        /// <summary>
        /// Scenario: Testing method to test Changes the pinned catalog status of personal homepage method for null request.
        /// Expectation: response should be not found
        /// </summary>
        [TestMethod]
        public void ChangePinnedCatalogStatusOfPersonalHomepageForNullRequestTest()
        {
            //Act
            var actual = _target.ChangePinnedCatalogStatusOfPersonalHomepage(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Testing method to test Changes the pinned catalog status of personal homepage method for max limit reached.
        /// Expectation: response should be max limit reached.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCatalogStatusOfPersonalHomepageForMaxLimitReachedTest()
        {
            //Arrange
            var request = new PinnedUnpinnedCatalogFromHomepageRequest
            {
                UserId = 1,
                CompanyId = 1,
                Department = "IT",
                DocumentId = "345611",
                FunctionArea = "Test",
                IsDeleted = true,
                IsPinned = false
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetAddedCatalogOnHomepageCount(It.IsAny<int>())).Returns(26);

            //Act
            var actual = _target.ChangePinnedCatalogStatusOfPersonalHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario: Testing method to test Changes the pinned catalog status of personal homepage method.
        /// Expectation: response should be success.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCatalogStatusOfPersonalHomepageTest()
        {
            //Arrange
            var request = new PinnedUnpinnedCatalogFromHomepageRequest
            {
                UserId = 1,
                CompanyId = 1,
                Department = "IT",
                DocumentId = "345611",
                FunctionArea = "Test",
                IsDeleted = true,
                IsPinned = true
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetAddedCatalogOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageLibraryCatalogRepository.Setup(x=>x.ChangePinnedCatalogStatusOfPersonalHomepage(It.IsAny<HomepageLibraryCatalog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.ChangePinnedCatalogStatusOfPersonalHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockHomepageLibraryCatalogRepository.Verify(x=>x.ChangePinnedCatalogStatusOfPersonalHomepage(It.IsAny<HomepageLibraryCatalog>()),Times.Once);
        }

        /// <summary>
        /// Scenario: Testing method to test Changes the pinned catalog status of personal homepage method.
        /// Expectation: response should be success.
        /// </summary>
        [TestMethod]
        public void ChangePinnedCatalogStatusOfPersonalHomepageForPinnedCatalogTest()
        {
            //Arrange
            var request = new PinnedUnpinnedCatalogFromHomepageRequest
            {
                UserId = 1,
                CompanyId = 1,
                Department = "IT",
                DocumentId = "345611",
                FunctionArea = "Test",
                IsPinned = false
            };
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetAddedCatalogOnHomepageCount(It.IsAny<int>())).Returns(2);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.ChangePinnedCatalogStatusOfPersonalHomepage(It.IsAny<HomepageLibraryCatalog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.ChangePinnedCatalogStatusOfPersonalHomepage(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockHomepageLibraryCatalogRepository.Verify(x => x.ChangePinnedCatalogStatusOfPersonalHomepage(It.IsAny<HomepageLibraryCatalog>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method for testing Gets the homepage catalogs method for null request.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void GetHomepageCatalogsForNullRequestTest()
        {
            //Act
            var actual = _target.GetHomepageCatalogs(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario:Test method for testing Gets the homepage catalogs method when no catalogs are there.
        /// Expectation: Response should  be null.
        /// </summary>
        [TestMethod]
        public void GetHomepageCatalogsForNoCatalogsTest()
        {
            //Arrange
            var request = new HomepageCatalogRequest
            {
                UserId = 1
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(123);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetHomepageCatalogDocumentIds(It.IsAny<int>())).Returns(new List<string> { "123456", "4567823" });

            //Act
            var actual = _target.GetHomepageCatalogs(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to test Remove Selected Catalog From Homepage method for null request.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void RemoveSelectedCatalogFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveSelectedCatalogFromHomepage(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test Remove Selected Catalog From Homepage method
        /// Expectation: Result should not be null and return success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RemoveSelectedCatalogFromHomepageTest()
        {
            //Arrange
            var removeCatalogFromHomepageRequest = new RemoveCatalogFromHomepageRequest
            {
                UserId = 114754,
                DocumentId = "123456"
            };
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetHomepagePinnedCatalogId(It.IsAny<int>(), It.IsAny<string>())).Returns(1);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.ChangePinnedCatalogStatusOfPersonalHomepage(It.IsAny<HomepageLibraryCatalog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            
            //Act
            var actual = _target.RemoveSelectedCatalogFromHomepage(removeCatalogFromHomepageRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(EventType.PhpRemoveItem, expectedApplicationUsageLog.ElementAt(0).EventId);
        }

        /// <summary>
        /// Scenario: Test method to test Remove Selected Catalog From Homepage when catalog Not Found method
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void RemoveSelectedCatalogFromHomepageNotFoundTest()
        {
            //Arrange
            var removeCatalogFromHomepageRequest = new RemoveCatalogFromHomepageRequest
            {
                UserId = 114754,
                DocumentId = "123456"
            };
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockHomepageLibraryCatalogRepository.Setup(x => x.GetHomepagePinnedCatalogId(It.IsAny<int>(), It.IsAny<string>())).Returns(0);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RemoveSelectedCatalogFromHomepage(removeCatalogFromHomepageRequest);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region TestData

        private static ICollection<LibraryCatalogDTO> LibraryCatalog
        {
            get
            {
                return new List<LibraryCatalogDTO>
                {
                    new LibraryCatalogDTO
                    {
                        DocumentId = "345611",
                        Title = "Catalog",
                        DocumentType = "Boeken",
                        Publisher = "Test"
                    }
                };
            }
        }

        private static ICollection<HomepageLibraryCatalogDTO> HomepageCatalog
        {
            get
            {
                return new List<HomepageLibraryCatalogDTO>
                {
                    new HomepageLibraryCatalogDTO
                    {
                        DocumentId = "345611",
                        IsDeleted = true,
                        IsPinned = true
                    }

                };
            }
        }

        /// <summary>
        /// Gets or sets the application user.
        /// </summary>
        /// <value>
        /// The application user.
        /// </value>
        private static AppUserDTO AppUser
        {
            get
            {
                return new AppUserDTO
                {
                    Email = "user1@li.com",
                    FunctionArea = "Coding",
                    Department = "IT",
                    FullName = "User1",
                    CompID = 1
                };
            }
        }

        /// <summary>
        /// Gets the library catalog details.
        /// </summary>
        /// <value>
        /// The library catalog details.
        /// </value>
        public static LibraryCatalogDTO LibraryCatalogDetails => new LibraryCatalogDTO
        {
            DocumentId = "345611",
            Title = "Catalog",
            DocumentType = "Boeken",
            Publisher = "Test"
        };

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

        #endregion
    }
}
