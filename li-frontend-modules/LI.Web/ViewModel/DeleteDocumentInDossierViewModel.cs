using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Delete document in Dossier View model class.
    /// </summary>
    public class DeleteDocumentInDossierViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the name of the dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier.
        /// </value>
        public string DossierName { get; set; }
        
        /// <summary>
        /// Gets or sets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        public List<DossierDocument> DossierDocuments { get; set; }

        /// <summary>
        /// Gets or sets the hash.
        /// </summary>
        /// <value>
        /// The hash.
        /// </value>
        public string Hash { get; set; }

        #endregion
    }
}