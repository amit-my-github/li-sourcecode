using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report data provider test class
    /// </summary>
    [TestClass]
    public class BookshopReportDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBookshopReportDataProvider _target;

        /// <summary>
        /// The mock bookshop book purchase questionnaire repository
        /// </summary>
        private Mock<IBookshopBookPurchaseQuestionnaireRepository> _mockBookshopBookPurchaseQuestionnaireRepository;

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
            _mockBookshopBookPurchaseQuestionnaireRepository = new Mock<IBookshopBookPurchaseQuestionnaireRepository>();
            _target = new BookshopReportDataProvider(SubSiteCode.LegalIntelligence, _mockBookshopBookPurchaseQuestionnaireRepository.Object)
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
        /// Scenario: Test GetTeacherQuestionnaireReportData method with null request test.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetTeacherQuestionnaireReportData method when no data found.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataNoDataFoundTest()
        {
            //Arrange
            var request = GetBookshopTeacherQuestionnaireReportRequest();

            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(request);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetTeacherQuestionnaireReportData method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataTest()
        {
            //Arrange
            var request = GetBookshopTeacherQuestionnaireReportRequest();
            _mockBookshopBookPurchaseQuestionnaireRepository.Setup(x => x.GetBookshopTeacherQuestionnaireDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopTeacherQuestionnaireData);

            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(6, actual.TotalRows);
            Assert.AreEqual(6, actual.BookshopTeacherQuestionnaireDetails.Count);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the bookshop teacher questionnaire report request.
        /// </summary>
        /// <returns>
        /// Returns Bookshop teacher questionnaire report request
        /// </returns>
        private static BookshopTeacherQuestionnaireReportRequest GetBookshopTeacherQuestionnaireReportRequest()
        {
            var request = new BookshopTeacherQuestionnaireReportRequest
            {
                ExportedBy = 1,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };
            return request;
        }

        /// <summary>
        /// Bookshops the teacher questionnaire data.
        /// </summary>
        /// <returns>
        /// Returns bookshop teacher questionnaire data.
        /// </returns>
        private static DataSet BookshopTeacherQuestionnaireData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("UserId", typeof(int));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("EmailAddress", typeof(string));
            table.Columns.Add("CompanyName", typeof(string));
            table.Columns.Add("QuestionCode", typeof(string));
            table.Columns.Add("Answer", typeof(string));
            table.Columns.Add("ProductId", typeof(string));
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("Publisher", typeof(string));
            table.Columns.Add("DateAdded", typeof(DateTime));
            var row1 = table.NewRow();
            row1["UserId"] = 1;
            row1["FullName"] = "test user1";
            row1["EmailAddress"] = "user1@test.comx";
            row1["CompanyName"] = "test company";
            row1["QuestionCode"] = BookPurchaseQuestionnaire.RequestReason;
            row1["Answer"] = "user copy";
            row1["ProductId"] = "9789013146097";
            row1["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row1["Publisher"] = "Wolters Kluwer";
            row1["DateAdded"] = new DateTime(2022, 04, 26);
            table.Rows.Add(row1);
            var row2 = table.NewRow();
            row2["UserId"] = 1;
            row2["FullName"] = "test user1";
            row2["EmailAddress"] = "user1@test.comx";
            row2["CompanyName"] = "test company";
            row2["QuestionCode"] = BookPurchaseQuestionnaire.PrescribedFor;
            row2["Answer"] = "Test";
            row2["ProductId"] = "9789013146097";
            row2["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row2["Publisher"] = "Wolters Kluwer";
            row2["DateAdded"] = new DateTime(2022, 04, 26);
            table.Rows.Add(row2);
            var row3 = table.NewRow();
            row3["UserId"] = 1;
            row3["FullName"] = "test user1";
            row3["EmailAddress"] = "user1@test.comx";
            row3["CompanyName"] = "test company";
            row3["QuestionCode"] = BookPurchaseQuestionnaire.StudyYear;
            row3["Answer"] = "Bachelor 1";
            row3["ProductId"] = "9789013146097";
            row3["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row3["Publisher"] = "Wolters Kluwer";
            row3["DateAdded"] = new DateTime(2022, 04, 26);
            table.Rows.Add(row3);
            var row4 = table.NewRow();
            row4["UserId"] = 1;
            row4["FullName"] = "test user1";
            row4["EmailAddress"] = "user1@test.comx";
            row4["CompanyName"] = "test company";
            row4["QuestionCode"] = BookPurchaseQuestionnaire.StudentCount;
            row4["Answer"] = "100";
            row4["ProductId"] = "9789013146097";
            row4["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row4["Publisher"] = "Wolters Kluwer";
            row4["DateAdded"] = new DateTime(2022, 04, 26);
            table.Rows.Add(row4);
            var row5 = table.NewRow();
            row5["UserId"] = 1;
            row5["FullName"] = "test user1";
            row5["EmailAddress"] = "user1@test.comx";
            row5["CompanyName"] = "test company";
            row5["QuestionCode"] = BookPurchaseQuestionnaire.ForSemester;
            row5["Answer"] = "Semester 1";
            row5["ProductId"] = "9789013146097";
            row5["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row5["Publisher"] = "Wolters Kluwer";
            row5["DateAdded"] = new DateTime(2022, 04, 26);
            table.Rows.Add(row5);
            var row6 = table.NewRow();
            row6["UserId"] = 1;
            row6["FullName"] = "test user1";
            row6["EmailAddress"] = "user1@test.comx";
            row6["CompanyName"] = "test company";
            row6["QuestionCode"] = BookPurchaseQuestionnaire.StudySubjectStart;
            row6["Answer"] = "01-05-2024";
            row6["ProductId"] = "9789013146097";
            row6["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row6["Publisher"] = "Wolters Kluwer";
            row6["DateAdded"] = new DateTime(2022, 04, 26);
            table.Rows.Add(row6);
            data.Tables.Add(table);
            var table2 = new DataTable { TableName = "TotalCount", Locale = CultureInfo.InvariantCulture };
            table2.Columns.Add("TotalRows", typeof(int));
            var row = table2.NewRow();
            row["TotalRows"] = 6;
            table2.Rows.Add(row);
            data.Tables.Add(table2);
            return data;
        }

        #endregion
    }
}
