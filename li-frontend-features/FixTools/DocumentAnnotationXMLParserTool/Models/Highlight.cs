using System.Xml.Serialization;

namespace DocumentAnnotationXMLParserTool.Models
{
    /// <summary>
    /// Highlight class
    /// </summary>
    [System.Serializable()]
    [XmlType("AnnotsHighlight", AnonymousType = true, Namespace = "http://ns.adobe.com/xfdf/")]
    [XmlRoot("AnnotsHighlight")]
    public class Highlight
    {
        #region Properties

        /// <summary>
        /// Gets or sets the TRN custom data.
        /// </summary>
        /// <value>
        /// The TRN custom data.
        /// </value>
        [XmlElement("trn-custom-data")]
        public HighlightTrncustomData TrnCustomData { get; set; }

        /// <summary>
        /// Gets or sets the contents.
        /// </summary>
        /// <value>
        /// The contents.
        /// </value>
        [XmlIgnore()]
        public string Contents { get; set; }

        /// <summary>
        /// Gets or sets the contents rich text.
        /// </summary>
        /// <value>
        /// The contents rich text.
        /// </value>
        [XmlElement("contents-richtext")]
        public object ContentsRichText { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [XmlText()]
        public string[] Text { get; set; }

        /// <summary>
        /// Gets or sets the page.
        /// </summary>
        /// <value>
        /// The page.
        /// </value>
        [XmlAttribute("page")]
        public ushort Page { get; set; }

        /// <summary>
        /// Gets or sets the rect.
        /// </summary>
        /// <value>
        /// The rect.
        /// </value>
        [XmlIgnore()]
        public string Rect { get; set; }

        /// <summary>
        /// Gets or sets the color.
        /// </summary>
        /// <value>
        /// The color.
        /// </value>
        [XmlIgnore()]
        public string Color { get; set; }

        /// <summary>
        /// Gets or sets the flags.
        /// </summary>
        /// <value>
        /// The flags.
        /// </value>
        [XmlIgnore()]
        public string Flags { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [XmlAttribute("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        [XmlAttribute("title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        [XmlIgnore()]
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        /// <value>
        /// The date.
        /// </value>
        [XmlAttribute("date")]
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets the creation date.
        /// </summary>
        /// <value>
        /// The creation date.
        /// </value>
        [XmlIgnore()]
        public string CreationDate { get; set; }

        /// <summary>
        /// Gets or sets the coords.
        /// </summary>
        /// <value>
        /// The coords.
        /// </value>
        [XmlIgnore()]
        public string Coords { get; set; }

        /// <summary>
        /// Gets or sets the opacity.
        /// </summary>
        /// <value>
        /// The opacity.
        /// </value>
        [XmlIgnore()]
        public decimal Opacity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether opacity specified.
        /// </summary>
        /// <value>
        ///   <c>true</c> if opacity specified; otherwise, <c>false</c>.
        /// </value>
        [XmlIgnore()]
        public bool OpacitySpecified { get; set; }

        #endregion
    }
}
