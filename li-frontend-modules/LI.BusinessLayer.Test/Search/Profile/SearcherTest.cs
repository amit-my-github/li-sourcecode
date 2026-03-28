using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Profile;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.SearchV2.Profile;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.Profile
{
    /// <summary>
    /// Profile searcher test class
    /// </summary>
    [TestClass]
    public class SearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearcher _target;

        /// <summary>
        /// The mock solr index searcher
        /// </summary>
        private Mock<ISolrIndexSearcher> _mockSolrIndexSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrIndexSearcher = new Mock<ISolrIndexSearcher>();
            _target = new Searcher("LI", _mockSolrIndexSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Test Search with null search text
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void SearchWithNullSearchTextTest()
        {
            //Act
            var actual = _target.Search(null);

            //Assert
            Assert.IsNull(actual);
        }


        /// <summary>
        /// Scenario: Test Search with valid search text
        /// Expectation: Actual output should not be null
        /// </summary>
        [TestMethod]
        public void SearchWithValidRequestTest()
        {
            //Arrange
            var profileRequest = new ProfileRequest
            {
                SearchText = "recht"
            };
            profileRequest.ExcludedFilters.Add("Sources:NJ");
            _mockSolrIndexSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockSolrIndexSearcher.Setup(x => x.Execute()).Returns(new SolrResult { ExtendedResult = new ExtendedResult() });

            //Act
            var actual = _target.Search(profileRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.ExtendedResult);
        }

        #endregion
    }
}
