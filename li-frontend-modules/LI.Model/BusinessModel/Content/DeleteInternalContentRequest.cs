using System.Collections.Generic;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// Delete internal content request
    /// </summary>
    public class DeleteInternalContentRequest
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteInternalContentRequest"/> class.
        /// </summary>
        public DeleteInternalContentRequest()
        {
            DocumentIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the internal content identifier.
        /// </summary>
        /// <value>
        /// The internal content identifier.
        /// </value>
        public long InternalContentId { get; set; }

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds { get;private set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to prevent synchronize file information.
        /// </summary>
        /// <value>
        ///   <c>true</c> if to prevent synchronize file information; otherwise, <c>false</c>.
        /// </value>
        public bool PreventSyncFileInformation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is batch request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is batch request; otherwise, <c>false</c>.
        /// </value>
        public bool IsBatchRequest { get; set; }

        #endregion
    }
}
