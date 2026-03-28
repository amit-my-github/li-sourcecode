using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Automatic login token provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    [TestClass]
    public class AutoLoginTokenProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAutoLoginTokenProvider _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockAppUserRepository.SetupAllProperties();
            _target = new AutoLoginTokenProvider(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object)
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test method to authorize user for auto login endpoint accessibility.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithInvalidUserIdentifierTest()
        {
            //Act
            var actual = _target.IsAuthorized(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.Invalid, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to authorize user for auto login endpoint accessibility.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void IsAuthorizedWithUserWhoDoesNotExistTest()
        {
            //Arrange
            const int userId = 420;
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(userId, null)).Returns((AppUserDTO)null);

            //Act
            var actual = _target.IsAuthorized(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.UserNotFound, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when user access before company contract start.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserWantsToAccessBeforeCompanyContractTest()
        {
            //Arrange
            var userDetails = UserData;
            userDetails.CompanyContractStart = DateTime.Today.AddDays(1);
            const int userId = 114907;
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(userId, null)).Returns(userDetails);

            //Act
            var actual = _target.IsAuthorized(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.LogOnBeforeContract, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when user access after company contract end.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserWantsToAccessAfterCompanyContractTest()
        {
            //Arrange
            var userDetails = UserData;
            userDetails.CompanyContractEnd = DateTime.Today.AddDays(-1);
            const int userId = 114907;
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(userId, null)).Returns(userDetails);

            //Act
            var actual = _target.IsAuthorized(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.LogOnAfterContract, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when user access before user contract start.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserWantsToAccessBeforeUserContractTest()
        {
            //Arrange
            var userDetails = UserData;
            userDetails.StartDate = DateTime.Today.AddDays(1);
            const int userId = 114907;
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(userId, null)).Returns(userDetails);

            //Act
            var actual = _target.IsAuthorized(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.LogOnBeforeUserContract, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when user access after user contract end.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void UserWantsToAccessAfterUserContractTest()
        {
            //Arrange
            var userDetails = UserData;
            userDetails.EndDate = DateTime.Today.AddDays(-1);
            const int userId = 114907;
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(userId, null)).Returns(userDetails);

            //Act
            var actual = _target.IsAuthorized(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.LogOnAfterUserContract, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when api user wants to generate auto login token but company does not allowed login via auto login feature.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void ApiUserWantsToGenerateTokenButCompanyDoesNotAllowedLoginFeatureViaApiTest()
        {
            //Arrange
            var userDetails = UserData;
            userDetails.AllowToLoginViaAutoLoginToken = false;
            const int userId = 114907;
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(userId, null)).Returns(userDetails);

            //Act
            var actual = _target.IsAuthorized(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.NotAllowedToLoginViaAutoLoginToken, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when api user wants to generate auto login token but company does not allowed.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ApiUserWantsToGenerateTokenButCompanyDoesNotAllowedTest()
        {
            //Arrange
            var userDetails = UserData;
            userDetails.AllowToGenerateAutoLoginToken = false;
            const int userId = 114907;
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(userId, null)).Returns(userDetails);

            //Act
            var actual = _target.IsAuthorized(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.NotAllowedToGenerateAutoLoginToken, actual, StringComparison.OrdinalIgnoreCase));
            _mockAppUserRepository.Verify(x => x.GetUserDetailToGenerateAutoLoginToken(It.IsAny<int?>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method when api user found with block status.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void AutoLoginUserFoundWithBlockStatusTest()
        {
            //Arrange
            var userDetails = UserData;
            userDetails.Status = UserStatusCode.Blocked;

            //Act
            var actual = _target.ValidateUser(userDetails, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actual));
            Assert.IsTrue(string.Equals(ResponseStatus.AccountBlocked, actual, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test method when api user found with deactivated status.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void AutoLoginUserFoundWithDeactivatedStatusTest()
        {
            //Arrange 
            var deactivatedUser = UserData;
            deactivatedUser.Status = UserStatusCode.Deactivated;

            //Act
            var actual = _target.ValidateUser(deactivatedUser, true);

            //Assert
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual));
            _mockAppUserRepository.Verify(x => x.ActivateUsers(It.IsAny<ICollection<int>>(), It.IsAny<string>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test method when api user is valid user.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void ValidateAutoLoginUserTest()
        {
            //Act
            var actual = _target.ValidateUser(UserData, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actual));
        }

        /// <summary>
        /// Scenario: Test method when user identifier is invalid.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void VerifyAndUpdateFirstLogOnWithInvalidUserIdentifierTest()
        {
            //Act
            var actual = _target.VerifyAndUpdateFirstLogOn(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
            _mockAppUserRepository.Verify(x => x.UpdateFirstLogOnDate(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method when user blocked.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void VerifyAndUpdateFirstLogOnWhenUserIsBlockedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetAutoLoginUserEmail(It.IsAny<int>())).Returns(string.Empty);

            //Act
            var actual = _target.VerifyAndUpdateFirstLogOn(1149087);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
            _mockAppUserRepository.Verify(x => x.UpdateFirstLogOnDate(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method when company restricted to login via auto login token.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void VerifyAndUpdateFirstLogOnWhenCompanyRestrictedToLoginViaAutoLoginTokenTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetAutoLoginUserEmail(It.IsAny<int>())).Returns(string.Empty);

            //Act
            var actual = _target.VerifyAndUpdateFirstLogOn(114907);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual.Status);
            _mockAppUserRepository.Verify(x => x.UpdateFirstLogOnDate(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method when user is valid.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void VerifyAndUpdateFirstLogOnTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetAutoLoginUserEmail(It.IsAny<int>())).Returns("admin@ms.comx");
            _mockAppUserRepository.Setup(x => x.UpdateFirstLogOnDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.VerifyAndUpdateFirstLogOn(114907);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual("admin@ms.comx", actual.EmailAddress);
            _mockAppUserRepository.Verify(x => x.UpdateFirstLogOnDate(It.IsAny<int>()), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Users the data.
        /// </summary>
        /// <returns>
        /// Returns Application user data
        /// </returns>
        private static AppUserDTO UserData => new AppUserDTO
        {
            UserID = 114907,
            CompID = 729,
            StartDate = DateTime.Today.AddYears(-1),
            EndDate = DateTime.Today.AddYears(1),
            CompanyContractStart = DateTime.Today.AddYears(-2),
            CompanyContractEnd = DateTime.Today.AddYears(2),
            AllowToLoginViaAutoLoginToken = true,
            AllowToGenerateAutoLoginToken = true,
            IsAllowApiAccessToDeactivatedUser = true,
            Status = UserStatusCode.Valid
        };

        #endregion

    }
}
