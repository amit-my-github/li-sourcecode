using LI.Model.BusinessModel.HelpCenter;

namespace LI.BusinessLayer.HelpCenter
{

    /// <summary>
    /// Interface for the feedback management
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IFeedbackManagement : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Save feedback.
        /// </returns>
        long Save(HelpCenterFeedback request);

        #endregion
    }
}
