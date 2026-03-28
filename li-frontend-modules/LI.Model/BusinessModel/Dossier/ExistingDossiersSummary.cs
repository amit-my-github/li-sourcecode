namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Existing dossiers summary class
    /// </summary>
    public class ExistingDossiersSummary
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance has dossier.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has dossier; otherwise, <c>false</c>.
        /// </value>
        public bool HasDossier { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has bookshelf.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has bookshelf; otherwise, <c>false</c>.
        /// </value>
        public bool HasBookshelf { get; set; }

        #endregion
    }
}