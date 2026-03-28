using LI.Resources.Localization;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Resources
{
    public static partial class TextResources
    {
        #region Properties

        /// <summary>
        /// Gets the search type basic search.
        /// </summary>
        /// <value>
        /// The search type basic search.
        /// </value>
        public static string SearchTypeBasicSearch => GetResource(TextResourceKeys.SearchTypeBasicSearch);

        /// <summary>
        /// Gets the search type comprehensive search.
        /// </summary>
        /// <value>
        /// The search type comprehensive search.
        /// </value>
        public static string SearchTypeComprehensiveSearch => GetResource(TextResourceKeys.SearchTypeComprehensiveSearch);

        /// <summary>
        /// Gets the search type document browser with bron.
        /// </summary>
        /// <value>
        /// The search type document browser with bron.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bron")]
        public static string SearchTypeDocumentBrowserWithBron => GetResource(TextResourceKeys.SearchTypeDocumentBrowserWithBron);

        /// <summary>
        /// Gets the source usage report title.
        /// </summary>
        /// <value>
        /// The source usage report title.
        /// </value>
        public static string SourceUsageReportTitle => GetResource(TextResourceKeys.SourceUsageReportTitle);

        /// <summary>
        /// Gets the source usage report description.
        /// </summary>
        /// <value>
        /// The source usage report description.
        /// </value>
        public static string SourceUsageReportDescription => GetResource(TextResourceKeys.SourceUsageReportDescription);

        /// <summary>
        /// Gets the source usage report total usage title.
        /// </summary>
        /// <value>
        /// The source usage report total usage title.
        /// </value>
        public static string TotalUsageReportTitle => GetResource(TextResourceKeys.TotalUsageReportTitle);

        /// <summary>
        /// Gets the dossier default section.
        /// </summary>
        /// <value>
        /// The dossier default section.
        /// </value>
        public static string DossierDefaultSection => GetResource(TextResourceKeys.DossierDefaultSection);

        /// <summary>
        /// Gets the library catalog check in confirmation message.
        /// </summary>
        /// <value>
        /// The library catalog check in confirmation message.
        /// </value>
        public static string LibraryCatalogCheckInConfirmationMessage => GetResource(TextResourceKeys.LibraryCatalogCheckInConfirmationMessage);

        /// <summary>
        /// Gets the annotation.
        /// </summary>
        /// <value>
        /// The annotation.
        /// </value>
        public static string Annotation => GetResource(TextResourceKeys.Annotation);

        /// <summary>
        /// Gets the document open library title.
        /// </summary>
        /// <value>
        /// The document open library title.
        /// </value>
        public static string DocumentOpenLibraryTitle => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogTitle);

        /// <summary>
        /// Gets the name of the document open library catalog series.
        /// </summary>
        /// <value>
        /// The name of the document open library catalog series.
        /// </value>
        public static string DocumentOpenLibraryCatalogSeriesName => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogSeriesName);

        /// <summary>
        /// Gets the document open library catalog series number.
        /// </summary>
        /// <value>
        /// The document open library catalog series number.
        /// </value>
        public static string DocumentOpenLibraryCatalogSeriesNumber => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogSeriesNumber);

        /// <summary>
        /// Gets the dossier preview no document found.
        /// </summary>
        /// <value>
        /// The dossier preview no document found.
        /// </value>
        public static string DossierPreviewNoDocumentFound => GetResource(TextResourceKeys.DossierPreviewNoDocumentFound);

        /// <summary>
        /// Gets the date of last newsletter sent.
        /// </summary>
        /// <value>
        /// The date of last newsletter sent.
        /// </value>
        public static string DateOfLastNewsletterSent => GetResource(TextResourceKeys.DateOfLastNewsletterSent);

        /// <summary>
        /// Gets the note plural.
        /// </summary>
        /// <value>
        /// The note plural.
        /// </value>
        public static string NotePlural => GetResource(TextResourceKeys.NotePlural);

        /// <summary>
        /// Gets the document open library catalog publication number.
        /// </summary>
        /// <value>
        /// The document open library catalog publication number.
        /// </value>
        public static string DocumentOpenLibraryCatalogPublicationNumber => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogPublicationNumber);

        /// <summary>
        /// Gets the document open library catalog place of publication.
        /// </summary>
        /// <value>
        /// The document open library catalog place of publication.
        /// </value>
        public static string DocumentOpenLibraryCatalogPlaceOfPublication => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogPlaceOfPublication);

        /// <summary>
        /// Gets the type of the document open library catalog document.
        /// </summary>
        /// <value>
        /// The type of the document open library catalog document.
        /// </value>
        public static string DocumentOpenLibraryCatalogDocumentType => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogDocumentType);

        /// <summary>
        /// Gets the document open library catalog keyword.
        /// </summary>
        /// <value>
        /// The document open library catalog keyword.
        /// </value>
        public static string DocumentOpenLibraryCatalogKeyword => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogKeyword);

        /// <summary>
        /// Gets the document open library catalog number of pages.
        /// </summary>
        /// <value>
        /// The document open library catalog number of pages.
        /// </value>
        public static string DocumentOpenLibraryCatalogNumberOfPages => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogNumberOfPages);

        /// <summary>
        /// Gets the document open library catalog language.
        /// </summary>
        /// <value>
        /// The document open library catalog language.
        /// </value>
        public static string DocumentOpenLibraryCatalogLanguage => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogLanguage);

        /// <summary>
        /// Gets the document open library catalog annotation.
        /// </summary>
        /// <value>
        /// The document open library catalog annotation.
        /// </value>
        public static string DocumentOpenLibraryCatalogAnnotation => GetResource(TextResourceKeys.DocumentOpenLibraryCatalogAnnotation);

        /// <summary>
        /// Gets the open in new tab.
        /// </summary>
        /// <value>
        /// The open in new tab.
        /// </value>
        public static string OpenInNewTab => GetResource(TextResourceKeys.OpenInNewTab);

        /// <summary>
        /// Gets the name of the library catalog series.
        /// </summary>
        /// <value>
        /// The name of the library catalog series.
        /// </value>
        public static string LibraryCatalogSeriesName => GetResource(TextResourceKeys.LibraryCatalogSeriesName);

        /// <summary>
        /// Gets the library catalog series number.
        /// </summary>
        /// <value>
        /// The library catalog series number.
        /// </value>
        public static string LibraryCatalogSeriesNumber => GetResource(TextResourceKeys.LibraryCatalogSeriesNumber);

        /// <summary>
        /// Gets the library catalog publication number.
        /// </summary>
        /// <value>
        /// The library catalog publication number.
        /// </value>
        public static string LibraryCatalogPublicationNumber => GetResource(TextResourceKeys.LibraryCatalogPublicationNumber);

        /// <summary>
        /// Gets the library catalog issue year.
        /// </summary>
        /// <value>
        /// The library catalog issue year.
        /// </value>
        public static string LibraryCatalogIssueYear => GetResource(TextResourceKeys.LibraryCatalogIssueYear);

        /// <summary>
        /// Gets the library catalog other publisher.
        /// </summary>
        /// <value>
        /// The library catalog other publisher.
        /// </value>
        public static string LibraryCatalogOtherPublisher => GetResource(TextResourceKeys.LibraryCatalogOtherPublisher);

        /// <summary>
        /// Gets the library catalog place of publication.
        /// </summary>
        /// <value>
        /// The library catalog place of publication.
        /// </value>
        public static string LibraryCatalogPlaceOfPublication => GetResource(TextResourceKeys.LibraryCatalogPlaceOfPublication);

        /// <summary>
        /// Gets the library catalog keyword.
        /// </summary>
        /// <value>
        /// The library catalog keyword.
        /// </value>
        public static string LibraryCatalogKeyword => GetResource(TextResourceKeys.LibraryCatalogKeyword);

        /// <summary>
        /// Gets the library catalog number of pages.
        /// </summary>
        /// <value>
        /// The library catalog number of pages.
        /// </value>
        public static string LibraryCatalogNumberOfPages => GetResource(TextResourceKeys.LibraryCatalogNumberOfPages);

        /// <summary>
        /// Gets the library catalog language.
        /// </summary>
        /// <value>
        /// The library catalog language.
        /// </value>
        public static string LibraryCatalogLanguage => GetResource(TextResourceKeys.LibraryCatalogLanguage);

        /// <summary>
        /// Gets the library catalog annotation.
        /// </summary>
        /// <value>
        /// The library catalog annotation.
        /// </value>
        public static string LibraryCatalogAnnotation => GetResource(TextResourceKeys.LibraryCatalogAnnotation);

        /// <summary>
        /// Gets the library catalog URL.
        /// </summary>
        /// <value>
        /// The library catalog URL.
        /// </value>
        public static string LibraryCatalogUrl => GetResource(TextResourceKeys.LibraryCatalogUrl);

        /// <summary>
        /// Gets the library catalog URL title.
        /// </summary>
        /// <value>
        /// The library catalog URL title.
        /// </value>
        public static string LibraryCatalogUrlTitle => GetResource(TextResourceKeys.LibraryCatalogUrlTitle);

        /// <summary>
        /// Gets the validation only numeric value allowed message.
        /// </summary>
        /// <value>
        /// The validation only numeric value allowed message.
        /// </value>
        public static string ValidationOnlyNumericValueAllowedMessage => GetResource(TextResourceKeys.ValidationOnlyNumericValueAllowedMessage);

        /// <summary>
        /// Gets the library catalog add keyword message.
        /// </summary>
        /// <value>
        /// The library catalog add keyword message.
        /// </value>
        public static string LibraryCatalogAddKeywordMessage => GetResource(TextResourceKeys.LibraryCatalogAddKeywordMessage);

        /// <summary>
        /// Gets the library catalog add URL detail.
        /// </summary>
        /// <value>
        /// The library catalog add URL detail.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string LibraryCatalogAddUrlDetail => GetResource(TextResourceKeys.LibraryCatalogAddUrlDetail);

        /// <summary>
        /// Gets the library catalog keyword maximum length message.
        /// </summary>
        /// <value>
        /// The library catalog keyword maximum length message.
        /// </value>
        public static string LibraryCatalogKeywordMaxLengthMessage => GetResource(TextResourceKeys.LibraryCatalogKeywordMaxLengthMessage);

        /// <summary>
        /// Gets the library catalog URL name maximum length message.
        /// </summary>
        /// <value>
        /// The library catalog URL name maximum length message.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string LibraryCatalogUrlNameMaxLengthMessage => GetResource(TextResourceKeys.LibraryCatalogUrlNameMaxLengthMessage);

        /// <summary>
        /// Gets the library catalog URL maximum length message.
        /// </summary>
        /// <value>
        /// The library catalog URL maximum length message.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string LibraryCatalogUrlMaxLengthMessage => GetResource(TextResourceKeys.LibraryCatalogUrlMaxLengthMessage);

        /// <summary>
        /// Gets the library catalog empty URL message.
        /// </summary>
        /// <value>
        /// The library catalog empty URL message.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string LibraryCatalogEmptyUrlMessage => GetResource(TextResourceKeys.LibraryCatalogEmptyUrlMessage);

        /// <summary>
        /// Gets the library catalog issue year validation message.
        /// </summary>
        /// <value>
        /// The library catalog issue year validation message.
        /// </value>
        public static string LibraryCatalogIssueYearValidationMessage => GetResource(TextResourceKeys.LibraryCatalogIssueYearValidationMessage);

        /// <summary>
        /// Gets the library catalog law area.
        /// </summary>
        /// <value>
        /// The library catalog law area.
        /// </value>
        public static string LibraryCatalogLawArea => GetResource(TextResourceKeys.LibraryCatalogLawArea);

        /// <summary>
        /// Gets the library catalog remark.
        /// </summary>
        /// <value>
        /// The library catalog remark.
        /// </value>
        public static string LibraryCatalogRemark => GetResource(TextResourceKeys.LibraryCatalogRemark);

        /// <summary>
        /// Gets the library catalog author alternative text.
        /// </summary>
        /// <value>
        /// The library catalog author alternative text.
        /// </value>
        public static string LibraryCatalogAuthorAlternativeText => GetResource(TextResourceKeys.LibraryCatalogAuthorAlternativeText);

        /// <summary>
        /// Gets the library catalog issue year alternative text.
        /// </summary>
        /// <value>
        /// The library catalog issue year alternative text.
        /// </value>
        public static string LibraryCatalogIssueYearAlternativeText => GetResource(TextResourceKeys.LibraryCatalogIssueYearAlternativeText);

        /// <summary>
        /// Gets the library catalog isbn alternative text.
        /// </summary>
        /// <value>
        /// The library catalog isbn alternative text.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string LibraryCatalogIsbnAlternativeText => GetResource(TextResourceKeys.LibraryCatalogIsbnAlternativeText);

        /// <summary>
        /// Gets the library catalog publisher alternative text.
        /// </summary>
        /// <value>
        /// The library catalog publisher alternative text.
        /// </value>
        public static string LibraryCatalogPublisherAlternativeText => GetResource(TextResourceKeys.LibraryCatalogPublisherAlternativeText);

        /// <summary>
        /// Gets the library catalog publication date alternative text.
        /// </summary>
        /// <value>
        /// The library catalog publication date alternative text.
        /// </value>
        public static string LibraryCatalogPublicationDateAlternativeText => GetResource(TextResourceKeys.LibraryCatalogPublicationDateAlternativeText);

        /// <summary>
        /// Gets the admin digibieb show in.
        /// </summary>
        /// <value>
        /// The admin digibieb show in.
        /// </value>
        public static string AdminDigibiebShowIn => GetResource(TextResourceKeys.AdminDigibiebShowIn);

        /// <summary>
        /// Gets the admin digibieb sub site selection.
        /// </summary>
        /// <value>
        /// The admin digibieb sub site selection.
        /// </value>
        public static string AdminDigibiebSubSiteSelection => GetResource(TextResourceKeys.AdminDigibiebSubSiteSelection);


        /// <summary>
        /// Gets the admin digibieb license extend message.
        /// </summary>
        /// <value>
        /// The admin digibieb license extend message.
        /// </value>
        public static string AdminDigibiebLicenseExtendMessage => GetResource(TextResourceKeys.AdminDigibiebLicenseExtendMessage);

        /// <summary>
        /// Gets the library catalog number of pages alternative text.
        /// </summary>
        /// <value>
        /// The library catalog number of pages alternative text.
        /// </value>
        public static string LibraryCatalogNumberOfPagesAlternativeText => GetResource(TextResourceKeys.LibraryCatalogNumberOfPagesAlternativeText);
        /// <summary>
        /// Gets the library catalog remark alternative text.
        /// </summary>
        /// <value>
        /// The library catalog remark alternative text.
        /// </value>
        public static string LibraryCatalogRemarkAlternativeText => GetResource(TextResourceKeys.LibraryCatalogRemarkAlternativeText);

        /// <summary>
        /// Gets the library catalog type alternative text.
        /// </summary>
        /// <value>
        /// The library catalog type alternative text.
        /// </value>
        public static string LibraryCatalogTypeAlternativeText => GetResource(TextResourceKeys.LibraryCatalogTypeAlternativeText);

        /// <summary>
        /// Gets the library catalog duplicate author validation message.
        /// </summary>
        /// <value>
        /// The library catalog duplicate author validation message.
        /// </value>
        public static string LibraryCatalogDuplicateAuthorValidationMessage => GetResource(TextResourceKeys.LibraryCatalogDuplicateAuthorValidationMessage);

        /// <summary>
        /// Gets the library catalog duplicate keyword validation message.
        /// </summary>
        /// <value>
        /// The library catalog duplicate keyword validation message.
        /// </value>
        public static string LibraryCatalogDuplicateKeywordValidationMessage => GetResource(TextResourceKeys.LibraryCatalogDuplicateKeywordValidationMessage);

        /// <summary>
        /// Gets the automatic complete report total keystrokes saved title.
        /// </summary>
        /// <value>
        /// The automatic complete report total keystrokes saved title.
        /// </value>
        public static string AutoCompleteReportTotalKeystrokesSavedTitle => GetResource(TextResourceKeys.AutoCompleteReportTotalKeystrokesSavedTitle);

        /// <summary>
        /// Gets the admin company detail sap identifier required message.
        /// </summary>
        /// <value>
        /// The admin company detail sap identifier required message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string AdminCompanyDetailSapIdRequiredMessage => GetResource(TextResourceKeys.AdminCompanyDetailSapIdRequiredMessage);

        /// <summary>
        /// Gets the NPS feedback text.
        /// </summary>
        /// <value>
        /// The NPS feedback text.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackText => GetResource(TextResourceKeys.NpsFeedbackText);

        /// <summary>
        /// Gets the admin company detail option is allow reporting to publisher bju.
        /// </summary>
        /// <value>
        /// The admin company detail option is allow reporting to publisher bju.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        public static string AdminCompanyDetailOptionIsAllowReportingToPublisherBju => GetResource(TextResourceKeys.AdminCompanyDetailOptionIsAllowReportingToPublisherBju);

        /// <summary>
        /// Gets the library catalog minimum character for autocomplete message.
        /// </summary>
        /// <value>
        /// The library catalog minimum character for autocomplete message.
        /// </value>
        public static string LibraryCatalogMinimumCharacterForAutoCompleteMessage => GetResource(TextResourceKeys.LibraryCatalogMinimumCharacterForAutoCompleteMessage);

        /// <summary>
        /// Gets the source text.
        /// </summary>
        /// <value>
        /// The source text.
        /// </value>
        public static string SourceText => GetResource(TextResourceKeys.SourceText);

        /// <summary>
        /// Gets the library catalog search label.
        /// </summary>
        /// <value>
        /// The library catalog search label.
        /// </value>
        public static string LibraryCatalogSearchLabel => GetResource(TextResourceKeys.LibraryCatalogSearchLabel);

        /// <summary>
        /// Gets the library catalog search placeholder text.
        /// </summary>
        /// <value>
        /// The library catalog search placeholder text.
        /// </value>
        public static string LibraryCatalogSearchPlaceholderText => GetResource(TextResourceKeys.LibraryCatalogSearchPlaceholderText);

        /// <summary>
        /// Gets the library catalog search metadata button text.
        /// </summary>
        /// <value>
        /// The library catalog search metadata button text.
        /// </value>
        public static string LibraryCatalogSearchMetadataButtonText => GetResource(TextResourceKeys.LibraryCatalogSearchMetadataButtonText);

        /// <summary>
        /// Gets the library catalog search with invalid isbn message.
        /// </summary>
        /// <value>
        /// The library catalog search with invalid isbn message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string LibraryCatalogSearchWithInvalidIsbnMessage => GetResource(TextResourceKeys.LibraryCatalogSearchWithInvalidIsbnMessage);

        /// <summary>
        /// Gets the library catalog search data not found message.
        /// </summary>
        /// <value>
        /// The library catalog search data not found message.
        /// </value>
        public static string LibraryCatalogSearchDataNotFoundMessage => GetResource(TextResourceKeys.LibraryCatalogSearchDataNotFoundMessage);

        /// <summary>
        /// Gets the solr search syntax error message.
        /// </summary>
        /// <value>
        /// The solr search syntax error message.
        /// </value>
        public static string SolrSearchSyntaxErrorMessage => GetResource(TextResourceKeys.SolrSearchSyntaxErrorMessage);

        /// <summary>
        /// Gets the admin library book manage collection access.
        /// </summary>
        /// <value>
        /// The admin library book manage collection access.
        /// </value>
        public static string AdminLibraryBookManageCollectionAccess => GetResource(TextResourceKeys.AdminLibraryBookManageCollectionAccess);

        /// <summary>
        /// Gets the admin library book collection access.
        /// </summary>
        /// <value>
        /// The admin library book collection access.
        /// </value>
        public static string AdminLibraryBookCollectionAccess => GetResource(TextResourceKeys.AdminLibraryBookCollectionAccess);

        /// <summary>
        /// Gets the admin library book collection not exist message.
        /// </summary>
        /// <value>
        /// The admin library book collection not exist message.
        /// </value>
        public static string AdminLibraryBookCollectionNotExistMessage => GetResource(TextResourceKeys.AdminLibraryBookCollectionNotExistMessage);

        /// <summary>
        /// Gets the admin library book access collection.
        /// </summary>
        /// <value>
        /// The admin library book access collection.
        /// </value>
        public static string AdminLibraryBookAccessCollection => GetResource(TextResourceKeys.AdminLibraryBookAccessCollection);

        /// <summary>
        /// Gets the admin library collection publisher select.
        /// </summary>
        /// <value>
        /// The admin library collection publisher select.
        /// </value>
        public static string AdminLibraryCollectionPublisherSelect => GetResource(TextResourceKeys.AdminLibraryCollectionPublisherSelect);

        /// <summary>
        /// Gets the general report title.
        /// </summary>
        /// <value>
        /// The general report title.
        /// </value>
        public static string GeneralReportTitle => GetResource(TextResourceKeys.GeneralReportTitle);

        /// <summary>
        /// Gets the general report event identifier filter header text.
        /// </summary>
        /// <value>
        /// The general report event identifier filter header text.
        /// </value>
        public static string GeneralReportEventIdFilterHeaderText => GetResource(TextResourceKeys.GeneralReportEventIdFilterHeaderText);

        /// <summary>
        /// Gets the general report filters description.
        /// </summary>
        /// <value>
        /// The general report filters description.
        /// </value>
        public static string GeneralReportFiltersDescription => GetResource(TextResourceKeys.GeneralReportFiltersDescription);

        /// <summary>
        /// Gets the event identifier text.
        /// </summary>
        /// <value>
        /// The event identifier text.
        /// </value>
        public static string EventIdText => GetResource(TextResourceKeys.EventIdText);

        /// <summary>
        /// Gets the search type identifier text.
        /// </summary>
        /// <value>
        /// The search type identifier text.
        /// </value>
        public static string SearchTypeIdText => GetResource(TextResourceKeys.SearchTypeIdText);

        /// <summary>
        /// Gets the save alert newsletter message.
        /// </summary>
        /// <value>
        /// The save alert newsletter message.
        /// </value>
        public static string SaveAlertNewsletterMessage => GetResource(TextResourceKeys.SaveAlertNewsletterMessage);

        /// <summary>
        /// Gets the name of the library catalog export report.
        /// </summary>
        /// <value>
        /// The name of the library catalog export report.
        /// </value>
        public static string LibraryCatalogExportReportName => GetResource(TextResourceKeys.LibraryCatalogExportReportName);

        /// <summary>
        /// Gets the library catalog export.
        /// </summary>
        /// <value>
        /// The library catalog export.
        /// </value>
        public static string LibraryCatalogExport => GetResource(TextResourceKeys.LibraryCatalogExport);

        /// <summary>
        /// Gets the general report description.
        /// </summary>
        /// <value>
        /// The general report description.
        /// </value>
        public static string GeneralReportDescription => GetResource(TextResourceKeys.GeneralReportDescription);

        /// <summary>
        /// Gets the catalog plural.
        /// </summary>
        /// <value>
        /// The catalog plural.
        /// </value>
        public static string CatalogPlural => GetResource(TextResourceKeys.CatalogPlural);

        /// <summary>
        /// Gets the library catalog export success message.
        /// </summary>
        /// <value>
        /// The library catalog export success message.
        /// </value>
        public static string LibraryCatalogExportSuccessMessage => GetResource(TextResourceKeys.LibraryCatalogExportSuccessMessage);

        /// <summary>
        /// Gets the library credit balance amount.
        /// </summary>
        /// <value>
        /// The library credit balance amount.
        /// </value>
        public static string LibraryCreditBalanceAmount => GetResource(TextResourceKeys.LibraryCreditBalanceAmount);

        /// <summary>
        /// Gets the library credit total amount.
        /// </summary>
        /// <value>
        /// The library credit total amount.
        /// </value>
        public static string LibraryCreditTotalAmount => GetResource(TextResourceKeys.LibraryCreditTotalAmount);

        /// <summary>
        /// Gets the website text.
        /// </summary>
        /// <value>
        /// The website text.
        /// </value>
        public static string WebsiteText => GetResource(TextResourceKeys.WebsiteText);

        /// <summary>
        /// Gets the logging text.
        /// </summary>
        /// <value>
        /// The logging text.
        /// </value>
        public static string LoggingText => GetResource(TextResourceKeys.LoggingText);

        /// <summary>
        /// Gets the library catalog export data not found message.
        /// </summary>
        /// <value>
        /// The library catalog export data not found message.
        /// </value>
        public static string LibraryCatalogExportDataNotFoundMessage => GetResource(TextResourceKeys.LibraryCatalogExportDataNotFoundMessage);

        #endregion
    }
}