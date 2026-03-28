using System.Xml.Linq;

namespace AlertOspToNspMigrationTool
{
    /// <summary>
    /// Basic search information class
    /// </summary>
    public class BasicSearchInfo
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
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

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
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                allElement.Add(new XElement("searchtext", new XCData(SearchText)));
            }
            if (!string.IsNullOrWhiteSpace(SortBy))
            {
                allElement.Add(new XElement("SortBy", SortBy));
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
