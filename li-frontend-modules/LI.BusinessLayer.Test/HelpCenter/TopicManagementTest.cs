using LI.BusinessLayer.HelpCenter;
using LI.BusinessLayer.HelpCenter.Email;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.HelpCenter
{
    /// <summary>
    /// Topic management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class TopicManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ITopicManagement _target;

        /// <summary>
        /// The mock topics repository
        /// </summary>
        private Mock<IHelpCenterTopicRepository> _mockTopicsRepository;

        /// <summary>
        /// The mock help center email provider
        /// </summary>
        private Mock<IHelpCenterEmailProvider> _mockHelpCenterEmailProvider;

        /// <summary>
        /// The mock help center logger
        /// </summary>
        private Mock<ILogger> _mockHelpCenterLogger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            _mockTopicsRepository = new Mock<IHelpCenterTopicRepository>();
            _mockHelpCenterEmailProvider = new Mock<IHelpCenterEmailProvider>();
            _mockHelpCenterLogger = new Mock<ILogger>();
            _target = new TopicManagement(SubSiteCode.LegalIntelligence, _mockTopicsRepository.Object, _mockHelpCenterEmailProvider.Object, _mockHelpCenterLogger.Object)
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
        /// Scenario: Test method get topic data based on Topicid.
        /// Expectation: Result should not null and topic data.
        /// </summary>
        [TestMethod]
        public void GetTopicTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.GetTopic(It.IsAny<long>())).Returns(Topic);

            //Act
            var actual = _target.GetTopic(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual("Alert", actual.Title);
            Assert.AreEqual("Alert Description", actual.Description);
            Assert.AreEqual(1, actual.SortingPriority);
            Assert.IsFalse(actual.IsEnabled);
        }

        /// <summary>
        /// Scenario: Test method get topic data for null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetTopicNullTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.GetTopic(It.IsAny<long>())).Returns(EmptyTopic);

            //Act
            var actual = _target.GetTopic(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to delete topics.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void DeleteTopicTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.Delete(It.IsAny<long>()));

            //Act
            _target.Delete(1010);

            //Assert
            _mockTopicsRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method save topic data for topic data.
        /// Expectation: Expected response should be successful.
        /// </summary>
        [TestMethod]
        public void SaveTopicTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.Save(It.IsAny<HelpCenterTopic>())).Returns(true);

            //Act
            var actual = _target.Save(AddTopic);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method with null request
        /// Expectation: Expected response should be not found.
        /// </summary>
        [TestMethod]
        public void SaveTopicNullTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method update exising topic data.
        /// Expectation: Expected response should be successful.
        /// </summary>
        [TestMethod]
        public void SaveTopicForUpdateTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.Save(It.IsAny<HelpCenterTopic>())).Returns(true);

            //Act
            var actual = _target.Save(UpdateTopicRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test "HelpCenterExport" method for get helpcenter topic, related subtopic and related step details and process for send mail with attached pdf(s).
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HelpCenterExportTest()
        {
            //Arrange
            var actualApplicationUsageLog = new List<ApplicationUsageLog>();
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            _mockTopicsRepository.Setup(x => x.GetTopicsDetailsForMail(It.IsAny<ICollection<long>>(), It.IsAny<bool>())).Returns(TopicsDetailsForMailData);
            _mockHelpCenterEmailProvider.Setup(x => x.SendEmail(It.IsAny<DataSet>(), It.IsAny<int>())).Returns(true);
            _mockHelpCenterLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { actualApplicationUsageLog.Add(logData); });
            
            //Act
            var actual = _target.HelpCenterExport(HelpCenterExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(4, actualApplicationUsageLog.Count);
            Assert.AreEqual(EventType.HelpCenterEmailRequested, actualApplicationUsageLog.ElementAt(0).EventId);
        }

        /// <summary>
        /// Scenario: Test "HelpCenterExport" method for send mail with attached pdf(s) but somehow it will fail to send mail.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HelpCenterExportFailTest()
        {
            //Arrange
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            _mockTopicsRepository.Setup(x => x.GetTopicsDetailsForMail(It.IsAny<ICollection<long>>(), It.IsAny<bool>())).Returns(TopicsDetailsForMailData);
            _mockHelpCenterEmailProvider.Setup(x => x.SendEmail(It.IsAny<DataSet>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.HelpCenterExport(HelpCenterExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario:Test method with null request.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void HelpCenterExportWithNullTest()
        {
            //Act
            var actual = _target.HelpCenterExport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public static HelpCenterTopic Topic => new HelpCenterTopic
        {
            Icon = null,
            Description = "Alert Description",
            Id = 1,
            Title = "Alert",
            IsEnabled = false,
            SortingPriority = 1
        };

        /// <summary>
        /// Gets the empty topic.
        /// </summary>
        /// <value>
        /// The empty topic.
        /// </value>
        public static HelpCenterTopic EmptyTopic => null;

        /// <summary>
        /// Gets the topics request.
        /// </summary>
        /// <value>
        /// The topics request.
        /// </value>
        public static Topic AddTopic => new Topic
        {
            Icon = null,
            Description = "Alert Description",
            Id = 0,
            Title = "Alert",
            IsEnabled = false,
            SortingPriority = 1
        };

        /// <summary>
        /// Gets the update topics request.
        /// </summary>
        /// <value>
        /// The update topics request.
        /// </value>
        public static Topic UpdateTopicRequest => new Topic
        {
            Icon = null,
            Description = "Alerts Description",
            Id = 1,
            Title = "Alerts",
            IsEnabled = false,
            SortingPriority = 2
        };

        /// <summary>
        /// Gets the help center export request.
        /// </summary>
        /// <value>
        /// The help center export request.
        /// </value>
        private static HelpCenterExportRequest HelpCenterExportRequest
        {
            get
            {
                var response = new HelpCenterExportRequest { UserId = 1 };
                response.HelpCenterItems.Add(1);
                response.HelpCenterItems.Add(2);
                response.HelpCenterItems.Add(3);
                response.HelpCenterItems.Add(4);
                return response;
            }
        }

        /// <summary>
        /// Gets the selected ids.
        /// </summary>
        /// <value>
        /// The selected ids.
        /// </value>
        private static ICollection<long> SelectedIds => new List<long> { 77 };

        /// <summary>
        /// Gets the topic structure.
        /// </summary>
        /// <returns>
        /// Returns topic data structure
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetTopicStructure()
        {
            using (var table = new DataTable { Locale = CultureInfo.InvariantCulture })
            {
                table.Columns.Add("IsTopic", typeof(bool));
                table.Columns.Add("TopicId", typeof(long));
                table.Columns.Add("TopicTitle", typeof(string));
                table.Columns.Add("TopicDescription", typeof(string));
                table.Columns.Add("IsSubtopic", typeof(bool));
                table.Columns.Add("SubtopicId", typeof(long));
                table.Columns.Add("SubtopicTitle", typeof(string));
                table.Columns.Add("SubtopicDescription", typeof(string));
                table.Columns.Add("IsStep", typeof(bool));
                table.Columns.Add("StepId", typeof(long));
                table.Columns.Add("StepDescription", typeof(string));
                table.Columns.Add("StepImage", typeof(byte[]));
                table.Columns.Add("StepImageContentType", typeof(string));
                return table.Clone();
            }
        }

        /// <summary>
        /// Gets the topics details for mail data.
        /// </summary>
        /// <value>
        /// The topics details for mail data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet TopicsDetailsForMailData
        {
            get
            {
                var userCountData = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = GetTopicStructure();
                    var dataRow = dataTable.NewRow();
                    dataRow["IsTopic"] = true;
                    dataRow["TopicId"] = 77;
                    dataRow["TopicTitle"] = "Main Topic";
                    dataRow["TopicDescription"] = "Main Topic's Description.";
                    dataRow["IsSubtopic"] = true;
                    dataRow["SubtopicId"] = 141;
                    dataRow["SubtopicTitle"] = "Subtopic Part 1";
                    dataRow["SubtopicDescription"] = "Description of Subtopic Part 1&nbsp;<br />";
                    dataRow["IsStep"] = true;
                    dataRow["StepId"] = 51;
                    dataRow["StepDescription"] = "subtopic 1<br />Steps 1";
                    dataRow["StepImage"] = null;
                    dataRow["StepImageContentType"] = null;
                    dataTable.Rows.Add(dataRow);
                    userCountData.Tables.Add(dataTable);
                }
                return userCountData;
            }
        }

        #endregion
    }
}
