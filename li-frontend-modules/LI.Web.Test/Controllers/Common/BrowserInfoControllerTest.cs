using LI.Web.Controllers.Common;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Common
{
    /// <summary>
    /// Test class for Browser information controller 
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class BrowserInfoControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private BrowserInfoController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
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
            _target = new BrowserInfoController
            {
                AuthenticationService = MockAuthenticationServiceProxy
            };
            InitializeController(_target);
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

        #region Method

        /// <summary>
        /// Scenario: Open BrowserInfo page and this will call default action of controller
        /// Expectation: View Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockAuthenticationServiceProxy.Expect(x => x.SsoAuthenticationByIpAddresses(new List<string>())).Return(TestData.SsoAuthenticationResult).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as BrowserInformationViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual("Firefox", viewModel.BrowserName);
            Assert.AreEqual("Mozilla/5.0 (Windows NT 6.3; WOW64; rv:35.0) Gecko/20100101 Firefox/35.0 ", viewModel.UserAgent);
            Assert.AreEqual("35.0", viewModel.Version);
            Assert.AreEqual(35, viewModel.MajorVersion);
            Assert.AreEqual("-", viewModel.HttpXForwardedForServerVariable);
            Assert.AreEqual(true, viewModel.IsSsoEnabled);
            Assert.AreEqual("10.0.2.33", viewModel.IpAddresses);
        }

        #endregion

    }
}