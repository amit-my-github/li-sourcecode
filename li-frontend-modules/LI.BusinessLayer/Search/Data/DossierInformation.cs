using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Dossier information class
    /// </summary>
    public class DossierInformation
    {
        #region Constructor and Finalizer
        
        /// <summary>
        /// Initializes a new instance of the <see cref="DossierInformation"/> class.
        /// </summary>
        public DossierInformation()
        {
            Documents = new List<DossierDocument>();
            DocumentHavingAttachedNotes = new List<DossierDocument>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<DossierDocument> Documents { get; }
        
        /// <summary>
        /// Gets the document having attached notes.
        /// </summary>
        /// <value>
        /// The document having attached notes.
        /// </value>
        public ICollection<DossierDocument> DocumentHavingAttachedNotes { get; } 

        #endregion
    }
}
