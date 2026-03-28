using AutoMapper;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Basket provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    public class BasketProvider : BusinessBase, IBasketProvider
    {
        #region Member variables

        /// <summary>
        /// The intershop service client
        /// </summary>
        private readonly IIntershopServiceClient _intershopServiceClient;

        /// <summary>
        /// The bookshop unit of work
        /// </summary>
        private readonly IBookshopUnitOfWork _bookshopUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BasketProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="intershopServiceClient">The intershop service client.</param>
        /// <param name="bookshopUnitOfWork">The bookshop unit of work.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "intershop")]
        public BasketProvider(string subSiteCode, IIntershopServiceClient intershopServiceClient, IBookshopUnitOfWork bookshopUnitOfWork)
        {
            _intershopServiceClient = intershopServiceClient;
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
            _intershopServiceClient.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _intershopServiceClient.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the basket details
        /// </returns>
        public BookshopBasket GetBasket(int userId)
        {
            var bookshopBasket = new BookshopBasket();
            if (userId > 0)
            {
                _intershopServiceClient.UserId = userId;
                var basket = _intershopServiceClient.GetBasket();
                if (basket != null)
                {
                    bookshopBasket = Mapper.Map<Data.Basket, BookshopBasket>(basket);
                    if (bookshopBasket.BookshopBasketItems.HasItem())
                    {
                        foreach (var basketItem in bookshopBasket.BookshopBasketItems)
                        {
                            if (!string.IsNullOrWhiteSpace(_bookshopUnitOfWork.BookshopOrderItemRepository.GetProductId(userId, basketItem.Isbn)))
                            {
                                basketItem.IsNotAvailableForPurchase = true;
                            }
                        }
                    }
                }
            }
            return bookshopBasket;
        }

        /// <summary>
        /// Gets the basket.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns basket item count
        /// </returns>
        public int GetBasketItemCount(int userId)
        {
            return _bookshopUnitOfWork.BookshopBasketRepository.GetBasketItemCount(userId);
        }

        #endregion
    }
}
