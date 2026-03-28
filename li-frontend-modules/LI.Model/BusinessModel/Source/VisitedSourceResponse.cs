using System;

namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Visited source response class
    /// </summary>
    public class VisitedSourceResponse
    {
        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is new document added.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is new document added; otherwise, <c>false</c>.
        /// </value>
        public bool IsNewDocumentAdded { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public DateTime? PublicationDate { get; set; }
    }
}