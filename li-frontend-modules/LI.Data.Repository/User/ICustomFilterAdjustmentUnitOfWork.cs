using LI.Data.Repository.Awareness;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the custom filter adjustment unit of work.
    /// </summary>
    public interface ICustomFilterAdjustmentUnitOfWork
    {
        #region Properties
        
        /// <summary>
        /// Gets the alert repository.
        /// </summary>
        /// <value>
        /// The alert repository.
        /// </value>
        IAlertRepository AlertRepository { get; }

        /// <summary>
        /// Gets the share preselection profiles repository.
        /// </summary>
        /// <value>
        /// The share preselection profiles repository.
        /// </value>
        ISharePreSelectionProfilesRepository SharePreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the share preselection profile department repository.
        /// </summary>
        /// <value>
        /// The share preselection profile department repository.
        /// </value>
        ISharePreSelectionProfileDepartmentRepository SharePreSelectionProfileDepartmentRepository { get; }

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        #endregion
    }
}
