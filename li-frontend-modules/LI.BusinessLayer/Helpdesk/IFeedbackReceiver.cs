using LI.Model.BusinessModel.Content;

namespace LI.BusinessLayer.Helpdesk
{
    /// <summary>
    /// Interface for Feedback Receiver
    /// </summary>
    public interface IFeedbackReceiver : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the feedback.
        /// </summary>
        /// <param name="feedbackData">The feedback data.</param>
        void SendFeedback(Feedback feedbackData);

        #endregion
    }
}

