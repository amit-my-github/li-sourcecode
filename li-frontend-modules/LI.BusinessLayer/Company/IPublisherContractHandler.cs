namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the publisher contract handler.
    /// </summary>
    public interface IPublisherContractHandler : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Applies the publisher contract.
        /// </summary>
        /// <returns>
        /// Return response status.
        /// </returns>
        string ApplyPublisherContract();

        #endregion
    }
}
