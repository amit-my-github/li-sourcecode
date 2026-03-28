using System.Collections.Generic;

namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// Subtopics list response class.
    /// </summary>
    public class SubtopicsListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of class.
        /// </summary>
        public SubtopicsListResponse()
        {
            SubtopicsList = new List<SubtopicDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the subtopics list.
        /// </summary>
        /// <value>
        /// The subtopics list.
        /// </value>
        public ICollection<SubtopicDetail> SubtopicsList { get; private set; }
    
        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public long TotalResults { get; set; }

        /// <summary>
        /// Gets or sets the topic description.
        /// </summary>
        /// <value>
        /// The topic description.
        /// </value>
        public string TopicDescription { get; set; }

        /// <summary>
        /// Gets or sets the topic title.
        /// </summary>
        /// <value>
        /// The topic title.
        /// </value>
        public string TopicTitle { get; set; }

        /// <summary>
        /// Gets or sets the topic icon.
        /// </summary>
        /// <value>
        /// The topic icon.
        /// </value>
        public string TopicIcon { get; set; }

        #endregion
    }
}