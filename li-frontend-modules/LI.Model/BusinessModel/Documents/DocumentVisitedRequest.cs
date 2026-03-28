using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document visited request class
    /// </summary>
    public class DocumentVisitedRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Constructor for Document visited request
        /// </summary>
        public DocumentVisitedRequest()
        {
            Documents = new List<string>();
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
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<string> Documents { get; private set; }

        #endregion
    }
}