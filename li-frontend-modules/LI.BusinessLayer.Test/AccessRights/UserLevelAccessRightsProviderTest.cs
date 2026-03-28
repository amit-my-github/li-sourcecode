using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// User level access rights provider test class
    /// </summary>
    [TestClass]
    public class UserLevelAccessRightsProviderTest : TestBase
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
        private Mock<IAppUserRepository> _mockApUserRepository;

        /// <summary>
        /// The user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The access right unit of work
        /// </summary>
        private IAccessRightUnitOfWork _accessRightUnitOfWork;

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

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The target
        /// </summary>
        private IUserLevelAccessRightsProvider _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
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
            _mockApUserRepository = new Mock<IAppUserRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockPublicationTitleRepository = new Mock<IPublicationTitleRepository>();
            _mockBookLicenseRepository = new Mock<IBookLicenseRepository>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockReadingLockRepository = new Mock<IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockApUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _target = new UserLevelAccessRightsProvider(subSiteCode, _accessRightUnitOfWork, _mockSolrSearcher.Object)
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
        /// Scenario: Test method for verifying user level access code list for specific user.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByUserTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSites);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetAccessCodesByUser(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = actual.ToList();
            Assert.AreEqual(2, accessCodes.Count, "Access Code count is not equal");
            Assert.AreEqual(1, accessCodes[0].Id, "Id is not equal");
            Assert.AreEqual(true, accessCodes[0].HasAccess, "Has access is not equal");
            Assert.AreEqual("SDU_AC", accessCodes[0].AccessCode, "Access code is not equal");
            Assert.AreEqual("SDU", accessCodes[0].Publisher, "Publisher is not equal");
            Assert.AreEqual("test title sdu", accessCodes[0].PublicationTitle, "Publication title is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub site count is not equal");
            var subSites = (List<UserLevelSubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Has access is not equal");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[1].HasAccess, "Has access is not equal");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Has access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list for specific user with search text.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByUserSearchTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "BJU_AC";
            const string publicationTitle = "test title bju1, test title bju2, test title bju3, test title bju4, test title bju5, test title bju6, test title bju7, test title bju8, test title bju9, test title bju11[...]";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSites);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetAccessCodesByUser(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = actual.ToList();
            Assert.AreEqual(1, accessCodes.Count, "Access Code count is not equal");
            Assert.AreEqual(2, accessCodes[0].Id, "Id is not equal");
            Assert.AreEqual(true, accessCodes[0].HasAccess, "Has access is not equal");
            Assert.AreEqual("BJU_AC", accessCodes[0].AccessCode, "Access code is not equal");
            Assert.AreEqual("BJU", accessCodes[0].Publisher, "Publisher is not equal");
            Assert.AreEqual(publicationTitle, accessCodes[0].PublicationTitle, "Publication title is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub site count is not equal");
            var subSites = (List<UserLevelSubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Has access is not equal");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Has access is not equal");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[2].HasAccess, "Has access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list for specific user with null Solr result.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByUserWithNullSolrResultTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSites);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns((SolrResult)null);

            //Act
            var actual = _target.GetAccessCodesByUser(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = actual.ToList();
            Assert.AreEqual(2, accessCodes.Count, "Access Code count is not equal");
            Assert.AreEqual(1, accessCodes[0].Id, "Id is not equal");
            Assert.AreEqual(true, accessCodes[0].HasAccess, "Has access is not equal");
            Assert.AreEqual("SDU_AC", accessCodes[0].AccessCode, "Access code is not equal");
            Assert.AreEqual(null, accessCodes[0].Publisher, "Publisher is not equal");
            Assert.AreEqual(null, accessCodes[0].PublicationTitle, "Publication title is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub site count is not equal");
            var subSites = (List<UserLevelSubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Has access is not equal");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[1].HasAccess, "Has access is not equal");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Has access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list for specific user with no data from database.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByUserEmptyListTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "BJU_AC";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(EmptyUserLevelAccessDataSet);

            //Act
            var actual = _target.GetAccessCodesByUser(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = actual.ToList();
            Assert.AreEqual(0, accessCodes.Count, "Access Code count is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list with search text.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesSearchTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "BJU_AC";
            const string publicationTitle = "test title bju1, test title bju2, test title bju3, test title bju4, test title bju5, test title bju6, test title bju7, test title bju8, test title bju9, test title bju11[...]";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSites);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodes(It.IsAny<List<string>>())).Returns(AccessCodes);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var accessCodes = actual.UserAccessCodes.ToList();
            Assert.AreEqual(1, accessCodes.Count, "Access Code count is not equal");
            Assert.AreEqual(2, accessCodes[0].Id, "Id is not equal");
            Assert.AreEqual(false, accessCodes[0].HasAccess, "Has access is not equal");
            Assert.AreEqual("BJU_AC", accessCodes[0].AccessCode, "Access code is not equal");
            Assert.AreEqual("BJU", accessCodes[0].Publisher, "Publisher is not equal");
            Assert.AreEqual(publicationTitle, accessCodes[0].PublicationTitle, "Publication title is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub site count is not equal");
            var subSites = (List<UserLevelSubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Has access is not equal");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Has access is not equal");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Has access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list with no search text.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesEmptyListTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestData);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var status = actual.Status;
            Assert.IsNull(status, "Status is not null");
            var accessCodes = actual.UserAccessCodes.ToList();
            Assert.AreEqual(0, accessCodes.Count, "Access Code count is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list with no access code found.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesNotFoundTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "KLU_AC";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSites);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrNullResult);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var status = actual.Status;
            Assert.AreEqual(AccessRightResponseStatus.Invalid, status, "Status is not equal");
            var accessCodes = actual.UserAccessCodes.ToList();
            Assert.AreEqual(0, accessCodes.Count, "Access Code count is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list with with already added access code.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesUnsuccessfulTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "BJU_AC";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSites);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrFacetResult);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var status = actual.Status;
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, status, "Status is not equal");
            var accessCodes = actual.UserAccessCodes.ToList();
            Assert.AreEqual(0, accessCodes.Count, "Access Code count is not equal");
        }

        /// <summary>
        /// Scenario: Test method for verifying user level access code list with search text.
        /// Expectation: Expected user level access code list should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesSearchInvalidTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "BJU_AC";
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestData);
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccessByCompany(It.IsAny<int>())).Returns(CompanySubSites);
            _mockAccessCodeRepository.Setup(x => x.GetAccessCodes(It.IsAny<List<string>>())).Returns(EmptyAccessCodeList);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResult);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText);

            //Assert
            Assert.IsNotNull(actual);
            var status = actual.Status;
            Assert.AreEqual(AccessRightResponseStatus.Invalid, status, "Status is not equal");
            var accessCodes = actual.UserAccessCodes.ToList();
            Assert.AreEqual(0, accessCodes.Count, "Access Code count is not equal");
        }

        /// <summary>
        /// Scenario: Test "HasAccessBasedOnUserLevel" method for verifying the user has access based on user level with source.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void HasAccessBasedOnUserLevelTest()
        {
            //Arrange
            const int userId = 114978;
            const string source = "Wettelijke limitering van aansprakelijkheid - druk: 1 - 1990";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookCollectionAccess);
            _mockUserLevelAccessRepository.Setup(x => x.IsAccessCodeExist(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(true);

            //Act
            var actual = _target.HasAccessBasedOnUserLevel(userId, source);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUserLevelAccessRepository.Verify(x => x.IsAccessCodeExist(It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "HasAccessBasedOnUserLevel" method for verifying the user has access based on user level with no access code found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void HasAccessBasedOnUserLevelNotFoundTest()
        {
            //Arrange
            const int userId = 114978;
            const string source = "Handboek Huurrecht Bedrijfsruimte - druk: 2 - 2018";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrNullResult);

            //Act
            var actual = _target.HasAccessBasedOnUserLevel(userId, source);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUserLevelAccessRepository.Verify(x => x.IsAccessCodeExist(It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "HasAccessBasedOnUserLevel" method for verifying the user has access based on user level  when no data exist in database. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void HasAccessBasedOnUserLevelWhenNoDataExistInDatabaseTest()
        {
            //Arrange
            const int userId = 114978;
            const string source = "Handboek Huurrecht Bedrijfsruimte - druk: 2 - 2018";
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(LibraryBookCollectionAccess);
            _mockUserLevelAccessRepository.Setup(x => x.IsAccessCodeExist(It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(false);

            //Act
            var actual = _target.HasAccessBasedOnUserLevel(userId, source);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockUserLevelAccessRepository.Verify(x => x.IsAccessCodeExist(It.IsAny<int>(), It.IsAny<ICollection<string>>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user level access data.
        /// </summary>
        /// <value>
        /// The user level access data.
        /// </value>
        private static DataSet UserLevelAccessData
        {
            get
            {
                var userLevelAccess = new DataSet("UserLevelAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var userAccess = new DataTable("UserAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                userAccess.Clear();
                userAccess.Columns.Add("AccessCodeID", typeof(int));
                userAccess.Columns.Add("SiteID", typeof(int));
                userAccess.Columns.Add("AccessCode", typeof(string));
                var userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 1;
                userAccessDataRow["SiteID"] = 1;
                userAccessDataRow["AccessCode"] = "SDU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 1;
                userAccessDataRow["SiteID"] = 2;
                userAccessDataRow["AccessCode"] = "SDU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 2;
                userAccessDataRow["SiteID"] = 1;
                userAccessDataRow["AccessCode"] = "BJU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 2;
                userAccessDataRow["SiteID"] = 3;
                userAccessDataRow["AccessCode"] = "BJU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userLevelAccess.Tables.Add(userAccess);
                return userLevelAccess;
            }
        }

        /// <summary>
        /// Gets the user level access data.
        /// </summary>
        /// <value>
        /// The user level access data.
        /// </value>
        private static DataSet UserLevelAccessTestData
        {
            get
            {
                var userLevelAccess = new DataSet("UserLevelAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var userAccess = new DataTable("UserAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                userAccess.Clear();
                userAccess.Columns.Add("AccessCodeID", typeof(int));
                userAccess.Columns.Add("SiteID", typeof(int));
                userAccess.Columns.Add("AccessCode", typeof(string));
                var userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 1;
                userAccessDataRow["SiteID"] = 1;
                userAccessDataRow["AccessCode"] = "SDU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 1;
                userAccessDataRow["SiteID"] = 2;
                userAccessDataRow["AccessCode"] = "SDU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userLevelAccess.Tables.Add(userAccess);
                return userLevelAccess;
            }
        }

        /// <summary>
        /// Gets the company sub site data.
        /// </summary>
        /// <value>
        /// The company sub site data.
        /// </value>
        private static DataSet CompanySubSites
        {
            get
            {
                var siteInformation = new DataSet("SiteInformation")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var subSites = new DataTable("SubSites")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                subSites.Clear();
                subSites.Columns.Add("SiteID", typeof(int));
                subSites.Columns.Add("Code", typeof(string));
                var subSiteRow = subSites.NewRow();
                subSiteRow["SiteID"] = 1;
                subSiteRow["Code"] = "LI";
                subSites.Rows.Add(subSiteRow);
                subSiteRow = subSites.NewRow();
                subSiteRow["SiteID"] = 2;
                subSiteRow["Code"] = "TI";
                subSites.Rows.Add(subSiteRow);
                subSiteRow = subSites.NewRow();
                subSiteRow["SiteID"] = 3;
                subSiteRow["Code"] = "PI";
                subSites.Rows.Add(subSiteRow);
                siteInformation.Tables.Add(subSites);
                return siteInformation;
            }
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <value>
        /// The access codes.
        /// </value>
        private static ICollection<AccessCodesDTO> AccessCodes
        {
            get
            {
                var accessCodes = new List<AccessCodesDTO>
                {
                    new AccessCodesDTO
                    {
                        AccessCodeID = 2,
                        AccessCode1 = "BJU_AC"
                    }
                };
                return accessCodes;
            }
        }

        /// <summary>
        /// Gets the empty access code list.
        /// </summary>
        /// <value>
        /// The empty access code list.
        /// </value>
        private static ICollection<AccessCodesDTO> EmptyAccessCodeList
        {
            get
            {
                var accessCodes = new List<AccessCodesDTO>
                {
                    new AccessCodesDTO
                    {
                        AccessCodeID = 2,
                        AccessCode1 = "DIGIBIEBCOLL_BJU_BP_PFR"
                    }
                };
                return accessCodes;
            }
        }

        /// <summary>
        /// Gets the empty user level access data set.
        /// </summary>
        /// <value>
        /// The empty user level access data set.
        /// </value>
        private static DataSet EmptyUserLevelAccessDataSet
        {
            get
            {
                var userLevelAccess = new DataSet("UserLevelAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var userAccess = new DataTable("UserAccess")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                userAccess.Clear();
                userAccess.Columns.Add("AccessCodeID", typeof(int));
                userAccess.Columns.Add("SiteID", typeof(int));
                userAccess.Columns.Add("AccessCode", typeof(string));
                userLevelAccess.Tables.Add(userAccess);
                return userLevelAccess;
            }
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
                NumberFound = 13,
                Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "SDU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"SDU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title sdu"),
                            new DocumentField(SearchIndex.Source, "test title sdu"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju1"),
                            new DocumentField(SearchIndex.Source, "test title bju1"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju2"),
                            new DocumentField(SearchIndex.Source, "test title bju2"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju3"),
                            new DocumentField(SearchIndex.Source, "test title bju3"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju4"),
                            new DocumentField(SearchIndex.Source, "test title bju4"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju5"),
                            new DocumentField(SearchIndex.Source, "test title bju5"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju6"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju7"),
                            new DocumentField(SearchIndex.Source, "test title bju7"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju8"),
                            new DocumentField(SearchIndex.Source, "test title bju8"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju9"),
                            new DocumentField(SearchIndex.Source, "test title bju9"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_BP_ALG"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju10"),
                            new DocumentField(SearchIndex.Source, "test title bju10"),
                        }
                    },
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.Publisher, "BJU"),
                            new DocumentField(SearchIndex.AccessCode, new[] {"BJU_AC"}),
                            new DocumentField(SearchIndex.PrimaryTitle, "test title bju11"),
                            new DocumentField(SearchIndex.Source, "test title bju11"),
                        }
                    }
                },
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.AccessCode,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("BJU_AC", 11)
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the solr null result.
        /// </summary>
        /// <value>
        /// The solr null result.
        /// </value>
        private static SolrResult SolrNullResult =>
            new SolrResult
            {
                NumberFound = 0,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.AccessCode,
                        new List<KeyValuePair<string, int>>()
                    }
                }
            };

        /// <summary>
        /// Gets the solr facet result.
        /// </summary>
        /// <value>
        /// The solr facet result.
        /// </value>
        private static SolrResult SolrFacetResult =>
            new SolrResult
            {
                NumberFound = 0,
                FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
                {
                    {
                        SearchIndex.AccessCode,
                        new List<KeyValuePair<string, int>>
                        {
                            new KeyValuePair<string, int>("SDU_AC", 1)
                        }
                    }
                }
            };

        /// <summary>
        /// Gets the library book collection access.
        /// </summary>
        /// <value>
        /// The library book collection access.
        /// </value>
        private static SolrResult LibraryBookCollectionAccess => new SolrResult
        {
            NumberFound = 1,
            Documents = new List<SolrDocument>
                {
                    new SolrDocument
                    {
                        Fields = new List<DocumentField>
                        {
                            new DocumentField(SearchIndex.AccessCode, new[] {"DIGIBIEB_9789027131843"}),
                        }
                    },
                }
        };

        #endregion
    }
}
