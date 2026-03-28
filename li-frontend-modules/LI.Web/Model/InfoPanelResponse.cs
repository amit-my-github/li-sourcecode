using LI.Model.BusinessModel.HelpCenter;
using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Information Panel Response class
    /// </summary>
    public class InfoPanelResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of class.
        /// </summary>
        public InfoPanelResponse()
        {
            SubtopicList = new List<SubtopicDetail>();
            TopicList = new List<TopicDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the subtopic list.
        /// </summary>
        /// <value>
        /// The subtopic list.
        /// </value>
        public ICollection<SubtopicDetail> SubtopicList { get; private set; }

        /// <summary>
        /// Gets the topic list.
        /// </summary>
        /// <value>
        /// The topic list.
        /// </value>
        public ICollection<TopicDetail> TopicList { get; private set; }

        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the help desk email.
        /// </summary>
        /// <value>
        /// The help desk email.
        /// </value>
        public string HelpdeskEmail { get; set; }

        #endregion

    }
}
