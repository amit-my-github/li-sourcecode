using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Annotation list response class
    /// </summary>
    public class AnnotationListResponse
    {
        /// <summary>
        /// Gets or sets the annotations.
        /// </summary>
        /// <value>
        /// The annotations.
        /// </value>
        public ICollection<Annotation> Annotations { get; set; }

        /// <summary>
        /// Gets or sets for document identifier.
        /// </summary>
        /// <value>
        /// For document identifier.
        /// </value>
        public string ForDocumentId { get; set; }
    }
}
