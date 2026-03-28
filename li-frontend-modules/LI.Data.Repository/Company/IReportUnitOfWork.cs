using LI.Data.Repository.AccessCode;
using LI.Data.Repository.User;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the report unit of work.
    /// </summary>
    public interface IReportUnitOfWork 
    {
        #region Properties

        /// <summary>
        /// Gets the customer segment repository.
        /// </summary>
        /// <value>
        /// The customer segment repository.
        /// </value>
        ICustomerSegmentRepository CustomerSegmentRepository { get; }

        /// <summary>
        /// Gets the customer segment unit repository.
        /// </summary>
        /// <value>
        /// The customer segment unit repository.
        /// </value>
        ICustomerSegmentUnitRepository CustomerSegmentUnitRepository { get; }

        /// <summary>
        /// Gets the access code repository.
        /// </summary>
        /// <value>
        /// The access code repository.
        /// </value>
        IAccessCodeRepository AccessCodeRepository { get; }

        /// <summary>
        /// Gets the application user role repository.
        /// </summary>
        /// <value>
        /// The application user role repository.
        /// </value>
        IAppUserRoleRepository AppUserRoleRepository { get; }

        #endregion
    }
}
