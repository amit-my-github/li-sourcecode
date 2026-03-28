using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Interface for the steps management
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IStepManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the step by specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void Delete(long id);

        /// <summary>
        /// Saves the specified steps.
        /// </summary>
        /// <param name="steps">The steps.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        string Save(StepInformation steps);

        /// <summary>
        /// Deletes the steps image.
        /// </summary>
        /// <param name="stepId">The steps identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteStepImage(long stepId);

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepId">The identifier.</param>
        /// <returns></returns>
        StepInformation GetStepById(long stepId);

        /// <summary>
        /// Helps the center export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of help center export.
        /// </returns>
        string HelpCenterExport(HelpCenterExportRequest request);

        #endregion
    }
}
