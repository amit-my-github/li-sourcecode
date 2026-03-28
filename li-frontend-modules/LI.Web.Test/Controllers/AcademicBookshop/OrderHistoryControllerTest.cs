using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using LI.Web.Controllers.AcademicBookshop;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.AcademicBookshop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.AcademicBookshop
{
    /// <summary>
    /// Order History Controller Test Class
    /// 
    /// </summary>
    [TestClass]
    public class OrderHistoryControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private OrderHistoryController _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes
        
        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new OrderHistoryController
            {
                OrderHistoryProviderServiceProxy = MockOrderHistoryProviderServiceProxy,
            };
            InitializeController(_target);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
            _target.Dispose();
        }

        /// <summary>
        /// Scenario: Test index action listing orders history of university users.
        /// Expectation: Expected model should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var request = new BookshopOrderHistoryRequest
            {
                SelectedFilters = new List<string> { "OrderNumber:123456", "Publisher:WoltersKluwer" }
            };

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as BookshopOrderHistoryViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.SelectedFilters);
            Assert.AreEqual(2, model.SelectedFilters.Count);
        }

        /// <summary>
        /// Scenario: This method is verifying nullable parameter.
        /// Expectation: Expected model should be empty.
        /// </summary>
        [TestMethod]
        public void GetOrderHistoryParameterNullableTest()
        {
            //Act
            var actual = _target.GetOrderHistory(null);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as BookshopOrderHistoryViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Orders);
            Assert.IsNotNull(model.Filters);
            Assert.AreEqual(0, model.Filters.Count, "Filter group count is not same");
            Assert.AreEqual(0, model.Orders.Count, "Order count is not same");
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of orders list.
        /// Expectation: Expected model should not be empty and contain orders.
        /// </summary>
        [TestMethod]
        public void GetOrderHistoryTest()
        {
            //Arrange
            var request = new BookshopOrderHistoryRequest
            {
                SelectedFilters = new List<string> { "Publisher:Wolters Kluwer" }
            };
            SessionManager.UserId = 1;
            var orderRequest = new OrderHistoryRequest { PageNumber = request.PageNumber, SearchText = request.SearchText, UserId = SessionManager.UserId ?? 0 };
            var response = new OrderHistoryResponse
            {
                TotalCount = 1
            };
            response.Orders.AddRange(new List<LI.Model.BusinessModel.AcademicBookshop.Order>
            {
                new LI.Model.BusinessModel.AcademicBookshop.Order()
                {
                    OrderId = 1050, CustomerOrderReference = "Cust-Order-123", OrderDate = new DateTime(2022, 01, 01), OrderTotal = 150, Status = BookshopOrderStatus.SuccessWithPaymentConfirmed
                    ,FormattedOrderTotal = "150", Discount = 7.6m, FormattedDiscount = "7,60"
                }
            });
            response.Orders.ElementAt(0).OrderItems.Add(new LI.Model.BusinessModel.AcademicBookshop.OrderItem()
            {
                Authors = "Author-1",
                ActualPrice = 150,
                FormattedActualPrice = "150",
                ProductId = "Prd-1",
                ProductName = "Product-1",
                Publisher = "Wolters Kluwer"
            });
            response.Filters.Add(new FilterGroup { DisplayText = TextResources.OrderNumber });
            response.Filters.ElementAt(0).NavigationItems.Add(new FilterItem { DisplayText = "Cust-Order-123", Count = 1, NavigationType = string.Empty });
            response.Filters.Add(new FilterGroup { DisplayText = TextResources.Publisher });
            response.Filters.Last().NavigationItems.Add(new FilterItem { Count = 1, DisplayText = "Wolters Kluwer", Value = "Wolters Kluwer" });

            MockOrderHistoryProviderServiceProxy.Expect(x => x.GetOrdersHistory(orderRequest)).IgnoreArguments().Return(response);

            //Act
            var actual = _target.GetOrderHistory(request);

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as BookshopOrderHistoryViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Orders);
            Assert.IsNotNull(model.Filters);
            Assert.AreEqual(2, model.Filters.Count, "Filter group count is not same");
            Assert.AreEqual(1, model.Orders.Count, "Order count is not same");
            Assert.AreEqual(1, model.Orders.ElementAt(0).OrderItems.Count, "Order item count is not same");
        }

        /// <summary>
        /// Scenario: This method is verifying the order details popup.
        /// Expectation: Expected result should be equal to bad request.
        /// </summary>
        [TestMethod]
        public void LoadOrderBadRequestTest()
        {
            //Act
            var actual = _target.LoadOrder(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: This method is verifying the order details popup.
        /// Expectation: Expected result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadOrderTest()
        {
            // Arrange 
            const int orderId = 123;
            MockOrderHistoryProviderServiceProxy.Expect(x => x.GetOrderHistoryId(1,1)).IgnoreArguments().Return(1);

            //Act
            var actual = _target.LoadOrder(orderId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as BookshopOrderItemsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(orderId, viewModel.OrderId, "Order Id should be same");
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of order items.
        /// Expectation: Expected result should be equal to bad request.
        /// </summary>
        [TestMethod]
        public void GetOrderItemsBadRequestTest()
        {
            // Arrange 
            const int orderId = 0;

            //Act
            var actual = _target.GetOrderItems(orderId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of order items.
        /// Expectation: Expected result should contain order items details.
        /// </summary>
        [TestMethod]
        public void GetOrderItemsTest()
        {
            // Arrange 
            const int orderId = 1050;
            SessionManager.UserId = 1;
            var request = new OrderRequest()
            {
                OrderId = orderId,
                UserId = SessionManager.UserId ?? 0
            };
            var response = new LI.Model.BusinessModel.AcademicBookshop.Order()
            {
                OrderId = 1050,
                CustomerOrderReference = "Cust-Order-123",
                OrderDate = new DateTime(2022, 01, 01),
                OrderTotal = 150,
                Status = BookshopOrderStatus.SuccessWithPaymentConfirmed
                ,
                FormattedOrderTotal = "150"
            };
            response.OrderItems.Add(new LI.Model.BusinessModel.AcademicBookshop.OrderItem()
            {
                Authors = "Author-1",
                ActualPrice = 150,
                FormattedActualPrice = "150",
                ProductId = "Prd-1",
                ProductName = "Product-1",
                Publisher = "Wolters Kluwer",
                RegularPrice = 160,
                FormattedRegularPrice = "160"
            });

            MockOrderHistoryProviderServiceProxy.Expect(x => x.GetOrderItems(request)).IgnoreArguments().Return(response);
            MockOrderHistoryProviderServiceProxy.Expect(x => x.GetOrderHistoryId(1, 1)).IgnoreArguments().Return(1);

            //Act
            var actual = _target.GetOrderItems(orderId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as BookshopOrderItemsViewModel;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.OrderInformation);
            Assert.AreEqual(1, model.OrderInformation.OrderItems.Count, "Order item count is not same");
            Assert.IsTrue(model.OrderInformation.OrderItems.ElementAt(0).HasDiscount);
            Assert.AreEqual(160, model.OrderInformation.OrderItems.ElementAt(0).RegularPrice);
            Assert.AreEqual(150, model.OrderInformation.OrderItems.ElementAt(0).ActualPrice);
        }

        #endregion

    }

}