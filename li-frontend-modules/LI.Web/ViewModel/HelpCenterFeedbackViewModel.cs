using LI.Web.Core.Annotations;
using MaximumLengthValue = LI.Core.Database.Tables.HelpCenterStep;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// </summary>
    public class HelpCenterFeedbackViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is happy.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is happy; otherwise, <c>false</c>.
        /// </value>
        public bool IsHappy { get; set; }

        /// <summary>
        /// Gets or sets the feedback text.
        /// </summary>
        /// <value>
        /// The feedback text.
        /// </value>
        [InputValidation]
        [MaximumLength(MaximumLengthValue.FeedbackText)]
        public string FeedbackText { get; set; }

        #endregion
    }
}