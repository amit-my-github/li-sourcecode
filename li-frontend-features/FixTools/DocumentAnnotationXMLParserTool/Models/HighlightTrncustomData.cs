using System.Xml.Serialization;

namespace DocumentAnnotationXMLParserTool.Models
{
    /// <summary>
    /// Custom data class
    /// </summary>
    [XmlType(AnonymousType = true)]
    public class HighlightTrncustomData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the bytes.
        /// </summary>
        /// <value>
        /// The bytes.
        /// </value>
        [XmlAttribute("bytes")]
        public string Bytes { get; set; }

        #endregion
    }
}
