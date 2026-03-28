namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Dossier note class
    /// </summary>
    public class DossierNote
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
        /// Gets or sets the document's solr identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the subtitle.
        /// </summary>
        /// <value>
        /// The subtitle.
        /// </value>
        public string Subtitle { get; set; }

        /// <summary>
        /// Gets or sets the is pending note.
        /// </summary>
        /// <value>
        /// The is pending note.
        /// </value>
        public bool? IsPendingNote { get; set; }

        /// <summary>
        /// Gets or sets the dossier note URL.
        /// </summary>
        /// <value>
        /// The dossier note URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DossierNoteUrl { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        /// <value>
        /// The unique identifier.
        /// </value>
        public string UniqueId { get; set; }

        /// <summary>
        /// Gets or sets the display summary.
        /// </summary>
        /// <value>
        /// The display summary.
        /// </value>
        public string DisplaySummary { get; set; }

        #endregion
    }
}
