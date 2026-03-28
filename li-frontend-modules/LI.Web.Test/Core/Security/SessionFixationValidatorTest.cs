using LI.Web.Core.General;
using LI.Web.Core.Security;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.Web.Test.Core.Security
{

    /// <summary>
    /// Session fixation validator test class
    /// </summary>
    [TestClass]
    public class SessionFixationValidatorTest : TestBase
    {

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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

        #region Test methods

        /// <summary>
        /// Scenario: Test set token with valid http context
        /// Expectation: Token must be set in session
        ///</summary>
        [TestMethod]
        public void SetTokenTest()
        {
            //Act
            SessionFixationValidator.SetToken(MockHttpContextBase);

            //Assert
            Assert.IsTrue(!string.IsNullOrWhiteSpace(SessionManager.SessionFixationToken));
            Assert.IsTrue(!string.IsNullOrWhiteSpace(CookieManager.SessionFixationToken));
            Assert.AreEqual(CookieManager.SessionFixationToken, SessionManager.SessionFixationToken);
        }

        /// <summary>
        /// Scenario: Test set token when http context not available
        /// Expectation: Token not set in session
        ///</summary>
        [TestMethod]
        public void SetTokenNullContextTest()
        {
            //Act
            SessionFixationValidator.SetToken(null);

            //Assert
            Assert.IsTrue(string.IsNullOrWhiteSpace(SessionManager.SessionFixationToken));
        }

        /// <summary>
        /// Scenario: Session token should match with token generated from request
        /// Expectation: Validation pass.
        ///</summary>
        [TestMethod]
        public void IsValidTokenTest()
        {
            //Arrange
            const bool expected = true;
            SessionManager.SessionFixationToken = "FC85D7EEC78C463F6DCFCB6BDC7AC7729E5ACF66";
            CookieManager.AddSessionFixationToken("FC85D7EEC78C463F6DCFCB6BDC7AC7729E5ACF66");

            //Act
            bool actual = SessionFixationValidator.IsValidToken(MockHttpContextBase);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Session token should NOT match with token generated from request
        /// Expectation: Validation fail.
        ///</summary>
        [TestMethod]
        public void IsValidTokenFailTest()
        {
            //Arrange
            const bool expected = false;
            SessionManager.SessionFixationToken = "KFSF86443E4EE58C2BC51CB19FD5BB5DFDS35646D0";
            CookieManager.AddSessionFixationToken("FC85D7EEC78C463F6DCFCB6BDC7AC7729E5ACF66");

            //Act
            bool actual = SessionFixationValidator.IsValidToken(MockHttpContextBase);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Validation not performed when http context not available
        /// Expectation: Validation pass.
        ///</summary>
        [TestMethod]
        public void IsValidTokenNullContextTest()
        {
            //Arrange
            const bool expected = true;
            
            //Act
            bool actual = SessionFixationValidator.IsValidToken(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
