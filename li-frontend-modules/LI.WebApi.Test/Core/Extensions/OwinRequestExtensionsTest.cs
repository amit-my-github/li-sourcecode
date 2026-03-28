using LI.Core.Common.Constants;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.Owin;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.WebApi.Test.Core.Extensions
{
    /// <summary>
    /// Owin request extensions test class
    /// </summary>
    [TestClass]
    public class OwinRequestExtensionsTest : TestBase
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

        #region Methods

        /// <summary>
        /// Scenario: Test "GetHeader" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetHeaderTest()
        {
            //Arrange
            IOwinRequest request = new OwinRequest();
            request.Headers.Add(Headers.SubSiteCode, new[]{SubSiteCode.LegalIntelligence});
            const string key = Headers.SubSiteCode;
            const string expected = SubSiteCode.LegalIntelligence;

            //Act
            var actual = request.GetHeader(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetHeader" method when key not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetHeaderWhenKeyNotExistTest()
        {
            //Arrange
            IOwinRequest request = new OwinRequest();
            const string key = Headers.SubSiteCode;
            const string expected = null;

            //Act
            var actual = request.GetHeader(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
