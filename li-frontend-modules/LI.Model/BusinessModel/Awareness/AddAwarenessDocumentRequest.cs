using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{

    /// <summary>
    /// Add awareness document request class
    /// </summary>
    public class AddAwarenessDocumentRequest
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddAwarenessDocumentRequest"/> class.
        /// </summary>
        public AddAwarenessDocumentRequest()
        {
            Documents = new List<Document>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the dossier attached with alert is collection type.
        /// </summary>
        /// <value>
        ///   <c>true</c> if the dossier attached with alert is collection type; otherwise, <c>false</c>.
        /// </value>
        public bool IsCollection { get; set; }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<Document> Documents {get;}

        #endregion
    }
}
