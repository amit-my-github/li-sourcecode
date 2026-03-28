using System.Collections.Generic;

namespace LI.WebApi.Models.Version2.Content
{
    /// <summary>
    /// Deleted content response class
    /// </summary>
    public class DeletedContentResponse
    {
        #region Constructor and finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletedContentResponse"/> class.
        /// </summary>
        public DeletedContentResponse()
        {
            DocumentIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds { get; }

        #endregion
    }
}