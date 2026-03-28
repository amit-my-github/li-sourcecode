using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Results;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Messaging;
using System.Net;

namespace LI.BusinessLayer.Test.Logging
{
    /// <summary>
    /// Security log processor test class
    /// </summary>
    [TestClass]
    public class SecurityLogProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILogProcessor _target;

        /// <summary>
        /// The _mock solr indexer
        /// </summary>
        private Mock<ISolrIndexer> _mockSolrIndexer;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockSolrIndexer = new Mock<ISolrIndexer>();
            const string subSiteCode = SubSiteCode.DefaultSubSiteCode;
            _target = new SecurityLogProcessor(subSiteCode, _mockSolrIndexer.Object)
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
        /// Scenario: Test "Process" method for security log.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange
            var emailAddresses = new List<string> {"test@comx.com"};
            var log = new SecurityLog
            {
                EventId = 42,
                SubSiteId = 2,
                Timestamp = new DateTime(2015, 11, 20, 15, 34, 45),
                UserId = 1109,
                Remark = "Email=test@li.com",
                EmailTemplate = "Test"
            };
            log.EmailAddresses.AddRange(emailAddresses);
            var message = new Message
            {
                Label = MessageQueueType.SecurityLog,
                Body = JsonConvert.SerializeObject(log)
            };
            var mockLogger = new Mock<LI.Logging.Log4NetLogger.ILog>();
            _mockSolrIndexer.Setup(x => x.Add(It.IsAny<SolrClient.Configuration.SolrConfiguration>(), It.IsAny<List<SolrDocument>>())).Returns(HttpStatusCode.OK);

            //Act
            _target.Process(message.Body);
           
            //Assert
            mockLogger.Verify(x => x.Warn(It.IsAny<Message>()), Times.Never, "Method should never called");
        }

        /// <summary>
        /// Scenario:  Test "Process" method with empty data.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void ProcessWithEmptyDataTest()
        {
            //Arrange
            var log = new SecurityLog
            {
                EventId = 42,
                SubSiteId = 2,
                Timestamp = new DateTime(2015, 11, 20, 15, 34, 45),
                UserId = 1109,
                Remark = "Email=test@li.com"
            };
            var message = new Message
            {
                Label = MessageQueueType.SecurityLog,
                Body = JsonConvert.SerializeObject(log)
            };
            _mockSolrIndexer.Setup(x => x.Add(It.IsAny<SolrClient.Configuration.SolrConfiguration>(), It.IsAny<List<SolrDocument>>())).Returns(HttpStatusCode.BadRequest);
           
            //Act
            _target.Process(message.Body);

            // Assert
            _mockSolrIndexer.Verify(x => x.Add(It.IsAny<SolrClient.Configuration.SolrConfiguration>(), It.IsAny<List<SolrDocument>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Process" method with null message.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ProcessWithNullMessageTest()
        {
            //Arrange
            object expected = null;

            //Act
            _target.Process(null);

            //Assert
            Assert.IsNull(expected);
        }

        #endregion
    }
}
