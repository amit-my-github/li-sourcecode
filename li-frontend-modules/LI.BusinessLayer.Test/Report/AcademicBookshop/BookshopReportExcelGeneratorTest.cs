using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report excel generator test class.
    /// </summary>
    [TestClass]
    public class BookshopReportExcelGeneratorTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private BookshopReportExcelGenerator _target;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new BookshopReportExcelGenerator("LI")
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Scenario: Request to export with report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Method

        /// <summary>
        /// Scenario: Request to export with report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetReportDataTest()
        {
            //Act
            var actual = _target.GetReportData(BookshopReportData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetShopPurchaseReportDataTest()
        {
            //Act
            var actual = _target.GetShopPurchaseReportData(BookshopReportDataRequest, BookshopReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with shop purchase previous year report response model.
        /// Expectation: The Export function execute with shop purchase previous year report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetShopPurchaseReportPreviousYearDataTest()
        {
            //Act
            var actual = _target.GetShopPurchaseReportData(BookshopReportPreviousYearDataRequest, BookshopReportPreviousYearResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with shop earning report response model.
        /// Expectation: The Export function execute with shop earning report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportDataTest()
        {
            //Act
            var actual = _target.GetShopEarningReportData(BookshopReportDataRequest, BookshopReportResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with earning report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetShopEarningReportPreviousYearDataTest()
        {
            //Act
            var actual = _target.GetShopEarningReportData(BookshopReportPreviousYearDataRequest, BookshopReportPreviousYearResponse());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataTest()
        {
            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(BookshopQuestionnaireReportData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length > 0);
        }

        /// <summary>
        /// Scenario: Request to export with report response model.
        /// Expectation: The Export function execute with report response and convert data to excel file.
        /// </summary>
        [TestMethod]
        public void GetTeacherQuestionnaireReportDataWithNullTest()
        {
            //Act
            var actual = _target.GetTeacherQuestionnaireReportData(new BookshopQuestionnaireReportData());

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Length == 0);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the bookshop report data.
        /// </summary>
        /// <value>
        /// The bookshop report data.
        /// </value>
        private static BookshopReportData BookshopReportData
        {
            get
            {
                var bookshopReportData = new BookshopReportData
                {
                    TotalRows = 1
                };
                var shopTransactionDetails = new BookshopTransactionDetails
                {
                    CompanyName = "p company",
                    UserId = 1153,
                    CustomerOrderReference = "NL00020551",
                    EmailAddress = "pd@pcompany.comx",
                    FullName = "Pankti dave",
                    FormattedOrderDate = "04/05/2022",
                    OrderStatus = BookshopOrderStatus.Pending,
                    OrderTotal = "322.26",
                    Isbn = "NPTCABSRT-OU",
                    BookTitle = "Tekst & Commentaar Aanbestedingsrecht",
                    BookPrice = "38.26m",
                    Publisher = "Wolters Kluwer"
                };
                bookshopReportData.BookshopTransactionDetails.Add(shopTransactionDetails);
                return bookshopReportData;
            }
        }

        /// <summary>
        /// Bookshops the report response.
        /// </summary>
        /// <returns>
        /// Returns bookshop report response
        /// </returns>
        private static BookshopReportResponse BookshopReportResponse()
        {
            var bookshopReportResponse = new BookshopReportResponse();
            bookshopReportResponse.Charts.AddRange(ChartData);
            bookshopReportResponse.Years.Add("2022");
            return bookshopReportResponse;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static ICollection<BookshopChartData> ChartData =>
            new List<BookshopChartData>
            {
                new BookshopChartData {Name = "2022-5", Count = 10},
                new BookshopChartData {Name = "2022-6", Count = 10},
                new BookshopChartData {Name = "2022-7", Count = 10},
                new BookshopChartData {Name = "2022-8", Count = 10}
            };

        /// <summary>
        /// Gets the bookshop report data request.
        /// </summary>
        /// <value>
        /// The bookshop report data request.
        /// </value>
        private static BookshopReportDataRequest BookshopReportDataRequest => new BookshopReportDataRequest
        {
            ExportedBy = 115,
            StartDate = new DateTime(2021, 05, 12),
            EndDate = new DateTime(2022, 05, 12),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Gets the bookshop report previous year data request.
        /// </summary>
        /// <value>
        /// The bookshop report previous year data request.
        /// </value>
        private static BookshopReportDataRequest BookshopReportPreviousYearDataRequest => new BookshopReportDataRequest
        {
            ExportedBy = 115,
            StartDate = new DateTime(2021, 05, 12),
            EndDate = new DateTime(2022, 05, 12),
            ReportPeriod = ReportPeriod.Month,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static List<BookshopChartData> PreviousYearChartData => new List<BookshopChartData>
        {
            new BookshopChartData {Name = "2021-3", Count = 10},
            new BookshopChartData {Name = "2021-4", Count = 10},
            new BookshopChartData {Name = "2021-5", Count = 10},
            new BookshopChartData {Name = "2021-6", Count = 10}
        };

        /// <summary>
        /// Bookshops the report previous year response.
        /// </summary>
        /// <returns>
        /// Returns bookshop report response
        /// </returns>
        private static BookshopReportResponse BookshopReportPreviousYearResponse()
        {
            var bookshopReportResponse = new BookshopReportResponse();
            bookshopReportResponse.PreviousYearChartData.AddRange(PreviousYearChartData);
            bookshopReportResponse.Charts.AddRange(ChartData);
            return bookshopReportResponse;
        }

        /// <summary>
        /// Gets the bookshop questionnaire report data.
        /// </summary>
        /// <value>
        /// The bookshop questionnaire report data.
        /// </value>
        private static BookshopQuestionnaireReportData BookshopQuestionnaireReportData
        {
            get
            {
                var bookshopQuestionnaireReportData = new BookshopQuestionnaireReportData
                {
                    TotalRows = 1
                };
                var bookshopTeacherQuestionnaireDetails = new BookshopTeacherQuestionnaireDetails
                {
                    UserId = 1153,
                    FullName = "test user",
                    EmailAddress = "user1@company.comx",
                    CompanyName = "test company",
                    Question = "test question",
                    Answer = "test answer",
                    ProductId = "9789013146097",
                    ProductName = "Tekst & Commentaar Aanbestedingsrecht",
                    Publisher = "Wolters Kluwer",
                    DateAdded = DateTime.Now.ToString(CultureInfo.InvariantCulture)
                };
                bookshopQuestionnaireReportData.BookshopTeacherQuestionnaireDetails.Add(bookshopTeacherQuestionnaireDetails);
                return bookshopQuestionnaireReportData;
            }
        }

        #endregion

    }
}
