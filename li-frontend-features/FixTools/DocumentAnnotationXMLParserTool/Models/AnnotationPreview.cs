using Newtonsoft.Json;

namespace DocumentAnnotationXMLParserTool.Models
{
    /// <summary>
    /// Annotation preview class
    /// </summary>
    public class AnnotationPreview
    {
        /// <summary>
        /// Gets or sets the highlighted text.
        /// </summary>
        /// <value>
        /// The highlighted text.
        /// </value>
        [JsonProperty("trn-annot-preview")]
        public string HighlightedText { get; set; }
    }
}
