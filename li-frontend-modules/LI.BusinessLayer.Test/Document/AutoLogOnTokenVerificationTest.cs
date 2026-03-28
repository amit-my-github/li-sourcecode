using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Auto log on token verification test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AutoLogOnTokenVerificationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AutoLogOnTokenVerification _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new AutoLogOnTokenVerification(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test to verify token.
        /// Expectation: It should return token verification response.
        /// </summary>
        [TestMethod]
        public void VerifyTest()
        {
            //Arrange
            var userEmail = "admin@ms.comx";
            var userId = 114907;
            _mockAppUserRepository.Setup(s => s.GetAutoLogOnUserEmail(It.IsAny<int>())).Returns(new AppUserDTO {Email = userEmail});

            //Act
            var actual = _target.Verify(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, string.Equals(ResponseStatus.Success, actual.Status));
            Assert.AreEqual(true, string.Equals(userEmail, actual.EmailAddress));
        }

        #endregion
    }
}
