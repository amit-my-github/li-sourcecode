using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{

    /// <summary>
    /// Order History Provider Test Class
    /// </summary>
    [TestClass]
    public class OrderHistoryProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IOrderHistoryProvider _target;

        /// <summary>
        /// The mock bookshop order repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _target = new OrderHistoryProvider(SubSiteCode.LegalIntelligence, _mockBookshopOrderRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Test method is verifying null request parameter test. 
        /// Expectation: Response should be null. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryNullTest()
        {
            //Act
            var actual = _target.GetOrdersHistory(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders history with Pending status.
        /// Expectation: Result should be contained orders items. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryWithPendingStatusTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            request.SelectedFilters.Add("OrderNumber:Customer-Order-1");
            request.SelectedFilters.Add("Publisher:WoltersKluwer");

            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(OrderInformationWithOrderPending);

            //Act
            var actual = _target.GetOrdersHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(0, actual.Filters.Count, "Filter Count should be same");
            Assert.AreEqual(1, actual.Orders.Count, "Order count should be same");
            Assert.AreEqual("Pending", actual.Orders.ElementAt(0).Status, "Order status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders history with Success status.
        /// Expectation: Result should be contained orders items. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryWithSuccessStatusTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            request.SelectedFilters.Add("Publisher:WoltersKluwer");

            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(OrderInformationWithOrderSuccess);

            //Act
            var actual = _target.GetOrdersHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(0, actual.Filters.Count, "Filter Count should be same");
            Assert.AreEqual(1, actual.Orders.Count, "Order count should be same");
            Assert.AreEqual("Success With Payment Confirmed", actual.Orders.ElementAt(0).Status, "Order status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders history with Success status.
        /// Expectation: Result should be contained orders items. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryWithSuccessPaymentPendingStatusTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            request.SelectedFilters.Add("Publisher:WoltersKluwer");

            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(OrderInformationWithSuccessWithPaymentConfirmationPending);

            //Act
            var actual = _target.GetOrdersHistory(request);


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(0, actual.Filters.Count, "Filter Count should be same");
            Assert.AreEqual(1, actual.Orders.Count, "Order count should be same");
            Assert.AreEqual("Success With Payment Pending", actual.Orders.ElementAt(0).Status, "Order status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders history with Cancel status.
        /// Expectation: Result should be contained orders items. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryWithCancelStatusTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            request.SelectedFilters.Add("Publisher:WoltersKluwer");

            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(OrderInformationWithCancel);

            //Act
            var actual = _target.GetOrdersHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(0, actual.Filters.Count, "Filter Count should be same");
            Assert.AreEqual(1, actual.Orders.Count, "Order count should be same");
            Assert.AreEqual("Cancelled", actual.Orders.ElementAt(0).Status, "Order status should be same");

        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders history with Access revoked status.
        /// Expectation: Result should be same as expected. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryWithAccessRevokedStatusTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            request.SelectedFilters.Add("Publisher:WoltersKluwer");

            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(OrderInformationWithAccessRevoked);

            //Act
            var actual = _target.GetOrdersHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(0, actual.Filters.Count, "Filter Count should be same");
            Assert.AreEqual(1, actual.Orders.Count, "Order count should be same");
            Assert.AreEqual("Access revoked", actual.Orders.ElementAt(0).Status, "Order status should be same");

        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders history with fail status.
        /// Expectation: Result should be contained orders items. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryWithFailTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            request.SelectedFilters.Add("Publisher:WoltersKluwer");

            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(OrderInformationWithFail);

            //Act
            var actual = _target.GetOrdersHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(0, actual.Filters.Count, "Filter Count should be same");
            Assert.AreEqual(1, actual.Orders.Count, "Order count should be same");
            Assert.AreEqual("Payment failed", actual.Orders.ElementAt(0).Status, "Order status should be same");

        }

        /// <summary>
        /// Scenario: Test method is verifying null request parameter test. 
        /// Expectation: Response should be null. 
        /// </summary>
        [TestMethod]
        public void GetOrderItemsNullTest()
        {
            //Act
            var actual = _target.GetOrderItems(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying order details. 
        /// Expectation: Response should contain details of order. 
        /// </summary>
        [TestMethod]
        public void GetOrderItemsTest()
        {
            //Arrange
            var request = new OrderRequest() { OrderId = 1, UserId = 1 };
            _mockBookshopOrderRepository.Setup(x => x.GetOrderItems(It.IsAny<int>(), It.IsAny<long>())).Returns(OrderInformation);

            //Act
            var actual = _target.GetOrderItems(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.OrderItems.Count, "Order item count should be same");
            Assert.AreEqual("Success With Payment Confirmed", actual.Status, "Order status should be same");
            Assert.AreEqual(150, actual.OrderItems.ElementAt(0).ActualPrice);
            Assert.AreEqual(160, actual.OrderItems.ElementAt(0).RegularPrice);
            Assert.AreEqual(7.6m, actual.Discount);
        }


        /// <summary>
        /// Scenario: Test method is verifying order history id for authorization. 
        /// Expectation: Response should contain requested orderId. 
        /// </summary>
        [TestMethod]
        public void GetOrderHistoryIdTest()
        {
            //Arrange 
            const int userId = 1;
            const int orderId = 1;
            _mockBookshopOrderRepository.Setup(x => x.GetOrderHistoryId(It.IsAny<long>(), It.IsAny<int>())).Returns(1);

            //Act
            var actual = _target.GetOrderHistoryId(orderId, userId);

            //Assert
            Assert.AreEqual(1, actual, "Order history id should be same");
        }


        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders items list.
        /// Expectation: Response should contain orders. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoriesTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            
            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(Orders);

            //Act
            var actual = _target.GetOrdersHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(3, actual.Orders.Count, "Order count should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of orders history with free access status.
        /// Expectation: Result should be contained orders items. 
        /// </summary>
        [TestMethod]
        public void GetOrdersHistoryWithFreeAccessTest()
        {
            //Arrange
            var request = new OrderHistoryRequest
            {
                UserId = 1,
                PageNumber = 1
            };
            request.SelectedFilters.Add("Publisher:WoltersKluwer");

            _mockBookshopOrderRepository.Setup(x => x.GetOrdersHistory(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(FreeAccessOrderInformation);

            //Act
            var actual = _target.GetOrdersHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.TotalCount, "Total count should be same");
            Assert.AreEqual(0, actual.Filters.Count, "Filter Count should be same");
            Assert.AreEqual(1, actual.Orders.Count, "Order count should be same");
            Assert.AreEqual("Free Access", actual.Orders.ElementAt(0).Status, "Order status should be same");

        }

        #endregion

        #region TestMethods


        /// <summary>
        /// Gets the order information with order pending.
        /// </summary>
        /// <value>
        /// The order information with order pending.
        /// </value>
        private static DataSet OrderInformationWithOrderPending
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 1;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }
                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "WoltersKluwer";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.Pending;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }

        /// <summary>
        /// Gets the order information with order success.
        /// </summary>
        /// <value>
        /// The order information with order success.
        /// </value>
        private static DataSet OrderInformationWithOrderSuccess
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 1;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }
                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "WoltersKluwer";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    order.Columns.Add("Discount", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.SuccessWithPaymentConfirmed;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    dtRow["Discount"] = new decimal(7.6);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }

        /// <summary>
        /// Gets the order information with success with payment confirmation pending.
        /// </summary>
        /// <value>
        /// The order information with success with payment confirmation pending.
        /// </value>
        private static DataSet OrderInformationWithSuccessWithPaymentConfirmationPending
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 1;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }

                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "Wolters Kluwer";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.SuccessWithPaymentConfirmationPending;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }

        /// <summary>
        /// Gets the order information with cancel.
        /// </summary>
        /// <value>
        /// The order information with cancel.
        /// </value>
        private static DataSet OrderInformationWithCancel
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 1;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }

                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "Wolters Kluwer";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.Cancel;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }

        private static DataSet OrderInformationWithAccessRevoked
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };                
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 1;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }

                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "Wolters Kluwer";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.AccessRevoked;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }

        /// <summary>
        /// Gets the order information with fail.
        /// </summary>
        /// <value>
        /// The order information with fail.
        /// </value>
        private static DataSet OrderInformationWithFail
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 1;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }

                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "WoltersKluwer";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.Fail;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }


        /// <summary>
        /// Gets the free access order information.
        /// </summary>
        /// <value>
        /// The free access order information.
        /// </value>
        private static DataSet FreeAccessOrderInformation
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 1;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }

                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "WoltersKluwer";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.SuccessWithFreeAccess;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }

        /// <summary>
        /// Gets the order information.
        /// </summary>
        /// <value>
        /// The order information.
        /// </value>
        private static Data.Entity.BookshopOrder OrderInformation => new Data.Entity.BookshopOrder
        {
            OrderTotal = 150,
            CustomerOrderReference = "Customer-Order-1",
            Status = BookshopOrderStatus.SuccessWithPaymentConfirmed,
            OrderDate = new DateTime(2022, 01, 01),
            Discount = 7.6m,
            BookshopOrderItems = new List<Data.Entity.BookshopOrderItem>()
            {
                new Data.Entity.BookshopOrderItem {Authors = "Author-1", ActualPrice = 150, Publisher = "Wolters Kluwer", ProductName = "Item-1", RegularPrice = 160}
            }
        };

        /// <summary>
        /// Gets the order information with order pending.
        /// </summary>
        /// <value>
        /// The order information with order pending.
        /// </value>
        private static DataSet Orders
        {
            get
            {
                var history = new DataSet("History")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var orderCount = new DataTable("OrderCount"))
                {
                    orderCount.Locale = CultureInfo.InvariantCulture;
                    orderCount.Clear();
                    orderCount.Columns.Add("Counts", typeof(int));
                    var dtRow = orderCount.NewRow();
                    dtRow["Counts"] = 3;
                    orderCount.Rows.Add(dtRow);
                    history.Tables.Add(orderCount);
                }
                using (var publisherCount = new DataTable("PublisherCount"))
                {
                    publisherCount.Locale = CultureInfo.InvariantCulture;
                    publisherCount.Clear();
                    publisherCount.Columns.Add("Publisher", typeof(string));
                    publisherCount.Columns.Add("Counts", typeof(int));
                    var dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "WoltersKluwer";
                    dtRow["Counts"] = 2;
                    publisherCount.Rows.Add(dtRow);
                    dtRow = publisherCount.NewRow();
                    dtRow["Publisher"] = "Ars Aequi";
                    dtRow["Counts"] = 1;
                    publisherCount.Rows.Add(dtRow);
                    history.Tables.Add(publisherCount);
                }
                using (var order = new DataTable("Order"))
                {
                    order.Locale = CultureInfo.InvariantCulture;
                    order.Clear();
                    order.Columns.Add("OrderId", typeof(long));
                    order.Columns.Add("CustomerOrderReference", typeof(string));
                    order.Columns.Add("Status", typeof(string));
                    order.Columns.Add("OrderDate", typeof(DateTime));
                    order.Columns.Add("OrderTotal", typeof(decimal));
                    var dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-1";
                    dtRow["Status"] = BookshopOrderStatus.Pending;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 01, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(150.65);
                    order.Rows.Add(dtRow);
                    dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-2";
                    dtRow["Status"] = BookshopOrderStatus.Pending;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 02, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(100.65);
                    order.Rows.Add(dtRow);
                    dtRow = order.NewRow();
                    dtRow["OrderId"] = 1;
                    dtRow["CustomerOrderReference"] = "Customer-Order-3";
                    dtRow["Status"] = BookshopOrderStatus.Pending;
                    dtRow["OrderDate"] = new DateTime(2022, 05, 02, 00, 00, 00);
                    dtRow["OrderTotal"] = new decimal(250.00);
                    order.Rows.Add(dtRow);
                    history.Tables.Add(order);
                }
                return history;
            }
        }

        #endregion

    }
}
