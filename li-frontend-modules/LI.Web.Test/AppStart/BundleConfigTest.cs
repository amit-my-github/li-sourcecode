using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Optimization;

namespace LI.Web.Test.AppStart
{
    /// <summary>
    /// BundleConfig Test Class
    /// </summary>
    [TestClass]
    public class BundleConfigTest : TestBase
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
        /// Registers the bundles test.
        /// </summary>
        [TestMethod]
        public void RegisterBundlesTest()
        {
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Assert.IsTrue(BundleTable.EnableOptimizations,"EnableOptimization is false");
            Assert.IsTrue(BundleTable.Bundles.Count > 0, "Total bundle are not correct");
        }
        
        #endregion
    }
}
