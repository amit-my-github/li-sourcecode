using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sharing.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IShare : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the operation status.
        /// </returns>
        string Save(SharedAlertRequest requestData);

        #endregion
    }
}
