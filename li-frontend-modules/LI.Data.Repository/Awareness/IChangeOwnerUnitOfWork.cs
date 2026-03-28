namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for change owner unit of work
    /// </summary>
    public interface IChangeOwnerUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets the pre selection profiles repository.
        /// </summary>
        /// <value>
        /// The pre selection profiles repository.
        /// </value>
        IPreSelectionProfilesRepository PreSelectionProfilesRepository { get; }

        /// <summary>
        /// Gets the share pre selection profile repository.
        /// </summary>
        /// <value>
        /// The share pre selection profile repository.
        /// </value>
        ISharePreSelectionProfileRepository SharePreSelectionProfileRepository { get; }

        #endregion
    }
}