using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Messaging.Producers;
using LI.BusinessLayer.Report.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Report;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report sender test class.
    /// </summary>
    [TestClass]
    public class BookshopReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target.
        /// </summary>
        private BookshopReportSender _target;

        /// <summary>
        /// The mock event producer
        /// </summary>
        private Mock<IEventProducer> _mockEventProducer;

        /// <summary>
        /// The mock bookshop order repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        /// <summary>
        /// The mock bookshop report excel generator
        /// </summary>
        private Mock<IBookshopReportExcelGenerator> _mockBookshopReportExcelGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock bookshop chart data provider
        /// </summary>
        private Mock<IBookshopChartDataProvider> _mockBookshopChartDataProvider;

        /// <summary>
        /// The mock bookshop book purchase questionnaire repository
        /// </summary>
        private Mock<IBookshopBookPurchaseQuestionnaireRepository> _mockBookshopBookPurchaseQuestionnaireRepository;

        /// <summary>
        /// The bookshop report sender unit of work
        /// </summary>
        private IBookshopReportSenderUnitOfWork _bookshopReportSenderUnitOfWork;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockEventProducer = new Mock<IEventProducer>();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookshopReportExcelGenerator = new Mock<IBookshopReportExcelGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockBookshopChartDataProvider = new Mock<IBookshopChartDataProvider>();
            _mockBookshopBookPurchaseQuestionnaireRepository = new Mock<IBookshopBookPurchaseQuestionnaireRepository>();
            _bookshopReportSenderUnitOfWork = new BookshopReportSenderUnitOfWork(_mockAppUserRepository.Object, _mockBookshopOrderRepository.Object, _mockBookshopBookPurchaseQuestionnaireRepository.Object);
            _target = new BookshopReportSender(SubSiteCode.LegalIntelligence, _mockEventProducer.Object, _bookshopReportSenderUnitOfWork, _mockBookshopReportExcelGenerator.Object, _mockMailManager.Object, _mockBookshopChartDataProvider.Object)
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
        /// Scenario: Test method of send the bookshop transaction report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendBookshopTransactionReportTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportBookshopTransactionReportEvent>())).Verifiable();

            //Act
            _target.SendChartData(BookshopTransactionReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportBookshopTransactionReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendNullRequestTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<Data.Repository.AcademicBookshop.BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderData);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetReportData(It.IsAny<BookshopReportData>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(null);

            //Assert
            _mockBookshopOrderRepository.Verify(x => x.GetBookshopTransactionDetails(It.IsAny<Data.Repository.AcademicBookshop.BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockBookshopReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<BookshopReportData>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);

        }

        /// <summary>
        /// Scenario: Test method for sending bookshop transaction report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendBookshopTransactionReportDataTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<Data.Repository.AcademicBookshop.BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderData);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetReportData(It.IsAny<BookshopReportData>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(BookshopReportRequest);

            //Assert
            _mockBookshopReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<BookshopReportData>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending bookshop transaction report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendBookshopTransactionReportDataScheduleTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<Data.Repository.AcademicBookshop.BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderData);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetReportData(It.IsAny<BookshopReportData>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.Send(BookshopReportScheduleRequest());

            //Assert
            _mockBookshopReportExcelGenerator.Verify(x => x.GetReportData(It.IsAny<BookshopReportData>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the bookshop report data.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendBookshopReportDataTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportBookshopReportEvent>())).Verifiable();

            //Act
            _target.SendBookshopReportData(BookshopReportDataRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportBookshopReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendShopPurchaseNullRequestTest()
        {
            //Arrange
            _mockBookshopChartDataProvider.Setup(x => x.GetShopPurchaseReportData(It.IsAny<BookshopReportDataRequest>())).Returns(BookshopReportResponse);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetShopPurchaseReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>())).Returns(GetBytes);

            //Act
            _target.SendShopPurchaseReport(null);

            //Assert
            _mockBookshopChartDataProvider.Verify(x => x.GetShopPurchaseReportData(It.IsAny<BookshopReportDataRequest>()), Times.Never);
            _mockBookshopReportExcelGenerator.Verify(x => x.GetShopPurchaseReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending bookshop purchase report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendShopPurchaseReportTest()
        {
            //Arrange
            _mockBookshopChartDataProvider.Setup(x => x.GetShopPurchaseReportData(It.IsAny<BookshopReportDataRequest>())).Returns(BookshopReportResponse);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetShopPurchaseReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>())).Returns(GetBytes);

            //Act
            _target.SendShopPurchaseReport(BookshopReportDataRequest);

            //Assert
            _mockBookshopReportExcelGenerator.Verify(x => x.GetShopPurchaseReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying null request.
        /// Expectation: Result should not be null and response as expected.
        /// </summary>
        [TestMethod]
        public void SendShopEarningNullRequestTest()
        {
            //Arrange
            _mockBookshopChartDataProvider.Setup(x => x.GetShopEarningReportData(It.IsAny<BookshopReportDataRequest>())).Returns(BookshopReportResponse);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetShopEarningReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>())).Returns(GetBytes);

            //Act
            _target.SendShopEarningReport(null);

            //Assert
            _mockBookshopChartDataProvider.Verify(x => x.GetShopEarningReportData(It.IsAny<BookshopReportDataRequest>()), Times.Never);
            _mockBookshopReportExcelGenerator.Verify(x => x.GetShopEarningReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for sending bookshop Earning report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendShopEarningReportTest()
        {
            //Arrange
            _mockBookshopChartDataProvider.Setup(x => x.GetShopEarningReportData(It.IsAny<BookshopReportDataRequest>())).Returns(BookshopReportResponse);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetShopEarningReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>())).Returns(GetBytes);

            //Act
            _target.SendShopEarningReport(BookshopReportDataRequest);

            //Assert
            _mockBookshopReportExcelGenerator.Verify(x => x.GetShopEarningReportData(It.IsAny<BookshopReportDataRequest>(), It.IsAny<BookshopReportResponse>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method of send the bookshop teacher questionnaire report.
        /// Expectation: Result should not be null and should return data for export
        /// </summary>
        [TestMethod]
        public void SendTeacherQuestionnaireReportDataTest()
        {
            //Arrange
            _mockEventProducer.Setup(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportBookshopTeacherQuestionnaireReportEvent>())).Verifiable();

            //Act
            _target.SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest);

            //Assert
            _mockEventProducer.Verify(x => x.Produce(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<BusinessLayer.Messaging.Models.Reports.ExportBookshopTeacherQuestionnaireReportEvent>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for sending the bookshop teacher questionnaire report with null request. 
        /// Expectation: Result should not be null and response as expected.
        ///</summary>
        [TestMethod]
        public void SendTeacherQuestionnaireReportWithNullRequestTest()
        {
            //Arrange
            _mockBookshopBookPurchaseQuestionnaireRepository.Setup(x => x.GetBookshopTeacherQuestionnaireDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopTeacherQuestionnaireData);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetTeacherQuestionnaireReportData(It.IsAny<BookshopQuestionnaireReportData>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTeacherQuestionnaireReport(null);

            //Assert
            _mockBookshopBookPurchaseQuestionnaireRepository.Verify(x => x.GetBookshopTeacherQuestionnaireDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            _mockBookshopReportExcelGenerator.Verify(x => x.GetTeacherQuestionnaireReportData(It.IsAny<BookshopQuestionnaireReportData>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Never);

        }

        /// <summary>
        /// Scenario: Test method for sending bookshop teacher questionnaire report data
        /// Expectation: Result should not be null and should return data for send
        /// </summary>
        [TestMethod]
        public void SendTeacherQuestionnaireReportTest()
        {
            //Arrange
            _mockBookshopBookPurchaseQuestionnaireRepository.Setup(x => x.GetBookshopTeacherQuestionnaireDetails(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopTeacherQuestionnaireData);
            _mockBookshopReportExcelGenerator.Setup(x => x.GetTeacherQuestionnaireReportData(It.IsAny<BookshopQuestionnaireReportData>())).Returns(GetBytes).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns("admin@li.comx").Verifiable();

            //Act
            _target.SendTeacherQuestionnaireReport(BookshopReportRequest);

            //Assert
            _mockBookshopReportExcelGenerator.Verify(x => x.GetTeacherQuestionnaireReportData(It.IsAny<BookshopQuestionnaireReportData>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.GetEmailByUserId(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the bookshop transaction report request.
        /// </summary>
        /// <value>
        /// The bookshop transaction report request.
        /// </value>
        private static BookshopTransactionReportRequest BookshopTransactionReportRequest =>
            new BookshopTransactionReportRequest
            {
                ExportedBy = 115,
                StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified)
            };

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <value>
        /// The bookshop report request.
        /// </value>
        private static Model.BusinessModel.Reports.AcademicBookshop.BookshopReportRequest BookshopReportRequest => new Model.BusinessModel.Reports.AcademicBookshop.BookshopReportRequest
        {
            ExportedBy = 115,
            StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified)
        };

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <value>
        /// The bookshop report request.
        /// </value>
        private static Model.BusinessModel.Reports.AcademicBookshop.BookshopReportRequest BookshopReportScheduleRequest()
        {
            var bookshopReportRequest = new Model.BusinessModel.Reports.AcademicBookshop.BookshopReportRequest
            {
                ExportedBy = 115,
                StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
                IsScheduledReportRequest = true,
                ScheduleName = "Schedule-1",
                ScheduleType = ReportScheduleType.Monthly
            };
            bookshopReportRequest.Email.Add("Test@User.comx");
            return bookshopReportRequest;
        }

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Bookshops the order data status.
        /// </summary>
        /// <returns>
        /// Returns bookshop data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopOrderData()
        {
            var data = new DataSet { Locale = CultureInfo.InvariantCulture };
            var table = new DataTable { Locale = CultureInfo.InvariantCulture };
            table.Columns.Add("UserId", typeof(int));
            table.Columns.Add("OrderDate", typeof(DateTime));
            table.Columns.Add("CompanyName", typeof(string));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("EmailAddress", typeof(string));
            table.Columns.Add("CustomerOrderReference", typeof(string));
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("Publisher", typeof(string));
            table.Columns.Add("ProductId", typeof(string));
            table.Columns.Add("ProductPrice", typeof(decimal));
            table.Columns.Add("OrderTotal", typeof(decimal));
            table.Columns.Add("OrderStatus", typeof(string));
            table.Columns.Add("OrderCurrency", typeof(string));
            var row = table.NewRow();
            row["UserId"] = 1153;
            row["OrderDate"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
            row["CompanyName"] = "P company";
            row["FullName"] = "pankti";
            row["EmailAddress"] = "pd@pcompany@comx";
            row["CustomerOrderReference"] = "NL00020551";
            row["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row["Publisher"] = "Wolters Kluwer";
            row["ProductId"] = "NPTCABSRT-OU";
            row["ProductPrice"] = 38.26m;
            row["OrderTotal"] = 322.26m;
            row["OrderStatus"] = BookshopOrderStatus.Pending;
            row["OrderCurrency"] = "€";
            table.Rows.Add(row);
            var row2 = table.NewRow();
            row2["UserId"] = 1153;
            row2["OrderDate"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
            row2["CompanyName"] = "P company";
            row2["FullName"] = "pankti";
            row2["EmailAddress"] = "pd@pcompany@comx";
            row2["CustomerOrderReference"] = "NL00020551";
            row2["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row2["Publisher"] = "Wolters Kluwer";
            row2["ProductId"] = "NPTCABSRT-OU";
            row2["ProductPrice"] = 38.26m;
            row2["OrderTotal"] = 322.26m;
            row2["OrderStatus"] = BookshopOrderStatus.SuccessWithPaymentConfirmed;
            row2["OrderCurrency"] = "€";
            table.Rows.Add(row2);
            var row3 = table.NewRow();
            row3["UserId"] = 1153;
            row3["OrderDate"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
            row3["CompanyName"] = "P company";
            row3["FullName"] = "pankti";
            row3["EmailAddress"] = "pd3@pcompany@comx";
            row3["CustomerOrderReference"] = "NL00020551";
            row3["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row3["Publisher"] = "Wolters Kluwer";
            row3["ProductId"] = "NPTCABSRT-OU";
            row3["ProductPrice"] = 38.26m;
            row3["OrderTotal"] = 322.26m;
            row3["OrderStatus"] = BookshopOrderStatus.SuccessWithPaymentConfirmationPending;
            row3["OrderCurrency"] = "€";
            table.Rows.Add(row3);
            var row4 = table.NewRow();
            row4["UserId"] = 1153;
            row4["OrderDate"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
            row4["CompanyName"] = "P company";
            row4["FullName"] = "pankti";
            row4["EmailAddress"] = "pd@pcompany@comx";
            row4["CustomerOrderReference"] = "NL00020551";
            row4["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row4["Publisher"] = "Wolters Kluwer";
            row4["ProductId"] = "NPTCABSRT-OU";
            row4["ProductPrice"] = 38.26m;
            row4["OrderTotal"] = 322.26m;
            row4["OrderStatus"] = BookshopOrderStatus.Cancel;
            row4["OrderCurrency"] = "€";
            table.Rows.Add(row4);
            var row5 = table.NewRow();
            row5["UserId"] = 1153;
            row5["OrderDate"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
            row5["CompanyName"] = "P company";
            row5["FullName"] = "pankti";
            row5["EmailAddress"] = "pd@pcompany@comx";
            row5["CustomerOrderReference"] = "NL00020551";
            row5["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row5["Publisher"] = "Wolters Kluwer";
            row5["ProductId"] = "NPTCABSRT-OU";
            row5["ProductPrice"] = 38.26m;
            row5["OrderTotal"] = 322.26m;
            row5["OrderStatus"] = BookshopOrderStatus.Fail;
            row5["OrderCurrency"] = "€";
            table.Rows.Add(row5);
            var row6 = table.NewRow();
            row6["UserId"] = 1153;
            row6["OrderDate"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
            row6["CompanyName"] = "P company";
            row6["FullName"] = "pankti";
            row6["EmailAddress"] = "pd@pcompany@comx";
            row6["CustomerOrderReference"] = "NL00020589";
            row6["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht1";
            row6["Publisher"] = "Wolters Kluwer";
            row6["ProductId"] = "NPTCABSRT-OU1";
            row6["ProductPrice"] = 38.26m;
            row6["OrderTotal"] = 322.26m;
            row6["OrderStatus"] = BookshopOrderStatus.AccessRevoked;
            row6["OrderCurrency"] = "€";
            table.Rows.Add(row6);
            data.Tables.Add(table);
            var table2 = new DataTable { TableName = "TotalCount", Locale = CultureInfo.InvariantCulture };
            table2.Columns.Add("TotalRows", typeof(int));
            var row1 = table2.NewRow();
            row1["TotalRows"] = 1;
            table2.Rows.Add(row1);
            data.Tables.Add(table2);
            return data;
        }

        /// <summary>
        /// Gets the bookshop report data request.
        /// </summary>
        /// <value>
        /// The bookshop report data request.
        /// </value>
        private static BookshopReportDataRequest BookshopReportDataRequest => new BookshopReportDataRequest
        {
            ExportedBy = 115,
            StartDate = new DateTime(2021, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2022, 05, 12, 0, 0, 0, DateTimeKind.Unspecified),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.CurrentPeriod
        };

        /// <summary>
        /// Bookshops the report response.
        /// </summary>
        /// <returns>
        /// Returns bookshop report response
        /// </returns>
        private BookshopReportResponse BookshopReportResponse()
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
        private static ICollection<BookshopChartData> ChartData
        {
            get
            {
                return new List<BookshopChartData>
                {
                    new BookshopChartData {Name = "2022-5", Count = 10},
                    new BookshopChartData {Name = "2022-6", Count = 10},
                    new BookshopChartData {Name = "2022-7", Count = 10},
                    new BookshopChartData {Name = "2022-8", Count = 10}
                };
            }
        }

        /// <summary>
        /// Gets the bookshop teacher questionnaire report request.
        /// </summary>
        /// <value>
        /// The bookshop teacher questionnaire report request.
        /// </value>
        private static BookshopTeacherQuestionnaireReportRequest BookshopTeacherQuestionnaireReportRequest =>
            new BookshopTeacherQuestionnaireReportRequest
            {
                ExportedBy = 1,
                StartDate = DateTime.Now.AddDays(-365).Date,
                EndDate = DateTime.Now.Date
            };

        /// <summary>
        /// Bookshops teacher questionnaire data.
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
            row1["DateAdded"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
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
            row2["DateAdded"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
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
            row3["DateAdded"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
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
            row4["DateAdded"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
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
            row5["DateAdded"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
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
            row6["DateAdded"] = new DateTime(2022, 04, 26, 0, 0, 0, DateTimeKind.Unspecified);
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
