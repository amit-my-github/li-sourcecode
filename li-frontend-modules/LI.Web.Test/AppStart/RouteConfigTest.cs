using System;
using System.Web;
using System.Web.Routing;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;

namespace LI.Web.Test.AppStart
{
    /// <summary>
    /// RouteConfig Test
    /// </summary>
    [TestClass]
    public class RouteConfigTest : TestBase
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
        /// Registers the routes test.
        /// </summary>
        [TestMethod]
        public void RegisterRoutesTest()
        {
            const string url = "~/";

            MockAppSettingManager.Expect(x => x.GetKeyInternal("SubSiteCodeForUrlRouting", "")).Return("(TI|PI)").Repeat.Any();


            var mockRequest = MockRepository.GenerateStub<HttpRequestBase>();
            var mockContext = MockRepository.GenerateStub<HttpContextBase>();

            mockRequest.Stub(r => r.AppRelativeCurrentExecutionFilePath).Return(url).Repeat.Any();
            mockRequest.Stub(r => r.PathInfo).Return(string.Empty).Repeat.Any();
            mockContext.Stub(c => c.Request).Return(mockRequest).Repeat.Any();

            RouteTable.Routes.Clear();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            var routeData = RouteTable.Routes.GetRouteData(mockContext);
            
            // Assert
            Assert.IsNotNull(routeData, "RouteData is null");

            Assert.AreEqual("Home", routeData.Values["controller"].ToString(), "", StringComparison.InvariantCultureIgnoreCase);

            Assert.AreEqual("Index", routeData.Values["action"].ToString(), "", StringComparison.InvariantCultureIgnoreCase);
        }

        #endregion
    }
}
