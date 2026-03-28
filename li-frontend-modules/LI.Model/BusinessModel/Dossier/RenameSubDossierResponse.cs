namespace LI.Model.BusinessModel.Dossier
{
    /// <summary>
    /// Rename subdossier response class
    /// </summary>
    public class RenameSubDossierResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the document.
        /// </summary>
        /// <value>
        /// The document.
        /// </value>
        public Search.Document Document { get; set; }
    }
}