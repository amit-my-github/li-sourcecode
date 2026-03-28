using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Routing;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// Area helper test class
    /// </summary>
    [TestClass]
    public class AreaHelperTest : TestBase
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
        /// Scenario: Test "GetAreaName" method without route data
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void GetAreaNameNullTest()
        {
            //Arrange
            var expected = string.Empty;

            //Act
            var actual = AreaHelper.GetAreaName(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetAreaName" method
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void GetAreaNameTest()
        {
            //Arrange
            var routeData =  new RouteData();
            routeData.DataTokens.Add(RouteDataKeys.Area, "Administrator");
            const string expected = "Administrator";

            //Act
            var actual = AreaHelper.GetAreaName(routeData);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetAreaName" method when DataTokens empty
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void GetAreaNameWhenDataTokensEmptyTest()
        {
            //Arrange
            var routeData = new RouteData();
            var expected = string.Empty;

            //Act
            var actual = AreaHelper.GetAreaName(routeData);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
