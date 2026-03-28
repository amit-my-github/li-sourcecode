using System;
using System.Xml.Linq;

namespace OspAlertMigrationTool
{
    /// <summary>
    /// Comprehensive search information class
    /// </summary>
    public class ComprehensiveSearchInfo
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
        
        /// <summary>
        /// Gets or sets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public string NotText { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }

        ///// <summary>
        ///// Gets or sets the comprehensive search breadcrumb.
        ///// </summary>
        ///// <value>
        ///// The comprehensive search breadcrumb.
        ///// </value>
        //public string ComprehensiveSearchBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is extended.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is extended; otherwise, <c>false</c>.
        /// </value>
        public bool? IsExtended { get; set; }

        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        public string AuthorText { get; set; }

        /// <summary>
        /// Gets or sets the date filter option.
        /// </summary>
        /// <value>
        /// The date filter option.
        /// </value>
        public string DateFilterOption { get; set; }

        /// <summary>
        /// Gets or sets the from date.
        /// </summary>
        /// <value>
        /// The cs from date.
        /// </value>
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets the to date.
        /// </summary>
        /// <value>
        /// The to date.
        /// </value>
        public string ToDate { get; set; }

        /// <summary>
        /// Gets or sets the is boolean wildcard.
        /// </summary>
        /// <value>
        /// The is boolean wildcard.
        /// </value>
        public string IsBooleanWildcard { get; set; }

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
            var comprehensiveSearchElement = new XElement("ComprehensiveSearch");
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                comprehensiveSearchElement.Add(new XElement("searchtext", new XCData(SearchText)));
            }
            if (!string.IsNullOrWhiteSpace(DateFilterOption))
            {
                comprehensiveSearchElement.Add(new XElement("DatumPublicatie", DateFilterOption));
                comprehensiveSearchElement.Add(new XElement("CSToDateChecked", "1"));
            }
            if (!string.IsNullOrWhiteSpace(FromDate))
            {
                comprehensiveSearchElement.Add(new XElement("CSFromDate", FromDate));
            }
            if (!string.IsNullOrWhiteSpace(ToDate))
            {
                comprehensiveSearchElement.Add(new XElement("CSToDate", ToDate));
            }
            if (!string.IsNullOrWhiteSpace(NotText))
            {
                comprehensiveSearchElement.Add(new XElement("Nottext", new XCData(NotText)));
            }
            if (!string.IsNullOrWhiteSpace(TitleText))
            {
                comprehensiveSearchElement.Add(new XElement("TitleText", new XCData(TitleText)));
            }
            if (!string.IsNullOrWhiteSpace(AuthorText))
            {
                comprehensiveSearchElement.Add(new XElement("CSAuthorText", new XCData(AuthorText)));
            }
            if (!string.IsNullOrWhiteSpace(Breadcrumb))
            {
                comprehensiveSearchElement.Add(new XElement("BreadCrumb", new XCData(Breadcrumb)));
            }
            if (IsExtended.HasValue)
            {
                comprehensiveSearchElement.Add(new XElement("IsExtended", IsExtended.Value ? "True" : "False"));
            }
            if (string.Equals(IsBooleanWildcard, "true", StringComparison.OrdinalIgnoreCase))
            {
                comprehensiveSearchElement.Add(new XElement("IsBooleanWildCard", "true"));
            }
            if (!string.IsNullOrWhiteSpace(SortBy))
            {
                comprehensiveSearchElement.Add(new XElement("SortBy", SortBy));
            }
            //if (!string.IsNullOrWhiteSpace(ComprehensiveSearchBreadcrumb))
            //{
            //    comprehensiveSearchElement.Add(new XElement("CSBreadcrumb", new XCData(ComprehensiveSearchBreadcrumb)));
            //}
            allElement.Add(comprehensiveSearchElement);
            return allElement.ToString(SaveOptions.DisableFormatting);
        }

        #endregion
    }
}
