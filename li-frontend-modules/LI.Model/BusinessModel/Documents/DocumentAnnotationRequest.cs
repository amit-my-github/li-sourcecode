namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document annotation request class
    /// </summary>
    public class DocumentAnnotationRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentAnnotationRequest"/> class.
        /// </summary>
        public DocumentAnnotationRequest() { }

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
        /// Gets or sets the XFDF.
        /// </summary>
        /// <value>
        /// The XFDF.
        /// </value>
        public string Xfdf { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        /// <summary>
        /// Gets or sets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public string Version { get; set; }

        #endregion
    }
}
