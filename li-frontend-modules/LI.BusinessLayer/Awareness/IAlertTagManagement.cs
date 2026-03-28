using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert tag management.
    /// </summary>
    public interface IAlertTagManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified alert tag request.
        /// </summary>
        /// <param name="alertTagRequest">The alert tag request.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        string Save(AlertTagRequest alertTagRequest);

        /// <summary>
        /// Gets the alert tags.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert tags.
        /// </returns>
        AlertTagResponse GetAlertTags(int alertId, int userId);

        #endregion
    }
}
