using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Dossier tag navigation request class.
    /// </summary>
    public class DossierTagNavigationRequest
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierTagNavigationRequest"/> class.
        /// </summary>
        public DossierTagNavigationRequest()
        {
            Filters = new List<string>();
            Documents = new List<string>();
            PendingNotes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<string> Documents { get; private set; }

        /// <summary>
        /// Gets the pending notes.
        /// </summary>
        /// <value>
        /// The pending notes.
        /// </value>
        public ICollection<string> PendingNotes { get; private set; }

        #endregion

    }
}
