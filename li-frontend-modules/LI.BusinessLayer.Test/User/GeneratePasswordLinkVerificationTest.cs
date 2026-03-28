using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Generate password link verification test class
    /// </summary>
    [TestClass]
    public class GeneratePasswordLinkVerificationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IGeneratePasswordLinkVerification _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        [CLSCompliant(false)]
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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockSolrSearcher.SetupAllProperties();
            _target = new GeneratePasswordLinkVerification(SubSiteCode.LegalIntelligence, _mockSolrSearcher.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test method to verify generate password link 
        /// Expectation: It should should return true
        ///</summary>
        [TestMethod]
        public void VerifyTest()
        {
            //Arrange 
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 0 });

            //Act
            var actual = _target.Verify(1, "a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method to verify generate password link when token in link used before
        /// Expectation: It should return false
        ///</summary>
        [TestMethod]
        public void VerifyTokenUsedBeforeTest()
        {
            //Arrange 
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 2 });

            //Act
            var actual = _target.Verify(1, "a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd");

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to verify with invalid userId
        /// Expectation: It should return false
        ///</summary>
        [TestMethod]
        public void VerifyWithInvalidUserIdTest()
        {
            //Arrange 
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 2 });

            //Act
            var actual = _target.Verify(0, "a5c97e5c-39f2-48f7-b96a-f4ddb9d655cd");

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to verify with null token
        /// Expectation: It should return false
        ///</summary>
        [TestMethod]
        public void VerifyWithNullTokenTest()
        {
            //Arrange 
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 2 });

            //Act
            var actual = _target.Verify(1, null);

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion
    }
}