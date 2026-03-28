namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Delete document annotation dossier note mapping request class
    /// </summary>
    public class DeleteDocumentAnnotationDossierNoteMappingRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the annotation identifier.
        /// </summary>
        /// <value>
        /// The annotation identifier.
        /// </value>
        public string AnnotationId { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        #endregion
    }
}
