using LI.ServiceProxy.Search;
using LI.Web.Controllers.Document;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Document
{
    /// <summary>
    /// Check publication title access controller test class.
    /// </summary>
    [TestClass]
    public class CheckPublicationTitleAccessControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private CheckPublicationTitleAccessController _target;

        /// <summary>
        /// The mock source service proxy
        /// </summary>
        private ISourceServiceProxy _mockSourceServiceProxy;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSourceServiceProxy = MockRepository.GenerateMock<ISourceServiceProxy>();
            _target = new CheckPublicationTitleAccessController
            {
                SourceService = _mockSourceServiceProxy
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

        #region Methods

        /// <summary>
        /// Scenario: When user open document in law brower passes null as argument for the document belongs to multiple sources.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void IndexNullTest()
        {
            //Act
            var actual = _target.Index(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user open document which belongs to multiple sources but user don't have access to those sources.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void IndexWhenNoSourceFoundTest()
        {
            //Arrange
            _mockSourceServiceProxy.Expect(x => x.GetSourcesByAccessRights(null)).Return(new List<string>()).IgnoreArguments();

            //Act
            var actual = _target.Index(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user open document which belongs to multiple sources.
        /// Expectation: Result should not be null and return the display code of sources having access to the user.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserId = 114754;
            var checkPublicationTitleAccessViewModel = new CheckPublicationTitleAccessViewModel
            {
                DisplayCode = new List<string> { "NJ", "FTV", "PTO" }
            };
            _mockSourceServiceProxy.Expect(x => x.GetSourcesByAccessRights(null)).Return(new List<string> { "NJ", "PTV" }).IgnoreArguments();

            //Act
            var actual = _target.Index(checkPublicationTitleAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var displayCodes = actual.GetObject<List<string>>("d");
            Assert.IsNotNull(displayCodes);
            Assert.AreEqual(2, displayCodes.Count);
        }

        #endregion
    }
}
