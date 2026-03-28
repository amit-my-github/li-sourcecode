using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert owner information interface.
    /// </summary>
    public interface IAlertOwnerChangeManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Get the alert owner details.
        /// </summary>
        /// <param name="requestData">The alert owner detail.</param>
        /// <returns>
        /// Returns alert owner.
        /// </returns>
        AlertOwnerListResponse GetAlertOwner(AlertOwnerRequest requestData);

        /// <summary>
        /// Changes the alert owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        ChangeAlertOwnerResponse ChangeAlertOwner(ChangeAlertOwnerRequest requestData);

        #endregion
    }
}