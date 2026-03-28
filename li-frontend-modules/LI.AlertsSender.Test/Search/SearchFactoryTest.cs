using LI.AlertsSender.Search;
using LI.AlertsSender.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.AlertsSender.Test.Search
{

    /// <summary>
    /// Factory search test class
    /// </summary>
    [TestClass]
    public class SearchFactoryTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        /// <summary>
        /// The _target
        /// </summary>
        private SearchFactory _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _target = new SearchFactory();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Method for verifying the instance of source class 
        /// when search type is current content. 
        /// Expectation: Expected result should be an instance of source class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfSourceTest()
        {
            //Arrange
            const string searchType = Core.Common.Constants.SearchType.CurrentContent;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceSearchManager), "Should be source instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of source class when
        /// search type is source. 
        /// Expectation: Expected result should be an instance of source class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfSourceWithSourceTest()
        {
            //Arrange
            const string searchType = Core.Common.Constants.SearchType.DocumentBrowserWithBron;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceSearchManager), "Should be source instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of default search class
        /// when search type is basic search. 
        /// Expectation: Expected result should be an instance of default search class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfDefaultHanderTest()
        {
            //Arrange
            const string searchType = Core.Common.Constants.SearchType.Basic;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(DefaultSearchManager), "Should be default instance");
        }

        /// <summary>
        /// Scenario: Method is verifying the instance of library book search executor class
        /// when search type is library alert. 
        /// Expectation: Expected result should be an instance of library book search executor class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfLibraryBookSearchExecutorTest()
        {
            //Arrange
            const string searchType = Core.Common.Constants.SearchType.Library;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(LibraryBookSearchExecutor), "Should be default instance");
        }

        /// <summary>
        /// Scenario: Method is verifying the instance of source catalog search executor class
        /// when search type is library alert. 
        /// Expectation: Expected result should be an instance of source catalog search executor class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfSourceCatalogSearchExecutorTest()
        {
            //Arrange
            const string searchType = Core.Common.Constants.SearchType.SourceAndCatalog;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceCatalogSearchExecutor), "Should be default instance");
        }

        #endregion
    }
}
