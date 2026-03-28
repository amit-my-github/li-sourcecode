using LI.Model.BusinessModel.HelpCenter;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Interface for the step provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IStepProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <param name="stepListRequest">The step list request.</param>
        /// <returns>
        /// Returns Step list response
        /// </returns>
        StepResponse GetSteps(StepRequest stepListRequest);

        /// <summary>
        /// Gets the step breadcrumb.
        /// </summary>
        /// <param name="subtopicId">The subtopic identifier.</param>
        /// <returns>
        /// Returns the step breadcrumb.
        /// </returns>
        StepBreadcrumb GetStepBreadcrumb(long subtopicId);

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
