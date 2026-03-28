using LI.BusinessLayer.Messaging.Models.Reports;
using LI.BusinessLayer.Messaging.Processors.Reports;
using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Messaging.Processors.Reports
{
    /// <summary>
    /// Export bookshop teacher questionnaire report event processor test class
    /// </summary>
    [TestClass]
    public class ExportBookshopTeacherQuestionnaireReportEventProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ExportBookshopTeacherQuestionnaireReportEventProcessor _target;

        /// <summary>
        /// The mock bookshop report sender
        /// </summary>
        private Mock<IBookshopReportSender> _mockBookshopReportSender;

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
            _mockBookshopReportSender = new Mock<IBookshopReportSender>();
            _target = new ExportBookshopTeacherQuestionnaireReportEventProcessor("LI", _mockBookshopReportSender.Object)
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
        /// Scenario: Test method for verifying nullable. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void ProcessNullTest()
        {
            //Act
            _target.Process(null);

            //Assert
            _mockBookshopReportSender.Verify(x => x.SendTeacherQuestionnaireReport(It.IsAny<BookshopReportRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for process to send teacher questionnaire report.
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void ProcessToSendTeacherQuestionnaireReportTest()
        {
            //Arrange
            _mockBookshopReportSender.Setup(x => x.SendTeacherQuestionnaireReport(It.IsAny<BookshopReportRequest>())).Verifiable();

            //Act
            _target.Process(ExportBookshopTeacherQuestionnaireReportEvent);

            //Assert
            _mockBookshopReportSender.Verify(x => x.SendTeacherQuestionnaireReport(It.IsAny<BookshopReportRequest>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the export bookshop transaction report event.
        /// </summary>
        /// <value>
        /// The export bookshop transaction report event.
        /// </value>
        private static ExportBookshopTeacherQuestionnaireReportEvent ExportBookshopTeacherQuestionnaireReportEvent =>
            new ExportBookshopTeacherQuestionnaireReportEvent
            {
                ExportedBy = 115,
                StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified)
            };

        #endregion
    }
}
