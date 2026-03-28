using System.Xml.Linq;

namespace ParliamentHistoryAlertMigrationTool
{
    /// <summary>
    /// Parliament history search information class
    /// </summary>
    public class ParliamentHistorySearchInfo
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the parliament history text.
        /// </summary>
        /// <value>
        /// The parliament history text.
        /// </value>
        public string ParliamentHistoryText { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        public string SpecialFeatureName { get; set; }
        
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
            allElement.Add(!string.IsNullOrWhiteSpace(SearchText) ? new XElement("SearchText", new XCData(SearchText)) : new XElement("SearchText", string.Empty));
            if (!string.IsNullOrWhiteSpace(ParliamentHistoryText))
            {
                allElement.Add(new XElement("PHSearch", new XCData(ParliamentHistoryText)));
            }
            if (!string.IsNullOrWhiteSpace(DocumentId))
            {
                allElement.Add(new XElement("DocID", DocumentId));
            }
            if (!string.IsNullOrWhiteSpace(SpecialFeatureName))
            {
                allElement.Add(new XElement("SpecialFeatureName", SpecialFeatureName));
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
