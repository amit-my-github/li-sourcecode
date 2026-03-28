using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Remove user manager test class
    /// </summary>
    [TestClass]
    public class RemoveUserManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IRemoveUserManager _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock dossier home page repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock access rights details repository
        /// </summary>
        private Mock<IAccessRightsDetailsRepository> _mockAccessRightsDetailsRepository;

        /// <summary>
        /// The mock recent search repository
        /// </summary>
        private Mock<IRecentSearchRepository> _mockRecentSearchRepository;

        /// <summary>
        /// The mock search result email history repository
        /// </summary>
        private Mock<ISearchResultEmailHistoryRepository> _mockSearchResultEmailHistoryRepository;

        /// <summary>
        /// The mock user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock remove user logger
        /// </summary>
        private Mock<IRemoveUserLogger> _mockRemoveUserLogger;

        /// <summary>
        /// The remove user unit of work
        /// </summary>
        private IRemoveUserUnitOfWork _removeUserUnitOfWork;

        /// <summary>
        /// The mock dependency adjustment
        /// </summary>
        private Mock<IDependencyAdjustment> _mockDependencyAdjustment;

        /// <summary>
        /// The mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock custom filter manager
        /// </summary>
        private Mock<ICustomFilterManager> _mockCustomFilterManager;

        /// <summary>
        /// The mock feature user access repository
        /// </summary>
        private Mock<IFeatureUserAccessRepository> _mockFeatureUserAccessRepository;

        /// <summary>
        /// The mock homepage widget position repository
        /// </summary>
        private Mock<IHomepageWidgetPositionRepository> _mockHomepageWidgetPositionRepository;

        /// <summary>
        /// The mock homepage RSS feed repository
        /// </summary>
        private Mock<IHomepageRssFeedRepository> _mockHomepageRssFeedRepository;

        /// <summary>
        /// The mock homepage bronnen repository
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

        /// <summary>
        /// The mock custom link repository
        /// </summary>
        private Mock<IHomepageCustomLinkRepository> _mockCustomLinkRepository;

        /// <summary>
        /// The mock homepage knowhow filter repository
        /// </summary>
        private Mock<IHomepageKnowhowFilterRepository> _mockHomepageKnowhowFilterRepository;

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
            InitializeTest();
            _mockRemoveUserLogger = new Mock<IRemoveUserLogger>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockAccessRightsDetailsRepository = new Mock<IAccessRightsDetailsRepository>();
            _mockRecentSearchRepository = new Mock<IRecentSearchRepository>();
            _mockSearchResultEmailHistoryRepository = new Mock<ISearchResultEmailHistoryRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockFeatureUserAccessRepository = new Mock<IFeatureUserAccessRepository>();
            _mockHomepageWidgetPositionRepository = new Mock<IHomepageWidgetPositionRepository>();
            _mockHomepageRssFeedRepository = new Mock<IHomepageRssFeedRepository>();
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockCustomLinkRepository = new Mock<IHomepageCustomLinkRepository>();
            _mockHomepageKnowhowFilterRepository = new Mock<IHomepageKnowhowFilterRepository>();
            _removeUserUnitOfWork = new RemoveUserUnitOfWork(_mockAppUserRepository.Object, _mockAppUserRoleRepository.Object, _mockDossierRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockAlertRepository.Object, _mockHomepageAwarenessRepository.Object, _mockHomepageDossierRepository.Object, _mockAccessRightsDetailsRepository.Object, _mockRecentSearchRepository.Object, _mockSearchResultEmailHistoryRepository.Object, _mockUserAccessRepository.Object, _mockSharedDossierRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockFeatureUserAccessRepository.Object, _mockHomepageWidgetPositionRepository.Object, _mockHomepageRssFeedRepository.Object, _mockHomepageBronnenRepository.Object, _mockCustomLinkRepository.Object, _mockHomepageKnowhowFilterRepository.Object);
            _mockDependencyAdjustment = new Mock<IDependencyAdjustment>();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockCustomFilterManager = new Mock<ICustomFilterManager>();
            _target = new RemoveUserManager(SubSiteCode.LegalIntelligence, _mockRemoveUserLogger.Object, _removeUserUnitOfWork, _mockDependencyAdjustment.Object, _mockAuthorizer.Object, _mockCustomFilterManager.Object)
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
        /// Scenario: Request to get admin and dossier details with null value passed
        /// Expectation: The GetAdminAndDossierDetails function should not be called GetUsersForChangeOwnership and return null
        /// </summary>
        [TestMethod]
        public void GetAdminAndDossierDetailsNullTest()
        {
            //Act
            var actual = _target.GetAdminAndDossierDetails(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to get admin and dossier details with companyId, userIds.
        /// Expectation: The GetAdminAndDossierDetails function should call GetUsersForChangeOwnership and return RemoveUserResponse model
        /// </summary>
        [TestMethod]
        public void GetAdminAndDossierDetailsTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                UserIds = new List<int> { 1, 2 }
            };
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeOwnership(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<string>())).Returns(AppUserDtoList);
            _mockDossierRepository.Setup(x => x.GetSharedPadoListByUserIds(It.IsAny<List<int>>())).Returns(SharedPadoList);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailSsoSunscription);
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(AppUserDtoList);
            _mockAppUserRoleRepository.Setup(x => x.CountAdminRolesFromUserList(It.IsAny<List<int>>())).Returns(5);

            //Act
            var actual = _target.GetAdminAndDossierDetails(removeUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.HasAdminUser);
            Assert.IsFalse(actual.HasSsoUser);
            Assert.AreEqual(true, actual.HasUsers);
            var dossierTypeDetails = (List<DossierTypeDetails>)actual.DossierTypeDetails;
            Assert.IsNotNull(dossierTypeDetails);
            Assert.AreEqual(DossierTypeDetailsList[0].Id, dossierTypeDetails[0].Id);
            Assert.AreEqual(DossierTypeDetailsList[0].UserId, dossierTypeDetails[0].UserId);
            Assert.AreEqual(DossierTypeDetailsList[0].TypeFlag, dossierTypeDetails[0].TypeFlag);
            Assert.AreEqual(DossierTypeDetailsList[0].TypeName, dossierTypeDetails[0].TypeName);
        }

        /// <summary>
        /// Scenario: Request to get admin and dossier details using alternative configuration with companyId, userIds.
        /// Expectation: The GetAdminAndDossierDetails function should call GetUsersForChangeOwnership and return RemoveUserResponse model
        /// </summary>
        [TestMethod]
        public void GetAdminAndDossierDetailsWithAlternateConfigurationTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                UserIds = new List<int> { 1, 2 },
            };
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeOwnership(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<string>())).Returns(AppUserDtoList);
            _mockDossierRepository.Setup(x => x.GetSharedPadoListByUserIds(It.IsAny<List<int>>())).Returns(SharedPadoList);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailRegularSubscription);
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(new List<AppUserDTO>());
            _mockAppUserRoleRepository.Setup(x => x.CountAdminRolesFromUserList(It.IsAny<List<int>>())).Returns(5);

            //Act
            var actual = _target.GetAdminAndDossierDetails(removeUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.HasAdminUser);
            Assert.IsFalse(actual.HasSsoUser);
            Assert.AreEqual(true, actual.HasUsers);
            var dossierTypeDetails = (List<DossierTypeDetails>)actual.DossierTypeDetails;
            Assert.IsNotNull(dossierTypeDetails);
            Assert.AreEqual(DossierTypeDetailsList[0].Id, dossierTypeDetails[0].Id);
            Assert.AreEqual(DossierTypeDetailsList[0].UserId, dossierTypeDetails[0].UserId);
            Assert.AreEqual(DossierTypeDetailsList[0].TypeFlag, dossierTypeDetails[0].TypeFlag);
            Assert.AreEqual(DossierTypeDetailsList[0].TypeName, dossierTypeDetails[0].TypeName);
        }

        /// <summary>
        /// Scenario: Request to remove users with null test
        /// Expectation: The RemoveUsers function should not be called methods and returns null
        /// </summary>
        [TestMethod]
        public void RemoveUsersNullTest()
        {
            //Act
            var actual = _target.RemoveUsers(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to remove users with RemoveUserRequestModel
        /// Expectation: The RemoveUsers function should call methods from repositories and InsertLog from business
        /// </summary>
        [TestMethod]
        public void RemoveUsersTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                NewOwnerUserId = 5,
                CurrentLoggedInUserId = 3,
                AlertIds = AlertIds,
                DossierIds = DossierIds,
                ShareProfileIds = ShareProfileIds,
                UserIds = new List<int> { 1, 2 }
            };
            RemoveUserCommonTest(removeUserRequest);
        }

        /// <summary>
        /// Scenario: Request to remove users with RemoveUserRequestModel using alternative configuration
        /// Expectation: The RemoveUsers function should call methods from repositories and InsertLog from business
        /// </summary>
        [TestMethod]
        public void RemoveUsersAlternativeConfigurationTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                NewOwnerUserId = 5,
                CurrentLoggedInUserId = 3,
                AlertIds = AlertIds,
                DossierIds = DossierIds,
                ShareProfileIds = new Dictionary<int, ICollection<int>>(),
                UserIds = new List<int> { 1, 2 }
            };
            RemoveUserCommonTest(removeUserRequest);
        }

        /// <summary>
        /// Scenario: Request to remove users with RemoveUserRequest model.
        /// Expectation: Return should not null.
        /// </summary>
        [TestMethod]
        public void RemoveUsersNoAccessTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                NewOwnerUserId = 5,
                CurrentLoggedInUserId = 3,
                AlertIds = AlertIds,
                DossierIds = DossierIds,
                ShareProfileIds = new Dictionary<int, ICollection<int>>(),
                UserIds = new List<int> { 1, 2 }
            };
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.RemoveUsers(removeUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Request to remove users with RemoveUserRequest model.
        /// Expectation: Return should not null.
        /// </summary>
        [TestMethod]
        public void RemoveUsersNoAccessForAdjustOwnershipTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                NewOwnerUserId = 5,
                CurrentLoggedInUserId = 3,
                AlertIds = AlertIds,
                DossierIds = DossierIds,
                ShareProfileIds = new Dictionary<int, ICollection<int>>(),
                UserIds = new List<int> { 1, 2 }
            };
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAuthorizer.Setup(x => x.AuthorizeAdjustOwnership(It.IsAny<RemoveUserRequest>())).Returns(false);

            //Act
            var actual = _target.RemoveUsers(removeUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Removes the user common test.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void RemoveUserCommonTest(RemoveUserRequest removeUserRequest)
        {
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockAlertRepository.Setup(x => x.GetPreSelectionProfileForAlert(It.IsAny<List<int>>())).Returns(AlertDetails);
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteHomepageAwareness(It.IsAny<int>())).Verifiable();
            _mockHomepageDossierRepository.Setup(x => x.DeleteHomepageDossier(It.IsAny<int>())).Verifiable();
            _mockAccessRightsDetailsRepository.Setup(x => x.DeleteAccessRightDetailsByUserId(It.IsAny<int>())).Verifiable();
            _mockRecentSearchRepository.Setup(x => x.DeleteRecentSearches(It.IsAny<int>())).Verifiable();
            _mockSearchResultEmailHistoryRepository.Setup(x => x.DeleteSearchResultEmailHistories(It.IsAny<int>())).Verifiable();
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterIds(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(CustomFilterIds);
            _mockCustomFilterManager.Setup(x => x.Delete(It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.DeleteUser(It.IsAny<int>())).Verifiable();
            _mockAlertRepository.Setup(x => x.DeleteAlerts(It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();
            _mockDossierRepository.Setup(x => x.DeleteDossiers(It.IsAny<int>(), It.IsAny<List<long>>())).Verifiable();
            _mockUserAccessRepository.Setup(x => x.DeleteUserAccessByUserId(It.IsAny<int>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.DeleteSharedDossiers(It.IsAny<int>(), It.IsAny<List<long>>())).Verifiable();
            _mockRemoveUserLogger.Setup(x => x.Log(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.AdjustOwnership(removeUserRequest)).Verifiable();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAuthorizer.Setup(x => x.AuthorizeAdjustOwnership(It.IsAny<RemoveUserRequest>())).Returns(true);
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureUserAccessByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockHomepageBronnenRepository.Setup(x => x.DeleteBronnenByUserId(It.IsAny<int>())).Verifiable();
            _mockHomepageRssFeedRepository.Setup(x => x.DeleteRssFeedsByUserId(It.IsAny<int>())).Verifiable();
            _mockCustomLinkRepository.Setup(x => x.DeleteByUserId(It.IsAny<int>())).Verifiable();
            _mockHomepageWidgetPositionRepository.Setup(x => x.DeleteAllWidgetPositionByUserId(It.IsAny<int>())).Verifiable();
            _mockHomepageKnowhowFilterRepository.Setup(x => x.DeleteByUserId(It.IsAny<int>())).Verifiable();

            //Act
            _target.RemoveUsers(removeUserRequest);

            //Assert
            _mockAlertRepository.Verify();
            _mockHomepageAwarenessRepository.Verify();
            _mockHomepageDossierRepository.Verify();
            _mockAccessRightsDetailsRepository.Verify();
            _mockRecentSearchRepository.Verify();
            _mockSearchResultEmailHistoryRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockDossierRepository.Verify();
            _mockUserAccessRepository.Verify();
            _mockSharedDossierRepository.Verify();
            _mockCustomFilterManager.Verify();
            _mockRemoveUserLogger.Verify();
            _mockDependencyAdjustment.Verify();
            _mockFeatureUserAccessRepository.Verify();
            _mockHomepageBronnenRepository.Verify();
            _mockHomepageRssFeedRepository.Verify();
            _mockHomepageWidgetPositionRepository.Verify();
            _mockCustomLinkRepository.Verify();
            _mockHomepageKnowhowFilterRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method to get users for change ownership.
        /// Expectation: Return new owner user data with userid and full name.
        /// </summary>
        [TestMethod]
        public void GetUsersForChangeOwnershipTest()
        {
            //Arrange
            var autoCompleteUserRequest = new AutoCompleteUserRequest();
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeOwnership(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns(AppUserDtoList);

            //Act
            var actual = _target.GetUsersForChangeOwnership(autoCompleteUserRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count);
            var autocompeteUserDeatails = (List<AutoCompleteUserData>)actual;
            Assert.AreEqual(1, autocompeteUserDeatails[0].UserId);
            Assert.AreEqual("test user", autocompeteUserDeatails[0].FullName);
            Assert.AreEqual(true, autocompeteUserDeatails[0].IsAdmin);
            Assert.AreEqual(2, autocompeteUserDeatails[1].UserId);
            Assert.AreEqual("test1 user", autocompeteUserDeatails[1].FullName);
            Assert.AreEqual(false, autocompeteUserDeatails[1].IsAdmin);
        }

        /// <summary>
        /// Scenario: Test method to get null user list for change ownership.
        /// Expectation: Return should be null.
        /// </summary>
        [TestMethod]
        public void GetNullUsersForChangeOwnershipTest()
        {
            //Arrange
            var autoCompleteUserRequest = new AutoCompleteUserRequest();
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeOwnership(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<string>())).Returns((ICollection<AppUserDTO>)null);

            //Act
            var actual = _target.GetUsersForChangeOwnership(autoCompleteUserRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockAppUserRoleRepository.Verify(x => x.GetUserRolesByUserId(It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the shared pado list.
        /// </summary>
        /// <value>
        /// The shared pado list.
        /// </value>
        private static DataSet SharedPadoList
        {
            get
            {
                var dataset = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("ID");
                dataTable.Columns.Add("Name");
                dataTable.Columns.Add("TypeFlag");
                dataTable.Columns.Add("TypeName");
                dataTable.Columns.Add("UserId");
                var row = dataTable.NewRow();
                row["ID"] = 101;
                row["Name"] = "test dossier";
                row["TypeFlag"] = 'D';
                row["TypeName"] = "Dossier";
                row["UserId"] = 1;
                dataTable.Rows.Add(row);
                dataset.Tables.Add(dataTable);
                return dataset;
            }
        }

        /// <summary>
        /// Gets the customer sso detail.
        /// </summary>
        /// <value>
        /// The customer sso detail.
        /// </value>
        private static CustomerSSODetailDTO CustomerSsoDetailSsoSunscription
        {
            get
            {
                return new CustomerSSODetailDTO
                {
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    SSOStatus = true
                };
            }
        }

        /// <summary>
        /// Gets the customer sso detail regular subscription.
        /// </summary>
        /// <value>
        /// The customer sso detail regular subscription.
        /// </value>
        private static CustomerSSODetailDTO CustomerSsoDetailRegularSubscription
        {
            get
            {
                return new CustomerSSODetailDTO
                {
                    SubscriptionType = SubscriptionTypeCode.Regular,
                    SSOStatus = false
                };
            }
        }

        /// <summary>
        /// Gets the application user DTO list.
        /// </summary>
        /// <value>
        /// The application user DTO list.
        /// </value>
        private static List<AppUserDTO> AppUserDtoList
        {
            get
            {
                return new List<AppUserDTO>
                {
                    new AppUserDTO
                    {
                        UserID = 1, Email = "test@test.com", FullName = "test user", CompID = 1, AdminUserId = 1
                    },
                    new AppUserDTO
                    {
                        UserID = 2, Email = "test1@test.com", FullName = "test1 user", CompID = 1, AdminUserId = null
                    }
                };
            }
        }

        /// <summary>
        /// Gets the dossier type details list.
        /// </summary>
        /// <value>
        /// The dossier type details list.
        /// </value>
        private static List<DossierTypeDetails> DossierTypeDetailsList
        {
            get
            {
                var dossierTypeDetailsList = new List<DossierTypeDetails>();
                {
                    var dossierTypeDetails = new DossierTypeDetails { Id = 101, Name = "test dossier", TypeFlag = 'D', TypeName = "Dossier", UserId = 1 };
                    dossierTypeDetailsList.Add(dossierTypeDetails);
                }
                return dossierTypeDetailsList;
            }
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <value>
        /// The alert details.
        /// </value>
        private static DataSet AlertDetails
        {
            get
            {
                var dataset = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("AlertID");
                dataTable.Columns.Add("AlertOwnerID");
                dataTable.Columns.Add("PreSelectionProfileID");
                dataTable.Columns.Add("ProfileOwnerID");
                dataTable.Columns.Add("SharingType");
                var row = dataTable.NewRow();
                row["AlertID"] = 1234;
                row["AlertOwnerID"] = 1;
                row["PreSelectionProfileID"] = 456;
                row["ProfileOwnerID"] = 1;
                row["SharingType"] = SharingTypes.Private;
                dataTable.Rows.Add(row);
                dataset.Tables.Add(dataTable);
                return dataset;
            }
        }

        /// <summary>
        /// Gets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        private static Dictionary<int, ICollection<int>> AlertIds
        {
            get
            {
                var alertIds = new Dictionary<int, ICollection<int>>();
                {
                    alertIds.Add(1, new Collection<int> { 12345, 45678 });
                    alertIds.Add(2, new Collection<int> { 12345, 45678 });
                }
                return alertIds;
            }
        }

        /// <summary>
        /// Gets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        private static Dictionary<int, ICollection<long>> DossierIds
        {
            get
            {
                var dossierIds = new Dictionary<int, ICollection<long>>();
                {
                    dossierIds.Add(1, new Collection<long> { 23456, 56789 });
                    dossierIds.Add(2, new Collection<long> { 23456, 56789 });
                }
                return dossierIds;
            }
        }

        /// <summary>
        /// Gets the share profile ids.
        /// </summary>
        /// <value>
        /// The share profile ids.
        /// </value>
        private static Dictionary<int, ICollection<int>> ShareProfileIds
        {
            get
            {
                var shareProfileIds = new Dictionary<int, ICollection<int>>();
                {
                    shareProfileIds.Add(1, new Collection<int> { 54321, 87654 });
                }
                return shareProfileIds;
            }
        }

        /// <summary>
        /// Gets the custom filter ids.
        /// </summary>
        /// <value>
        /// The custom filter ids.
        /// </value>
        public static ICollection<int> CustomFilterIds
        {
            get
            {
                return new Collection<int>
                {
                    1,
                    2
                };
            }
        }

        #endregion
    }
}