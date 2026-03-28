using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Report
{
    /// <summary>
    /// Bookshop report sender unit of work class
    /// </summary>
    public class BookshopReportSenderUnitOfWork : IBookshopReportSenderUnitOfWork
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        /// <summary>
        /// The bookshop book purchase questionnaire repository
        /// </summary>
        private readonly IBookshopBookPurchaseQuestionnaireRepository _bookshopBookPurchaseQuestionnaireRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        public IAppUserRepository AppUserRepository 
        { 
            get { return _appUserRepository; } 
        }

        /// <summary>
        /// Gets the bookshop order repository.
        /// </summary>
        /// <value>
        /// The bookshop order repository.
        /// </value>
        public IBookshopOrderRepository BookshopOrderRepository { 
            get { return _bookshopOrderRepository; }
        }

        /// <summary>
        /// Gets the bookshop book purchase questionnaire repository.
        /// </summary>
        /// <value>
        /// The bookshop book purchase questionnaire repository.
        /// </value>
        public IBookshopBookPurchaseQuestionnaireRepository BookshopBookPurchaseQuestionnaireRepository 
        { 
            get { return _bookshopBookPurchaseQuestionnaireRepository; }
        }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopReportSenderUnitOfWork"/> class.
        /// </summary>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        /// <param name="bookshopBookPurchaseQuestionnaireRepository">The bookshop book purchase questionnaire repository.</param>
        public BookshopReportSenderUnitOfWork(IAppUserRepository appUserRepository, IBookshopOrderRepository bookshopOrderRepository, IBookshopBookPurchaseQuestionnaireRepository bookshopBookPurchaseQuestionnaireRepository)
        {
            _appUserRepository = appUserRepository;
            _bookshopOrderRepository = bookshopOrderRepository;
            _bookshopBookPurchaseQuestionnaireRepository = bookshopBookPurchaseQuestionnaireRepository;
        }

        #endregion        
    }
}
