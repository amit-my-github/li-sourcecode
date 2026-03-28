namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Annotation list request class
    /// </summary>
    public class AnnotationListRequest
    {
        /// <summary>
        /// Gets or sets for document id.
        /// </summary>
        /// <value>
        /// For document id.
        /// </value>
        public string ForDocumentId { get; set; }
        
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
    }
}
