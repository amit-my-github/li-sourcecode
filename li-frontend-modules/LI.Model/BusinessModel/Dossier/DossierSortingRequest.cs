using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Dossier sorting request class
    /// </summary>
    public class DossierSortingRequest
    {
        #region Constructors & Finalizers        

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierSortingRequest"/> class.
        /// </summary>
        public DossierSortingRequest()
        {
            DocumentIds = new List<string>();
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
        /// Gets or sets the previous document.
        /// </summary>
        /// <value>
        /// The previous document.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public Tuple<string, long?, long?> PreviousDocument { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public ICollection<string> DocumentIds { get; private set; }

        /// <summary>
        /// Gets or sets the user selected header identifier.
        /// </summary>
        /// <value>
        /// The user selected header identifier.
        /// </value>
        public long UserSelectedHeaderId { get; set; }

        #endregion
    }
}