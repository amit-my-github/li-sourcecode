using LI.BusinessLayer.Content;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Content;
using LI.Data.Repository.User;
using LI.Data.Entity.DTO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Authorization test class.
    /// </summary>
    [TestClass]
    public class AuthorizerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAuthorizer _target;

        /// <summary>
        /// The mock news repository
        /// </summary>
        private Mock<INewsRepository> _mockNewsRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new Authorizer(SubSiteCode.DefaultSubSiteCode, _mockNewsRepository.Object, _mockAppUserRepository.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method to authorization for news with company admin.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedToAccessNewsSuccessTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(CompanyNews);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(User);

            //Act
            var actual = _target.IsAuthorizedToAccessNews(1, 2, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual, "Return value is not equal");
        }

        /// <summary>
        /// Scenario: Test method to authorization for news with company admin.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedToAccessNewsFailTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(CompanyNewsNoAccess);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(User);

            //Act
            var actual = _target.IsAuthorizedToAccessNews(1, 2, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual, "Return value is not equal");
        }

        /// <summary>
        /// Scenario: Test method to authorization for news with li-admin.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedToAccessNewsSuccessLiAdminTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.UserRoles);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(CompanyNews);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(User);

            //Act
            var actual = _target.IsAuthorizedToAccessNews(1, 2, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual, "Return value is not equal");
        }

        /// <summary>
        /// Scenario: Test method to authorization for news with company admin and null company id.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedToAccessNewsSuccessNullCompanyTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(NewsManagementTestData.CompanyAdminUserRoles);
            _mockNewsRepository.Setup(x => x.GetNewsById(It.IsAny<int>())).Returns(CompanyNews);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(User);

            //Act
            var actual = _target.IsAuthorizedToAccessNews(1, 2, null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual, "Return value is not equal");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the company news.
        /// </summary>
        /// <value>
        /// The company news.
        /// </value>
        public static Data.Entity.News CompanyNews
        {
            get
            {
                return new Data.Entity.News
                {
                    ID = 1,
                    Header = "Test",
                    News1 = "Test News",
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28,
                    CompID = 1
                };
            }
        }

        /// <summary>
        /// Gets the company news no access.
        /// </summary>
        /// <value>
        /// The company news no access.
        /// </value>
        public static Data.Entity.News CompanyNewsNoAccess
        {
            get
            {
                return new Data.Entity.News
                {
                    ID = 1,
                    Header = "Test",
                    News1 = "Test News",
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00),
                    ExpiryDays = 28,
                    CompID = 2
                };
            }
        }

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        public static AppUserDTO User
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 2,
                    CompID = 1
                };
            }
        }

        #endregion

    }
}
