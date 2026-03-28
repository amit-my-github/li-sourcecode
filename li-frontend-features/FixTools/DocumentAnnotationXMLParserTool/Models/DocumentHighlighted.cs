using System.Xml.Serialization;

namespace DocumentAnnotationXMLParserTool.Models
{
    /// <summary>
    /// Document highlighted class
    /// </summary>
    [System.Serializable()]
    [XmlRoot("xfdf", Namespace = "http://ns.adobe.com/xfdf/", IsNullable = false)]
    [XmlType("xfdf", AnonymousType = true, Namespace = "http://ns.adobe.com/xfdf/")]
    public class DocumentHighlighted
    {
        #region Properties

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        [XmlIgnore()]
        public object Fields { get; set; }

        /// <summary>
        /// Gets or sets the annots.
        /// </summary>
        /// <value>
        /// The annots.
        /// </value>
        [XmlElement("annots")]
        public Annotations Annots { get; set; }

        /// <summary>
        /// Gets or sets the pages.
        /// </summary>
        /// <value>
        /// The pages.
        /// </value>
        [XmlIgnore()]
        public object Pages { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText()]
        public string[] Text { get; set; }

        /// <summary>
        /// Gets or sets the space.
        /// </summary>
        /// <value>
        /// The space.
        /// </value>
        [XmlAttribute("space", Form = System.Xml.Schema.XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
        public string Space { get; set; }

        #endregion
    }
}
