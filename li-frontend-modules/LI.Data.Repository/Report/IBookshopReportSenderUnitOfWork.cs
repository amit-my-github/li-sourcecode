using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Report
{
    /// <summary>
    /// Interface for the bookshop report sender unit of work.
    /// </summary>
    public interface IBookshopReportSenderUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the application user repository.
        /// </summary>
        /// <value>
        /// The application user repository.
        /// </value>
        IAppUserRepository AppUserRepository { get; }

        /// <summary>
        /// Gets the bookshop order repository.
        /// </summary>
        /// <value>
        /// The bookshop order repository.
        /// </value>
        IBookshopOrderRepository BookshopOrderRepository { get; }

        /// <summary>
        /// Gets the bookshop book purchase questionnaire repository.
        /// </summary>
        /// <value>
        /// The bookshop book purchase questionnaire repository.
        /// </value>
        IBookshopBookPurchaseQuestionnaireRepository BookshopBookPurchaseQuestionnaireRepository { get; }

        #endregion
    }
}
