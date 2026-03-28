using System;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library catalog Topic request class
    /// </summary>
    public class LibraryCatalogTopicRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the topic identifier.
        /// </summary>
        /// <value>
        /// The topic identifier.
        /// </value>
        public long TopicId { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public string Topic { get; set; }

        /// <summary>
        /// Gets or sets the added on.
        /// </summary>
        /// <value>
        /// The added on.
        /// </value>
        public DateTime AddedOn { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }


        #endregion
    }
}
