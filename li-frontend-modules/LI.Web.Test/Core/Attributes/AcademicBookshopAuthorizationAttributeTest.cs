using LI.Core.Common.Constants;
using LI.Web.Core.Attributes;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Specialized;
using System.Web.Mvc;

namespace LI.Web.Test.Core.Attributes
{
    /// <summary>
    /// Academic Bookshop Authorization Attribute Test
    /// </summary>
    [TestClass]
    public class AcademicBookshopAuthorizationAttributeTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private AcademicBookshopAuthorizationAttribute _target;

        /// <summary>
        /// The context
        /// </summary>
        private ControllerContext _context;

        #endregion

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
            _target = new AcademicBookshopAuthorizationAttribute();
            var controller = new Web.Controllers.Awareness.AwarenessController();
            InitializeController(controller);
            _context = controller.ControllerContext;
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
        /// Scenario: Test "OnAuthorization" method without session
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void OnAuthorizationWithoutSessionTest()
        {
            //Arrange
            var filterContext = new AuthorizationContext(_context, MockRepository.GenerateStub<ActionDescriptor>());

            //Act
            _target.OnAuthorization(filterContext);

            //Assert
            Assert.AreEqual(null, filterContext.Result);
        }

        /// <summary>
        /// Scenario: Test "OnAuthorization" method with null context
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void OnAuthorizationWithNullContextTest()
        {
            //Act
            _target.OnAuthorization(null);
        }

        /// <summary>
        /// Scenario: Test "OnAuthorization" method with invalid role
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void OnAuthorizationWithInvalidTest()
        {
            //Arrange
            var filterContext = new AuthorizationContext(_context, MockRepository.GenerateStub<ActionDescriptor>());
            SessionManager.UserId = 11109;
            const string expected = "~/usermenu/logoff?logoff=F";

            //Act
            _target.OnAuthorization(filterContext);

            //Assert
            Assert.IsNotNull(filterContext.Result);
            if (filterContext.Result is RedirectResult redirectResult) Assert.AreEqual(expected, redirectResult.Url);
        }

        /// <summary>
        /// Scenario: Test "OnAuthorization" method with Ajax call
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void OnAuthorizationWithAjaxCallTest()
        {
            //Arrange
            var controller = new Web.Controllers.Awareness.AwarenessController();
            var headers = new NameValueCollection { { "x-requested-with", "XMLHttpRequest" } };
            InitializeController(controller, null, headers);
            _context = controller.ControllerContext;
            var filterContext = new AuthorizationContext(_context, MockRepository.GenerateStub<ActionDescriptor>());
            SessionManager.UserId = 11109;
            const string expected = "https://localhost/LIWeb/usermenu/logoff?logoff=F";

            //Act
            _target.OnAuthorization(filterContext);

            //Assert
            Assert.IsNotNull(filterContext.Result);
            if (filterContext.Result is HttpStatusCodeResult redirectResult)
            {
                Assert.AreEqual((int)System.Net.HttpStatusCode.Unauthorized, redirectResult.StatusCode);
                Assert.AreEqual(expected, filterContext.HttpContext.Response.Headers["Location"]);
            }
        }


        /// <summary>
        /// Scenario: Test "OnAuthorization" method without session
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void OnAuthorizationForUniversityUserTest()
        {
            //Arrange
            var filterContext = new AuthorizationContext(_context, MockRepository.GenerateStub<ActionDescriptor>());
            SessionManager.UserId = 11109;
            SessionManager.CompanyType = CompanyType.University;
            
            //Act
            _target.OnAuthorization(filterContext);

            //Assert
            Assert.AreEqual(null, filterContext.Result);
        }


        #endregion
    }
}
