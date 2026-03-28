using LI.Web.Controllers.Share;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Share
{
    /// <summary>
    /// Test class for Access Token Controller
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class AccessTokenControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private AccessTokenController _target;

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
            _target = new AccessTokenController();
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
        /// Scenario: Test FacebookFeedback action. 
        /// Expectation: View should be null.
        /// </summary>
        [TestMethod]
        public void FacebookFeedbackTest()
        {
            //Act 
            var actual = _target.FacebookFeedback() as ViewResult;
            
            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNull(actual.Model, "View should be null");
        }

        #endregion

    }
}
