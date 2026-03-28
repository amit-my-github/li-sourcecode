using System.Xml.Linq;

namespace OspAlertMigrationTool
{
    /// <summary>
    /// Source search information class
    /// </summary>
    public class SourceSearchInfo
    {
        #region Properties

        /// <summary>
        /// Gets or sets the source selected nodes.
        /// </summary>
        /// <value>
        /// The source selected nodes.
        /// </value>
        public string SourceSelectedNodes { get; set; }

        /// <summary>
        /// Gets or sets the bron.
        /// </summary>
        /// <value>
        /// The bron.
        /// </value>
        public string Bron { get; set; }
        
        /// <summary>
        /// Gets or sets the publication identifier.
        /// </summary>
        /// <value>
        /// The publication identifier.
        /// </value>
        public string PublicationId { get; set; }

        /// <summary>
        /// Gets or sets the selected cc.
        /// </summary>
        /// <value>
        /// The selected cc.
        /// </value>
        public string SelectedCc { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public string Breadcrumb { get; set; }
        
        #endregion

        #region Methods

        /// <summary>
        /// Returns a <see cref="string" /> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="string" /> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            var allElement = new XElement("all");
            if (!string.IsNullOrWhiteSpace(SourceSelectedNodes))
            {
                allElement.Add(new XElement("PBSelectedNodes", new XCData(SourceSelectedNodes)));
            }
            if (!string.IsNullOrWhiteSpace(Bron))
            {
                allElement.Add(new XElement("PBBron", new XCData(Bron)));
            }
            if (!string.IsNullOrWhiteSpace(PublicationId))
            {
                allElement.Add(new XElement("PublicationId", new XCData(PublicationId)));
            }
            if (!string.IsNullOrWhiteSpace(SelectedCc))
            {
                allElement.Add(new XElement("SelectedCC", new XCData(SelectedCc)));
            }
            if (!string.IsNullOrWhiteSpace(Breadcrumb))
            {
                allElement.Add(new XElement("BreadCrumb", new XCData(Breadcrumb)));
            }
            return allElement.ToString(SaveOptions.DisableFormatting);
        }

        #endregion
    }
}
