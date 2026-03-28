using LI.Model.BusinessModel.PersonalHomepage;
using LI.Web.Core.Results;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace LI.Web.Test.Core.Results
{
    /// <summary>
    ///This is a test class for Light box Result Test and is intended
    ///to contain all LightboxResultTest Unit Tests
    ///</summary>
    [TestClass]
    public class LightBoxResultTest : TestBase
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
        /// Test method, to verify the anonymous object returned, meets the expectation
        /// </summary>
        [TestMethod]
        public void GetResultTest()
        {
            var expectedResultData = new
            {
                success = true,
                selfRedirect = true,
                pageRefresh = false
            };
            var resultData = LightBoxResult.GetResult(true, true, false);
            Assert.AreEqual(JsonConvert.SerializeObject(expectedResultData), JsonConvert.SerializeObject(resultData), message: "The result (anonymous object) doesn't match the expected output.");
        }

        /// <summary>
        /// Test method, Gets the result with dynamic object test.
        /// </summary>
        [TestMethod]
        public void GetResultWithDynamicObjectTest()
        {
            var homepageSuggestionValue = new List<HomepageSuggestion> { new HomepageSuggestion { SearchText = null }};
            var expectedResultData = new
            {
                success = true,
                selfRedirect = false,
                pageRefresh = false,
                response = homepageSuggestionValue
            };
            var resultData = LightBoxResult.GetResult(true, false, false, homepageSuggestionValue);
            Assert.AreEqual(JsonConvert.SerializeObject(expectedResultData), JsonConvert.SerializeObject(resultData), message: "The result (anonymous object) doesn't match the expected output.");
        }

        #endregion
    }
}
