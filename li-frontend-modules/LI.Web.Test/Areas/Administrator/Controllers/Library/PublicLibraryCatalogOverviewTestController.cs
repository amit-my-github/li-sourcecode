using LI.Web.Areas.Administrator.Controllers.Library;
using LI.Web.Core.General.WebConstants;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Public library catalog overview test controller class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class PublicLibraryCatalogOverviewTestController : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target class
        /// </summary>
        private PublicLibraryCatalogOverviewController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new PublicLibraryCatalogOverviewController();
            InitializeController(_target);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
            _target.Dispose();
        }

        #endregion

        #region Test methods

        /// <summary>
        /// Scenario: Test index method
        /// Expectation:Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var request = new SearchRequest { SearchText = "recht" };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SearchViewModel;
            Assert.IsNotNull(viewModel);
            Assert.IsNotNull(viewModel.SearchRequest);
            Assert.IsTrue(viewModel.SearchRequest.IsPublicLibraryCatalogOverviewRequest);
            Assert.AreEqual(SearchType.LibraryCatalog, viewModel.SearchRequest.SearchType);
        }

        #endregion

    }
}