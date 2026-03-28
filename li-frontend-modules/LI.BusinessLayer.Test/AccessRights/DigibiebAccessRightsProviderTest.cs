using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Digibieb access rights provider test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DigibiebAccessRightsProviderTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

        /// <summary>
        /// The access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The access rights detail repository
        /// </summary>
        private Mock<IAccessRightsDetailRepository> _mockAccessRightsDetailRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The publisher contract repository
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

        /// <summary>
        /// The site access code mapping repository
        /// </summary>
        private Mock<ISiteAccessCodeMappingRepository> _mockSiteAccessCodeMappingRepository;

        /// <summary>
        /// The access rights profile repository
        /// </summary>
        private Mock<IAccessRightsProfileRepository> _mockAccessRightsProfileRepository;

        /// <summary>
        /// The access rights profile detail repository
        /// </summary>
        private Mock<IAccessRightsProfileDetailRepository> _mockAccessRightsProfileDetailRepository;

        /// <summary>
        /// The pub title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockPublisherTitleContractRepository;

        /// <summary>
        /// The app user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The access right unit of work
        /// </summary>
        private IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The target
        /// </summary>
        private IDigibiebAccessRightsProvider _target;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock book license repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock reading lock repository
        /// </summary>
        private Mock<IBookReadingLockRepository> _mockReadingLockRepository;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookPurchaseRepository> _mockBookPurchaseRepository;

        /// <summary>
        /// The mock book contract repository
        /// </summary>
        private Mock<IBookContractRepository> _mockBookContractRepository;

        /// <summary>
        /// The mock library credit repository
        /// </summary>
        private Mock<ILibraryCreditRepository> _mockLibraryCreditRepository;

        /// <summary>
        /// The mock library credit transaction repository
        /// </summary>
        private Mock<ILibraryCreditTransactionRepository> _mockLibraryCreditTransactionRepository;

        /// <summary>
        /// The mock book purchase credit transaction mapping repository
        /// </summary>
        private Mock<IBookPurchaseCreditTransactionMappingRepository> _mockBookPurchaseCreditTransactionMappingRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanyAccessRepository = new Mock<ICompanyAccessRepository>();
            _mockUserLevelAccessRepository = new Mock<IUserLevelAccessRepository>();
            _mockAccessCodeRepository = new Mock<IAccessCodeRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockAccessRightsDetailRepository = new Mock<IAccessRightsDetailRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockSiteAccessCodeMappingRepository = new Mock<ISiteAccessCodeMappingRepository>();
            _mockAccessRightsProfileRepository = new Mock<IAccessRightsProfileRepository>();
            _mockAccessRightsProfileDetailRepository = new Mock<IAccessRightsProfileDetailRepository>();
            _mockPublisherContractRepository = new Mock<IPublisherContractRepository>();
            _mockPublisherRepository = new Mock<IPublisherRepository>();
            _mockPublisherTitleContractRepository = new Mock<IPubTitleContractRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new DigibiebAccessRightsProvider(subSiteCode, _accessRightUnitOfWork, MockSolrSearcher.Object)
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
        /// Scenario: Test method for verifying the publisher 
        /// list when no digibieb access code is available in database.  
        /// Expectation: No publisher item return in this case.
        ///</summary>
        [TestMethod]
        public void GetPublisherNullableTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(new List<AccessCodesDTO>());
            const int companyId = 615;

            //Act 
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual, "Should not be null");
            Assert.AreEqual(0, actual.Count, "Should be zero");
        }

        /// <summary>
        /// Scenario: Test method for verifying the publisher 
        /// when digibieb access codes are available in db.  
        /// Expectation: Expected response should contain publishers item.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPublisherTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(3);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodeAssignedData);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Publisher).Returns(Assigned);
            _mockBookContractRepository.Setup(x => x.GetByCompanyId(It.IsAny<int>())).Returns(BookContracts);
            const int companyId = 615;

            //Act 
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(1, actual.Count, "Should not be zero");
            Assert.AreEqual("Kluwer", actual.ElementAt(0).Name, "Publisher name should be same");
            Assert.AreEqual(3, actual.ElementAt(0).SubSiteCount, "Publisher name should be same");
            Assert.AreEqual(3, actual.ElementAt(0).AccessCount, "Publisher name should be same");
            Assert.AreEqual(AccessRightAccessStatus.AllAccess, actual.ElementAt(0).AccessStatus, "Publisher name should be same");
            Assert.IsNotNull(actual.ElementAt(0).BookContract);
            Assert.AreEqual(1, actual.ElementAt(0).BookContract.License);
            Assert.AreEqual(new DateTime(2019, 10, 01, 00, 00, 00), actual.ElementAt(0).BookContract.StartDate);
            Assert.AreEqual(new DateTime(2019, 10, 10, 00, 00, 00), actual.ElementAt(0).BookContract.EndDate);
        }

        /// <summary>
        /// Scenario: Test method for verifying the publisher 
        /// when digibieb access codes are available in db.  
        /// Expectation: Expected response should contain publishers item.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetNoAccessStatusTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(3);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodeAssignedData.Clone());
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Publisher);
            _mockBookContractRepository.Setup(x => x.GetByCompanyId(It.IsAny<int>())).Returns(BookContracts);
            const int companyId = 615;

            //Act 
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(1, actual.Count, "Should not be zero");
            Assert.AreEqual("Kluwer", actual.ElementAt(0).Name, "Publisher name should be same");
            Assert.AreEqual(3, actual.ElementAt(0).SubSiteCount, "Publisher name should be same");
            Assert.AreEqual(3, actual.ElementAt(0).AccessCount, "Publisher name should be same");
            Assert.AreEqual(AccessRightAccessStatus.NoAccess, actual.ElementAt(0).AccessStatus, "Access status should be same");
            Assert.IsNotNull(actual.ElementAt(0).BookContract);
            Assert.AreEqual(1, actual.ElementAt(0).BookContract.License);
            Assert.AreEqual(new DateTime(2019, 10, 01, 00, 00, 00), actual.ElementAt(0).BookContract.StartDate);
            Assert.AreEqual(new DateTime(2019, 10, 10, 00, 00, 00), actual.ElementAt(0).BookContract.EndDate);
        }

        /// <summary>
        /// Scenario: Test method for verifying the publisher with access status
        /// when digibieb access codes are available in db.  
        /// Expectation: Expected response should contain publishers item and access status should be same.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPartialStatusTest()
        {
            //Arrange
            var solrResult = new SolrResult
            {
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.Publisher,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("Kluwer", 1)
                        }
                    }
                }
            };
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessCount(It.IsAny<int>())).Returns(3);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DsResult);
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Publisher).Returns(solrResult);
            _mockBookContractRepository.Setup(x => x.GetByCompanyId(It.IsAny<int>())).Returns((ICollection<BookContract>)null);
            const int companyId = 615;

            //Act 
            var actual = _target.GetPublishers(companyId);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(1, actual.Count, "Should not be zero");
            Assert.AreEqual("Kluwer", actual.ElementAt(0).Name, "Publisher name should be same");
            Assert.AreEqual(3, actual.ElementAt(0).SubSiteCount, "Publisher name should be same");
            Assert.AreEqual(3, actual.ElementAt(0).AccessCount, "Publisher name should be same");
            Assert.AreEqual(AccessRightAccessStatus.PartialAccess, actual.ElementAt(0).AccessStatus, "Access status should be same");
            Assert.IsNull(actual.ElementAt(0).BookContract);
        }

        /// <summary>
        /// Scenario: Test method for verifying digibieb access items when digibieb 
        /// access codes are not available in db.  
        /// Expectation: Expected response should not contain any digibieb access items.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByPublisherNullableTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(new List<AccessCodesDTO>());
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodeAssignedData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess.Clone());
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            const int companyId = 615;
            const string publisher = "Kluwer";

            //Act 
            var actual = _target.GetAccessCodesByPublisher(publisher, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual, "Should not be null");
            Assert.AreEqual(0, actual.Count, "Should be zero");
        }

        /// <summary>
        /// Scenario: Test method for verifying the digibieb access data when company has single sub site access.
        /// Expectation: Expected response should contain digibieb access code items mapped with
        /// specific publisher and contain only single sub site.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByPublisherWithSingleSubSiteTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodeAssignedData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SingleSubSiteAccess);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchaseInformationByCompany(It.IsAny<int>())).Returns(BookPurchaseInformation);
            const int companyId = 615;
            const string publisher = "Kluwer";

            //Act 
            var actual = _target.GetAccessCodesByPublisher(publisher, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(3, actual.Count, "Should not be zero");
            Assert.AreEqual(3957, actual.ElementAt(0).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", actual.ElementAt(0).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(0).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(0).Sources.Count, "Source count should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(0).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150568", actual.ElementAt(0).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(0).Sources.ElementAt(0).License, "License value should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(0).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(3958, actual.ElementAt(1).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150995", actual.ElementAt(1).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(1).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(1).Sources.Count, "Source count should be same");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", actual.ElementAt(1).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", actual.ElementAt(1).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(1).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150995", actual.ElementAt(1).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(1).Sources.ElementAt(0).License, "License value should be same");
            Assert.AreEqual(1, actual.ElementAt(1).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(1).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(1).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(1).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(3959, actual.ElementAt(2).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013144536", actual.ElementAt(2).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(2).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(2).Sources.Count, "Source count should be same");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", actual.ElementAt(2).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", actual.ElementAt(2).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(2).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013144536", actual.ElementAt(2).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(2).Sources.ElementAt(0).License, "License value should be same");
            Assert.AreEqual(new decimal(75.25), actual.ElementAt(2).Sources.ElementAt(0).Price, "Bookprice is not same");
            Assert.AreEqual(1, actual.ElementAt(2).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(2).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(2).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(2).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(DigibiebAddedFromType.Access, actual.ElementAt(0).AddedFrom);
            Assert.AreEqual(DigibiebAddedFromType.AccessAllIn, actual.ElementAt(1).AddedFrom);
            Assert.AreEqual(DigibiebAddedFromType.AnnualPackage, actual.ElementAt(2).AddedFrom);

        }

        /// <summary>
        /// Scenario: Test method for verifying the digibieb access data based on searchText value.
        /// Expectation: Expected response should contain digibieb access code items mapped with
        /// specific publisher and contain only single sub site.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByPublisherWithSearchTextTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocument);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodeAssignedData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SingleSubSiteAccess);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchaseInformationByCompany(It.IsAny<int>())).Returns(BookPurchaseInformation);
            const int companyId = 615;
            const string publisher = "Kluwer";
            const string searchText = "9789013150568";

            //Act 
            var actual = _target.GetAccessCodesByPublisher(publisher, companyId, searchText);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(1, actual.Count, "Should not be zero");
            Assert.AreEqual(3957, actual.ElementAt(0).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", actual.ElementAt(0).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(0).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(0).Sources.Count, "Source count should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(0).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150568", actual.ElementAt(0).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(0).Sources.ElementAt(0).License, "License value should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(0).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(DigibiebAddedFromType.Access, actual.ElementAt(0).AddedFrom);
        }

        /// <summary>
        /// Scenario: Test method for verifying the digibieb access data when company has multiple subsite access 
        /// Expectation: Expected response should contain digibieb access code items mapped with
        /// specific publisher and contain multiple sub site items.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByPublisherWithMultipleSubSiteTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodeAssignedData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchaseInformationByCompany(It.IsAny<int>())).Returns(BookPurchaseInformation);
            const int companyId = 615;
            const string publisher = "Kluwer";

            //Act 
            var actual = _target.GetAccessCodesByPublisher(publisher, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(3, actual.Count, "Should not be zero");

            Assert.AreEqual(3957, actual.ElementAt(0).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", actual.ElementAt(0).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(0).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(0).Sources.Count, "Source count should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(0).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150568", actual.ElementAt(0).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(0).Sources.ElementAt(0).License, "License value should be same");
            Assert.IsNotNull(actual.ElementAt(0).SubSites, "SubSite list should not be null");
            Assert.AreEqual(3, actual.ElementAt(0).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(0).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(DigibiebAddedFromType.Access, actual.ElementAt(0).AddedFrom);
            Assert.AreEqual(3, actual.ElementAt(0).SubSites.ElementAt(1).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("PI", actual.ElementAt(0).SubSites.ElementAt(1).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(1).HasAccess, "SubSite count should be same");
            Assert.AreEqual(2, actual.ElementAt(0).SubSites.ElementAt(2).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("TI", actual.ElementAt(0).SubSites.ElementAt(2).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(2).HasAccess, "SubSite count should be same");
            Assert.AreEqual(3958, actual.ElementAt(1).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150995", actual.ElementAt(1).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(1).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(1).Sources.Count, "Source count should be same");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", actual.ElementAt(1).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", actual.ElementAt(1).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(1).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150995", actual.ElementAt(1).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(1).Sources.ElementAt(0).License, "License value should be same");
            Assert.IsNotNull(actual.ElementAt(1).SubSites, "SubSite list should not be null");
            Assert.AreEqual(3, actual.ElementAt(1).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(1).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(1).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(1).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(3, actual.ElementAt(1).SubSites.ElementAt(1).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("PI", actual.ElementAt(1).SubSites.ElementAt(1).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(1).SubSites.ElementAt(1).HasAccess, "SubSite count should be same");
            Assert.AreEqual(2, actual.ElementAt(1).SubSites.ElementAt(2).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("TI", actual.ElementAt(1).SubSites.ElementAt(2).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(1).SubSites.ElementAt(2).HasAccess, "SubSite count should be same");
            Assert.AreEqual(3959, actual.ElementAt(2).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013144536", actual.ElementAt(2).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(2).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(2).Sources.Count, "Source count should be same");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", actual.ElementAt(2).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", actual.ElementAt(2).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(2).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013144536", actual.ElementAt(2).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(2).Sources.ElementAt(0).License, "License value should be same");
            Assert.IsNotNull(actual.ElementAt(2).SubSites, "SubSite list should not be null");
            Assert.AreEqual(3, actual.ElementAt(2).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(2).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(2).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(2).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(3, actual.ElementAt(2).SubSites.ElementAt(1).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("PI", actual.ElementAt(2).SubSites.ElementAt(1).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(2).SubSites.ElementAt(1).HasAccess, "SubSite count should be same");
            Assert.AreEqual(2, actual.ElementAt(2).SubSites.ElementAt(2).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("TI", actual.ElementAt(2).SubSites.ElementAt(2).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(2).SubSites.ElementAt(2).HasAccess, "SubSite count should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying the the digibieb access item
        /// when company has only signal access code
        /// Expectation: Expected response should contain digibieb access code items mapped with
        /// specific publisher and contain assigned access code with assigned sub site items.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByPublisherWithAssignedAccessCodeTest()
        {
            //Arrange

            var bookLicense = BookLicensesEntityItems.Where(x => x.SourceId == 12345).Select(x => x).ToList();
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocuments);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(MappedAccessCode);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(MultipleSubSiteAccess);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(bookLicense);
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchaseInformationByCompany(It.IsAny<int>())).Returns((ICollection<BookPurchaseDTO>)null);
            const int companyId = 615;
            const string publisher = "Kluwer";

            //Act 
            var actual = _target.GetAccessCodesByPublisher(publisher, companyId, string.Empty);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(3, actual.Count, "Should not be zero");
            Assert.AreEqual(3957, actual.ElementAt(0).Id, "Access code Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", actual.ElementAt(0).Code, "access code value should be same");
            Assert.AreEqual(true, actual.ElementAt(0).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(0).Sources.Count, "Source count should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(true, actual.ElementAt(0).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150568", actual.ElementAt(0).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(2, actual.ElementAt(0).Sources.ElementAt(0).License, "License value should be same");
            Assert.IsNotNull(actual.ElementAt(0).SubSites, "SubSite list should not be null");
            Assert.AreEqual(3, actual.ElementAt(0).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(0).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(true, actual.ElementAt(0).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(DigibiebAddedFromType.Access, actual.ElementAt(0).AddedFrom);
            Assert.AreEqual(3, actual.ElementAt(0).SubSites.ElementAt(1).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("PI", actual.ElementAt(0).SubSites.ElementAt(1).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(1).HasAccess, "SubSite count should be same");
            Assert.AreEqual(2, actual.ElementAt(0).SubSites.ElementAt(2).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("TI", actual.ElementAt(0).SubSites.ElementAt(2).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(2).HasAccess, "SubSite count should be same");
            Assert.AreEqual(3958, actual.ElementAt(1).Id, "Access code Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150995", actual.ElementAt(1).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(1).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(1).Sources.Count, "Source count should be same");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", actual.ElementAt(1).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1", actual.ElementAt(1).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(1).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150995", actual.ElementAt(1).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(1).Sources.ElementAt(0).License, "License value should be same");
            Assert.IsNotNull(actual.ElementAt(1).SubSites, "SubSite list should not be null");
            Assert.AreEqual(3, actual.ElementAt(1).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(1).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(1).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(1).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(3, actual.ElementAt(1).SubSites.ElementAt(1).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("PI", actual.ElementAt(1).SubSites.ElementAt(1).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(1).SubSites.ElementAt(1).HasAccess, "SubSite count should be same");
            Assert.AreEqual(2, actual.ElementAt(1).SubSites.ElementAt(2).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("TI", actual.ElementAt(1).SubSites.ElementAt(2).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(1).SubSites.ElementAt(2).HasAccess, "SubSite count should be same");
            Assert.AreEqual(3959, actual.ElementAt(2).Id, "Access code Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013144536", actual.ElementAt(2).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(2).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(2).Sources.Count, "Source count should be same");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", actual.ElementAt(2).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Belastingwetten - pocketeditie 2018 - druk: 1", actual.ElementAt(2).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(2).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013144536", actual.ElementAt(2).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(2).Sources.ElementAt(0).License, "License value should be same");
            Assert.IsNotNull(actual.ElementAt(2).SubSites, "SubSite list should not be null");
            Assert.AreEqual(3, actual.ElementAt(2).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(2).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(2).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(2).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(3, actual.ElementAt(2).SubSites.ElementAt(1).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("PI", actual.ElementAt(2).SubSites.ElementAt(1).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(2).SubSites.ElementAt(1).HasAccess, "SubSite count should be same");
            Assert.AreEqual(2, actual.ElementAt(2).SubSites.ElementAt(2).SubSiteId, "SubSite count should be same");
            Assert.AreEqual("TI", actual.ElementAt(2).SubSites.ElementAt(2).SubSiteCode, "SubSite count should be same");
            Assert.AreEqual(false, actual.ElementAt(2).SubSites.ElementAt(2).HasAccess, "SubSite count should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying the digibieb access data based on source searchText value.
        /// Expectation: Expected response should contain digibieb access code items mapped with specific publisher and contain only single sub site.
        ///</summary>
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetAccessCodesByPublisherWithSourceSearchTextTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(DigibiebAccessDocument);
            _mockCompanyAccessRepository.Setup(x => x.GetDigibiebAccessCodesByCompany(It.IsAny<int>())).Returns(DigibiebAccessCodeAssignedData.Clone());
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(SingleSubSiteAccess);
            _mockBookLicenseRepository.Setup(x => x.GetBookLicenseByCompany(It.IsAny<int>())).Returns(new List<BookLicenseDTO>());
            _mockBookPurchaseRepository.Setup(x => x.GetBookPurchaseInformationByCompany(It.IsAny<int>())).Returns(BookPurchaseInformation);
            const int companyId = 615;
            const string publisher = "Kluwer";
            const string searchText = "verwijzingsinstructies";

            //Act 
            var actual = _target.GetAccessCodesByPublisher(publisher, companyId, searchText);

            //Assert
            Assert.IsNotNull(actual, "Should not be nulled");
            Assert.AreEqual(1, actual.Count, "Should not be zero");
            Assert.AreEqual(3957, actual.ElementAt(0).Id, "Id should be same");
            Assert.AreEqual("DIGIBIEB_9789013150568", actual.ElementAt(0).Code, "access code value should be same");
            Assert.AreEqual(false, actual.ElementAt(0).HasAccess, "Access code should have no access");
            Assert.AreEqual(1, actual.ElementAt(0).Sources.Count, "Source count should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).Name, "Source name should be same");
            Assert.AreEqual("Omtrent verwijzingsinstructies (1915-1952) - druk: 1", actual.ElementAt(0).Sources.ElementAt(0).DisplayCode, "Source Display name should be same");
            Assert.AreEqual(false, actual.ElementAt(0).Sources.ElementAt(0).IsActive, "Source should not ve access");
            Assert.AreEqual("9789013150568", actual.ElementAt(0).Sources.ElementAt(0).Isbn, "Isbn number hould be same");
            Assert.AreEqual(0, actual.ElementAt(0).Sources.ElementAt(0).License, "License value should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.Count, "SubSite count should be same");
            Assert.AreEqual(1, actual.ElementAt(0).SubSites.ElementAt(0).SubSiteId, "SubSite Id should be same");
            Assert.AreEqual("LI", actual.ElementAt(0).SubSites.ElementAt(0).SubSiteCode, "SubSite code should be same");
            Assert.AreEqual(false, actual.ElementAt(0).SubSites.ElementAt(0).HasAccess, "SubSite should have access");
            Assert.AreEqual(DigibiebAddedFromType.Access, actual.ElementAt(0).AddedFrom);
        }

        /// <summary>
        /// Scenario: Test GetPublisherByIsbn method to get publisher name based on isbn search.
        /// Expectation: response should be same as expected.
        ///</summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetPublisherByIsbnTest()
        {
            //Arrange
            _mockAccessCodeRepository.Setup(x => x.GetDigibiebAccessCodes()).Returns(DigibiebAccessCodes);
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PublisherName);

            //Act
            var actual = _target.GetPublisherByIsbn("1231245363453");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Kluwer", actual);
        }

        /// <summary>
        /// Scenario: Test GetPublisherByIsbn method with null ISBN.
        /// Expectation: response should be null.
        ///</summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        [TestMethod]
        public void GetPublisherByIsbnNullTest()
        {

            //Act
            var actual = _target.GetPublisherByIsbn(null);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data


        /// <summary>
        /// Gets the publisher and access codes pivot.
        /// </summary>
        /// <value>
        /// The publisher and access count.
        /// </value>
        private static SolrResult Publisher => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    SearchIndex.Publisher,
                    new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("Kluwer", 3)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the publisher and access codes pivot.
        /// </summary>
        /// <value>
        /// The publisher and assigned access count.
        /// </value>
        private static SolrResult Assigned => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    SearchIndex.Publisher,
                    new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("Kluwer", 3)
                    }
                }
            }
        };


        /// <summary>
        /// Gets the digibieb access codes.
        /// </summary>
        /// <value>
        /// The digibieb access codes.
        /// </value>
        private static ICollection<AccessCodesDTO> DigibiebAccessCodes
        {
            get
            {
                return new List<AccessCodesDTO>
                {
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150568", AccessCodeID = 3957, CompID = 615},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013150995", AccessCodeID = 3958, CompID = 615},
                    new AccessCodesDTO {AccessCode1 = "DIGIBIEB_9789013144536", AccessCodeID = 3959, CompID = 615}
                };
            }
        }

        /// <summary>
        /// Gets the book licenses entity items.
        /// </summary>
        /// <value>
        /// The book licenses entity items.
        /// </value>
        private static ICollection<BookLicenseDTO> BookLicensesEntityItems
        {
            get
            {
                return new List<BookLicenseDTO>
                {
                    new BookLicenseDTO {Id = 1, License = 2, CompanyId = 615, SourceId = 12345},
                    new BookLicenseDTO {Id = 2, License = 3, CompanyId = 615, SourceId = 12346},
                    new BookLicenseDTO {Id = 3, License = 4, CompanyId = 615, SourceId = 12347}
                };
            }
        }

        /// <summary>
        /// Gets the digibieb access documents.
        /// </summary>
        /// <value>
        /// The digibieb access documents.
        /// </value>
        private static SolrResult DigibiebAccessDocuments
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                                new DocumentField(SearchIndex.SourceId, 12345),
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150995"}),
                                new DocumentField(SearchIndex.Source, new[] {"Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150995"),
                                new DocumentField(SearchIndex.TitleText, "Wegwijzer van Waterwet naar Omgevingswet 2018 - druk: 1"),
                                new DocumentField(SearchIndex.SourceId, 12346),
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013144536"}),
                                new DocumentField(SearchIndex.Source, new[] {"Belastingwetten - pocketeditie 2018 - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013144536"),
                                new DocumentField(SearchIndex.TitleText, "Belastingwetten - pocketeditie 2018 - druk: 1"),
                                new DocumentField(SearchIndex.BookPrice, 75.25f),
                                new DocumentField(SearchIndex.SourceId, 12347),
                            }
                        }

                    }
                };
            }
        }

        /// <summary>
        /// Gets the digibieb access document.
        /// </summary>
        /// <value>
        /// The digibieb access document.
        /// </value>
        private static SolrResult DigibiebAccessDocument
        {
            get
            {
                return new SolrResult
                {
                    NumberFound = 3,
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Publisher, "Kluwer"),
                                new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789013150568"}),
                                new DocumentField(SearchIndex.Source, new[] {"Omtrent verwijzingsinstructies (1915-1952) - druk: 1"}),
                                new DocumentField(SearchIndex.IsbnIssn, "9789013150568"),
                                new DocumentField(SearchIndex.TitleText, "Omtrent verwijzingsinstructies (1915-1952) - druk: 1"),
                                new DocumentField(SearchIndex.SourceId, 12345),
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Gets the multiple sub site access.
        /// </summary>
        /// <value>
        /// The multiple sub site access.
        /// </value>
        private static DataSet MultipleSubSiteAccess
        {
            get
            {
                var subSiteInformation = new DataSet("SubSiteInformation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subSite = new DataTable("SubSite")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subSite.Clear();
                subSite.Columns.Add("Code", typeof(string));
                subSite.Columns.Add("SiteID", typeof(int));
                var subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "LI";
                subSiteDataRow["SiteID"] = 1;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "PI";
                subSiteDataRow["SiteID"] = 3;
                subSite.Rows.Add(subSiteDataRow);
                subSiteDataRow = subSite.NewRow();
                subSiteDataRow["Code"] = "TI";
                subSiteDataRow["SiteID"] = 2;
                subSite.Rows.Add(subSiteDataRow);
                subSiteInformation.Tables.Add(subSite);
                return subSiteInformation;
            }
        }

        /// <summary>
        /// Gets the digibieb access code assigned data.
        /// </summary>
        /// <value>
        /// The digibieb access code assigned data.
        /// </value>
        private static DataSet DigibiebAccessCodeAssignedData
        {
            get
            {
                var digibiebCompanyAccessDataSet = new DataSet("CompanyAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var digibiebCompanyAccessDataSetTable = new DataTable("CompanyAccessTable")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                digibiebCompanyAccessDataSetTable.Clear();
                digibiebCompanyAccessDataSetTable.Columns.Add("AccessCodeID", typeof(int));
                digibiebCompanyAccessDataSetTable.Columns.Add("SiteID", typeof(int));
                digibiebCompanyAccessDataSetTable.Columns.Add("AccessCode", typeof(string));
                digibiebCompanyAccessDataSetTable.Columns.Add("IsExcluded", typeof(bool));
                var digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3957;
                digibiebCompanyAccessDataRow["SiteID"] = 1;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150568";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3957;
                digibiebCompanyAccessDataRow["SiteID"] = 2;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150568";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3957;
                digibiebCompanyAccessDataRow["SiteID"] = 3;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150568";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3958;
                digibiebCompanyAccessDataRow["SiteID"] = 1;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150985";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3958;
                digibiebCompanyAccessDataRow["SiteID"] = 2;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150985";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3958;
                digibiebCompanyAccessDataRow["SiteID"] = 3;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150985";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3959;
                digibiebCompanyAccessDataRow["SiteID"] = 1;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150995";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3959;
                digibiebCompanyAccessDataRow["SiteID"] = 2;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150995";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataRow = digibiebCompanyAccessDataSetTable.NewRow();
                digibiebCompanyAccessDataRow["AccessCodeID"] = 3959;
                digibiebCompanyAccessDataRow["SiteID"] = 3;
                digibiebCompanyAccessDataRow["AccessCode"] = "DIGIBIEB_9789013150995";
                digibiebCompanyAccessDataRow["IsExcluded"] = false;
                digibiebCompanyAccessDataSetTable.Rows.Add(digibiebCompanyAccessDataRow);
                digibiebCompanyAccessDataSet.Tables.Add(digibiebCompanyAccessDataSetTable);
                return digibiebCompanyAccessDataSet;
            }
        }

        /// <summary>
        /// Gets the mapped access code.
        /// </summary>
        /// <value>
        /// The mapped access code.
        /// </value>
        private static DataSet MappedAccessCode
        {
            get
            {
                var mappedAccessCode = new DataSet("MappedAccessCodeDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                mappedAccessCode.Tables.Add(DigibiebAccessCodeAssignedData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == 1 && x.Field<int>("AccessCodeID") == 3957).CopyToDataTable());
                return mappedAccessCode;
            }
        }

        /// <summary>
        /// Gets the single sub site access.
        /// </summary>
        /// <value>
        /// The single sub site access.
        /// </value>
        private static DataSet SingleSubSiteAccess
        {
            get
            {
                var singleSubSiteAccess = new DataSet("SingleSubSiteAccessDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                singleSubSiteAccess.Tables.Add(MultipleSubSiteAccess.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == 1).CopyToDataTable());
                return singleSubSiteAccess;
            }
        }

        /// <summary>
        /// Gets the ds result.
        /// </summary>
        /// <value>
        /// The ds result.
        /// </value>
        private static DataSet DsResult
        {
            get
            {
                var dsResult = new DataSet("DsResultDataSet")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dsResult.Tables.Add(DigibiebAccessCodeAssignedData.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == 1 && x.Field<int>("AccessCodeID") == 3957).CopyToDataTable());
                return dsResult;
            }
        }


        /// <summary>
        /// Gets the book contracts.
        /// </summary>
        /// <value>
        /// The book contracts.
        /// </value>
        private static ICollection<BookContract> BookContracts => new List<BookContract>
        {
            new BookContract
            {
                Publisher = "Kluwer",
                License = 1,
                StartDate = new DateTime(2019, 10, 01, 00, 00, 00),
                EndDate = new DateTime(2019, 10, 10, 00, 00, 00)
            }
        };

        /// <summary>
        /// Gets the book purchase information.
        /// </summary>
        /// <value>
        /// The book purchase information.
        /// </value>
        private static ICollection<BookPurchaseDTO> BookPurchaseInformation => new List<BookPurchaseDTO>
        {
            new BookPurchaseDTO
            {
              PurchasedDate = new DateTime(2021, 01, 14, 5, 00, 00),
              AddedFrom = DigibiebAddedFromType.Access,
              SourceId = 12345
            },
            new BookPurchaseDTO
            {
                PurchasedDate = new DateTime(2021, 02, 14, 12, 00, 00),
                AddedFrom = DigibiebAddedFromType.AccessAllIn,
                SourceId = 12346
            },
            new BookPurchaseDTO
            {
                PurchasedDate = new DateTime(2021, 03, 14, 22, 00, 00),
                AddedFrom = DigibiebAddedFromType.AnnualPackage,
                SourceId = 12347
            }
        };

        /// <summary>
        /// Gets the digibieb access document.
        /// </summary>
        /// <value>
        /// The digibieb access document.
        /// </value>
        private static SolrResult PublisherName
        {
            get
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
                                new DocumentField(SearchIndex.Publisher, "Kluwer")
                            }
                        }
                    }
                };
            }
        }

        #endregion
    }
}
