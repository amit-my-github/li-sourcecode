using System.Xml.Linq;

namespace OspAlertMigrationTool
{
    /// <summary>
    /// Dossier search information class
    /// </summary>
    public class DossierSearchInfo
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
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }
        
        /// <summary>
        /// Gets or sets the clicked tag ids.
        /// </summary>
        /// <value>
        /// The clicked tag ids.
        /// </value>
        public string ClickedTagIds { get; set; }

        /// <summary>
        /// Gets or sets the excluded tag ids.
        /// </summary>
        /// <value>
        /// The excluded tag ids.
        /// </value>
        public string ExcludedTagIds { get; set; }
        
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
            allElement.Add(new XElement("DossierID", DossierId));
            if (SubDossierId.HasValue)
            {
                allElement.Add(new XElement("SubDossierId", SubDossierId.Value));
            }
            allElement.Add(!string.IsNullOrWhiteSpace(ClickedTagIds) ? new XElement("ClickedTagIDs", new XCData(ClickedTagIds)) : new XElement("ClickedTagIDs", string.Empty));
            allElement.Add(!string.IsNullOrWhiteSpace(ExcludedTagIds) ? new XElement("ExcludedTagIDs", new XCData(ExcludedTagIds)) : new XElement("ExcludedTagIDs", string.Empty));
            if (!string.IsNullOrWhiteSpace(Breadcrumb))
            {
                allElement.Add(new XElement("BreadCrumb", new XCData(Breadcrumb)));
            }
            return allElement.ToString(SaveOptions.DisableFormatting);
        }

        #endregion
    }
}
