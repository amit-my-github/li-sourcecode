namespace LI.Core.Common.Constants.Library
{
    /// <summary>
    /// Library book onix field default value class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Onix")]
    public static class LibraryBookOnixFieldDefaultValue
    {
        #region Constants

        /// <summary>
        /// The onix namespace
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Onix")]
        public const string OnixDefaultNamespace = @"http://ns.editeur.org/onix/3.0/reference";

        /// <summary>
        /// The onix XML schema instance
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Onix")]
        public const string OnixXmlSchemaInstance = @"http://www.w3.org/2001/XMLSchema-instance";

        /// <summary>
        /// The XML schema location
        /// </summary>
        public const string XmlSchemaLocation = @"http://ns.editeur.org/onix/3.0/reference ONIX_BookProduct_3.0_reference.xsd";

        /// <summary>
        /// The onix release
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Onix")]
        public const string OnixRelease = "3.0";

        /// <summary>
        /// The default price type
        /// </summary>
        public const string DefaultPriceType = "01";

        /// <summary>
        /// The default currency code
        /// </summary>
        public const string DefaultCurrencyCode = "EUR";

        /// <summary>
        /// The notification type
        /// </summary>
        public const string NotificationType = "03";

        /// <summary>
        /// The product identifier type for sku
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sku")]
        public const string ProductIdTypeForSku = "01";

        /// <summary>
        /// The product identifier type for isbn
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public const string ProductIdTypeForIsbn = "15";

        /// <summary>
        /// The product composition
        /// </summary>
        public const string ProductComposition = "00";

        /// <summary>
        /// The product form
        /// </summary>
        public const string ProductForm = "00";

        /// <summary>
        /// The collection type
        /// </summary>
        public const string CollectionType = "10";

        /// <summary>
        /// The title type
        /// </summary>
        public const string TitleType = "01";

        /// <summary>
        /// The title element level for series
        /// </summary>
        public const string TitleElementLevelForSeries = "02";

        /// <summary>
        /// The title element level for book
        /// </summary>
        public const string TitleElementLevelForBook = "01";

        /// <summary>
        /// The contributor role
        /// </summary>
        public const string ContributorRole = "A01";

        /// <summary>
        /// The extent type
        /// </summary>
        public const string ExtentType = "05";

        /// <summary>
        /// The extent unit
        /// </summary>
        public const string ExtentUnit = "03";

        /// <summary>
        /// The subject scheme identifier of law area
        /// </summary>
        public const string SubjectSchemeIdentifierOfLawArea = "23";

        /// <summary>
        /// The subject scheme identifier of collection
        /// </summary>
        public const string SubjectSchemeIdentifierOfCollection = "24";

        /// <summary>
        /// The text type
        /// </summary>
        public const string TextType = "03";

        /// <summary>
        /// The content audience
        /// </summary>
        public const string ContentAudience = "00";

        /// <summary>
        /// The summary text format
        /// </summary>
        public const string SummaryTextFormat = "02";

        /// <summary>
        /// The publishing role
        /// </summary>
        public const string PublishingRole = "01";

        /// <summary>
        /// The publishing date role
        /// </summary>
        public const string PublishingDateRole = "01";

        /// <summary>
        /// The published date format
        /// </summary>
        public const string PublishedDateFormat = "00";

        /// <summary>
        /// The published year format
        /// </summary>
        public const string PublishedYearFormat = "05";

        /// <summary>
        /// The product relation code
        /// </summary>
        public const string ProductRelationCode = "13";

        /// <summary>
        /// The supplier role
        /// </summary>
        public const string SupplierRole = "09";

        /// <summary>
        /// The product availability
        /// </summary>
        public const string ProductAvailability = "21";

        /// <summary>
        /// The price type
        /// </summary>
        public const string PriceType = "03";

        /// <summary>
        /// The unpriced item type
        /// </summary>
        public const string UnpricedItemType = "02";

        /// <summary>
        /// The collection subject schema name
        /// </summary>
        public const string CollectionSubjectSchemaName = "LI Library subscription";

        #endregion
    }
}
