using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the custom filter adjustment.
    /// </summary>
    public interface ICustomFilterAdjustment : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adjusts the custom filter ownership.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="removeUserRequest">The remove user request.</param>
        void AdjustCustomFilterOwnership(int userId, RemoveUserRequest removeUserRequest);

        /// <summary>
        /// Resets the custom filter sharing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns response status.</returns>
        string ResetCustomFilterSharing(int userId, int companyId);

        #endregion
    }
}
