using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary>
    /// Interface for steps service proxy
    /// </summary>
    public interface IStepServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified steps.
        /// </summary>
        /// <param name="steps">The steps.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        string Save(StepInformation steps);

        /// <summary>
        /// Delete steps image.
        /// </summary>
        /// <param name="stepId">The steps identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteStepImage(long stepId);

        /// <summary>
        /// Gets the news by identifier.
        /// </summary>
        /// <param name="stepId">The identifier.</param>
        /// <returns></returns>
        StepInformation GetStepsById(long stepId);

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepListRequest">The step list request.</param>
        /// <returns>
        /// Returns Step list response
        /// </returns>
        StepResponse GetSteps(StepRequest stepListRequest);

        /// <summary>
        /// Deletes the step by specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void Delete(long id);

        /// <summary>
        /// Gets the step breadcrumb.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the step breadcrumb.
        /// </returns>
        StepBreadcrumb GetStepBreadcrumb(long subtopicId);

        /// <summary>
        /// Helps the center export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status of help center export.
        /// </returns>
        string HelpCenterExport(HelpCenterExportRequest request);

        /// <summary>
        /// Gets the steps by subtopic identifier.
        /// </summary>
        /// <param name="stepRequest">The step request.</param>
        /// <returns>
        /// Returns Step response
        /// </returns>
        StepResponse GetStepsBySubtopicId(StepRequest stepRequest);

        #endregion
    }
}
