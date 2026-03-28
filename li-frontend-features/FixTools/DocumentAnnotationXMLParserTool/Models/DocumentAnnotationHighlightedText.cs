using System;

namespace DocumentAnnotationXMLParserTool.Models
{
    /// <summary>
    /// Document annotation highlighted text class
    /// </summary>
    public class DocumentAnnotationHighlightedText
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the highlighted text.
        /// </summary>
        /// <value>
        /// The highlighted text.
        /// </value>
        public string HighlightedText { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        /// <summary>
        /// Gets or sets the annotation identifier.
        /// </summary>
        /// <value>
        /// The annotation identifier..
        /// </value>
        public string AnnotationId { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the document annotation identifier.
        /// </summary>
        /// <value>
        /// The document annotation identifier.
        /// </value>
        public long DocumentAnnotationId { get; set; }

        /// <summary>
        /// Gets or sets the added date.
        /// </summary>
        /// <value>
        /// The added date.
        /// </value>
        public DateTime AddedDate { get; set; } 

        #endregion
    }
}
