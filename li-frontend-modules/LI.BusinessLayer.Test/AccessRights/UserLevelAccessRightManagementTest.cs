using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// User level access right management test class
    /// </summary>
    [TestClass]
    public class UserLevelAccessRightManagementTest : TestBase
    {
        #region Member variables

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
        /// The target
        /// </summary>
        private IUserLevelAccessRightManagement _target;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock publication title repository
        /// </summary>
        private Mock<IPublicationTitleRepository> _mockPublicationTitleRepository;

        /// <summary>
        /// The mock book licence repository
        /// </summary>
        private Mock<IBookLicenseRepository> _mockBookLicenseRepository;

        /// <summary>
        /// The mock reading lock repository
        /// </summary>
        private Mock<Data.Repository.Document.IBookReadingLockRepository> _mockReadingLockRepository;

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
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockReadingLockRepository = new Mock<Data.Repository.Document.IBookReadingLockRepository>();
            _mockBookPurchaseRepository = new Mock<IBookPurchaseRepository>();
            _mockBookContractRepository = new Mock<IBookContractRepository>();
            _mockLibraryCreditRepository = new Mock<ILibraryCreditRepository>();
            _mockLibraryCreditTransactionRepository = new Mock<ILibraryCreditTransactionRepository>();
            _mockBookPurchaseCreditTransactionMappingRepository = new Mock<IBookPurchaseCreditTransactionMappingRepository>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockLogger = new Mock<ILogger>();
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object, _mockUserLevelAccessRepository.Object, _mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockPublisherTitleContractRepository.Object, _mockApUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _target = new UserLevelAccessRightManagement(subSiteCode, _accessRightUnitOfWork, _mockAccessCodeCache.Object, _mockLogger.Object)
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
        /// Scenario: Test method for saving access codes. 
        /// Expectation: Expected status should be same. 
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesForUserTest()
        {
            //Arrange
            const string expectedStatus = AccessRightResponseStatus.Success;
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestData);
            _mockUserLevelAccessRepository.Setup(x => x.AddAccessCodeSubSites(It.IsAny<UserLevelAccess>()));
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserDeviationCache(It.IsAny<int>()));

            //Act
            var actual = _target.SaveAccessCodesForUser(SaveUserLevelAccessRightRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method for saving access codes un-success. 
        /// Expectation: Expected status should be same. 
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesForUserNullableTest()
        {
            //Act
            var actual = _target.SaveAccessCodesForUser(null);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, actual);
        }

        /// <summary>
        /// Scenario: Test method for adding access codes. 
        /// Expectation: Expected status should be same. 
        /// </summary>
        [TestMethod]
        public void AddAccessCodesForUserTest()
        {
            //Arrange
            const string expectedStatus = AccessRightResponseStatus.Success;
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestData);
            _mockUserLevelAccessRepository.Setup(x => x.AddAccessCodeSubSites(It.IsAny<UserLevelAccess>()));
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserDeviationCache(It.IsAny<int>()));

            //Act
            var actual = _target.AddAccessCodesForUser(AddUserLevelAccessRightRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method for adding access codes. 
        /// Expectation: Expected status should be same. 
        /// </summary>
        [TestMethod]
        public void AddAccessCodesForUserNewDataTest()
        {
            //Arrange
            const string expectedStatus = AccessRightResponseStatus.Success;
            _mockUserLevelAccessRepository.Setup(x => x.GetAccessCodesByUser(It.IsAny<int>())).Returns(UserLevelAccessTestNoData);
            _mockUserLevelAccessRepository.Setup(x => x.AddAccessCodeSubSites(It.IsAny<UserLevelAccess>()));
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserDeviationCache(It.IsAny<int>()));

            //Act
            var actual = _target.AddAccessCodesForUser(AddUserLevelAccessRightRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method for adding access codes un-success. 
        /// Expectation: Expected status should be same. 
        /// </summary>
        [TestMethod]
        public void AddAccessCodesForUserNullableTest()
        {
            //Act
            var actual = _target.AddAccessCodesForUser(null);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, actual);
        }

        /// <summary>
        /// Scenario: Test method for deleting user level access codes
        /// Expectation: Expected status should be same. 
        /// </summary>
        [TestMethod]
        public void DeleteUserAccessCodesTest()
        {
            //Arrange
            const string expectedStatus = AccessRightResponseStatus.Success;
            _mockUserLevelAccessRepository.Setup(x => x.DeleteAccessCodes(114907, new List<int> { 4 }));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()));
            _mockAccessCodeCache.Setup(x => x.ExpireUserDeviationCache(It.IsAny<int>()));

            //Act
            var actual = _target.DeleteUserAccessCodes(DeleteUserLevelAccessRightRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockUserLevelAccessRepository.Verify(x => x.DeleteAccessCodes(114907, new List<int> { 4 }), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()), Times.Once);
            _mockAccessCodeCache.Verify(x => x.ExpireUserDeviationCache(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for deleting access codes un-success. 
        /// Expectation: Expected status should be same. 
        /// </summary>
        [TestMethod]
        public void DeleteUserAccessCodesNullableTest()
        {
            //Act
            var actual = _target.DeleteUserAccessCodes(null);

            //Assert
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the save user level access right request.
        /// </summary>
        /// <value>
        /// The save user level access right request.
        /// </value>
        private static SaveUserLevelAccessRightRequest SaveUserLevelAccessRightRequest
        {
            get
            {
                var saveUserLevelAccessRightRequest = new SaveUserLevelAccessRightRequest
                {
                    AdminId = 115946,
                    AdminName = "Test admin",
                    AdminCompanyName = "Test admin company",
                    CompanyId = 970,
                    CompanyName = "Test company",
                    UserId = 115982
                };
                saveUserLevelAccessRightRequest.UserAccessCodes.AddRange(SaveUserAccessCodes);
                return saveUserLevelAccessRightRequest;
            }
        }

        /// <summary>
        /// Sets the save user access codes.
        /// </summary>
        /// <value>
        /// The save user access codes.
        /// </value>
        private static List<UserLevelAccessCode> SaveUserAccessCodes
        {
            get
            {
                var userAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode1 = new UserLevelAccessCode
                {
                    Id = 1,
                    AccessCode = "BJU_AC",
                    HasAccess = false,
                    Publisher = "Test publisher bju",
                    PublicationTitle = "Test title bju"
                };
                userLevelAccessCode1.SubSites.AddRange(SaveUserAccessCodesSubSitesBju);
                userAccessCodes.Add(userLevelAccessCode1);
                var userLevelAccessCode2 = new UserLevelAccessCode
                {
                    Id = 2,
                    AccessCode = "SDU_AC",
                    HasAccess = true,
                    Publisher = "Test publisher sdu",
                    PublicationTitle = "Test title sdu"
                };
                userLevelAccessCode2.SubSites.AddRange(SaveUserAccessCodesSubSitesSdu);
                userAccessCodes.Add(userLevelAccessCode2);
                return userAccessCodes;
            }
        }

        /// <summary>
        /// Gets the save user access codes sub sites bju.
        /// </summary>
        /// <value>
        /// The save user access codes sub sites bju.
        /// </value>
        private static List<UserLevelSubSiteAccess> SaveUserAccessCodesSubSitesBju
        {
            get
            {
                var userLevelSubSiteAccesses = new List<UserLevelSubSiteAccess>
                {
                    new UserLevelSubSiteAccess { SubSiteId = 1, SubSiteCode = "LI", HasAccess = true },
                    new UserLevelSubSiteAccess { SubSiteId = 2, SubSiteCode = "TI", HasAccess = false },
                    new UserLevelSubSiteAccess { SubSiteId = 3, SubSiteCode = "PI", HasAccess = false }
                };
                return userLevelSubSiteAccesses;
            }
        }

        /// <summary>
        /// Gets the save user access codes sub sites sdu.
        /// </summary>
        /// <value>
        /// The save user access codes sub sites sdu.
        /// </value>
        private static List<UserLevelSubSiteAccess> SaveUserAccessCodesSubSitesSdu
        {
            get
            {
                var userLevelSubSiteAccesses = new List<UserLevelSubSiteAccess>
                {
                    new UserLevelSubSiteAccess {SubSiteId = 1, SubSiteCode = "LI", HasAccess = true},
                    new UserLevelSubSiteAccess {SubSiteId = 2, SubSiteCode = "TI", HasAccess = true},
                    new UserLevelSubSiteAccess {SubSiteId = 3, SubSiteCode = "PI", HasAccess = false}
                };
                return userLevelSubSiteAccesses;
            }
        }

        /// <summary>
        /// Gets the add user level access right request.
        /// </summary>
        /// <value>
        /// The add user level access right request.
        /// </value>
        private static SaveUserLevelAccessRightRequest AddUserLevelAccessRightRequest
        {
            get
            {
                var saveUserLevelAccessRightRequest = new SaveUserLevelAccessRightRequest
                {
                    AdminId = 115946,
                    AdminName = "Test admin",
                    AdminCompanyName = "Test admin company",
                    CompanyId = 970,
                    CompanyName = "Test company",
                    UserId = 115982
                };
                saveUserLevelAccessRightRequest.UserAccessCodes.AddRange(AddUserAccessCode);
                return saveUserLevelAccessRightRequest;
            }
        }

        /// <summary>
        /// Gets the add user access code.
        /// </summary>
        /// <value>
        /// The add user access code.
        /// </value>
        private static List<UserLevelAccessCode> AddUserAccessCode
        {
            get
            {
                var userAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode = new UserLevelAccessCode()
                {
                    Id = 4,
                    AccessCode = "WK_AC",
                    HasAccess = true,
                    Publisher = "Test publisher wk",
                    PublicationTitle = "Test title wk",
                };
                userLevelAccessCode.SubSites.AddRange(AddUserAccessCodesSubSites);
                userAccessCodes.Add(userLevelAccessCode);
                return userAccessCodes;
            }
        }

        /// <summary>
        /// Gets the delete user level access right request.
        /// </summary>
        /// <value>
        /// The add delete level access right request.
        /// </value>
        private static SaveUserLevelAccessRightRequest DeleteUserLevelAccessRightRequest
        {
            get
            {
                var saveUserLevelAccessRightRequest = new SaveUserLevelAccessRightRequest
                {
                    AdminId = 115946,
                    AdminName = "Test admin",
                    AdminCompanyName = "Test admin company",
                    CompanyId = 970,
                    CompanyName = "Test company",
                    UserId = 114907
                };
                saveUserLevelAccessRightRequest.UserAccessCodes.AddRange(DeleteUserAccessCode);
                return saveUserLevelAccessRightRequest;
            }
        }

        /// <summary>
        /// Gets the delete user access code.
        /// </summary>
        /// <value>
        /// The delete user access code.
        /// </value>
        private static List<UserLevelAccessCode> DeleteUserAccessCode
        {
            get
            {
                var userAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode = new UserLevelAccessCode()
                {
                    Id = 4,
                    AccessCode = "DIGIBIEB_000111",
                    HasAccess = false,
                    Publisher = "Test publisher wk",
                    PublicationTitle = "Test title wk",
                };
                userAccessCodes.Add(userLevelAccessCode);
                return userAccessCodes;
            }
        }

        /// <summary>
        /// Gets the add user access codes sub sites.
        /// </summary>
        /// <value>
        /// The add user access codes sub sites.
        /// </value>
        private static List<UserLevelSubSiteAccess> AddUserAccessCodesSubSites
        {
            get
            {
                var userLevelSubSiteAccesses = new List<UserLevelSubSiteAccess>
                {
                    new UserLevelSubSiteAccess {SubSiteId = 1, SubSiteCode = "LI", HasAccess = true},
                    new UserLevelSubSiteAccess {SubSiteId = 2, SubSiteCode = "TI", HasAccess = false},
                    new UserLevelSubSiteAccess {SubSiteId = 3, SubSiteCode = "PI", HasAccess = true}
                };
                return userLevelSubSiteAccesses;
            }
        }

        /// <summary>
        /// Gets the add user level access data.
        /// </summary>
        /// <value>
        /// The add user level access data.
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
                userAccessDataRow["AccessCode"] = "BJU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 2;
                userAccessDataRow["SiteID"] = 1;
                userAccessDataRow["AccessCode"] = "SDU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 2;
                userAccessDataRow["SiteID"] = 3;
                userAccessDataRow["AccessCode"] = "SDU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userAccessDataRow = userAccess.NewRow();
                userAccessDataRow["AccessCodeID"] = 3;
                userAccessDataRow["SiteID"] = 1;
                userAccessDataRow["AccessCode"] = "KLU_AC";
                userAccess.Rows.Add(userAccessDataRow);
                userLevelAccess.Tables.Add(userAccess);
                return userLevelAccess;
            }
        }

        /// <summary>
        /// Gets the user level access test no data.
        /// </summary>
        /// <value>
        /// The user level access test no data.
        /// </value>
        private static DataSet UserLevelAccessTestNoData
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

        #endregion
    }
}
