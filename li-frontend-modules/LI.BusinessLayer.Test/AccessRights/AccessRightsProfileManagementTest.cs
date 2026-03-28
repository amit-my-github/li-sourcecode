using LI.BusinessLayer.AccessRights;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.AccessCode;
using LI.Data.Repository.AccessRights;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Source;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.AccessRights;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.AccessRights
{
    /// <summary>
    /// Access rights profile management test class
    /// </summary>
    [TestClass]
    public class AccessRightsProfileManagementTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccessRightsProfileManagement _target;

        /// <summary>
        /// The mock access right unit of work
        /// </summary>
        private IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock company access repository
        /// </summary>
        private Mock<ICompanyAccessRepository> _mockCompanyAccessRepository;

        /// <summary>
        /// The mock user level access repository
        /// </summary>
        private Mock<IUserLevelAccessRepository> _mockUserLevelAccessRepository;

        /// <summary>
        /// The mock access code repository
        /// </summary>
        private Mock<IAccessCodeRepository> _mockAccessCodeRepository;

        /// <summary>
        /// The mock publisher repository
        /// </summary>
        private Mock<IPublisherRepository> _mockPublisherRepository;

        /// <summary>
        /// The mock access rights detail repository
        /// </summary>
        private Mock<IAccessRightsDetailRepository> _mockAccessRightsDetailRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock publisher contract repository
        /// </summary>
        private Mock<IPublisherContractRepository> _mockPublisherContractRepository;

        /// <summary>
        /// The mock site access code mapping repository
        /// </summary>
        private Mock<ISiteAccessCodeMappingRepository> _mockSiteAccessCodeMappingRepository;

        /// <summary>
        /// The mock access rights profile repository
        /// </summary>
        private Mock<IAccessRightsProfileRepository> _mockAccessRightsProfileRepository;

        /// <summary>
        /// The mock access rights profile detail repository
        /// </summary>
        private Mock<IAccessRightsProfileDetailRepository> _mockAccessRightsProfileDetailRepository;

        /// <summary>
        /// The mock publisher title contract repository
        /// </summary>
        private Mock<IPubTitleContractRepository> _mockpublisherTitleContractRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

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
            _mockpublisherTitleContractRepository = new Mock<IPubTitleContractRepository>();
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
            _accessRightUnitOfWork = new AccessRightUnitOfWork(_mockCompanySiteAccessRepository.Object, _mockCompanyAccessRepository.Object,_mockUserLevelAccessRepository.Object ,_mockAccessCodeRepository.Object, _mockPublisherRepository.Object, _mockAccessRightsDetailRepository.Object, _mockCompanyRepository.Object, _mockPublisherContractRepository.Object, _mockSiteAccessCodeMappingRepository.Object, _mockAccessRightsProfileRepository.Object, _mockAccessRightsProfileDetailRepository.Object, _mockpublisherTitleContractRepository.Object, _mockAppUserRepository.Object, _mockUserAccessRepository.Object, _mockAppUserRoleRepository.Object, _mockPublicationTitleRepository.Object, _mockBookLicenseRepository.Object, _mockReadingLockRepository.Object, _mockBookPurchaseRepository.Object, _mockBookContractRepository.Object, _mockLibraryCreditRepository.Object, _mockLibraryCreditTransactionRepository.Object, _mockBookPurchaseCreditTransactionMappingRepository.Object);
            _target = new AccessRightsProfileManagement(SubSiteCode.LegalIntelligence, _accessRightUnitOfWork)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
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
        ///  Scenario: Test method for null request. 
        /// Expectation: The save function will call and return the not found response.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightsProfileNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.SaveAccessRightsProfile(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to save access rights profile.
        /// Expectation: The save function will call and return the success response.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightsProfileTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAccessRightsProfileRepository.Setup(x => x.Save(It.IsAny<Data.Entity.AccessRightsProfile>())).Returns(2);
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Save(It.IsAny<List<Data.Entity.AccessRightsProfileDetail>>(), It.IsAny<int>()));

            //Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to save access rights profile for specific publisher.
        /// Expectation: The save function will call and return the success response.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightsProfileForSpecificPublisherTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var request = new AccessRightProfileRequest
            {
                Id = 0,
                Name = "abc",
                PublisherId = 0,
                AccessRightProfileDetail = AccessRightProfileDetail,
                SubSiteId = null
            };
            _mockAccessRightsProfileRepository.Setup(x => x.Save(It.IsAny<Data.Entity.AccessRightsProfile>())).Returns(2);
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Save(It.IsAny<List<Data.Entity.AccessRightsProfileDetail>>(), It.IsAny<int>()));

            //Act
            var actual = _target.SaveAccessRightsProfile(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to save access rights profile not found.
        /// Expectation: The save function will call and return the not found response.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightsProfileNotFoundTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            _mockAccessRightsProfileRepository.Setup(x => x.IsValidProfileIds(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileRequestWithProfileId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to save access rights profile.
        /// Expectation: The save function will call and return the success response.
        /// </summary>
        [TestMethod]
        public void SaveAccessRightsProfileFromExcludePublicSourceTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAccessRightsProfileRepository.Setup(x => x.Save(It.IsAny<Data.Entity.AccessRightsProfile>())).Returns(2);
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Save(It.IsAny<List<Data.Entity.AccessRightsProfileDetail>>(), It.IsAny<int>()));

            //Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileRequestForExcludePublicSource);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to update access rights profile details.
        /// Expectation: The save function will call and return the success response.
        /// </summary>
        [TestMethod]
        public void UpdateAccessRightsProfileDetailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAccessRightsProfileRepository.Setup(x => x.IsValidProfileIds(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(true);
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Delete(It.IsAny<List<int>>()));
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Save(It.IsAny<List<Data.Entity.AccessRightsProfileDetail>>(), It.IsAny<int>()));

            //Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileRequestWithProfileId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        ///  Scenario: Test method for null request. 
        /// Expectation: The delete function will call and return the not found response.
        /// </summary>
        [TestMethod]
        public void DeleteAccessRightsProfileNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.DeleteAccessRightsProfile(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to delete access rights profile.
        /// Expectation: The delete function will call.
        /// </summary>
        [TestMethod]
        public void DeleteAccessRightsProfileTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAccessRightsProfileRepository.Setup(x => x.IsValidProfileIds(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(true);
            _mockAccessRightsProfileRepository.Setup(x => x.Delete(It.IsAny<List<int>>()));
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Delete(It.IsAny<List<int>>()));

            //Act
            var actual = _target.DeleteAccessRightsProfile(DeleteAccessRightProfileRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to delete access rights profile for specific publisher.
        /// Expectation: The delete function will call.
        /// </summary>
        [TestMethod]
        public void DeleteAccessRightsProfileForSpecificPublisherTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var request = new DeleteAccessRightProfileRequest
            {
                Ids = ProfileIds,
                PublisherId = 0
            };
            _mockAccessRightsProfileRepository.Setup(x => x.IsValidProfileIds(It.IsAny<List<int>>(), It.IsAny<int?>())).Returns(true);
            _mockAccessRightsProfileRepository.Setup(x => x.Delete(It.IsAny<List<int>>()));
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Delete(It.IsAny<List<int>>()));

            //Act
            var actual = _target.DeleteAccessRightsProfile(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to delete access rights profile not found.
        /// Expectation: The delete function will call.
        /// </summary>
        [TestMethod]
        public void DeleteAccessRightsProfileNotFoundTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            _mockAccessRightsProfileRepository.Setup(x => x.IsValidProfileIds(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(false);
            _mockAccessRightsProfileRepository.Setup(x => x.Delete(It.IsAny<List<int>>()));
            _mockAccessRightsProfileDetailRepository.Setup(x => x.Delete(It.IsAny<List<int>>()));

            //Act
            var actual = _target.DeleteAccessRightsProfile(DeleteAccessRightProfileRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Request to check whether the profile name already exist or not.
        /// Expectation: The function Isprofile name exist will call name return the response.
        /// </summary>
        [TestMethod]
        public void AlreadyExistProfileTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Duplicate;
            _mockAccessRightsProfileRepository.Setup(x => x.IsProfileNameExist(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.SaveAccessRightsProfile(AccessRightProfileRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the access right profile request.
        /// </summary>
        /// <value>
        /// The access right profile request.
        /// </value>
        private static AccessRightProfileRequest AccessRightProfileRequest
        {
            get
            {
                return new AccessRightProfileRequest
                {
                    Id = 0,
                    Name = "abc",
                    PublisherId = 5,
                    AccessRightProfileDetail = AccessRightProfileDetail
                };
            }
        }

        /// <summary>
        /// Gets the access right profile request with profile identifier.
        /// </summary>
        /// <value>
        /// The access right profile request with profile identifier.
        /// </value>
        private static AccessRightProfileRequest AccessRightProfileRequestWithProfileId
        {
            get
            {
                return new AccessRightProfileRequest
                {
                    Id = ProfileIds[0],
                    Name = "abc",
                    PublisherId = 5,
                    AccessRightProfileDetail = AccessRightProfileDetail
                };
            }
        }

        /// <summary>
        /// Gets the access right profile detail.
        /// </summary>
        /// <value>
        /// The access right profile detail.
        /// </value>
        private static List<AccessRightProfileDetail> AccessRightProfileDetail
        {
            get
            {
                return new List<AccessRightProfileDetail>
                    {
                        new AccessRightProfileDetail {AccessCodePublicationTitleId = 1, IsAccessToAllUsers = true, IsExcluded = true},
                        new AccessRightProfileDetail {AccessCodePublicationTitleId = 2, IsAccessToAllUsers = false, IsExcluded = true}
                    };
            }
        }

        /// <summary>
        /// Gets the profile ids.
        /// </summary>
        /// <value>
        /// The profile ids.
        /// </value>
        private static List<int> ProfileIds
        {
            get
            {
                return new List<int> { 1, 3, 4 };
            }
        }

        /// <summary>
        /// Gets the delete access right profile request.
        /// </summary>
        /// <value>
        /// The delete access right profile request.
        /// </value>
        private static DeleteAccessRightProfileRequest DeleteAccessRightProfileRequest
        {
            get
            {
                return new DeleteAccessRightProfileRequest
                {
                    Ids = ProfileIds,
                    PublisherId = 5
                };
            }
        }

        /// <summary>
        /// Gets the access right profile request for exclude public source.
        /// </summary>
        /// <value>
        /// The access right profile request for exclude public source.
        /// </value>
        private static AccessRightProfileRequest AccessRightProfileRequestForExcludePublicSource
        {
            get
            {
                return new AccessRightProfileRequest
                {
                    Id = 0,
                    Name = "abc",
                    PublisherId = 5,
                    AccessRightProfileDetail = AccessRightProfileDetail,
                    SubSiteId = 1
                };
            }
        }

        #endregion
    }
}
