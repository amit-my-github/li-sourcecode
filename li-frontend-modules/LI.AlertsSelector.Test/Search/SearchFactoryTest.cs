using LI.AlertsSelector.Search;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.AlertsSelector.Test.Search
{
    /// <summary>
    /// Factory search test class
    /// </summary>
    [TestClass]
    public class SearchFactoryTest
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
        /// Scenario: Method for verifying the instance of source search class 
        /// when search type is current content. 
        /// Expectation: Expected result should be an instance of source search class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfSourceSearchTest()
        {
            //Arrange
            const string searchType = SearchType.CurrentContent;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceSearchExecutor), "Should be source search instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of source search class when
        /// search type is source. 
        /// Expectation: Expected result should be an instance of source search class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfSourceSearchWithSourceTest()
        {
            //Arrange
            const string searchType = SearchType.DocumentBrowserWithBron;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceSearchExecutor), "Should be source search instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of default search class
        /// when search type is comprehensive search. 
        /// Expectation: Expected result should be an instance of default search class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfTextSearchWithComprehensiveTest()
        {
            //Arrange
            const string searchType = SearchType.Comprehensive;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(TextSearchExecutor), "Should be text search executorinstance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of text search executor class
        /// when search type is comprehensive search. 
        /// Expectation: Expected result should be an instance of text search executor class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfTextSearchExecutorForBasicSearchTest()
        {
            //Arrange
            const string searchType = SearchType.Basic;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(TextSearchExecutor), "Should be text search executor instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of source search executor class
        /// when search type is collection search. 
        /// Expectation: Expected result should be an instance of source search executor class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfSourceSearchExecutorWithCollectionSearchTest()
        {
            //Arrange
            const string searchType = SearchType.Collection;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceSearchExecutor), "Should be text source search executor instance");
        }
        
        /// <summary>
        /// Scenario: Test GetInstance method with ParliamentHistory search
        /// Expectation: Result should be an instance of TextSearchExecutor class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfParliamentHistorySearchTest()
        {
            //Arrange
            const string searchType = SearchType.ParliamentHistory;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(TextSearchExecutor), "Should be TextSearchExecutor instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of TextSearchExecutor class when search type is dossier.
        /// Expectation: Expected result should be an instance of TextSearchExecutor class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfDossierSearchTest()
        {
            //Arrange
            const string searchType = SearchType.Dossier;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(TextSearchExecutor), "Should be default search instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of LibraryBookSearchExecutor class when search type is library.
        /// Expectation: Expected result should be an instance of LibraryBookSearchExecutor class. 
        ///</summary>
        [TestMethod]
        public void GetInstanceOfLibraryBookSearchExecutorTest()
        {
            //Arrange
            const string searchType = SearchType.Library;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(LibraryBookSearchExecutor), "Should be default search instance");
        }

        /// <summary>
        /// Scenario: Method for verifying the instance of source and catalog class 
        /// when search type is source and catalog. 
        /// Expectation: Expected result should be an instance of source search class. 
        ///</summary>
        [TestMethod]
        public void SourceCatalogSearchExecutorTest()
        {
            //Arrange
            const string searchType = SearchType.SourceAndCatalog;

            //Act
            var actual = _target.GetManager(searchType);

            //Assert
            Assert.IsInstanceOfType(actual, typeof(SourceCatalogSearchExecutor), "Should be source and catalog search executor");
        }

        #endregion
    }
}
