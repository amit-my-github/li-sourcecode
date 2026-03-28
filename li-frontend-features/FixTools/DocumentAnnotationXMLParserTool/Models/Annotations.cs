using System.Xml.Serialization;

namespace DocumentAnnotationXMLParserTool.Models
{
    /// <summary>
    /// Annotations class
    /// </summary>
    [System.Serializable()]
    [XmlType("Annots", AnonymousType = true, Namespace = "http://ns.adobe.com/xfdf/")]
    [XmlRoot("Annots")]
    public class Annotations
    {
        #region Properties

        /// <summary>
        /// Gets or sets the highlight.
        /// </summary>
        /// <value>
        /// The highlight.
        /// </value>
        [XmlElement("highlight")]
        public Highlight[] Highlight { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlIgnore()]
        public string Text { get; set; }

        #endregion
    }
}
