using LI.Core.Common.Constants;
using System;
using System.Globalization;
using System.Xml.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Search Info Xml Generator Class
    /// </summary>
    public class SearchInfoXmlGenerator : ISearchInfoXmlGenerator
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
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search from date.
        /// </summary>
        /// <value>
        /// The comprehensive search from date.
        /// </value>
        public DateTime? ComprehensiveSearchFromDate { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search to date.
        /// </summary>
        /// <value>
        /// The comprehensive search to date.
        /// </value>
        public DateTime? ComprehensiveSearchToDate { get; set; }

        /// <summary>
        /// Gets or sets the not search text.
        /// </summary>
        /// <value>
        /// The not search text.
        /// </value>
        public string NotSearchText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search title text.
        /// </summary>
        /// <value>
        /// The comprehensive search title text.
        /// </value>
        public string ComprehensiveSearchTitleText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search author text.
        /// </summary>
        /// <value>
        /// The comprehensive search author text.
        /// </value>
        public string ComprehensiveSearchAuthorText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard; otherwise, <c>false</c>.
        /// </value>
        public bool? IsBooleanWildcard { get; set; }

        /// <summary>
        /// Gets or sets the bread crumb.
        /// </summary>
        /// <value>
        /// The bread crumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the is extended.
        /// </summary>
        /// <value>
        /// The is extended.
        /// </value>
        public bool? IsExtended { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search to date checked.
        /// </summary>
        /// <value>
        /// The comprehensive search to date checked.
        /// </value>
        public int? ComprehensiveSearchToDateChecked { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search breadcrumb.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb.
        /// </value>
        public string ComprehensiveSearchBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the parliament history search.
        /// </summary>
        /// <value>
        /// The parliament history search.
        /// </value>
        public string ParliamentHistorySearch { get; set; }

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
        /// Gets or sets the included tags.
        /// </summary>
        /// <value>
        /// The included tags (ClickedTagIDs).
        /// </value>
        public string IncludedTags { get; set; }

        /// <summary>
        /// Gets or sets the excluded tags.
        /// </summary>
        /// <value>
        /// The excluded tags(ExcludedTagIDs).
        /// </value>
        public string ExcludedTags { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code(PBBron).
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the publication title ids.
        /// </summary>
        /// <value>
        /// The publication title ids (PBSelectedNodes).
        /// </value>
        public string PublicationTitleIds { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        #endregion

        #region Constructors & Finalizers

        #endregion

        #region Methods

        /// <summary>
        /// Generates the specified search type.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// return search info xml string
        /// </returns>
        public string Generate(string searchType)
        {
            var xml = string.Empty;
            if (!string.IsNullOrWhiteSpace(searchType))
            {
                xml = ConvertToXml(GenerateXml(searchType));
            }
            return xml;
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            SearchText = string.Empty;
            PublicationDate = string.Empty;
            ComprehensiveSearchFromDate = null;
            ComprehensiveSearchToDate = null;
            NotSearchText = string.Empty;
            ComprehensiveSearchTitleText = string.Empty;
            ComprehensiveSearchAuthorText = string.Empty;
            IsBooleanWildcard = null;
            Breadcrumb = string.Empty;
            IsExtended = null;
            SortBy = string.Empty;
            ComprehensiveSearchToDateChecked = null;
            ComprehensiveSearchBreadcrumb = string.Empty;
            DossierId = null;
            ParliamentHistorySearch = string.Empty;
            DocumentId = string.Empty;
            SpecialFeatureName = string.Empty;
            IncludedTags = string.Empty;
            ExcludedTags = string.Empty;
            DisplayCode = string.Empty;
            PublicationTitleIds = string.Empty;
            SubDossierId = null;
        }

        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <returns>
        /// Returns xml string
        /// </returns>
        private static string ConvertToXml(XElement node)
        {
            return node.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Generates the XML.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// Returns search info xml element.
        /// </returns>
        private XElement GenerateXml(string searchType)
        {
            var recordNode = new XElement(AlertSearchInformationXmlElement.Root);
            switch (searchType)
            {
                case SearchType.Comprehensive:
                    recordNode.Add(ComprehensiveXElement());
                    break;
                case SearchType.Basic:
                    AddBasicSearchReportInXml(recordNode);
                    break;
                case SearchType.SourceAndCatalog:
                case SearchType.Library:
                    if (!string.IsNullOrWhiteSpace(SearchText))
                    {
                        recordNode.Add(new XElement(AlertSearchInformationXmlElement.SearchText, new XCData(SearchText)));
                    }
                    if (!string.IsNullOrWhiteSpace(SortBy))
                    {
                        recordNode.Add(new XElement(AlertSearchInformationXmlElement.SortBy, new XCData(SortBy)));
                    }
                    if (!string.IsNullOrWhiteSpace(Breadcrumb))
                    {
                        recordNode.Add(new XElement(AlertSearchInformationXmlElement.Breadcrumb, new XCData(Breadcrumb)));
                    }
                    break;
                case SearchType.Dossier:
                    AddDossierRecordsInXml(recordNode);
                    break;
                case SearchType.ParliamentHistory:
                    recordNode.Add(new XElement(AlertSearchInformationXmlElement.SearchText, !string.IsNullOrWhiteSpace(SearchText) ? new XCData(SearchText) : null));
                    AddParliamentHistoryRecordsInXml(recordNode);
                    break;
                case SearchType.DocumentBrowserWithBron:
                    if (!string.IsNullOrWhiteSpace(PublicationTitleIds))
                    {
                        recordNode.Add(new XElement(AlertSearchInformationXmlElement.PublisherSelectedNodes, new XCData(PublicationTitleIds)));
                    }
                    if (!string.IsNullOrWhiteSpace(DisplayCode))
                    {
                        recordNode.Add(new XElement(AlertSearchInformationXmlElement.PublisherSource, new XCData(DisplayCode)));
                    }
                    if (!string.IsNullOrWhiteSpace(Breadcrumb))
                    {
                        recordNode.Add(new XElement(AlertSearchInformationXmlElement.Breadcrumb, new XCData(Breadcrumb)));
                    }
                    break;
            }
            return recordNode;
        }

        /// <summary>
        /// Adds the basic search report in XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        private void AddBasicSearchReportInXml(XElement recordNode)
        {
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.BasicSearchText, new XCData(SearchText)));
            }

            if (!string.IsNullOrWhiteSpace(SortBy))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.SortBy, new XCData(SortBy)));
            }

            if (!string.IsNullOrWhiteSpace(Breadcrumb))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.Breadcrumb, new XCData(Breadcrumb)));
            }
        }

        /// <summary>
        /// Adds the parliament history records in XML.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        private void AddParliamentHistoryRecordsInXml(XElement recordNode)
        {
            if (!string.IsNullOrWhiteSpace(ParliamentHistorySearch))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.ParliamentHistorySearch, new XCData(ParliamentHistorySearch)));
            }

            if (!string.IsNullOrWhiteSpace(DocumentId))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.DocumentId, new XCData(DocumentId)));
            }

            if (!string.IsNullOrWhiteSpace(SpecialFeatureName))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.SpecialFeatureName, new XCData(SpecialFeatureName)));
            }

            if (!string.IsNullOrWhiteSpace(Breadcrumb))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.Breadcrumb, new XCData(Breadcrumb)));
            }
        }

        /// <summary>
        /// Adds the record in XML for dossier.
        /// </summary>
        /// <param name="recordNode">The record node.</param>
        private void AddDossierRecordsInXml(XElement recordNode)
        {
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.SearchText, new XCData(SearchText)));
            }
            if (DossierId.HasValue)
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.DossierId, DossierId.Value));
            }
            if (!string.IsNullOrWhiteSpace(IncludedTags))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.ClickedTagIds, new XCData(IncludedTags)));
            }
            if (!string.IsNullOrWhiteSpace(ExcludedTags))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.ExcludedTagIds, new XCData(ExcludedTags)));
            }
            if (!string.IsNullOrWhiteSpace(Breadcrumb))
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.Breadcrumb, new XCData(Breadcrumb)));
            }
            if (SubDossierId.HasValue)
            {
                recordNode.Add(new XElement(AlertSearchInformationXmlElement.SubDossierId, SubDossierId.Value));
            }
        }

        /// <summary>
        /// Comprehensives search info XElement of comprehensive search type.
        /// </summary>
        /// <returns>
        /// Return search info XElement of comprehensive search type
        /// </returns>
        private XElement ComprehensiveXElement()
        {
            var csNode = new XElement(AlertSearchInformationXmlElement.ComprehensiveSearch);
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.CsSearchText, new XCData(SearchText)));
            }
            if (!string.IsNullOrWhiteSpace(PublicationDate))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.PublicationDate, new XCData(PublicationDate)));
            }
            if (ComprehensiveSearchFromDate.HasValue)
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.ComprehensiveSearchFromDate, ComprehensiveSearchFromDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture)));
            }
            if (ComprehensiveSearchToDate.HasValue)
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.ComprehensiveSearchToDate, ComprehensiveSearchToDate.Value.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture)));
            }
            if (!string.IsNullOrWhiteSpace(NotSearchText))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.NoteText, new XCData(NotSearchText)));
            }
            if (!string.IsNullOrWhiteSpace(ComprehensiveSearchTitleText))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.TitleText, new XCData(ComprehensiveSearchTitleText)));
            }
            if (!string.IsNullOrWhiteSpace(ComprehensiveSearchAuthorText))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.ComprehensiveSearchAuthorText, new XCData(ComprehensiveSearchAuthorText)));
            }
            if (IsBooleanWildcard.HasValue)
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.IsBooleanWildcard, IsBooleanWildcard.Value.ToString(CultureInfo.InvariantCulture)));
            }
            if (!string.IsNullOrWhiteSpace(Breadcrumb))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.Breadcrumb, new XCData(Breadcrumb)));
            }
            if (IsExtended.HasValue)
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.IsExtended, IsExtended.Value.ToString(CultureInfo.InvariantCulture)));
            }
            if (!string.IsNullOrWhiteSpace(SortBy))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.SortBy, new XCData(SortBy)));
            }
            if (ComprehensiveSearchToDateChecked.HasValue)
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.ComprehensiveSearchDateChecked, ComprehensiveSearchToDateChecked.Value.ToString(CultureInfo.InvariantCulture)));
            }
            if (!string.IsNullOrWhiteSpace(ComprehensiveSearchBreadcrumb))
            {
                csNode.Add(new XElement(AlertSearchInformationXmlElement.ComprehensiveSearchBreadcrumb, new XCData(ComprehensiveSearchBreadcrumb)));
            }
            return csNode;
        }

        #endregion

    }
}