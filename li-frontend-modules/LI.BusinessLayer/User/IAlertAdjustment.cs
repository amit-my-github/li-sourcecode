using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for alert adjustment.
    /// </summary>
    public interface IAlertAdjustment : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adjusts the alert ownership.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="removeUserRequest">The remove user request.</param>
        void AdjustAlertOwnership(int userId, RemoveUserRequest removeUserRequest);

        /// <summary>
        /// Adjusts the alert access.
        /// </summary>
        /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
        /// <returns>Returns response status.</returns>
        string AdjustAlertAccess(DependencyAdjustmentInfo dependencyAdjustmentInfo);

        #endregion
    }
}
