using System;

namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// The feedback class.
    /// </summary>
    public class Feedback
    {
        /// <summary>Gets or sets the identifier.</summary>
        /// <value>The identifier.</value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the feedback date.
        /// </summary>
        /// <value>
        /// The feedback date.
        /// </value>
        public DateTime FeedbackDate { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [feedback type].
        /// </summary>
        /// <value>
        ///   <c>true</c> if feedback type is happy; otherwise, <c>false</c>.
        /// </value>
        public bool IsHappy { get; set; }

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public string UserFullName { get; set; }

        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the subtopic title.
        /// </summary>
        /// <value>
        /// The subtopic title.
        /// </value>
        public string SubtopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the feedback text.
        /// </summary>
        /// <value>
        /// The feedback text.
        /// </value>
        public string FeedbackText { get; set; }

        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        public string CompanyName { get; set; }

    }
}
