using System.Collections.Generic;

namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library catalog topic response class
    /// </summary>
    public class LibraryCatalogTopicResponse
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryCatalogTopicResponse"/> class.
        /// </summary>
        public LibraryCatalogTopicResponse()
        {
            LibraryCatalogTopic = new List<LibraryCatalogTopic>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the library catalog topic.
        /// </summary>
        /// <value>
        /// The library catalog topic.
        /// </value>
        public ICollection<LibraryCatalogTopic> LibraryCatalogTopic { get; private set; }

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
