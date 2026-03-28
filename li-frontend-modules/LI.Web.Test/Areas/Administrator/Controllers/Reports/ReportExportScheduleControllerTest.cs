using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Security;
using LI.Model.BusinessModel.Reports;
using LI.Web.Areas.Administrator.Controllers.Reports;
using LI.Web.Areas.Administrator.ViewModel.Reports;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;
using BookshopTeacherQuestionnaireReportRequest = LI.Web.Areas.Administrator.Models.Report.BookshopTeacherQuestionnaireReportRequest;

namespace LI.Web.Test.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Scheduled report controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ReportExportScheduleControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ReportExportScheduleController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _target = new ReportExportScheduleController
            {
                ReportExportScheduleServiceProxy = MockReportExportScheduleServiceProxy
            };
            CommonFunction.CompanyManagementService = MockCompanyManagementServiceProxy;
            InitializeController(_target);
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test method LoadSaveExportScheduleEdit.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void LoadSaveExportScheduleEditTest()
        {
            //Arrange
            MockReportExportScheduleServiceProxy.Expect(x => x.GetReportScheduleDetailsById(1, 2)).IgnoreArguments().Return(ReportExportScheduleData);

            //Act
            var actual = _target.LoadSaveExportSchedule(1, SearchReportType.TotalSearches, DataValidator.GetHash(SearchReportType.TotalSearches)) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Model as ReportExportScheduleViewModel;
            Assert.IsNotNull(response);
            Assert.AreEqual(1, response.Id);
            Assert.AreEqual("Schedule-1", response.Name);
        }

        /// <summary>
        /// Scenario: Test method LoadSaveExportSchedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void LoadSaveExportScheduleTest()
        {
            //Act
            var actual = _target.LoadSaveExportSchedule(null, SearchReportType.TotalSearches, DataValidator.GetHash(SearchReportType.TotalSearches)) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var response = actual.Model as ReportExportScheduleViewModel;
            Assert.IsNotNull(response);
            Assert.AreEqual(2, response.ReportPeriods.Count);
        }

        /// <summary>
        /// Scenario: Test method to load save export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void LoadSaveExportScheduleInvalidReportCodeTest()
        {
            //Act
            var actual = _target.LoadSaveExportSchedule(null, SearchReportType.TotalSearches, DataValidator.GetHash(SearchReportType.UniqueUsers));

            //Assert
            Assert.IsNotNull(actual);
            var response = actual as JsonResult;
            var jsonToken = response.Parse();
            Assert.AreEqual(TextResources.InvalidRequestMessage, jsonToken.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to update report export schedule details.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void UpdateReportExportScheduleTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            MockReportExportScheduleServiceProxy.Expect(x => x.UpdateReportExportSchedule(null)).IgnoreArguments();

            //Act
            var actual = _target.UpdateReportExportSchedule(ReportExportScheduleViewModel, hash, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method to update report export schedule details.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void UpdateReportExportScheduleNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            MockReportExportScheduleServiceProxy.Expect(x => x.UpdateReportExportSchedule(null)).IgnoreArguments();

            //Act
            var actual = _target.UpdateReportExportSchedule(ReportExportScheduleViewModel, hash, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to Update report export schedule.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void UpdateReportExportScheduleInvalidReportCodeTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(SearchReportType.TotalSearches);
            MockSourceUsageReportServiceProxy.Expect(x => x.GetExportSchedules(1, null, UserRole.LegalIntelligenceAdministrator)).IgnoreArguments();

            //Act
            var actual = _target.UpdateReportExportSchedule(ReportExportScheduleViewModelInvalidReportCode, hash, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.InvalidRequestMessage, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method to delete report export schedule details.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeleteReportExportScheduleTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            MockReportExportScheduleServiceProxy.Expect(x => x.DeleteReportExportSchedule(null)).IgnoreArguments();

            //Act
            var actual = _target.DeleteReportExportSchedule(1, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method to delete report export schedule details.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeleteReportExportScheduleNullTest()
        {
            //Arrange
            MockReportExportScheduleServiceProxy.Expect(x => x.DeleteReportExportSchedule(null)).IgnoreArguments();

            //Act
            var actual = _target.DeleteReportExportSchedule(0, false, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Deletes the report export schedule invalid report code test.
        /// </summary>
        [TestMethod]
        public void DeleteReportExportScheduleInvalidReportCodeTest()
        {
            //Arrange
            MockReportExportScheduleServiceProxy.Expect(x => x.DeleteReportExportSchedule(null)).IgnoreArguments();

            //Act
            var actual = _target.DeleteReportExportSchedule(1, true, DataValidator.GetHash(false.ToString()));

            //Assert
            Assert.IsNotNull(actual);
        }
        /// <summary>
        /// Scenario: Test method to change status of report export schedule details.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void ChangeStatusTest()
        {
            //Arrange
            MockReportExportScheduleServiceProxy.Expect(x => x.ChangeStatus(null)).IgnoreArguments();

            //Act
            var actual = _target.ChangeStatus(true, 1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to change status of report export schedule details.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void ChangeStatusFalseTest()
        {
            //Arrange
            MockReportExportScheduleServiceProxy.Expect(x => x.ChangeStatus(null)).IgnoreArguments();

            //Act
            var actual = _target.ChangeStatus(false, 1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Updates the bookshop teacher questionnaire report export schedule with invalid email test.
        /// </summary>
        [TestMethod]
        public void UpdateBookshopTeacherQuestionnaireReportExportScheduleWithInvalidEmailTest()
        {
            //Arrange
            var hash = DataValidator.GetHash(BookshopReportType.TeacherQuestionnaire);

            // Act
            var actual = _target.UpdateReportExportSchedule(ReportExportScheduleViewModelInvalidEmail, hash, false, DataValidator.GetHash(false.ToString()));

            // Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchResultsEmailSearchResultsEmailIsValidation, actual.GetObject<string>("response"));
        }
        #endregion

        #region Test Data

        /// <summary>
        /// Gets the report export schedule data.
        /// </summary>
        /// <value>
        /// The report export schedule data.
        /// </value>
        private static ReportExportScheduleDetails ReportExportScheduleData =>
            new ReportExportScheduleDetails
            {
                Name = "Schedule-1",
                Email = "TestUser@gmail.comx",
                ScheduleType = "W",
                Id = 1
            };

        /// <summary>
        /// Gets the report export schedule view model.
        /// </summary>
        /// <value>
        /// The report export schedule view model.
        /// </value>
        private static ReportExportScheduleViewModel ReportExportScheduleViewModel =>
            new ReportExportScheduleViewModel
            {
                Name = "Schedule-2",
                Email = "Test@ff.comx",
                ReportCode = SearchReportType.TotalSearches
            };

        /// <summary>
        /// Gets the report export schedule view model invalid report code.
        /// </summary>
        /// <value>
        /// The report export schedule view model invalid report code.
        /// </value>
        private static ReportExportScheduleViewModel ReportExportScheduleViewModelInvalidReportCode =>
            new ReportExportScheduleViewModel
            {
                Name = "Schedule-2",
                Email = "Test@ff.comx",
                ReportCode = SearchReportType.UniqueUsers
            };

        /// <summary>
        /// Gets the report export schedule view model invalid email.
        /// </summary>
        /// <value>
        /// The report export schedule view model invalid email.
        /// </value>
        private static ReportExportScheduleViewModel ReportExportScheduleViewModelInvalidEmail =>
            new ReportExportScheduleViewModel
            {
                Name = "Schedule-2",
                Email = "Test@f",
                ReportCode = BookshopReportType.TeacherQuestionnaire
            };

        #endregion
    }
}
