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
    /// Step management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class StepManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IStepManagement _target;

        /// <summary>
        /// The mock steps repository
        /// </summary>
        private Mock<IHelpCenterStepRepository> _mockStepsRepository;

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
            _mockStepsRepository = new Mock<IHelpCenterStepRepository>();
            _mockHelpCenterEmailProvider = new Mock<IHelpCenterEmailProvider>();
            _mockHelpCenterLogger = new Mock<ILogger>();
            _target = new StepManagement(SubSiteCode.LegalIntelligence, _mockStepsRepository.Object, _mockHelpCenterEmailProvider.Object, _mockHelpCenterLogger.Object)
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
        /// Scenario: Test the method save step data.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void SaveStepTest()
        {
            //Arrange
            var steps = new StepInformation { Description = "Test Data", IsEnabled = true, SortingPriority = 1, SubtopicId = 5 };
            _mockStepsRepository.Setup(x => x.Save(It.IsAny<HelpCenterStep>())).Returns(true);
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.Save(steps);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(expectedStatus, actual, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Test the method not found status during save the step data.
        /// Expectation: Result should not found.
        /// </summary>
        [TestMethod]
        public void SaveNotFoundTest()
        {
            //Arrange
            var steps = new StepInformation { Description = "Test Data", IsEnabled = true, SortingPriority = 1, SubtopicId = 5 };
            _mockStepsRepository.Setup(x => x.Save(It.IsAny<HelpCenterStep>())).Returns(false);
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.Save(steps);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test the method save step data to be null.
        /// Expectation: Result should not found.
        /// </summary>
        [TestMethod]
        public void SaveNullTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.Save(It.IsAny<HelpCenterStep>())).Returns(false);
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test the method get step details.
        /// Expectation: Result should not null.
        /// </summary>
        [TestMethod]
        public void GetStepsByIdTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.GetStep(It.IsAny<long>())).Returns(StepsData);

            //Act
            var actual = _target.GetStepById(5);

            //Assert
            Assert.IsNotNull(actual, "Status is not null");
        }


        /// <summary>
        /// Scenario: Test the method delete step image.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void DeleteStepImageTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.DeleteStepImage(It.IsAny<long>())).Returns(true);
            const string expectedStatus = ResponseStatus.Success;

            //Act
            var actual = _target.DeleteStepImage(51);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test method delete step image.
        /// Expectation: Result should be not found.
        /// </summary>
        [TestMethod]
        public void DeleteStepNoImageTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.DeleteStepImage(It.IsAny<long>())).Returns(false);
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.DeleteStepImage(51);

            //Assert
            Assert.AreEqual(expectedStatus, actual, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Test method to delete step data.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void DeleteStepSuccessTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.Delete(It.IsAny<long>())).Verifiable();

            //Act
            _target.Delete(1);

            //Assert
            _mockStepsRepository.Verify(x => x.Delete(It.IsAny<long>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test "HelpCenterExport" method for get helpcenter step details and process for send mail with attached pdf(s).
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void HelpCenterExportTest()
        {
            //Arrange
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            var actualApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockStepsRepository.Setup(x => x.GetTopicAndSubtopicTitleBySubtopicId(It.IsAny<long>())).Returns(TopicAndSubtopicTitle);
            _mockStepsRepository.Setup(x => x.GetStepsDetailsForMail(It.IsAny<long>())).Returns(StepsDetailsForMail);
            _mockHelpCenterEmailProvider.Setup(x => x.SendEmail(It.IsAny<DataSet>(), It.IsAny<int>())).Returns(true);
            _mockHelpCenterLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { actualApplicationUsageLog.Add(logData); });

            //Act
            var actual = _target.HelpCenterExport(HelpCenterExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(1, actualApplicationUsageLog.Count);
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
            _mockStepsRepository.Setup(x => x.GetTopicAndSubtopicTitleBySubtopicId(It.IsAny<long>())).Returns(TopicAndSubtopicTitle);
            _mockStepsRepository.Setup(x => x.GetStepsDetailsForMail(It.IsAny<long>())).Returns(StepsDetailsForMail);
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
        /// Gets the steps.
        /// </summary>
        /// <value>
        /// The steps.
        /// </value>
        public static HelpCenterStep StepsData
        {
            get
            {
                return new HelpCenterStep
                {
                    Id = 0,
                    Description = "Test",
                    SortingPriority = 10,
                    IsEnabled = true
                };
            }
        }
        
        /// <summary>
        /// Gets the topic and subtopic title.
        /// </summary>
        /// <value>
        /// The topic and subtopic title.
        /// </value>
        private static HelpCenterStepDTO TopicAndSubtopicTitle => new HelpCenterStepDTO
        {
            TopicTitle = "Dossier",
            SubtopicTitle = "Subdossier"
        };
        
        /// <summary>
        /// Gets the help center export request.
        /// </summary>
        /// <value>
        /// The help center export request.
        /// </value>
        private static HelpCenterExportRequest HelpCenterExportRequest => new HelpCenterExportRequest
        {
            UserId = 1
        };

        /// <summary>
        /// Gets the selected ids.
        /// </summary>
        /// <value>
        /// The selected ids.
        /// </value>
        private static ICollection<long> SelectedIds => new List<long> { 138 };

        /// <summary>
        /// Gets the steps structure.
        /// </summary>
        /// <returns>
        /// Returns steps data structure
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataTable GetStepsStructure()
        {
            using (var table = new DataTable { Locale = CultureInfo.InvariantCulture })
            {
                table.Columns.Add("IsTopic", typeof(bool));
                table.Columns.Add("IsSubtopic", typeof(bool));
                table.Columns.Add("SubtopicId", typeof(long));
                table.Columns.Add("SubtopicTitle", typeof(string));
                table.Columns.Add("IsStep", typeof(bool));
                table.Columns.Add("StepId", typeof(long));
                table.Columns.Add("StepDescription", typeof(string));
                table.Columns.Add("StepImage", typeof(byte[]));
                table.Columns.Add("StepImageContentType", typeof(string));
                return table.Clone();
            }
        }

        /// <summary>
        /// Gets the steps details for mail data.
        /// </summary>
        /// <value>
        /// The steps details for mail data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet StepsDetailsForMail
        {
            get
            {
                var userCountData = new DataSet { Locale = CultureInfo.InvariantCulture };
                {
                    var dataTable = GetStepsStructure();
                    var dataRow = dataTable.NewRow();
                    dataRow["IsTopic"] = false;
                    dataRow["IsSubtopic"] = false;
                    dataRow["SubtopicId"] = 141;
                    dataRow["SubtopicTitle"] = "Subtopic Part 1";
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
