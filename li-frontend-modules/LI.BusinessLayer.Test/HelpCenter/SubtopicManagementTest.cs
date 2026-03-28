using LI.BusinessLayer.HelpCenter;
using LI.BusinessLayer.HelpCenter.Email;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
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
    /// Subtopic management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SubtopicManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubtopicManagement _target;

        /// <summary>
        /// The mock subtopics repository
        /// </summary>
        private Mock<IHelpCenterSubtopicRepository> _mockSubtopicsRepository;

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
            _mockSubtopicsRepository = new Mock<IHelpCenterSubtopicRepository>();
            _mockTopicsRepository = new Mock<IHelpCenterTopicRepository>();
            _mockHelpCenterEmailProvider = new Mock<IHelpCenterEmailProvider>();
            _mockHelpCenterLogger = new Mock<ILogger>();
            _target = new SubtopicManagement(SubSiteCode.LegalIntelligence, _mockSubtopicsRepository.Object, _mockTopicsRepository.Object, _mockHelpCenterEmailProvider.Object, _mockHelpCenterLogger.Object)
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

        ///// <summary>
        ///// Scenario: Test method to delete subtopic data.
        ///// Expectation: Result should be match with expected result.
        ///// </summary>
        //[TestMethod]
        //public void DeleteStepSuccessTest()
        //{
        //    //Arrange
        //    const string expectedStatus = ResponseStatus.Success;
        //    _mockSubtopicsRepository.Setup(x => x.Delete(It.IsAny<long>())).Returns(true);

        //    //Act
        //    var actualStatus = _target.Delete(1);

        //    //Assert
        //    Assert.AreEqual(expectedStatus, actualStatus);
        //}

        ///<summary>
        /// Scenario: Test method get subtopic data based on subtopicid and topicid.
        /// Expectation: Result should not null and subtopic data.
        /// </summary>
        [TestMethod]
        public void GetSubtopicTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.GetSubtopic(It.IsAny<long>())).Returns(Subtopic);

            //Act
            var actual = _target.GetSubtopic(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Id);
            Assert.AreEqual(Subtopic.Title, actual.Title);
            Assert.AreEqual(Subtopic.Description, actual.Description);
            Assert.AreEqual(Subtopic.SortingPriority, actual.SortingPriority);
            Assert.IsFalse(actual.IsEnabled);
        }

        /// <summary>
        /// Scenario: Test method get subtopic data for null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetSubtopicNullTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.GetSubtopic(It.IsAny<long>())).Returns(EmptySubtopic);

            //Act
            var actual = _target.GetSubtopic(1973);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to delete topics.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void DeleteSubtopicTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.Delete(It.IsAny<long>()));

            //Act
            _target.Delete(1010);

            //Assert
            _mockSubtopicsRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test method save subtopic data for subtopics data.
        /// Expectation: Expected response should be successful.
        /// </summary>
        [TestMethod]
        public void SaveSubtopicTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.Save(It.IsAny<HelpCenterSubtopic>())).Returns(true);

            //Act
            var actual = _target.Save(SubtopicRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method with null request
        /// Expectation: Expected response should be not found.
        /// </summary>
        [TestMethod]
        public void SaveSubtopicNullTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method update exising subtopics data.
        /// Expectation: Expected response should be successful.
        /// </summary>
        [TestMethod]
        public void SaveSubtopicForUpdateTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.Save(It.IsAny<HelpCenterSubtopic>())).Returns(true);

            //Act
            var actual = _target.Save(UpdateSubtopicRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test Mothod when get topic title based on topicid when user create new subtopic page.
        /// Expectation: Result should be null and return title of topic.
        /// </summary>
        [TestMethod]
        public void GetTitleByTopicIdTest()
        {
            //Arrange
            const string expected = "Test";
            _mockTopicsRepository.Setup(x => x.GetTitleByTopicId(It.IsAny<long>())).Returns(expected);

            //Act
            var actual = _target.GetTitleByTopicId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "HelpCenterExport" method for get helpcenter subtopic, related step details and process for send mail with attached pdf(s).
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HelpCenterExportTest()
        {
            //Arrange
            var actualApplicationUsageLog = new List<ApplicationUsageLog>();
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            _mockTopicsRepository.Setup(x => x.GetTopic(It.IsAny<long>())).Returns(Topic);
            _mockSubtopicsRepository.Setup(x => x.GetSubtopicsDetailsForMail(It.IsAny<ICollection<long>>(), It.IsAny<bool>())).Returns(SubtopicsDetailsForMailData);
            _mockHelpCenterEmailProvider.Setup(x => x.SendEmail(It.IsAny<DataSet>(), It.IsAny<int>())).Returns(true);
            _mockHelpCenterLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { actualApplicationUsageLog.Add(logData); });
            _mockSubtopicsRepository.Setup(x => x.GetSubtopic(It.IsAny<long>())).Returns(SubtopicTitle);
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
            _mockSubtopicsRepository.Setup(x => x.GetSubtopic(It.IsAny<long>())).Returns(SubtopicTitle);
            _mockTopicsRepository.Setup(x => x.GetTopic(It.IsAny<long>())).Returns(Topic);
            _mockSubtopicsRepository.Setup(x => x.GetSubtopicsDetailsForMail(It.IsAny<ICollection<long>>(), It.IsAny<bool>())).Returns(SubtopicsDetailsForMailData);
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

        #region Testdata

        /// <summary>
        /// Gets the subtopic.
        /// </summary>
        /// <value>
        /// The subtopic.
        /// </value>
        public static HelpCenterSubtopicDTO Subtopic => new HelpCenterSubtopicDTO
        {
            Icon = null,
            Description = "Create Alert Description",
            Id = 1,
            Title = "Create Alert",
            IsEnabled = false,
            SortingPriority = 1,
            TopicId = 1,
            TopicTitle = "Alert"

        };

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public static HelpCenterTopic Topic => new HelpCenterTopic
        {
            Title = "Alert",
        };

        /// <summary>
        /// Gets the subtopic title.
        /// </summary>
        /// <value>
        /// The subtopic title.
        /// </value>
        public static HelpCenterSubtopicDTO SubtopicTitle => new HelpCenterSubtopicDTO
        {
            Title = "Dossier",
        };
        /// <summary>
        /// Gets the empty subtopic.
        /// </summary>
        /// <value>
        /// The empty subtopic.
        /// </value>
        public static HelpCenterSubtopicDTO EmptySubtopic => null;

        /// <summary>
        /// Gets the subtopic request.
        /// </summary>
        /// <value>
        /// The subtopic request.
        /// </value>
        public static Subtopic SubtopicRequest => new Subtopic
        {
            Icon = null,
            Description = "Create Alert Description",
            Id = 0,
            Title = "Create Alert",
            IsEnabled = false,
            SortingPriority = 1,
            TopicId = 1,
            TopicTitle = "Alert"
        };

        /// <summary>
        /// Gets the update subtopic request.
        /// </summary>
        /// <value>
        /// The update subtopic request.
        /// </value>
        public static Subtopic UpdateSubtopicRequest => new Subtopic
        {
            Icon = null,
            Description = "Create Alerts Description",
            Id = 1,
            Title = "ACreate lerts",
            IsEnabled = false,
            SortingPriority = 2,
            TopicId = 1,
            TopicTitle = "Alert"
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
                var response = new HelpCenterExportRequest { UserId = 1};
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
        private static ICollection<long> SelectedIds => new List<long> { 138 };

        /// <summary>
        /// Gets the subtopic structure.
        /// </summary>
        /// <returns>Returns subtopic data structure</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetSubtopicStructure()
        {
            using (var table = new DataTable { Locale = CultureInfo.InvariantCulture })
            {
                table.Columns.Add("IsTopic", typeof(bool));
                table.Columns.Add("IsSubtopic", typeof(bool));
                table.Columns.Add("SubtopicId", typeof(long));
                table.Columns.Add("SubtopicTitle", typeof(string));
                table.Columns.Add("SubtopicDescription", typeof(string));
                table.Columns.Add("SubtopicIcon", typeof(string));
                table.Columns.Add("IsStep", typeof(bool));
                table.Columns.Add("StepId", typeof(long));
                table.Columns.Add("StepDescription", typeof(string));
                table.Columns.Add("StepImage", typeof(byte[]));
                table.Columns.Add("StepImageContentType", typeof(string));
                return table.Clone();
            }
        }

        /// <summary>
        /// Gets the subtopics details for mail data.
        /// </summary>
        /// <value>
        /// The subtopics details for mail data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet SubtopicsDetailsForMailData
        {
            get
            {
                var userCountData = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = GetSubtopicStructure();
                    var dataRow = dataTable.NewRow();
                    dataRow["IsTopic"] = false;
                    dataRow["IsSubtopic"] = true;
                    dataRow["SubtopicId"] = 141;
                    dataRow["SubtopicTitle"] = "Subtopic Part 1";
                    dataRow["SubtopicDescription"] = "Description of Subtopic Part 1&nbsp;<br />";
                    dataRow["SubtopicIcon"] = "PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K";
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
