using LI.Web.ViewModel.Document;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Dossier result option
    /// </summary>
    public class DossierResultOptionViewModel
    {
        #region Constructors & Finalizers 

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierResultOptionViewModel"/> class.
        /// </summary>
        public DossierResultOptionViewModel()
        {
            Documents = new List<DocumentOptionMetadata>();
            DossierNoteIds = new List<long>();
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
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier hash.
        /// </summary>
        /// <value>
        /// The dossier hash.
        /// </value>
        public string DossierHash { get; set; }
        
        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<DocumentOptionMetadata> Documents{ get; private set; }

        /// <summary>
        /// Gets or sets the dossier note ids.
        /// </summary>
        /// <value>
        /// The dossier note ids.
        /// </value>
        public ICollection<long> DossierNoteIds { get; private set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        #endregion
    }
}