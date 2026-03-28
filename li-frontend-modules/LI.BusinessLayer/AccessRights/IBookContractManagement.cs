namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the book contract management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookContractManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Applies the book contract.
        /// </summary>
        /// <returns>
        /// Returns status.
        /// </returns>
        string ApplyBookContract();

        #endregion
    }
}
