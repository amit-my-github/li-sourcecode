namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Sub dossier metadata class.
    /// </summary>
    public class SubDossierMetadata
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier document identifier.
        /// </summary>
        /// <value>
        /// The sub dossier document identifier.
        /// </value>
        public long SubDossierDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier title.
        /// </summary>
        /// <value>
        /// The sub dossier title.
        /// </value>
        public string SubDossierTitle { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier level.
        /// </summary>
        /// <value>
        /// The sub dossier level.
        /// </value>
        public int? SubDossierLevel { get; set; }

        #endregion
    }
}
