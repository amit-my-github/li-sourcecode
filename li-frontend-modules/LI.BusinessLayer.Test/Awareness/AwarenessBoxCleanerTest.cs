using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Mail;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Awareness box cleaner test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AwarenessBoxCleanerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAwarenessBoxCleaner _target;

        /// <summary>
        /// The mock solr indexer
        /// </summary>
        private Mock<ISolrIndexer> _mockSolrIndexer;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content of the text.
        /// </summary>
        /// <value>
        /// The content of the text.
        /// </value>
        public TextContent TextContent { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSolrIndexer = new Mock<ISolrIndexer>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockMailManager = new Mock<IMailManager>();
            _target = new AwarenessBoxCleaner(SubSiteCode.DefaultSubSiteCode, _mockSolrIndexer.Object, _mockSolrSearcher.Object, _mockMailManager.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        ///  Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "Delete" method to delete master awareness box data.
        /// Expectation: Result should not be null and matched with expected value.
        ///</summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            const HttpStatusCode expected = HttpStatusCode.OK;
            _mockSolrIndexer.Setup(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<SolrClient.Query.ISolrQuery>>())).Returns(HttpStatusCode.OK);

            //Act
            var actual = _target.Delete(CleanupTillDateTime);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying solr commit.  
        /// Expectation: Commit method should be call once.
        /// </summary>
        [TestMethod]
        public void CommitTest()
        {
            _target.Commit();

            //Assert
            _mockSolrIndexer.Verify(x => x.Commit(It.IsAny<SolrConfiguration>()), Times.Once, "Method call should be same");
        }

        /// <summary>
        /// Scenario: Test "GetDocumentCount" method.
        /// Expectation: Result should be 100.
        ///</summary>
        [TestMethod]
        public void GetDocumentCountTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult { NumberFound = 100 });

            //Act
            var actual = _target.GetDocumentCount(CleanupTillDateTime);

            //Assert
            Assert.AreEqual(100, actual);
        }

        /// <summary>
        /// Scenario: Test "SendReportMail" method.
        /// Expectation: Result should be same as expected.
        ///</summary>
        [TestMethod]
        public void SendReportMailTest()
        {
            //Arrange
            const int documentToMoveCount = 50;
            const bool status = true;
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.SendReportMail(documentToMoveCount , status);

            //Assert
            Assert.AreEqual(true, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the cleanup till date time.
        /// </summary>
        /// <value>
        /// The cleanup till date time.
        /// </value>
        private static DateTime CleanupTillDateTime => new DateTime(2019, 10, 26).Date;

        #endregion
    }
}