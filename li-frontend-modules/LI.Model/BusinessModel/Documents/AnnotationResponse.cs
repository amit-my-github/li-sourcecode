namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Annotation response class
    /// </summary>
    public class AnnotationResponse
    {
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }
        
        /// <summary>
        /// Gets or sets the annotation.
        /// </summary>
        /// <value>
        /// The annotation.
        /// </value>
        public Annotation Annotation { get; set; }
    }
}
