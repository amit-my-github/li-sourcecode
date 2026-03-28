using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Customfilter sharing handler test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class CustomFilterSharingHandlerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICustomFilterSharingHandler _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock custom filter notification sender
        /// </summary>
        private Mock<ICustomFilterNotificationSender> _mockCustomFilterNotificationSender;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock share pre selection profile department repository
        /// </summary>
        private Mock<ISharePreSelectionProfileDepartmentRepository> _mockSharePreSelectionProfileDepartmentRepository;

        /// <summary>
        /// The mock custom filter authorization
        /// </summary>
        private Mock<ICustomFilterAuthorization> _mockCustomFilterAuthorization;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock homepage template awareness repository
        /// </summary>
        private Mock<IHomepageTemplateAwarenessRepository> _mockHomepageTemplateAwarenessRepository;

        /// <summary>
        /// The mock share pre selection profiles repository
        /// </summary>
        private Mock<ISharePreSelectionProfilesRepository> _mockSharePreSelectionProfilesRepository;

        /// <summary>
        /// The custom filter manager unit of work
        /// </summary>
        private ICustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        /// <summary>
        /// The alert pre selection profile mapping repository
        /// </summary>
        private Mock<IAlertPreSelectionProfileMappingRepository> _mockAlertPreSelectionProfileMappingRepository;

        /// <summary>
        /// The mock share pre selection profile repository
        /// </summary>
        private Mock<ISharePreSelectionProfileRepository> _mockSharePreSelectionProfileRepository;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock pre selection profile group repository
        /// </summary>
        private Mock<IPreSelectionProfileGroupRepository> _mockPreSelectionProfileGroupRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSharePreSelectionProfileDepartmentRepository = new Mock<ISharePreSelectionProfileDepartmentRepository>();
            _mockSharePreSelectionProfilesRepository = new Mock<ISharePreSelectionProfilesRepository>();
            _mockAlertPreSelectionProfileMappingRepository = new Mock<IAlertPreSelectionProfileMappingRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockSharePreSelectionProfileRepository = new Mock<ISharePreSelectionProfileRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockHomepageTemplateAwarenessRepository = new Mock<IHomepageTemplateAwarenessRepository>();
            _mockCustomFilterAuthorization = new Mock<ICustomFilterAuthorization>();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockCustomFilterNotificationSender = new Mock<ICustomFilterNotificationSender>();
            _mockSharePreSelectionProfileDepartmentRepository = new Mock<ISharePreSelectionProfileDepartmentRepository>();
            _mockPreSelectionProfileGroupRepository = new Mock<IPreSelectionProfileGroupRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockSharePreSelectionProfileDepartmentRepository.SetupAllProperties();
            _customFilterManagerUnitOfWork = new CustomFilterManagerUnitOfWork(_mockHomepageAwarenessRepository.Object, _mockHomepageTemplateAwarenessRepository.Object, _mockCompanySiteAccessRepository.Object, _mockPreSelectionProfilesRepository.Object, _mockAlertRepository.Object, _mockSharePreSelectionProfilesRepository.Object, _mockSharePreSelectionProfileDepartmentRepository.Object, _mockAlertPreSelectionProfileMappingRepository.Object, _mockSharePreSelectionProfileRepository.Object, _mockCompanyRepository.Object, _mockAppUserRepository.Object, _mockPreSelectionProfileGroupRepository.Object, _mockUserPreferencesRepository.Object);
            _target = new CustomFilterSharingHandler("LI", _customFilterManagerUnitOfWork, _mockCustomFilterNotificationSender.Object, _mockCustomFilterAuthorization.Object)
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
        /// Scenario: Test method for Shared CustomFilter Details.
        /// Expectation: Expected return the custom filter detail.
        /// </summary>
        [TestMethod]
        public void GetSharedCustomFilterDetailsTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 11025;
            const int profileId = 1;
            const string companyType = "Company";
            const string expectedFilterName = "test1";
            const string expectedRemark = "testRemark";
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetCustomFilterSharingInfo(It.IsAny<int>())).Returns(new PreSelectionProfileDTO { CompanyId = 2, AwarenessId = 32, DeletedOn = DateTime.Now, GroupID = 2, ID = 32, Name = "testName1", Remarks = "test" });
            _mockSharePreSelectionProfilesRepository.Setup(x => x.GetCustomFilterSharedUser(It.IsAny<int>(), It.IsAny<int>())).Returns(SharePreSelectionProfile);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(DepartmentData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(companyType);

            //Act
            var actual = _target.GetSharedCustomFilterDetails(profileId, companyId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedFilterName, actual.FilterName);
            Assert.AreEqual(expectedRemark, actual.Remark);
            _mockPreSelectionProfilesRepository.Verify();
            _mockSharePreSelectionProfilesRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for share custom filter get details with un authorize user.
        /// Expectation: No access status.
        /// </summary>
        [TestMethod]
        public void GetSharedCustomFilterDetailsNoAccessTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 11025;
            const int profileId = 1;
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterData);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);

            //Act
            var actual = _target.GetSharedCustomFilterDetails(profileId, companyId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            _mockPreSelectionProfilesRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for share custom filter get details with not authorize user with no details.
        /// Expectation: No access status.
        /// </summary>
        [TestMethod]
        public void GetSharedCustomFilterDetailsNoAccessNullTest()
        {
            //Arrange
            const int companyId = 2;
            const int userId = 11025;
            const int profileId = 1;
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);

            //Act
            var actual = _target.GetSharedCustomFilterDetails(profileId, companyId, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
            _mockPreSelectionProfilesRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for Save SharedPrivateCustom Filter.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedPrivateCustomFilterRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Private,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            var expectedStatus = ResponseStatus.Success;
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for remove sharing from company level sharing.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveCompanySharingTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Private,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            var expectedStatus = ResponseStatus.Success;
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for SaveShared PrivateCustomFilter with un authorize user.
        /// Expectation:Return no access status.
        /// </summary>
        [TestMethod]
        public void SaveSharedPrivateCustomFilterNoAccessRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Private,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            var expectedStatus = ResponseStatus.NoAccess;

            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockCustomFilterAuthorization.Verify();
        }

        /// <summary>
        /// Scenario: Test method for SaveShared PrivateCustomFilter with null request.
        /// Expectation:Return no access status.
        /// </summary>
        [TestMethod]
        public void SaveSharedPrivateCustomFilterNoAccessWithNullRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Private,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            var expectedStatus = ResponseStatus.NoAccess;

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockCustomFilterAuthorization.Verify();
        }

        /// <summary>
        /// Scenario: Test method for SaveShared PrivateCustomFilter NoAccess.
        /// Expectation: no access status.
        /// </summary>
        [TestMethod]
        public void SaveSharedPrivateCustomFilterNoAccessUserRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1452,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Private,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            var expectedStatus = ResponseStatus.NoAccess;
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockCustomFilterAuthorization.Verify();
            _mockPreSelectionProfilesRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save shared remove custom filter request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedRemoveCustomFilterRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = 0,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            var expectedStatus = ResponseStatus.Success;
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }


        /// <summary>
        /// Scenario: Test method for save shared custom filter request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedCompanyCustomFilterRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Company,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };

            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);


            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save shared custom filter request with user and department.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 11741, 12857 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save shared custom filter request with individual user and department.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualUserWithEmptyDepartmentRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalidEmail as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };

            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 12857 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save shared custom filter request with individual user
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualUserRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalidEmail as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };

            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 12857 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save shared custom filter request with individual company user
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualCompanyUserTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharing as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 12857 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save shared custom filter request with individual company.
        /// Expectation:success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualCompanyRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalid as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 12857 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save group shared custom filter request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalidEmail as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 12857 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for custom filter individual company user request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualCompanyUserRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharing as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 12857 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for custom filter individual request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalid as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for custom filter individual email request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualEmailRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalidEmail as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetSharedUser);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2656 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for custom filter individual email with department request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualUserWithDepartmentRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalidEmail as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2656 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario:  Test method for custom filter individual email assign and remove test.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualRequestAssignAndRemoveTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalid as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetSharedUsers(It.IsAny<int>())).Returns(GetShareUser);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetDepartmentList);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for custom filter individual email with department filter data request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualWithDepartmentRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalidEmail as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserEmailDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetRemoveSharedUserDetailsForDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<long>(), It.IsAny<int>())).Returns(GetShareUserDepartment);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserDepartment);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2656 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for custom filter individual email with department request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualFillUserDepartmentRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDataWithInvalidEmail as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetRemoveSharedUserDetailsForDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<long>(), It.IsAny<int>())).Returns(GetShareUserDepartment);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserDepartment);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2656 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for custom filter individual email with department request.
        /// Expectation: success status.
        /// </summary>
        [TestMethod]
        public void SaveSharedGroupCustomFilterIndividualNullDepartmentRequestTest()
        {
            //Arrange
            var request = new SharedCustomFilterRequest
            {
                UserId = 1,
                Email = "test@gmail.com",
                CompanyId = 2,
                SharingType = SharingTypes.Group,
                UserName = "user1",
                ProfileId = 1,
                SendEmail = true,
                SharingList = UserSharingDepartment as List<UserSharingData>,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfile(It.IsAny<long>())).Returns(PreSelectionData);
            _mockCustomFilterAuthorization.Setup(x => x.Authenticate(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CustomFilterAuthorizationMode>())).Returns(true);
            _mockPreSelectionProfilesRepository.Setup(x => x.CustomFilterAuthorization(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<CustomFilterAuthorizationMode>(), It.IsAny<int>())).Returns(CustomFilterRequest);
            _mockAppUserRepository.Setup(x => x.GetSharedCustomFilterUserDetails(It.IsAny<long>())).Returns(GetSharedCustomFilterUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetSharedDepartment(It.IsAny<int>())).Returns(GetSharedDepartment);
            _mockAppUserRepository.Setup(x => x.GetShareUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareDepartment);
            _mockAppUserRepository.Setup(x => x.GetCompanySharingEmailAddress(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetPreSelectionProfileData(It.IsAny<int>())).Returns(PreSelectionProfileData);
            _mockAlertRepository.Setup(x => x.GetAlertProfileMapping(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetAlertProfileMapping);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsers(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>())).Returns(GetCompanyUsers);
            _mockAppUserRepository.Setup(x => x.GetRemoveSharedUserDetailsForDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserDetails);
            _mockSharePreSelectionProfileDepartmentRepository.Setup(x => x.GetDepartmentList(It.IsAny<long>(), It.IsAny<int>())).Returns(GetShareUserDepartment);
            _mockPreSelectionProfilesRepository.Setup(x => x.GetDepartment(It.IsAny<int>(), It.IsAny<int>())).Returns(GetShareUserDepartment);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 1, 2656 });
            _mockAppUserRepository.Setup(x => x.GetUserEmailAdd(It.IsAny<ICollection<int>>())).Returns(GetCompanySharingEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetCompanyUsersEmail(It.IsAny<int>(), It.IsAny<int>())).Returns(GetCompanySharingEmailAddress);

            //Act
            var actual = _target.SaveSharedCustomFilter(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockPreSelectionProfilesRepository.Verify();
            _mockAppUserRepository.Verify();
            _mockSharePreSelectionProfileDepartmentRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method for save share custom filter with null request. 
        /// Expectation: success status failure.
        /// </summary>
        [TestMethod]
        public void SaveSharedPrivateCustomFilterNullRequestTest()
        {
            //Act
            var actual = _target.SaveSharedCustomFilter(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// User sharing data
        /// </summary>
        private static ICollection<UserSharingData> UserSharing
        {
            get
            {
                var userSharingDataListData = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Read,
                        CompanyId = 2,
                        Department = string.Empty,
                        Email = "usertest.comx",
                        IsInvitationAccepted = null,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = SharingTypeFilter.User
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        Department = string.Empty,
                        ItemType = SharingTypeFilter.Email,
                        CompanyId = 529,
                        Email = "DSC-User-2@dsc.comx",
                        UserId = 113737
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Read,
                        CompanyId = 2,
                        Department = "IT",
                        Email = "usertest.comx",
                        IsInvitationAccepted = true,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = "Department"
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        CompanyId = 2,
                        Department = "IT",
                        Email = "usertest.comx",
                        IsInvitationAccepted = false,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = "Department"
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the user sharing data with invalid.
        /// </summary>
        /// <value>
        /// The user sharing data with invalid.
        /// </value>

        public static ICollection<UserSharingData> UserSharingDataWithInvalid
        {
            get
            {
                var userSharingDataListData = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Read,
                        CompanyId = 2,
                        Department = string.Empty,
                        Email = "usertest.comx",
                        IsInvitationAccepted = null,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = SharingTypeFilter.User
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        CompanyId = 2,
                        Department = string.Empty,
                        Email = "usertest.comx",
                        IsInvitationAccepted = null,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = SharingTypeFilter.User
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        Department = string.Empty,
                        ItemType = SharingTypeFilter.Email,
                        CompanyId = 529,
                        Email = "DSC-User-2@dsc.comx",
                        UserId = 113737
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Read,
                        CompanyId = 2,
                        Department = "IT",
                        Email = "usertest.comx",
                        IsInvitationAccepted = true,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = "Department"
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        CompanyId = 2,
                        Department = "IT",
                        Email = "usertest.comx",
                        IsInvitationAccepted = false,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = "Department"
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Gets the user sharing data with invalid email.
        /// </summary>
        /// <value>
        /// The user sharing data with invalid email.
        /// </value>
        public static ICollection<UserSharingData> UserSharingDataWithInvalidEmail
        {
            get
            {
                var userSharingDataListData = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Read,
                        CompanyId = 2,
                        Department = string.Empty,
                        Email = "usertest.comx",
                        IsInvitationAccepted = null,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = SharingTypeFilter.User
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        Department = string.Empty,
                        ItemType = DepartmentType.NoDepartmentv2,
                        CompanyId = 529,
                        Email = "DSC-User-2@dsc.comx",
                        UserId = 113737
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        Department = string.Empty,
                        ItemType = SharingTypeFilter.Email,
                        CompanyId = 529,
                        Email = "DSC-User-2@dsc.comx",
                        UserId = 113737
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Read,
                        CompanyId = 2,
                        Department = "IT",
                        Email = "usertest.comx",
                        IsInvitationAccepted = true,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = "Department"
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        CompanyId = 2,
                        Department = "IT",
                        Email = "usertest.comx",
                        IsInvitationAccepted = false,
                        UserId = 1,
                        UserName = "user1",
                        ItemType = "Department"
                    }
                };
                return userSharingDataListData;
            }
        }

        /// <summary>
        /// Emails the template Global placeholder.
        /// </summary>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, string> EmailTemplateGlobalPlaceholder()
        {
            var globalPlaceholders = new Dictionary<string, string>
            {
                {Placeholder.GlobalLoggedInUserEmail, "GlobalPlaceholders 1"},
                {Placeholder.GlobalBasicImagePath, "GlobalPlaceholders 2"}
            };
            return globalPlaceholders;
        }

        /// <summary>
        /// Gets the get shared users.
        /// </summary>
        /// <value>
        /// The get shared users.
        /// </value>
        private static List<AppUserDTO> GetSharedUsers => new List<AppUserDTO>
        {
            new AppUserDTO {UserID = 1, FullName = "test1", AccessRights = "L"},
            new AppUserDTO {UserID = 2, FullName = "test2", AccessRights = "L"},
            new AppUserDTO {UserID = 3, FullName = "test3", AccessRights = "W"}
        };

        /// <summary>
        /// Gets the get shared user.
        /// </summary>
        /// <value>
        /// The get shared user.
        /// </value>
        private static List<AppUserDTO> GetShareUser => new List<AppUserDTO>
        {
            new AppUserDTO {UserID = 1, FullName = "test1", AccessRights = "L"},
            new AppUserDTO {UserID = 2, FullName = "test2", AccessRights = "W"},
            new AppUserDTO {UserID = 3, FullName = "test3", AccessRights = "W"}
        };

        /// <summary>
        /// Gets the get shared user.
        /// </summary>
        /// <value>
        /// The get shared user.
        /// </value>
        private static List<AppUserDTO> GetSharedUser => new List<AppUserDTO>
        {
            new AppUserDTO {UserID = 13, FullName = "test1", AccessRights = "L"},
            new AppUserDTO {UserID = 2, FullName = "test2", AccessRights = "L"},
            new AppUserDTO {UserID = 1, FullName = "test3", AccessRights = "W"}
        };

        /// <summary>
        /// Gets the share user email department.
        /// </summary>
        /// <returns>Return sharing department</returns>
        private static DataSet GetDepartmentList()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("PreselectionProfileId", typeof(int));
            dataTable.Columns.Add("AccessRights", typeof(string));
            dataTable.Columns.Add("DepartmentName", typeof(string));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["PreselectionProfileId"] = 15;
            dr["AccessRights"] = SharingAccessType.Read;
            dr["DepartmentName"] = "IT";
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["PreselectionProfileId"] = 151;
            dr["AccessRights"] = SharingAccessType.Write;
            dr["DepartmentName"] = "ACCOUNT";
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the company user.
        /// </summary>
        /// <returns>Return company user detail</returns>
        private static DataSet GetCompanyUsers()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("Email", typeof(string));
            dataTable.Columns.Add("AccessRights", typeof(string));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["Email"] = "test1@test.com";
            dr["AccessRights"] = SharingAccessType.Read;
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["Email"] = "test12@test.com";
            dr["AccessRights"] = SharingAccessType.Write;
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the alert profile mapping.
        /// </summary>
        /// <returns>Return alert profile mapping</returns>
        private static DataSet GetAlertProfileMapping()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            const string pastProfileData = "<PastProfiles><PreselectionProfileData><MetaFilterData><![CDATA[[{\"Filters\":[\"Source:Rechtspraak.nl\"]}]]]></MetaFilterData><TextFilterData><![CDATA[{\"1\":{\"SearchText\":\"wet\",\"NotText\":\"\",\"ThesaurusOption\":\"MET_THESAURUS\",\"IsExtendedSearch\":false}}]]></TextFilterData></PreselectionProfileData></PastProfiles>";
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("PastPreselectionProfileData", typeof(string));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["ID"] = 15;
            dr["PastPreselectionProfileData"] = pastProfileData;
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["ID"] = 15;
            dr["PastPreselectionProfileData"] = pastProfileData;
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["ID"] = 215;
            dr["PastPreselectionProfileData"] = pastProfileData;
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the pre selection profile data.
        /// </summary>
        /// <value>
        /// The pre selection profile data.
        /// </value>
        private static PreSelectionProfileDTO PreSelectionProfileData => new PreSelectionProfileDTO
        {
            CompanyId = 526,
            ProfileData = "[{\"Filters\":[\"Jurisdiction_HF:2|010_Nederland|010_Rechtspraak|250_Cassatie\"]},{\"Filters\":[\"IssuingInstitution_HF:1|001_Centrale Nederlandse rechtscolleges|010_Hoge Raad$$1|001_Centrale Nederlandse rechtscolleges|011_Raad van State\"]}]",
            TextFilterData = @"{""1"":{""SearchText"":""recht auto"",""NotText"":""india"",""ThesaurusOption"":""MET_THESAURUS"",""IsExtendedSearch"":false},""2"":{""SearchText"":""recht* auto"",""NotText"":null,""ThesaurusOption"":""BOOLEAN_WILDCARD"",""IsExtendedSearch"":true}}"
        };

        /// <summary>
        /// Gets the get shared custom filter user details.
        /// </summary>
        /// <value>
        /// The get shared custom filter user details.
        /// </value>
        private static List<string> GetSharedCustomFilterUserDetails =>
            new List<string>(new[]
            {
                "test1@test.com",
                "test2@test.com"
            });

        /// <summary>
        /// Gets the get shared department.
        /// </summary>
        /// <value>
        /// The get shared department.
        /// </value>
        private static List<string> GetSharedDepartment => new List<string>
        {
            "IT",
            "ACCOUNT"
        };

        /// <summary>
        /// Gets the company sharing email address.
        /// </summary>
        /// <returns>Return share department data</returns>
        private static DataSet GetCompanySharingEmailAddress()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("userid", typeof(int));
            dataTable.Columns.Add("email", typeof(string));
            dataTable.Columns.Add("RemoveOrAssign", typeof(string));
            dataTable.Columns.Add("status", typeof(string));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["userid"] = 1;
            dr["email"] = "test1@test.com";
            dr["RemoveOrAssign"] = "R";
            dr["status"] = "V";
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["userid"] = 151;
            dr["email"] = "test12@test.com";
            dr["RemoveOrAssign"] = "A";
            dr["status"] = "D";
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the share user email department.
        /// </summary>
        /// <returns>Return sharing email department</returns>
        private static DataSet GetShareUserEmailDepartment()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("userid", typeof(int));
            dataTable.Columns.Add("email", typeof(string));
            dataTable.Columns.Add("Department", typeof(string));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["userid"] = 15;
            dr["email"] = "test1@test.com";
            dr["Department"] = "IT";
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["userid"] = 151;
            dr["email"] = "test12@test.com";
            dr["Department"] = "ACCOUNT";
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="T:System.Object" /> class.
        /// </summary>
        /// <returns>Return pre selection data</returns>
        private static PreSelectionProfileDTO PreSelectionData()
        {
            var data = new PreSelectionProfileDTO
            {
                ID = 1,
                Name = "test1",
                UserID = 1,
                Remarks = "testRemark"
            };
            return data;
        }

        /// <summary>
        /// Customs the filter data.
        /// </summary>
        /// <returns>
        /// Returns custom filter data
        /// </returns>
        private static DataSet CustomFilterRequest()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("CustomFilterId", typeof(int));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["CustomFilterId"] = 1;
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Customs the filter data.
        /// </summary>
        /// <returns>
        /// Returns custom filter data
        /// </returns>
        private static DataSet CustomFilterData()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("CustomFilterId", typeof(int));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["CustomFilterId"] = 1;
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["CustomFilterId"] = 2;
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["CustomFilterId"] = 3;
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["CustomFilterId"] = 4;
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Shares the pre selection profile.
        /// </summary>
        /// <returns>Return pre selection data</returns>
        private static ICollection<SharePreSelectionProfileDTO> SharePreSelectionProfile()
        {
            var data = new List<SharePreSelectionProfileDTO>
            {
                new SharePreSelectionProfileDTO
                {
                    ID = 1,
                    UserFullName = "test",
                    UserID = 1,
                    AccessRights = "L"
                },
                new SharePreSelectionProfileDTO
                {
                    ID = 2,
                    UserFullName = "test1",
                    UserID = 2,
                    AccessRights = "W"
                },
                new SharePreSelectionProfileDTO
                {
                    ID = 3,
                    UserFullName = "test2",
                    UserID = 3,
                    AccessRights = "W"
                },
                new SharePreSelectionProfileDTO
                {
                    ID = 4,
                    UserFullName = "test3",
                    UserID = 4,
                    AccessRights = "L"
                }
            };

            return data;
        }

        /// <summary>
        /// Departments the data.
        /// </summary>
        /// <returns>Return department data</returns>
        private static DataSet DepartmentData()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("PreselectionProfileId", typeof(int));
            dataTable.Columns.Add("DepartmentName", typeof(string));
            dataTable.Columns.Add("AccessRights", typeof(string));
            data.Tables.Add(dataTable);
            var dr = dataTable.NewRow();
            dr["PreselectionProfileId"] = 1;
            dr["DepartmentName"] = "IT";
            dr["AccessRights"] = "L";
            dataTable.Rows.Add(dr);
            dr = dataTable.NewRow();
            dr["PreselectionProfileId"] = 2;
            dr["DepartmentName"] = "IT Department";
            dr["AccessRights"] = "W";
            dataTable.Rows.Add(dr);
            dr = dataTable.NewRow();
            dr["PreselectionProfileId"] = 3;
            dr["DepartmentName"] = DepartmentType.NoDepartmentv2;
            dr["AccessRights"] = "L";
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the share user department.
        /// </summary>
        /// <returns>Return share user department</returns>
        private static DataSet GetShareUserDepartment()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("userid", typeof(int));
            dataTable.Columns.Add("email", typeof(string));
            dataTable.Columns.Add("DepartmentName", typeof(string));
            dataTable.Columns.Add("AccessRights", typeof(string));
            data.Tables.Add(dataTable);
            var dr = dataTable.NewRow();
            dr["userid"] = 1;
            dr["email"] = "test1@test.com";
            dr["DepartmentName"] = "IT1";
            dr["AccessRights"] = "L";
            dataTable.Rows.Add(dr);
            dr = dataTable.NewRow();
            dr["userid"] = 151;
            dr["email"] = "test12@test.com";
            dr["DepartmentName"] = "ACCOUNT1";
            dr["AccessRights"] = "W";
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the share user details.
        /// </summary>
        /// <returns>Return share department</returns>
        private static DataSet GetShareUserDetails()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("userid", typeof(int));
            dataTable.Columns.Add("email", typeof(string));
            data.Tables.Add(dataTable);

            var dr = dataTable.NewRow();
            dr["userid"] = 11;
            dr["email"] = "test1@test.com";
            dataTable.Rows.Add(dr);

            dr = dataTable.NewRow();
            dr["userid"] = 1511;
            dr["email"] = "test12@test.com";
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the share user email department.
        /// </summary>
        /// <returns>Return share department</returns>
        private static DataSet GetShareDepartment()
        {
            var data = new DataSet("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            var dataTable = new DataTable("GetShareDepartment")
            {
                Locale = CultureInfo.InvariantCulture
            };
            dataTable.Columns.Add("userid", typeof(int));
            dataTable.Columns.Add("email", typeof(string));
            dataTable.Columns.Add("Department", typeof(string));
            data.Tables.Add(dataTable);
            var dr = dataTable.NewRow();
            dr["userid"] = 1;
            dr["email"] = "test1@test.com";
            dr["Department"] = "IT";
            dataTable.Rows.Add(dr);
            dr = dataTable.NewRow();
            dr["userid"] = 151;
            dr["email"] = "test12@test.com";
            dr["Department"] = "ACCOUNT";
            dataTable.Rows.Add(dr);
            return data;
        }

        /// <summary>
        /// Gets the user sharing department.
        /// </summary>
        /// <value>
        /// The user sharing department.
        /// </value>
        public static ICollection<UserSharingData> UserSharingDepartment
        {
            get
            {
                var userSharingDataListData = new List<UserSharingData>
                {
                    new UserSharingData
                    {
                        AccessType =SharingAccessType.Read,
                        CompanyId = 2,
                        Department = string.Empty,
                        Email = "usertest.comx",
                        IsInvitationAccepted = null,
                        UserId = 1,
                        UserName = "user1",
                        ItemType=SharingTypeFilter.User
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        Department = string.Empty,
                        ItemType = DepartmentType.NoDepartmentv2,
                        CompanyId = 529,
                        Email = "DSC-User-2@dsc.comx",
                        UserId = 113737
                    },
                    new UserSharingData
                    {
                        AccessType = SharingAccessType.Write,
                        Department = string.Empty,
                        ItemType = SharingTypeFilter.Email,
                        CompanyId = 529,
                        Email = "DSC-User-2@dsc.comx",
                        UserId = 113737
                    },
                };
                return userSharingDataListData;
            }
        }

        #endregion
    }
}