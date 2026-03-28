using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.AcademicBookshop
{

    /// <summary>
    /// Checkout logger test Class
    /// </summary>
    [TestClass]
    public class CheckoutLoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICheckoutLogger _target;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock bookshop basket repository
        /// </summary>
        private Mock<IBookshopBasketRepository> _mockBookshopBasketRepository;

        /// <summary>
        /// The mock bookshop basket item repository
        /// </summary>
        private Mock<IBookshopBasketItemRepository> _mockBookshopBasketItemRepository;

        /// <summary>
        /// The mock bookshop order repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        /// <summary>
        /// The mock bookshop order item repository
        /// </summary>
        private Mock<IBookshopOrderItemRepository> _mockBookshopOrderItemRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock bookshop payment callback tracker repository
        /// </summary>
        private Mock<IBookshopPaymentCallbackTrackerRepository> _mockBookshopPaymentCallbackTrackerRepository;

        /// <summary>
        /// The mock open access book repository
        /// </summary>
        private Mock<IOpenAccessBookRepository> _mockOpenAccessBookRepository;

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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _mockBookshopBasketRepository = new Mock<IBookshopBasketRepository>();
            _mockBookshopBasketItemRepository = new Mock<IBookshopBasketItemRepository>();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookshopOrderItemRepository = new Mock<IBookshopOrderItemRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockBookshopPaymentCallbackTrackerRepository = new Mock<IBookshopPaymentCallbackTrackerRepository>();
            _mockOpenAccessBookRepository = new Mock<IOpenAccessBookRepository>();
            var bookshopUnitOfWork = new BookshopUnitOfWork(_mockBookshopBasketRepository.Object, _mockBookshopBasketItemRepository.Object, _mockBookshopOrderRepository.Object, _mockBookshopOrderItemRepository.Object, _mockAppUserRepository.Object, _mockBookshopPaymentCallbackTrackerRepository.Object, _mockOpenAccessBookRepository.Object);
            _target = new CheckoutLogger(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockSubSiteInformation.Object, bookshopUnitOfWork)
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
        /// Scenario: Test "LogCheckoutDetails" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogCheckoutDetailsTest()
        {
            //Arrange
            const int userId = 115603;
            var expectedApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockBookshopBasketItemRepository.Setup(x => x.GetBookshopBasketProductIds(It.IsAny<long>())).Returns(new List<string>{ "9789013163704", "9789013166378" });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { expectedApplicationUsageLog.Add(logData); });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockBookshopBasketRepository.Setup(x => x.GetBookshopBasket(It.IsAny<int>())).Returns(BookshopBasket);

            //Act
            _target.LogCheckoutDetails(userId);

            //Assert
            Assert.AreEqual(EventType.OrderCheckoutInitiated, expectedApplicationUsageLog.ElementAt(0).EventId);
            Assert.IsNotNull(expectedApplicationUsageLog);
            Assert.AreEqual(1, expectedApplicationUsageLog.Count);
            Assert.AreEqual(2, expectedApplicationUsageLog.ElementAt(0).IsbnIssn.Count);
            Assert.AreEqual("9789013163704", expectedApplicationUsageLog.ElementAt(0).IsbnIssn.ElementAt(0));
            Assert.AreEqual(210.71f, expectedApplicationUsageLog.ElementAt(0).OrderAmount);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Exactly(1));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the bookshop basket.
        /// </summary>
        /// <value>
        /// The bookshop basket.
        /// </value>
        public static Data.Entity.BookshopBasket BookshopBasket => new Data.Entity.BookshopBasket { Id = 101, UserId = 115603, IntershopBasketId = "OWh_AAABpRsAAAF_P30IUuTy", ExpiresAt = DateTime.Now.AddHours(5), Token = "encryption0@PBEWithMD5AndTripleDES:KxfJn71Y1xE=|oMyWyKcbm4NonQWjuLn1mL9l2h5P0RUb5nWvlb+t24A6TyLdFAolWg==|s4ea55ee37c844996", Tax = 17.4m, Discount = 3.9m, OrderTotal = 210.71m, OrderCurrency = "€" };

        #endregion
    }
}
