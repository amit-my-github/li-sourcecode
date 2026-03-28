using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the i source list searcher unit of work.
    /// </summary>
    public interface ISourceListSearcherUnitOfWork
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
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the shared alert repository.
        /// </summary>
        /// <value>
        /// The shared alert repository.
        /// </value>
        ISharedAlertRepository SharedAlertRepository { get; }

        #endregion
    }
}