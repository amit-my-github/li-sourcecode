using LI.WebApi.Core.Common;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.WebApi.Test.Core.Common
{
    /// <summary>
    /// Website URL manager test class
    /// </summary>
    [TestClass]
    public class WebsiteUrlManagerTest : TestBase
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
        /// Scenario: Test "WebsiteBaseAddress" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void WebsiteBaseAddressTest()
        {
            //Arrange 
            MockAppSettingManager.Setup(x => x.GetKeyInternal("WebsiteBaseAddress", string.Empty)).Returns("http://localhost/LIWeb");

            //Act
            var actual = WebsiteUrlManager.WebsiteBaseAddress;

            //Assert
            Assert.AreEqual("https://localhost/LIWeb/", actual);
        }

        #endregion
    }
}
