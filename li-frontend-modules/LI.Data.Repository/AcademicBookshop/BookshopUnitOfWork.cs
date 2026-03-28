using LI.Data.Repository.User;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Bookshop unit of work class
    /// </summary>
    /// <seealso cref="IBookshopUnitOfWork" />
    public class BookshopUnitOfWork : IBookshopUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The bookshop basket repository
        /// </summary>
        private readonly IBookshopBasketRepository _bookshopBasketRepository;

        /// <summary>
        /// The bookshop basket item repository
        /// </summary>
        private readonly IBookshopBasketItemRepository _bookshopBasketItemRepository;

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        /// <summary>
        /// The bookshop order item repository
        /// </summary>
        private readonly IBookshopOrderItemRepository _bookshopOrderItemRepository;
        
        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The bookshop payment callback tracker repository
        /// </summary>
        private readonly IBookshopPaymentCallbackTrackerRepository _bookshopPaymentCallbackTrackerRepository;

        /// <summary>
        /// The open access book repository
        /// </summary>
        private readonly IOpenAccessBookRepository _openAccessBookRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopUnitOfWork" /> class.
        /// </summary>
        /// <param name="bookshopBasketRepository">The bookshop basket repository.</param>
        /// <param name="bookshopBasketItemRepository">The bookshop basket item repository.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        /// <param name="bookshopOrderItemRepository">The bookshop order item repository.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="bookshopPaymentCallbackTrackerRepository">The bookshop payment callback tracker repository.</param>
        /// <param name="openAccessBookRepository">The open access book repository.</param>
        public BookshopUnitOfWork(IBookshopBasketRepository bookshopBasketRepository, IBookshopBasketItemRepository bookshopBasketItemRepository, IBookshopOrderRepository bookshopOrderRepository, IBookshopOrderItemRepository bookshopOrderItemRepository, IAppUserRepository appUserRepository, IBookshopPaymentCallbackTrackerRepository bookshopPaymentCallbackTrackerRepository, IOpenAccessBookRepository openAccessBookRepository)
        {
            _bookshopBasketRepository = bookshopBasketRepository;
            _bookshopBasketItemRepository = bookshopBasketItemRepository;
            _bookshopOrderRepository = bookshopOrderRepository;
            _bookshopOrderItemRepository = bookshopOrderItemRepository;
            _appUserRepository = appUserRepository;
            _bookshopPaymentCallbackTrackerRepository = bookshopPaymentCallbackTrackerRepository;
            _openAccessBookRepository = openAccessBookRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the bookshop basket repository.
        /// </summary>
        /// <value>
        /// The bookshop basket repository.
        /// </value>
        public IBookshopBasketRepository BookshopBasketRepository => _bookshopBasketRepository;

        /// <summary>
        /// Gets the bookshop basket item repository.
        /// </summary>
        /// <value>
        /// The bookshop basket item repository.
        /// </value>
        public IBookshopBasketItemRepository BookshopBasketItemRepository => _bookshopBasketItemRepository;

        /// <summary>
        /// Gets the bookshop order repository.
        /// </summary>
        /// <value>
        /// The bookshop order repository.
        /// </value>
        public IBookshopOrderRepository BookshopOrderRepository => _bookshopOrderRepository;

        /// <summary>
        /// Gets the bookshop order item repository.
        /// </summary>
        /// <value>
        /// The bookshop order item repository.
        /// </value>
        public IBookshopOrderItemRepository BookshopOrderItemRepository => _bookshopOrderItemRepository;
        
        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository => _appUserRepository;
        
        /// <summary>
        /// Gets the bookshop payment callback tracker repository.
        /// </summary>
        /// <value>
        /// The bookshop payment callback tracker repository.
        /// </value>
        public IBookshopPaymentCallbackTrackerRepository BookshopPaymentCallbackTrackerRepository => _bookshopPaymentCallbackTrackerRepository;

        /// <summary>
        /// Gets the open access book repository.
        /// </summary>
        /// <value>
        /// The open access book repository.
        /// </value>
        public IOpenAccessBookRepository OpenAccessBookRepository => _openAccessBookRepository;

        #endregion

    }
}
