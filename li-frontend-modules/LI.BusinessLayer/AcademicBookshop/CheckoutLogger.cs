using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using System;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Checkout logger class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class CheckoutLogger : BusinessBase, ICheckoutLogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The bookshop unit of work
        /// </summary>
        private readonly IBookshopUnitOfWork _bookshopUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckoutLogger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="bookshopUnitOfWork">The bookshop unit of work.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        public CheckoutLogger(string subSiteCode, ILogger logger, ISubSiteInformation subSiteInformation, IBookshopUnitOfWork bookshopUnitOfWork)
        {
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _bookshopUnitOfWork = bookshopUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the checkout details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void LogCheckoutDetails(int userId)
        {
            var basket = _bookshopUnitOfWork.BookshopBasketRepository.GetBookshopBasket(userId);
            var productIds = _bookshopUnitOfWork.BookshopBasketItemRepository.GetBookshopBasketProductIds(basket.Id);
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.OrderCheckoutInitiated,
                Timestamp = DateTime.Now,
                UserId = userId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                OrderAmount = basket.OrderTotal.HasValue ? (float)basket.OrderTotal.Value : 0.0f
            };
            logRequestData.IsbnIssn.AddRange(productIds);
            _logger.LogApplicationUsage(logRequestData);
        }

        #endregion
    }
}
