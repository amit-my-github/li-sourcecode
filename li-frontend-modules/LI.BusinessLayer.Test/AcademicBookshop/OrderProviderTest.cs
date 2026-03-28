using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Data.Entity;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using BookshopReportRequest = LI.Data.Repository.AcademicBookshop.BookshopReportRequest;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Order provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class OrderProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IOrderProvider _target;

        /// <summary>
        /// The mock bookshop payment callback tracker repository
        /// </summary>
        private Mock<IBookshopPaymentCallbackTrackerRepository> _mockBookshopPaymentCallbackTrackerRepository;

        /// <summary>
        /// The mock bookshop order repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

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
            _mockBookshopPaymentCallbackTrackerRepository = new Mock<IBookshopPaymentCallbackTrackerRepository>();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _target = new OrderProvider(SubSiteCode.LegalIntelligence, _mockBookshopPaymentCallbackTrackerRepository.Object, _mockBookshopOrderRepository.Object)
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
        /// Scenario: Test "ValidateOrderConfirmation" method request doesn't have required data
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ValidateOrderConfirmationWithInvalidRequestTest()
        {
            //Arrange
            var request = new OrderConfirmationRequest { UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };

            //Act
            var actual = _target.ValidateOrderConfirmation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.InvalidRequest, actual);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.UpdateOrderAcknowledgment(It.IsAny<long>(), request.Status), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ValidateOrderConfirmation" method when confirmation request already acknowledged
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "AfterTime")]
        [TestMethod]
        public void ValidateOrderConfirmationAlreadyAcknowledgedTest()
        {
            //Arrange
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Success, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            var acknowledgedBookshopOrderTracking = BookshopOrderTrackingData;
            acknowledgedBookshopOrderTracking.AcknowledgedOn = DateTime.Now;
            acknowledgedBookshopOrderTracking.AcknowledgeStatus = PaymentGatewayStatus.Success;
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(acknowledgedBookshopOrderTracking);

            //Act
            var actual = _target.ValidateOrderConfirmation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.OrderAlreadyAcknowledged, actual);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.UpdateOrderAcknowledgment(It.IsAny<long>(), request.Status), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ValidateOrderConfirmation" method when confirmation time expired
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "AfterTime")]
        [TestMethod]
        public void ValidateOrderConfirmationAfterTimeExpiredTest()
        {
            //Arrange
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Success, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            var expiredBookshopOrderTracking = BookshopOrderTrackingData;
            expiredBookshopOrderTracking.CreatedOn = DateTime.Now.AddMinutes(-35);
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(expiredBookshopOrderTracking);

            //Act
            var actual = _target.ValidateOrderConfirmation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.OrderTrackingTimeExpired, actual);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.UpdateOrderAcknowledgment(It.IsAny<long>(), request.Status), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "ValidateOrderConfirmation" method
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ValidateOrderConfirmationTest()
        {
            //Arrange
            var request = new OrderConfirmationRequest { Status = PaymentGatewayStatus.Success, UserId = 114907, TrackerId = "e0aa0694-095d-4d44-afd1-9106f456210d" };
            _mockBookshopPaymentCallbackTrackerRepository.Setup(x => x.GetOrderTracking(It.IsAny<int>(), It.IsAny<string>())).Returns(BookshopOrderTrackingData);

            //Act
            var actual = _target.ValidateOrderConfirmation(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(OperationStatus.Success, actual);
            _mockBookshopPaymentCallbackTrackerRepository.Verify(x => x.UpdateOrderAcknowledgment(It.IsAny<long>(), request.Status), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "GetBookshopTransactionReportData" method with order status cancel.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataWithOrderStatusCancelTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderDataForCancelStatus);

            //Act
            var actual = _target.GetBookshopTransactionReportData(BookshopReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalRows);
            Assert.AreEqual("Canceled", actual.BookshopTransactionDetails.Select(x => x.OrderStatus).FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test "GetBookshopTransactionReportData" method
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderData);

            //Act
            var actual = _target.GetBookshopTransactionReportData(BookshopReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalRows);
            Assert.AreEqual("Failed", actual.BookshopTransactionDetails.Select(x => x.OrderStatus).FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test "GetBookshopTransactionReportData" method with order status pending.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataWithOrderStatusPendingTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderDataForPendingStatus);

            //Act
            var actual = _target.GetBookshopTransactionReportData(BookshopReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalRows);
            Assert.AreEqual("Pending", actual.BookshopTransactionDetails.Select(x => x.OrderStatus).FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test "GetBookshopTransactionReportData" method with book price.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataWithBookPrice()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderData);

            //Act
            var actual = _target.GetBookshopTransactionReportData(BookshopReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("38,26", actual.BookshopTransactionDetails.Select(x => x.BookPrice).FirstOrDefault());
            Assert.AreNotEqual("38.26", actual.BookshopTransactionDetails.Select(x => x.OrderTotal).FirstOrDefault());
        }

        /// <summary>
        /// Scenario: Test "GetBookshopTransactionReportData" method with order total.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetBookshopTransactionReportDataWithOrderTotal()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetBookshopTransactionDetails(It.IsAny<BookshopReportRequest>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BookshopOrderData);

            //Act
            var actual = _target.GetBookshopTransactionReportData(BookshopReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("322,26", actual.BookshopTransactionDetails.Select(x => x.OrderTotal).FirstOrDefault());
            Assert.AreNotEqual("322.26", actual.BookshopTransactionDetails.Select(x => x.OrderTotal).FirstOrDefault());
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the bookshop order tracking data.
        /// </summary>
        /// <value>
        /// The bookshop order tracking data.
        /// </value>
        private static BookshopPaymentCallbackTracker BookshopOrderTrackingData => new BookshopPaymentCallbackTracker { Id = 1, UserId = 114907, IntershopBasketId = "D85_AAABcooAAAGAfO8ITju7", TrackId = "e0aa0694-095d-4d44-afd1-9106f456210d", IntershopOrderId = "DpZ_AAAB1J8AAAF_YuwIVd7n", CreatedOn = DateTime.Now.AddMinutes(-10) };

        /// <summary>
        /// Bookshops the order data for pending status.
        /// </summary>
        /// <returns>
        /// Returns bookshop data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopOrderDataForPendingStatus()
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
            row["OrderDate"] = new DateTime(2022, 04, 26);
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
        /// Bookshops the order data.
        /// </summary>
        /// <returns>
        /// Returns bookshop data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet BookshopOrderDataForCancelStatus()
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
            row["OrderDate"] = new DateTime(2022, 04, 26);
            row["CompanyName"] = "P company";
            row["FullName"] = "pankti";
            row["EmailAddress"] = "pd@pcompany@comx";
            row["CustomerOrderReference"] = "NL00020551";
            row["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row["Publisher"] = "Kluwer";
            row["ProductId"] = "NPTCABSRT-OU";
            row["ProductPrice"] = 38.26m;
            row["OrderTotal"] = 322.26m;
            row["OrderStatus"] = BookshopOrderStatus.Cancel;
            row["OrderCurrency"] = "€";
            table.Rows.Add(row);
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
        /// Bookshops the order data.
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
            row["OrderDate"] = new DateTime(2022, 04, 26);
            row["CompanyName"] = "P company";
            row["FullName"] = "pankti";
            row["EmailAddress"] = "pd@pcompany@comx";
            row["CustomerOrderReference"] = "NL00020551";
            row["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row["Publisher"] = "Wolters Kluwer";
            row["ProductId"] = "NPTCABSRT-OU";
            row["ProductPrice"] = 38.26m;
            row["OrderTotal"] = 322.26m;
            row["OrderStatus"] = BookshopOrderStatus.Fail;
            row["OrderCurrency"] = "€";
            var row1 = table.NewRow();
            row1["UserId"] = 1153;
            row1["OrderDate"] = new DateTime(2022, 04, 26);
            row1["CompanyName"] = "P company";
            row1["FullName"] = "pankti";
            row1["EmailAddress"] = "pd@pcompany@comx";
            row1["CustomerOrderReference"] = "NL00020551";
            row1["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht";
            row1["Publisher"] = "Wolters Kluwer";
            row1["ProductId"] = "NPTCABSRT-OU";
            row1["ProductPrice"] = 38.26m;
            row1["OrderTotal"] = 322.26m;
            row1["OrderStatus"] = BookshopOrderStatus.SuccessWithPaymentConfirmationPending;
            row1["OrderCurrency"] = "€";
            var row2 = table.NewRow();
            row2["UserId"] = 1153;
            row2["OrderDate"] = new DateTime(2022, 04, 26);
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
            var row3 = table.NewRow();
            row3["UserId"] = 1153;
            row3["OrderDate"] = new DateTime(2022, 04, 26);
            row3["CompanyName"] = "P company";
            row3["FullName"] = "pankti";
            row3["EmailAddress"] = "pd@pcompany@comx";
            row3["CustomerOrderReference"] = "NL00020567";
            row3["ProductName"] = "Tekst & Commentaar Aanbestedingsrecht1";
            row3["Publisher"] = "Wolters Kluwer";
            row3["ProductId"] = "NPTCABSRT-OU1";
            row3["ProductPrice"] = 38.26m;
            row3["OrderTotal"] = 322.26m;
            row3["OrderStatus"] = BookshopOrderStatus.AccessRevoked;
            row3["OrderCurrency"] = "€";
            table.Rows.Add(row);
            table.Rows.Add(row1);
            table.Rows.Add(row2);
            table.Rows.Add(row3);
            data.Tables.Add(table);
            var table2 = new DataTable { TableName = "TotalCount", Locale = CultureInfo.InvariantCulture };
            table2.Columns.Add("TotalRows", typeof(int));
            var totalCountRow = table2.NewRow();
            totalCountRow["TotalRows"] = 1;
            table2.Rows.Add(totalCountRow);
            data.Tables.Add(table2);
            return data;
        }

        /// <summary>
        /// Gets the bookshop report request.
        /// </summary>
        /// <value>
        /// The bookshop report request.
        /// </value>
        private static Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest BookshopReportRequest
        {
            get
            {
                return new Model.BusinessModel.Reports.AcademicBookshop.BookshopTransactionReportRequest
                {
                    PageSize = 20,
                    StartOffset = 0,
                    StartDate = new DateTime(2022, 01, 01),
                    EndDate = new DateTime(2022, 05, 12)
                };
            }
        }

        #endregion

    }
}
