using LI.BusinessLayer.Content;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using News = LI.Model.BusinessModel.Content.News;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// News management test class         
    /// </summary>
    [TestClass]
    public class NewsManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INewsManagement _target;

        /// <summary>
        /// The mock news repository
        /// </summary>
        private Mock<INewsRepository> _mockNewsRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLog;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock authorization
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorization;

        /// <summary>
        /// The mock news notification mail
        /// </summary>
        private Mock<INewsNotificationMail> _mockNewsNotificationMail;

        /// <summary>
        /// The mock news access unit of work
        /// </summary>
        private Mock<INewsAccessUnitOfWork> _mockNewsAccessUnitOfWork;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNewsRepository = new Mock<INewsRepository>();
            _mockLog = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockAuthorization = new Mock<IAuthorizer>();
            _mockNewsNotificationMail = new Mock<INewsNotificationMail>();
            _mockNewsRepository.SetupAllProperties();
            _mockNewsAccessUnitOfWork = new Mock<INewsAccessUnitOfWork>();
            _target = new NewsManagement(SubSiteCode.DefaultSubSiteCode, _mockNewsRepository.Object, _mockLog.Object, _mockSubSiteInformation.Object, _mockAuthorization.Object, _mockNewsNotificationMail.Object, _mockNewsAccessUnitOfWork.Object)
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
        /// Scenario: Test method to delete news data for Li admin.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void DeleteNewsAdminSuccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            const int loggedInUserId = 1;
            _mockNewsRepository.Setup(x => x.GetCompanyIdByNewsId(It.IsAny<int>())).Returns(1);
            _mockNewsRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsUserMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actualStatus = _target.Delete(1, loggedInUserId);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method to delete news data for comapny admin.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void DeleteNewsCompanyAdminSuccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            const int loggedInUserId = 1;
            _mockNewsRepository.Setup(x => x.GetCompanyIdByNewsId(It.IsAny<int>())).Returns(1);
            _mockNewsRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsUserMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actualStatus = _target.Delete(1, loggedInUserId);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method to delete news data for comapny admin.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void DeleteNewsCompanyAdminFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            const int loggedInUserId = 1;
            _mockNewsRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetCompanyIdByNewsId(It.IsAny<int>())).Returns(1);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(false);

            //Act
            var actualStatus = _target.Delete(1, loggedInUserId);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status is not equal");
            _mockNewsRepository.Verify(x => x.Delete(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method get comapny news data based on newsid
        /// Expectation: Result should not null and contains data of news.
        /// </summary>
        [TestMethod]
        public void GetCompanyNewsByIdTest()
        {
            //Arrange
            var newsSecurityRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.GetNewsSecurityRoles(It.IsAny<int>())).Returns(newsSecurityRoles);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.GetNewsAccessCodeIds(It.IsAny<int>())).Returns(NewsManagementTestData.AccessCodeIds);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.GetNewsCustomerSegmentIds(It.IsAny<int>())).Returns(NewsManagementTestData.CustomerSegmentIds);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.GetNewsLanguageMappingIds(It.IsAny<int>())).Returns(NewsManagementTestData.LanguageIds);

            //Act
            var actual = _target.GetNewsById(1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id, "Id are not equal");
            Assert.AreEqual("Test", actual.Header, "Header is not equal");
            Assert.AreEqual(28, actual.ExpiryDays, "ExpiryDays is not equal");
            Assert.AreEqual(newsSecurityRoles.Count, actual.SelectedRoles.Count);
            Assert.AreEqual(NewsManagementTestData.AccessCodeIds.Count, actual.SelectedAccessCodes.Count);
            Assert.AreEqual(NewsManagementTestData.CustomerSegmentIds.Count, actual.SelectedCustomerSegments.Count);
        }

        /// <summary>
        /// Scenario: Test method get li-admin news data based on newsid 
        /// Expectation: Result should not null and contains data of news.
        /// </summary>
        [TestMethod]
        public void GetNewsByIdTest()
        {
            //Arrange
            var newsSecurityRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            var newsManagementTestData = NewsManagementTestData.News;
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(newsManagementTestData);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.GetNewsSecurityRoles(It.IsAny<int>())).Returns(newsSecurityRoles);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.GetNewsAccessCodeIds(It.IsAny<int>())).Returns(NewsManagementTestData.AccessCodeIds);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.GetNewsCustomerSegmentIds(It.IsAny<int>())).Returns(NewsManagementTestData.CustomerSegmentIds);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.GetNewsLanguageMappingIds(It.IsAny<int>())).Returns(NewsManagementTestData.LanguageIds);

            //Act
            var actual = _target.GetNewsById(2, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Id, "Id is not equal");
            Assert.AreEqual("Test", actual.Header, "Header is not equal");
            Assert.AreEqual(true, actual.IsExpired);
            Assert.AreEqual(newsSecurityRoles.Count, actual.SelectedRoles.Count);
            Assert.AreEqual(NewsManagementTestData.AccessCodeIds.Count, actual.SelectedAccessCodes.Count);
            Assert.AreEqual(NewsManagementTestData.CustomerSegmentIds.Count, actual.SelectedCustomerSegments.Count);
        }

        /// <summary>
        /// Scenario: Test method get news data based on newsid 
        /// Expectation: Result should not null and returns no access status.
        /// </summary>
        [TestMethod]
        public void GetNewsByIdNoAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.News);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(false);

            //Act
            var actual = _target.GetNewsById(2, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Test method get news data for null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNewsByIdNullTest()
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.EmptyNews);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);

            //Act
            var actual = _target.GetNewsById(5, 1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method save company news data.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveCompanyNewsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddCompanyNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save company news data with Is send email enable.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveCompanyIsSendEmailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.NewsData);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddCompanyNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save company news data with IsEnableOptions enable.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveCompanyNewsIsEnableOptionsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.NewsIsEnableData);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddCompanyNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save new company news with isEmail send data.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveNewCompanyNewsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddAdminEmailNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save company news data.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SaveCompanyNewsNoAccessTest()
        {
            SaveNewsCommonTest(ResponseStatus.NoAccess, NewsManagementTestData.CompanyAdminUserRoles, NewsManagementTestData.AddCompanyNews, false);
        }

        /// <summary>
        /// Scenario: Test method save li-admin news data.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveNewsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            const int newsId = 1147;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>())).Returns(newsId);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.UserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.News);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddAdminNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save li-admin news data.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveNewsMailFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotificationEmailSentError;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.UserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.News);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(false);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddAdminNullNewsletter);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save li-admin news data.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateNewsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            const int newsId = 1147;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>())).Returns(newsId);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.UserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.News);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.UpdateAdminNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method to save news with null argument.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SaveNewsNullTest()
        {
            SaveNewsCommonTest(ResponseStatus.NotFound, NewsManagementTestData.UserRoles, NewsManagementTestData.EmptySaveNews, true);
        }

        /// <summary>
        /// Scenario: Test method save company news data for company admin.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveCompanyNewsForCompanyAdminSuccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddCompanyNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save company news data for company admin.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SaveCompanyNewsForCompanyAdminFailTest()
        {
            SaveNewsCommonTest(ResponseStatus.Failure, NewsManagementTestData.CompanyAdminUserRoles, NewsManagementTestData.AddCompanyNewsNullLoggedIn, true);
        }

        /// <summary>
        /// Scenario: Test method to get sub site access list by company id.
        /// Expectation: return should not null.
        /// </summary>
        [TestMethod]
        public void GetSubSiteAccessByCompanyIdTest()
        {
            //Arrange
            _mockNewsAccessUnitOfWork.Setup(x => x.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanySiteAccessList);

            //Act
            var actual = _target.GetSubSiteAccessByCompanyId(526);

            //Assert
            Assert.AreEqual(NewsManagementTestData.ExpectedCompanySiteAccessList[0].Id, actual.ElementAt(0).Id, "Id is not equal");
            Assert.AreEqual(NewsManagementTestData.ExpectedCompanySiteAccessList[0].Name, actual.ElementAt(0).Name, "Name is not equal");
        }

        /// <summary>
        /// Saves the news common test.
        /// </summary>
        /// <param name="status">The expected status.</param>
        /// <param name="roles">The roles.</param>
        /// <param name="newsData">The news data.</param>
        /// <param name="isAuthorizedToAccessNews">if set to <c>true</c> is authorized to access news.</param>
        private void SaveNewsCommonTest(string status, List<string> roles, News newsData, bool isAuthorizedToAccessNews)
        {
            //Arrange
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(roles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(isAuthorizedToAccessNews);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);

            //Act
            var actual = _target.Save(newsData);

            //Assert
            Assert.AreEqual(status, actual.Status, "Status is not equal");
            _mockNewsRepository.Verify(x => x.Save(It.IsAny<Data.Entity.News>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method save news via file upload with isEmail send data.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAdminNewsViaFileUploadTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsUserMappingRepository.Save(It.IsAny<List<NewsUserMapping>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>())).Returns(1).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.CompanySiteAccessRepository.GetSubSiteAccess(It.IsAny<int>())).Returns(new List<string> { "LI", "TI", "PI" });
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.NewsDetailForUploadFile);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save news via file re upload with isEmail send data.
        /// Expectation: Result should not null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Re")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maiantainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveAdminNewsViaFileUploadReUploadTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetCompanyIdByUserId(It.IsAny<int>())).Returns(1).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.CompanySiteAccessRepository.GetSubSiteAccess(It.IsAny<int>())).Returns(new List<string> { "LI", "TI", "PI" });
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsUserMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.NewsDetailForReUploadFile);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method save news via file upload with invalid user detail.
        /// Expectation: Result status should be invalid user
        /// </summary>
        [TestMethod]
        public void SaveAdminNewsViaFileUploadWithInvalidUserTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidUsers;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyNews);
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);

            //Act
            var actual = _target.Save(NewsManagementTestData.NewsDetailForUploadInvalidUser);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Test method enable news existing save news
        /// Expectation: Result should be success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void EnableNewsExistingSaveNewsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.NewsFileData);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddCompanyNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        /// <summary>
        /// Scenario: Test method create news with enable option.
        /// Expectation: Result should be success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CreateEnableNewsExistingSaveNewsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockNewsRepository.Setup(x => x.Save(It.IsAny<Data.Entity.News>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockAuthorization.Setup(x => x.IsAuthorizedToAccessNews(It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int?>())).Returns(true);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(NewsManagementTestData.NewsDataForCreate);
            _mockNewsNotificationMail.Setup(x => x.SendNotificationEmail(It.IsAny<News>())).Returns(true);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsSecurityRoleRepository.Save(It.IsAny<NewsSecurityRole>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsAccessCodeRepository.Save(It.IsAny<ICollection<NewsAccessCode>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsCustomerSegmentRepository.Save(It.IsAny<ICollection<NewsCustomerSegment>>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.AppUserRepository.GetUserDetails(It.IsAny<List<int>>())).Returns(NewsManagementTestData.AppUserListDto);
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.DeleteByNewsId(It.IsAny<int>())).Verifiable();
            _mockNewsAccessUnitOfWork.Setup(x => x.NewsLanguageMappingRepository.Save(It.IsAny<ICollection<NewsLanguageMapping>>())).Verifiable();

            //Act
            var actual = _target.Save(NewsManagementTestData.AddNews);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status, "Status is not equal");
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsSecurityRoleRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsAccessCodeRepository);
            _mockNewsAccessUnitOfWork.Verify(x => x.NewsCustomerSegmentRepository);
        }

        #endregion
    }
}