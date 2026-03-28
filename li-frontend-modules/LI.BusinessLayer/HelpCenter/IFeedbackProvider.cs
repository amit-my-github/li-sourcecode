using LI.Model.BusinessModel.HelpCenter;

namespace LI.BusinessLayer.HelpCenter
{

    /// <summary>
    /// Feedback provider interface class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IFeedbackProvider : IBusinessBase
    {

        #region Methods
        
        /// <summary>Gets the help center feedback.</summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns help center feedback response.</returns>
        FeedbackListResponse GetHelpCenterFeedback(FeedbackListRequest request); 

        #endregion

    }
}
