using System.Collections.Generic;

namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// The feedback list reponse class.
    /// </summary>
    public class FeedbackListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackListResponse"/> class.
        /// </summary>
        public FeedbackListResponse()
        {
            FeedbackList = new List<Feedback>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the feedback list.
        /// </summary>
        /// <value>
        /// The feedback list.
        /// </value>
        public ICollection<Feedback> FeedbackList { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        #endregion
    }
}
