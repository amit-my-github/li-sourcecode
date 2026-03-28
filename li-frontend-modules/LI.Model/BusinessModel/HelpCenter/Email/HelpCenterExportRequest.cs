using System.Collections.Generic;

namespace LI.Model.BusinessModel.HelpCenter.Email
{
    /// <summary>
    /// Email request model class
    /// </summary>
    public class HelpCenterExportRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpCenterExportRequest"/> class.
        /// </summary>
        public HelpCenterExportRequest()
        {
            HelpCenterItems = new List<long>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets the Help center items.
        /// </summary>
        /// <value>
        /// The help center items.
        /// </value>
        public ICollection<long> HelpCenterItems { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether show all topics.
        /// </summary>
        /// <value>
        /// True if show all topics otherwise, false.
        /// </value>
        public bool ShowAll { get; set; }

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the subtopic identifier.
        /// </summary>
        /// <value>
        /// The subtopic identifier.
        /// </value>
        public long SubtopicId { get; set; }

        #endregion
    }
}
