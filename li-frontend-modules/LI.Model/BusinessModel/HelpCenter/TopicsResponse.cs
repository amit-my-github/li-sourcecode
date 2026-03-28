using System.Collections.Generic;

namespace LI.Model.BusinessModel.HelpCenter
{
    /// <summary>
    /// TopicList response class
    /// </summary>
    public class TopicsResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TopicsResponse"/> class.
        /// </summary>
        public TopicsResponse()
        {
            TopicsList = new List<TopicDetail>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the topics list.
        /// </summary>
        /// <value>
        /// The topics list.
        /// </value>
        public ICollection<TopicDetail> TopicsList { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public long TotalResults { get; set; }

        #endregion
    }
}
