using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Interface for IDossier document parser
    /// </summary>
    public interface IDossierDocumentParser : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is dossier export call.
        /// </summary>
        /// <value>
        /// True, if this instance is dossier export call; otherwise, false.
        /// </value>
        bool IsDossierExportCall { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the dossier documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void ParseDossierDocuments(ICollection<Model.BusinessModel.SearchV2.Document> documents, long dossierId);

        #endregion
    }
}