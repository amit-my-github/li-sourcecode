using LI.Data.Repository.User;

namespace LI.Data.Repository.AcademicBookshop
{
    /// <summary>
    /// Interface of bookshop unit of work
    /// </summary>
    public interface IBookshopUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the bookshop basket repository.
        /// </summary>
        /// <value>
        /// The bookshop basket repository.
        /// </value>
        IBookshopBasketRepository BookshopBasketRepository { get; }

        /// <summary>
        /// Gets the bookshop basket item repository.
        /// </summary>
        /// <value>
        /// The bookshop basket item repository.
        /// </value>
        IBookshopBasketItemRepository BookshopBasketItemRepository { get; }

        /// <summary>
        /// Gets the bookshop order repository.
        /// </summary>
        /// <value>
        /// The bookshop order repository.
        /// </value>
        IBookshopOrderRepository BookshopOrderRepository { get; }

        /// <summary>
        /// Gets the bookshop order item repository.
        /// </summary>
        /// <value>
        /// The bookshop order item repository.
        /// </value>
        IBookshopOrderItemRepository BookshopOrderItemRepository { get; }
        
        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the bookshop payment callback tracker repository.
        /// </summary>
        /// <value>
        /// The bookshop payment callback tracker repository.
        /// </value>
        IBookshopPaymentCallbackTrackerRepository BookshopPaymentCallbackTrackerRepository { get; }

        /// <summary>
        /// Gets the open access book repository.
        /// </summary>
        /// <value>
        /// The open access book repository.
        /// </value>
        IOpenAccessBookRepository OpenAccessBookRepository { get; }


        #endregion
    }
}