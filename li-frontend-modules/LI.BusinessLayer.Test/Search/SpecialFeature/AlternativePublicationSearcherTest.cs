using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Search.SpecialFeature
{
    /// <summary>
    /// Alternative publication search test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlternativePublicationSearcherTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlternativePublicationSearcher _target;
        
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
            _target = new AlternativePublicationSearcher(SubSiteCode.LegalIntelligence, MockSolrSearcher.Object)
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

        #region Methods

        /// <summary>
        /// Scenario: Test Reset method.
        /// Expectation: All properties should be reset to their default.
        /// </summary>
        [TestMethod]
        public void ResetTest()
        {
            //Arrange
            _target.ExcludedDocumentId = "10001";
            _target.SearchNumberQuery = "SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586";

            //Act
            _target.Reset();

            //Assert
            Assert.IsNull(_target.ExcludedDocumentId);
            Assert.IsNull(_target.SearchNumberQuery);
        }

        /// <summary>
        /// Scenario: Test Execute without search numbers
        /// Expectation: Actual output should be null
        /// </summary>
        [TestMethod]
        public void ExecuteWithNullTest()
        {
            //Arrange
            _target.Reset();

            //Act
            var actual = _target.Execute();

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test Execute with valid data
        /// Expectation: Actual output should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExecuteWithValidData()
        {
            //Arrange 
            const string expectedExcludedDocumentId = "10001";
            _target.ExcludedDocumentId = expectedExcludedDocumentId;
            _target.SearchNumberQuery = "SearchNumbers:ECLI\\:NL\\:GHAMS\\:2012\\:BW6586";
            MockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(AlternativePublicationFirstIterationResult).Returns(AlternativePublicationSecondIterationResult).Returns((SolrResult)null);

            //Act
            var actual = _target.Execute();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.HasItem());
            Assert.AreEqual(3, actual.Count);
        }
        
        /// <summary>
        /// Scenario: Test Execute with invalid Company identifier.
        /// Expectation: Actual output should be same as expected.
        /// </summary>
        [TestMethod]
        public void ExecuteWithoutSearchNumberQueryTest()
        {
            //Arrange
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Verifiable();

            //Act
            var actual = _target.Execute();

            //Assert
            Assert.IsNull(actual);
            MockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the alternative publication first iteration result.
        /// </summary>
        /// <value>
        /// The alternative publication result.
        /// </value>
        private static SolrResult AlternativePublicationFirstIterationResult => new SolrResult
        {
            NumberFound = 4,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:HR:2004:AO9558")
                    }
                },
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.PublicationNumber, "RvdW 2004/111")
                    }
                }
            }
        };

        /// <summary>
        /// Gets the alternative publication second iteration result.
        /// </summary>
        /// <value>
        /// The alternative publication result.
        /// </value>
        private static SolrResult AlternativePublicationSecondIterationResult => new SolrResult
        {
            NumberFound = 4,
            Documents = new List<SolrDocument>
            {
                new SolrDocument
                {
                    Fields = new List<DocumentField>
                    {
                        new DocumentField(SearchIndex.PublicationNumber, "RFR 2004/25")
                    }
                }
            }
        };

        #endregion

    }
}
