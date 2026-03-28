using LI.Resources.Localization;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Resources
{
    public static partial class TextResources
    {
        #region Properties

        /// <summary>
        /// Gets the library catalog place title.
        /// </summary>
        /// <value>
        /// The library catalog place title.
        /// </value>
        public static string LibraryCatalogPlaceTitle => GetResource(TextResourceKeys.LibraryCatalogPlaceTitle);

        /// <summary>
        /// Gets the library catalog viewer header.
        /// </summary>
        /// <value>
        /// The library catalog viewer header.
        /// </value>
        public static string LibraryCatalogViewerHeader => GetResource(TextResourceKeys.LibraryCatalogViewerHeader);

        /// <summary>
        /// Gets the admin library collection access license extend message.
        /// </summary>
        /// <value>
        /// The admin library collection access license extend message.
        /// </value>
        public static string AdminLibraryCollectionAccessLicenseExtendMessage => GetResource(TextResourceKeys.AdminLibraryCollectionAccessLicenseExtendMessage);

        /// <summary>
        /// Gets the company detail option allow automatic login token.
        /// </summary>
        /// <value>
        /// The company detail option allow automatic login token.
        /// </value>
        public static string CompanyDetailOptionAllowAutoLogOnToken => GetResource(TextResourceKeys.CompanyDetailOptionAllowAutoLoginToken);

        /// <summary>
        /// Gets the admin user detail allow generate automatic login token API.
        /// </summary>
        /// <value>
        /// The admin user detail allow generate automatic login token API.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string AdminUserDetailAllowGenerateAutoLoginTokenApi => GetResource(TextResourceKeys.AdminUserDetailAllowGenerateAutoLoginTokenApi);

        /// <summary>
        /// Gets the admin user detail allow automatic creation account API.
        /// </summary>
        /// <value>
        /// The admin user detail allow automatic creation account API.
        /// </value>
        public static string AdminUserDetailAllowAutoCreationAccountApi => GetResource(TextResourceKeys.AdminUserDetailAllowAutoCreationAccountApi);

        /// <summary>
        /// Gets the automatic login invalid request main message.
        /// </summary>
        /// <value>
        /// The automatic login invalid request main message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string AutoLoginInvalidRequestMainMessage => GetResource(TextResourceKeys.AutoLoginInvalidRequestMainMessage);

        /// <summary>
        /// Gets the automatic login invalid request detail message.
        /// </summary>
        /// <value>
        /// The automatic login invalid request detail message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string AutoLoginInvalidRequestDetailMessage => GetResource(TextResourceKeys.AutoLoginInvalidRequestDetailMessage);

        /// <summary>
        /// Gets the automatic login invalid token main message.
        /// </summary>
        /// <value>
        /// The automatic login invalid token main message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string AutoLoginInvalidTokenMainMessage => GetResource(TextResourceKeys.AutoLoginInvalidTokenMainMessage);

        /// <summary>
        /// Gets the automatic login invalid token detail message.
        /// </summary>
        /// <value>
        /// The automatic login invalid token detail message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string AutoLoginInvalidTokenDetailMessage => GetResource(TextResourceKeys.AutoLoginInvalidTokenDetailMessage);

        /// <summary>
        /// Gets the automatic login token expired main message.
        /// </summary>
        /// <value>
        /// The automatic login token expired main message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string AutoLoginTokenExpiredMainMessage => GetResource(TextResourceKeys.AutoLoginTokenExpiredMainMessage);

        /// <summary>
        /// Gets the automatic login token expired detail message.
        /// </summary>
        /// <value>
        /// The automatic login token expired detail message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string AutoLoginTokenExpiredDetailMessage => GetResource(TextResourceKeys.AutoLoginTokenExpiredDetailMessage);

        /// <summary>
        /// Gets the automatic login invalid target URL main message.
        /// </summary>
        /// <value>
        /// The automatic login invalid target URL main message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AutoLoginInvalidTargetUrlMainMessage => GetResource(TextResourceKeys.AutoLoginInvalidTargetUrlMainMessage);

        /// <summary>
        /// Gets the automatic login invalid target URL detail message.
        /// </summary>
        /// <value>
        /// The automatic login invalid target URL detail message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AutoLoginInvalidTargetUrlDetailMessage => GetResource(TextResourceKeys.AutoLoginInvalidTargetUrlDetailMessage);

        /// <summary>
        /// Gets the unauthorized automatic login main message.
        /// </summary>
        /// <value>
        /// The unauthorized automatic login main message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string UnauthorizedAutoLoginMainMessage => GetResource(TextResourceKeys.UnauthorizedAutoLoginMainMessage);

        /// <summary>
        /// Gets the unauthorized automatic login detail message.
        /// </summary>
        /// <value>
        /// The unauthorized automatic login detail message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string UnauthorizedAutoLoginDetailMessage => GetResource(TextResourceKeys.UnauthorizedAutoLoginDetailMessage);

        /// <summary>
        /// Gets the juridisch economisch lexicon.
        /// </summary>
        /// <value>
        /// The juridisch economisch lexicon.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Juridisch")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Economisch")]
        public static string JuridischEconomischLexicon => GetResource(TextResourceKeys.JuridischEconomischLexicon);

        /// <summary>
        /// Gets the juridisch economisch lexicon term.
        /// </summary>
        /// <value>
        /// The juridisch economisch lexicon term.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Juridisch")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Economisch")]
        public static string JuridischEconomischLexiconTerm => GetResource(TextResourceKeys.JuridischEconomischLexiconTerm);

        /// <summary>
        /// Gets the juridisch economisch lexicon tool tip add search text.
        /// </summary>
        /// <value>
        /// The juridisch economisch lexicon tool tip add search text.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Juridisch")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Economisch")]
        public static string JuridischEconomischLexiconToolTipAddSearchText => GetResource(TextResourceKeys.JuridischEconomischLexiconToolTipAddSearchText);


        /// <summary>
        /// Gets the juridisch economisch lexicon external product link text
        /// </summary>
        /// <value>
        /// The juridisch economisch lexicon  external product link text.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Juridisch")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Economisch")]
        public static string JuridischEconomischLexiconExternalProductLinkText => GetResource(TextResourceKeys.JuridischEconomischLexiconExternalProductLinkText);

        /// <summary>
        /// Gets the document open document not available message.
        /// </summary>
        /// <value>
        /// The document open document not available message.
        /// </value>
        public static string DocumentOpenDocumentNotAvailableMessage => GetResource(TextResourceKeys.DocumentOpenDocumentNotAvailableMessage);

        /// <summary>
        /// Gets the document technical error message.
        /// </summary>
        /// <value>
        /// The document technical error message.
        /// </value>
        public static string DocumentTechnicalErrorMessage => GetResource(TextResourceKeys.DocumentTechnicalErrorMessage);

        /// <summary>
        /// Gets the newsletter edition.
        /// </summary>
        /// <value>
        /// The newsletter edition.
        /// </value>
        public static string NewsletterEdition => GetResource(TextResourceKeys.NewsletterEdition);

        /// <summary>
        /// Gets the name of the no department.
        /// </summary>
        /// <value>
        /// The name of the no department.
        /// </value>
        public static string NoDepartmentName => GetResource(TextResourceKeys.NoDepartmentName);

        /// <summary>
        /// Gets the user profile show library catalog widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show library catalog widget on PHP.
        /// </value>
        public static string UserProfileShowLibraryCatalogWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowLibraryCatalogWidgetOnPhp);

        /// <summary>
        /// Gets the personal homepage library catalog widget no data found message.
        /// </summary>
        /// <value>
        /// The personal homepage library catalog widget no data found message.
        /// </value>
        public static string PersonalHomepageLibraryCatalogWidgetNoDataFoundMessage => GetResource(TextResourceKeys.PersonalHomepageLibraryCatalogWidgetNoDataFoundMessage);

        /// <summary>
        /// Gets the help center search placeholder.
        /// </summary>
        /// <value>
        /// The help center search placeholder.
        /// </value>
        public static string HelpCenterSearchPlaceholder => GetResource(TextResourceKeys.HelpCenterSearchPlaceholder);

        /// <summary>
        /// Gets the transaction information.
        /// </summary>
        /// <value>
        /// The transaction information.
        /// </value>
        public static string TransactionInformation => GetResource(TextResourceKeys.TransactionInformation);

        /// <summary>
        /// Gets the transaction.
        /// </summary>
        /// <value>
        /// The transaction.
        /// </value>
        public static string Transaction => GetResource(TextResourceKeys.Transaction);

        /// <summary>
        /// Gets the parent transaction.
        /// </summary>
        /// <value>
        /// The parent transaction.
        /// </value>
        public static string ParentTransaction => GetResource(TextResourceKeys.ParentTransaction);

        /// <summary>
        /// Gets the duration millisecond.
        /// </summary>
        /// <value>
        /// The duration millisecond.
        /// </value>
        public static string DurationMillisecond => GetResource(TextResourceKeys.DurationMillisecond);

        /// <summary>
        /// Gets the search multiview show.
        /// </summary>
        /// <value>
        /// The search multiview show.
        /// </value>
        public static string SearchMultiviewShow => GetResource(TextResourceKeys.SearchMultiviewShow);

        /// <summary>
        /// Gets the search multiview hide.
        /// </summary>
        /// <value>
        /// The search multiview hide.
        /// </value>
        public static string SearchMultiviewHide => GetResource(TextResourceKeys.SearchMultiviewHide);

        /// <summary>
        /// Gets the library catalog depot title.
        /// </summary>
        /// <value>
        /// The library catalog depot title.
        /// </value>
        public static string LibraryCatalogDepotTitle => GetResource(TextResourceKeys.LibraryCatalogDepotTitle);

        /// <summary>
        /// Gets the comprehensive search thesaurus.
        /// </summary>
        /// <value>
        /// The comprehensive search thesaurus.
        /// </value>
        public static string ComprehensiveSearchThesaurus => GetResource(TextResourceKeys.ComprehensiveSearchThesaurus);

        /// <summary>
        /// Gets the comprehensive search with thesaurus.
        /// </summary>
        /// <value>
        /// The comprehensive search with thesaurus.
        /// </value>
        public static string ComprehensiveSearchWithThesaurus => GetResource(TextResourceKeys.ComprehensiveSearchWithThesaurus);

        /// <summary>
        /// Gets the comprehensive search with boolean and wildcard.
        /// </summary>
        /// <value>
        /// The comprehensive search with boolean and wildcard.
        /// </value>
        public static string ComprehensiveSearchWithBooleanAndWildcard => GetResource(TextResourceKeys.ComprehensiveSearchWithBooleanAndWildcard);

        /// <summary>
        /// Gets the comprehensive search boolean or wildcard message.
        /// </summary>
        /// <value>
        /// The comprehensive search boolean or wildcard message.
        /// </value>
        public static string ComprehensiveSearchBooleanOrWildcardMessage => GetResource(TextResourceKeys.ComprehensiveSearchBooleanOrWildcardMessage);

        /// <summary>
        /// Gets the search result boolean wildcard incorrect syntax.
        /// </summary>
        /// <value>
        /// The search result boolean wildcard incorrect syntax.
        /// </value>
        public static string SearchResultBooleanWildcardIncorrectSyntax => GetResource(TextResourceKeys.SearchResultBooleanWildcardIncorrectSyntax);

        /// <summary>
        /// Gets the search result boolean wildcard invalid multiple wildcard.
        /// </summary>
        /// <value>
        /// The search result boolean wildcard invalid multiple wildcard.
        /// </value>
        public static string SearchResultBooleanWildcardInvalidMultipleWildcard => GetResource(TextResourceKeys.SearchResultBooleanWildcardInvalidMultipleWildcard);

        /// <summary>
        /// Gets the search result boolean wildcard invalid not text.
        /// </summary>
        /// <value>
        /// The search result boolean wildcard invalid not text.
        /// </value>
        public static string SearchResultBooleanWildcardInvalidNotText => GetResource(TextResourceKeys.SearchResultBooleanWildcardInvalidNotText);

        /// <summary>
        /// Gets the search result boolean wildcard invalid operator.
        /// </summary>
        /// <value>
        /// The search result boolean wildcard invalid operator.
        /// </value>
        public static string SearchResultBooleanWildcardInvalidOperator => GetResource(TextResourceKeys.SearchResultBooleanWildcardInvalidOperator);

        /// <summary>
        /// Gets the search result boolean wildcard invalid phrase text.
        /// </summary>
        /// <value>
        /// The search result boolean wildcard invalid phrase text.
        /// </value>
        public static string SearchResultBooleanWildcardInvalidPhraseText => GetResource(TextResourceKeys.SearchResultBooleanWildcardInvalidPhraseText);

        /// <summary>
        /// Gets the help center minimum character for autocomplete message.
        /// </summary>
        /// <value>
        /// The help center minimum character for autocomplete message.
        /// </value>
        public static string HelpCenterMinimumCharacterForAutoCompleteMessage => GetResource(TextResourceKeys.HelpCenterMinimumCharacterForAutoCompleteMessage);

        /// <summary>
        /// Gets the searching message.
        /// </summary>
        /// <value>
        /// The searching message.
        /// </value>
        public static string SearchingMessage => GetResource(TextResourceKeys.SearchingMessage);

        /// <summary>
        /// Gets the library catalog isbn label.
        /// </summary>
        /// <value>
        /// The library catalog isbn label.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string LibraryCatalogIsbnLabel => GetResource(TextResourceKeys.LibraryCatalogIsbnLabel);

        /// <summary>
        /// Gets the remember email address.
        /// </summary>
        /// <value>
        /// The remember email address.
        /// </value>
        public static string RememberEmailAddress => GetResource(TextResourceKeys.RememberEmailAddress);

        /// <summary>
        /// Gets the search result view all grouped documents.
        /// </summary>
        /// <value>
        /// The search result view all grouped documents.
        /// </value>
        public static string SearchResultViewAllGroupedDocuments => GetResource(TextResourceKeys.SearchResultViewAllGroupedDocuments);

        /// <summary>
        /// Gets the company detail option allow check in for user.
        /// </summary>
        /// <value>
        /// The company detail option allow check in for user.
        /// </value>
        public static string CompanyDetailOptionAllowCheckInForUser => GetResource(TextResourceKeys.CompanyDetailOptionAllowCheckInForUser);

        /// <summary>
        /// Gets the company detail option automatic fill book code.
        /// </summary>
        /// <value>
        /// The company detail option automatic fill book code.
        /// </value>
        public static string CompanyDetailOptionAutoFillBookCode => GetResource(TextResourceKeys.CompanyDetailOptionAutoFillBookCode);

        /// <summary>
        /// Gets the company detail restrict multiple login sessions.
        /// </summary>
        /// <value>
        /// The company detail restrict multiple login sessions.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string CompanyDetailRestrictMultipleLoginSessions => GetResource(TextResourceKeys.CompanyDetailRestrictMultipleLoginSessions);

        /// <summary>
        /// Gets the admin company detail start value for book code message.
        /// </summary>
        /// <value>
        /// The admin company detail start value for book code message.
        /// </value>
        public static string AdminCompanyDetailStartValueForBookCodeMessage => GetResource(TextResourceKeys.AdminCompanyDetailStartValueForBookCodeMessage);

        /// <summary>
        /// Gets the book code start value placeholder.
        /// </summary>
        /// <value>
        /// The book code start value placeholder.
        /// </value>
        public static string BookCodeStartValuePlaceholder => GetResource(TextResourceKeys.BookCodeStartValuePlaceholder);

        /// <summary>
        /// Gets the no bookmark found.
        /// </summary>
        /// <value>
        /// The no bookmark found.
        /// </value>
        public static string NoBookmarkFound => GetResource(TextResourceKeys.NoBookmarkFound);

        /// <summary>
        /// Gets the administrator catalog not allowed to check in message.
        /// </summary>
        /// <value>
        /// The administrator catalog not allowed to check in message.
        /// </value>
        public static string AdministratorCatalogNotAllowedToCheckInMessage => GetResource(TextResourceKeys.AdministratorCatalogNotAllowedToCheckInMessage);

        /// <summary>
        /// Gets the administrator catalog not allowed to check out message.
        /// </summary>
        /// <value>
        /// The administrator catalog not allowed to check out message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        public static string AdministratorCatalogNotAllowedToCheckOutMessage => GetResource(TextResourceKeys.AdministratorCatalogNotAllowedToCheckOutMessage);

        /// <summary>
        /// Gets the search profile advance search with boolean wildcard search message.
        /// </summary>
        /// <value>
        /// The search profile advance search with boolean wildcard search message.
        /// </value>
        public static string SearchProfileAdvanceSearchWithBooleanWildcardSearchMessage => GetResource(TextResourceKeys.SearchProfileAdvanceSearchWithBooleanWildcardSearchMessage);

        /// <summary>
        /// Gets the personal homepage library catalog widget.
        /// </summary>
        /// <value>
        /// The personal homepage library catalog widget.
        /// </value>
        public static string PersonalHomepageLibraryCatalogWidget => GetResource(TextResourceKeys.PersonalHomepageLibraryCatalogWidget);

        /// <summary>
        /// Gets the dossiers maximum limit reached message.
        /// </summary>
        /// <value>
        /// The dossiers maximum limit reached message.
        /// </value>
        public static string DossiersMaximumLimitReachedMessage => GetResource(TextResourceKeys.DossiersMaximumLimitReachedMessage);

        /// <summary>
        /// Gets the admin edit text.
        /// </summary>
        /// <value>
        /// The admin edit text.
        /// </value>
        public static string AdminEditText => GetResource(TextResourceKeys.AdminEditText);

        /// <summary>
        /// Nps feedback campaign step
        /// </summary>        
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignStep => GetResource(TextResourceKeys.NpsFeedbackCampaignStep);

        /// <summary>
        /// Nps feedback campaign step unlikely text
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignUnlikeText => GetResource(TextResourceKeys.NpsFeedbackCampaignUnlikeText);

        /// <summary>
        /// Nps feedback campaign likely text
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignLikeText => GetResource(TextResourceKeys.NpsFeedbackCampaignLikeText);

        /// <summary>
        /// Nps feedback campaign suggestion
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignSuggestion => GetResource(TextResourceKeys.NpsFeedbackCampaignSuggestion);

        /// <summary>
        /// Nps feedback campaign suggestion button text
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignSuggestionButtonText => GetResource(TextResourceKeys.NpsFeedbackCampaignSuggestionButtonText);

        /// <summary>
        /// Nps feedback campaign contact info suggestion button text
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignContactInfoButtonText => GetResource(TextResourceKeys.NpsFeedbackCampaignContactInfoButtonText);

        /// <summary>
        /// Nps feedback campaign contact info
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignContactInfo => GetResource(TextResourceKeys.NpsFeedbackCampaignContactInfo);

        /// <summary>
        /// Nps feedback campaign success button text
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignSuccessButtonText => GetResource(TextResourceKeys.NpsFeedbackCampaignSuccessButtonText);

        /// <summary>
        /// Nps feedback campaign success
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static string NpsFeedbackCampaignSuccess => GetResource(TextResourceKeys.NpsFeedbackCampaignSuccess);

        /// <summary>
        /// Gets the sap identifier sold to.
        /// </summary>
        /// <value>
        /// The sap identifier sold to.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string SapIdSoldTo => GetResource(TextResourceKeys.SapIdSoldTo);

        /// <summary>
        /// Gets the admin company detail invalid sap identifier sold to message.
        /// </summary>
        /// <value>
        /// The admin company detail invalid sap identifier sold to message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string AdminCompanyDetailInvalidSapIdSoldToMessage => GetResource(TextResourceKeys.AdminCompanyDetailInvalidSapIdSoldToMessage);

        /// <summary>
        /// Gets the sales report sap identifier sold to header.
        /// </summary>
        /// <value>
        /// The sales report sap identifier sold to header.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string SalesReportSapIdSoldToHeader => GetResource(TextResourceKeys.SalesReportSapIdSoldToHeader);

        /// <summary>
        /// Gets the search result decaf header.
        /// </summary>
        /// <value>
        /// The search result decaf header.
        /// </value>
        public static string SearchResultDecafHeader => GetResource(TextResourceKeys.SearchResultDecafHeader);

        /// <summary>
        /// Gets the search result preview redirect to in view.
        /// </summary>
        /// <value>
        /// The search result preview redirect to in view.
        /// </value>
        public static string SearchResultPreviewRedirectToInView => GetResource(TextResourceKeys.SearchResultPreviewRedirectToInView);

        /// <summary>
        /// Gets the library book edit page text.
        /// </summary>
        /// <value>
        /// The library book edit page text.
        /// </value>
        public static string LibraryBookEditPageText => GetResource(TextResourceKeys.LibraryBookEditPageText);

        /// <summary>
        /// Gets the library book edit button text.
        /// </summary>
        /// <value>
        /// The library book edit button text.
        /// </value>
        public static string LibraryBookEditButtonText => GetResource(TextResourceKeys.LibraryBookEditButtonText);

        /// <summary>
        /// Gets the library book edit success message.
        /// </summary>
        /// <value>
        /// The library book edit success message.
        /// </value>
        public static string LibraryBookEditSuccessMessage => GetResource(TextResourceKeys.LibraryBookEditSuccessMessage);

        /// <summary>
        /// Gets the library book edit failure message.
        /// </summary>
        /// <value>
        /// The library book edit failure message.
        /// </value>
        public static string LibraryBookEditFailureMessage => GetResource(TextResourceKeys.LibraryBookEditFailureMessage);

        /// <summary>
        /// Gets the library book price label.
        /// </summary>
        /// <value>
        /// The library book price label.
        /// </value>
        public static string LibraryBookPriceLabel => GetResource(TextResourceKeys.LibraryBookPriceLabel);

        /// <summary>
        /// Gets the front end menu reports sales.
        /// </summary>
        /// <value>
        /// The front end menu reports sales.
        /// </value>
        public static string FrontEndMenuReportsSales => GetResource(TextResourceKeys.FrontEndMenuReportsSales);

        /// <summary>
        /// Gets the content of the information panel.
        /// </summary>
        /// <value>
        /// The content of the information panel.
        /// </value>
        public static string InfoPanelContent => GetResource(TextResourceKeys.InfoPanelContent);

        /// <summary>
        /// Gets the information panel text.
        /// </summary>
        /// <value>
        /// The information panel text.
        /// </value>
        public static string InfoPanelText => GetResource(TextResourceKeys.InfoPanelText);

        /// <summary>
        /// Gets the information panel tooltip.
        /// </summary>
        /// <value>
        /// The information panel tooltip.
        /// </value>
        public static string InfoPanelTooltip => GetResource(TextResourceKeys.InfoPanelTooltip);

        /// <summary>
        /// Gets the all content of the information panel.
        /// </summary>
        /// <value>
        /// The content of the information panel.
        /// </value>
        public static string InfoPanelAllContent => GetResource(TextResourceKeys.InfoPanelAllContent);

        /// <summary>
        /// Gets the information panel contact form.
        /// </summary>
        /// <value>
        /// The information panel contact form.
        /// </value>
        public static string InfoPanelContactForm => GetResource(TextResourceKeys.InfoPanelContactForm);

        /// <summary>
        /// Gets the user list deleted customer.
        /// </summary>
        /// <value>
        /// The user list deleted customer.
        /// </value>
        public static string UserListDeletedCustomer => GetResource(TextResourceKeys.UserListDeletedCustomer);

        /// <summary>
        /// Gets the user list deleted on text.
        /// </summary>
        /// <value>
        /// The user list deleted on text.
        /// </value>
        public static string UserListDeletedOnText => GetResource(TextResourceKeys.UserListDeletedOnText);

        /// <summary>
        /// Gets the other publishers.
        /// </summary>
        /// <value>
        /// The other publishers.
        /// </value>
        public static string OtherPublishers => GetResource(TextResourceKeys.OtherPublishers);

        /// <summary>
        /// Gets the source usage report segment section header.
        /// </summary>
        /// <value>
        /// The source usage report segment section header.
        /// </value>
        public static string SourceUsageReportSegmentSectionHeader => GetResource(TextResourceKeys.SourceUsageReportSegmentSectionHeader);

        /// <summary>
        /// Gets the save alert filter confirmation message.
        /// </summary>
        /// <value>
        /// The save alert filter confirmation message.
        /// </value>
        public static string SaveAlertFilterConfirmationMessage => GetResource(TextResourceKeys.SaveAlertFilterConfirmationMessage);

        /// <summary>
        /// Gets the account manager.
        /// </summary>
        /// <value>
        /// The account manager.
        /// </value>
        public static string AccountManager => GetResource(TextResourceKeys.AccountManager);

        /// <summary>
        /// Gets the website tour description information panel.
        /// </summary>
        /// <value>
        /// The website tour description information panel.
        /// </value>
        public static string WebsiteTourDescriptionInfoPanel => GetResource(TextResourceKeys.WebsiteTourDescriptionInfoPanel);

        /// <summary>
        /// Gets the website tour information panel step1.
        /// </summary>
        /// <value>
        /// The website tour information panel step1.
        /// </value>
        public static string WebsiteTourInfoPanelStep1 => GetResource(TextResourceKeys.WebsiteTourInfoPanelStep1);

        /// <summary>
        /// Gets the website tour information panel step2.
        /// </summary>
        /// <value>
        /// The website tour information panel step2.
        /// </value>
        public static string WebsiteTourInfoPanelStep2 => GetResource(TextResourceKeys.WebsiteTourInfoPanelStep2);

        /// <summary>
        /// Gets the website tour information panel step3.
        /// </summary>
        /// <value>
        /// The website tour information panel step3.
        /// </value>
        public static string WebsiteTourInfoPanelStep3 => GetResource(TextResourceKeys.WebsiteTourInfoPanelStep3);

        /// <summary>
        /// Gets the website tour information panel step4.
        /// </summary>
        /// <value>
        /// The website tour information panel step4.
        /// </value>
        public static string WebsiteTourInfoPanelStep4 => GetResource(TextResourceKeys.WebsiteTourInfoPanelStep4);

        /// <summary>
        /// Gets the website tour title information panel.
        /// </summary>
        /// <value>
        /// The website tour title information panel.
        /// </value>
        public static string WebsiteTourTitleInfoPanel => GetResource(TextResourceKeys.WebsiteTourTitleInfoPanel);

        /// <summary>
        /// Gets the catalog search option generic.
        /// </summary>
        /// <value>
        /// The catalog search option generic.
        /// </value>
        public static string CatalogSearchOptionGeneric => GetResource(TextResourceKeys.CatalogSearchOptionGeneric);

        /// <summary>
        /// Gets the catalog search option book code.
        /// </summary>
        /// <value>
        /// The catalog search option book code.
        /// </value>
        public static string CatalogSearchOptionBookCode => GetResource(TextResourceKeys.CatalogSearchOptionBookCode);

        /// <summary>
        /// Gets the secondary search option label.
        /// </summary>
        /// <value>
        /// The secondary search option label.
        /// </value>
        public static string SecondarySearchOptionLabel => GetResource(TextResourceKeys.SecondarySearchOptionLabel);

        /// <summary>
        /// Gets the catalog search option generic placeholder.
        /// </summary>
        /// <value>
        /// The catalog search option generic placeholder.
        /// </value>
        public static string CatalogSearchOptionGenericPlaceholder => GetResource(TextResourceKeys.CatalogSearchOptionGenericPlaceholder);

        /// <summary>
        /// Gets the catalog search option book code placeholder.
        /// </summary>
        /// <value>
        /// The catalog search option book code placeholder.
        /// </value>
        public static string CatalogSearchOptionBookCodePlaceholder => GetResource(TextResourceKeys.CatalogSearchOptionBookCodePlaceholder);

        /// <summary>
        /// Gets the catalog search empty book code message.
        /// </summary>
        /// <value>
        /// The catalog search empty book code message.
        /// </value>
        public static string CatalogSearchEmptyBookCodeMessage => GetResource(TextResourceKeys.CatalogSearchEmptyBookCodeMessage);

        /// <summary>
        /// Gets the sales general report description.
        /// </summary>
        /// <value>
        /// The sales general report description.
        /// </value>
        public static string SalesGeneralReportDescription => GetResource(TextResourceKeys.SalesGeneralReportDescription);

        /// <summary>
        /// Gets the sales report genera information header text.
        /// </summary>
        /// <value>
        /// The sales report genera information header text.
        /// </value>
        public static string SalesReportGeneraInfoHeaderText => GetResource(TextResourceKeys.SalesReportGeneraInfoHeaderText);

        /// <summary>
        /// Gets the company contract start date title.
        /// </summary>
        /// <value>
        /// The company contract start date title.
        /// </value>
        public static string CompanyContractStartDateTitle => GetResource(TextResourceKeys.CompanyContractStartDateTitle);

        /// <summary>
        /// Gets the company contract end date title.
        /// </summary>
        /// <value>
        /// The company contract end date title.
        /// </value>
        public static string CompanyContractEndDateTitle => GetResource(TextResourceKeys.CompanyContractEndDateTitle);

        /// <summary>
        /// Gets the sales report active user title.
        /// </summary>
        /// <value>
        /// The sales report active user title.
        /// </value>
        public static string SalesReportActiveUserTitle => GetResource(TextResourceKeys.SalesReportActiveUserTitle);

        /// <summary>
        /// Gets the sales report sap identifier title.
        /// </summary>
        /// <value>
        /// The sales report sap identifier title.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string SalesReportSapIdTitle => GetResource(TextResourceKeys.SalesReportSapIdTitle);

        /// <summary>
        /// Gets the sales report session request variable title.
        /// </summary>
        /// <value>
        /// The sales report session request variable title.
        /// </value>
        public static string SalesReportSessionRequestVariableTitle => GetResource(TextResourceKeys.SalesReportSessionRequestVariableTitle);

        /// <summary>
        /// Gets the decaf outcome positive.
        /// </summary>
        /// <value>
        /// The decaf outcome positive.
        /// </value>
        public static string DecafOutcomePositive => GetResource(TextResourceKeys.DecafOutcomePositive);

        /// <summary>
        /// Gets the decaf outcome negative.
        /// </summary>
        /// <value>
        /// The decaf outcome negative.
        /// </value>
        public static string DecafOutcomeNegative => GetResource(TextResourceKeys.DecafOutcomeNegative);

        /// <summary>
        /// Gets the decaf outcome neutral.
        /// </summary>
        /// <value>
        /// The decaf outcome neutral.
        /// </value>
        public static string DecafOutcomeNeutral => GetResource(TextResourceKeys.DecafOutcomeNeutral);

        /// <summary>
        /// Gets the unique users visits report chart header text.
        /// </summary>
        /// <value>
        /// The unique users visits report chart header text.
        /// </value>
        public static string UniqueUsersVisitsReportChartHeaderText => GetResource(TextResourceKeys.UniqueUsersVisitsReportChartHeaderText);

        /// <summary>
        /// Gets the front end menu reports company admin.
        /// </summary>
        /// <value>
        /// The front end menu reports company admin.
        /// </value>
        public static string FrontEndMenuReportsCompanyAdmin => GetResource(TextResourceKeys.FrontEndMenuReportsCompanyAdmin);

        /// <summary>
        /// Gets the library alert sorted by.
        /// </summary>
        /// <value>
        /// The library alert sorted by.
        /// </value>
        public static string LibraryAlertSortedBy => GetResource(TextResourceKeys.LibraryAlertSortedBy);

        /// <summary>
        /// Gets the source and catalog edit alert message.
        /// </summary>
        /// <value>
        /// The source and catalog edit alert message.
        /// </value>
        public static string SourceAndCatalogEditAlertMessage => GetResource(TextResourceKeys.SourceAndCatalogEditAlertMessage);

        /// <summary>
        /// Gets the search type source and catalog.
        /// </summary>
        /// <value>
        /// The search type source and catalog.
        /// </value>
        public static string SearchTypeSourceAndCatalog => GetResource(TextResourceKeys.SearchTypeSourceAndCatalog);


        /// <summary>
        /// Gets the publisher wolters kluwer.
        /// </summary>
        /// <value>
        /// The publisher wolters kluwer.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        public static string PublisherWoltersKluwer => GetResource(TextResourceKeys.PublisherWoltersKluwer);

        /// <summary>
        /// Gets the sso user new account failure.
        /// </summary>
        /// <value>
        /// The sso user new account failure.
        /// </value>
        public static string SsoUserNewAccountFailure => GetResource(TextResourceKeys.SsoUserNewAccountFailure);

        /// <summary>
        /// Gets the source usage report source type header.
        /// </summary>
        /// <value>
        /// The source usage report source type header.
        /// </value>
        public static string SourceUsageReportSourceTypeHeader => GetResource(TextResourceKeys.SourceUsageExportReportSourceTypeHeader);

        /// <summary>
        /// Gets the admin fallback setting company select.
        /// </summary>
        /// <value>
        /// The admin fallback setting company select.
        /// </value>
        public static string AdminFallbackSettingCompanySelect => GetResource(TextResourceKeys.AdminFallbackSettingCompanySelect);

        /// <summary>
        /// Gets the alphabetical sorting.
        /// </summary>
        /// <value>
        /// The alphabetical sorting.
        /// </value>
        public static string AlphabeticalSorting => GetResource(TextResourceKeys.AlphabeticalSorting);

        /// <summary>
        /// Gets the remove alert from homepage header.
        /// </summary>
        /// <value>
        /// The remove alert from homepage header.
        /// </value>
        public static string RemoveAlertFromHomepageHeader => GetResource(TextResourceKeys.RemoveAlertFromHomepageHeader);

        /// <summary>
        /// Gets the library catalog topic title.
        /// </summary>
        /// <value>
        /// The library catalog topic title.
        /// </value>
        public static string LibraryCatalogTopicTitle => GetResource(TextResourceKeys.LibraryCatalogTopicTitle);

        /// <summary>
        /// Gets the library catalog topic already exist text.
        /// </summary>
        /// <value>
        /// The library catalog topic already exist text.
        /// </value>
        public static string LibraryCatalogTopicAlreadyExistText => GetResource(TextResourceKeys.LibraryCatalogTopicAlreadyExistText);

        /// <summary>
        /// Gets the library catalog topic details.
        /// </summary>
        /// <value>
        /// The library catalog topic details.
        /// </value>
        public static string LibraryCatalogTopicDetails => GetResource(TextResourceKeys.LibraryCatalogTopicDetails);

        /// <summary>
        /// Gets the admin company detail default language.
        /// </summary>
        /// <value>
        /// The admin company detail default language.
        /// </value>
        public static string AdminCompanyDetailDefaultLanguage => GetResource(TextResourceKeys.AdminCompanyDetailDefaultLanguage);

        /// <summary>
        /// Gets the admin company detail language option header.
        /// </summary>
        /// <value>
        /// The admin company detail language option header.
        /// </value>
        public static string AdminCompanyDetailLanguageOptionHeader => GetResource(TextResourceKeys.AdminCompanyDetailLanguageOptionHeader);

        /// <summary>
        /// Gets the admin company detail select language message.
        /// </summary>
        /// <value>
        /// The admin company detail select language message.
        /// </value>
        public static string AdminCompanyDetailSelectLanguageMessage => GetResource(TextResourceKeys.AdminCompanyDetailSelectLanguageMessage);

        /// <summary>
        /// Gets the admin company detail select default language message.
        /// </summary>
        /// <value>
        /// The admin company detail select default language message.
        /// </value>
        public static string AdminCompanyDetailSelectDefaultLanguageMessage => GetResource(TextResourceKeys.AdminCompanyDetailSelectDefaultLanguageMessage);

        /// <summary>
        /// Gets the admin company detail language selection panel.
        /// </summary>
        /// <value>
        /// The admin company detail language selection panel.
        /// </value>
        public static string AdminCompanyDetailLanguageSelectionPanel => GetResource(TextResourceKeys.AdminCompanyDetailLanguageSelectionPanel);

        /// <summary>
        /// Gets the report email domain label.
        /// </summary>
        /// <value>
        /// The report email domain label.
        /// </value>
        public static string ReportEmailDomainLabel => GetResource(TextResourceKeys.ReportEmailDomainLabel);

        /// <summary>
        /// Gets the sharing type public.
        /// </summary>
        /// <value>
        /// The sharing type public.
        /// </value>
        public static string SharingTypePublic => GetResource(TextResourceKeys.SharingTypePublic);

        /// <summary>
        /// Gets the sharing type private text.
        /// </summary>
        /// <value>
        /// The sharing type private text.
        /// </value>
        public static string SharingTypePrivateText => GetResource(TextResourceKeys.SharingTypePrivateText);

        /// <summary>
        /// Gets the li library report title.
        /// </summary>
        /// <value>
        /// The li library report title.
        /// </value>
        public static string LILibraryReportTitle => GetResource(TextResourceKeys.LILibraryReportTitle);

        /// <summary>
        /// Gets the li catalog report title.
        /// </summary>
        /// <value>
        /// The li catalog report title.
        /// </value>
        public static string LICatalogReportTitle => GetResource(TextResourceKeys.LICatalogReportTitle);

        /// <summary>
        /// Gets the sap identifier billing.
        /// </summary>
        /// <value>
        /// The sap identifier billing.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string SapIdBilling => GetResource(TextResourceKeys.SapIdBilling);

        /// <summary>
        /// Gets the sap identifier holding.
        /// </summary>
        /// <value>
        /// The sap identifier holding.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string SapIdHolding => GetResource(TextResourceKeys.SapIdHolding);

        /// <summary>
        /// Gets the admin company detail invalid sap identifier holding message.
        /// </summary>
        /// <value>
        /// The admin company detail invalid sap identifier holding message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string AdminCompanyDetailInvalidSapIdHoldingMessage => GetResource(TextResourceKeys.AdminCompanyDetailInvalidSapIdHoldingMessage);

        /// <summary>
        /// Gets the admin company detail invalid sap identifier billing message.
        /// </summary>
        /// <value>
        /// The admin company detail invalid sap identifier billing message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string AdminCompanyDetailInvalidSapIdBillingMessage => GetResource(TextResourceKeys.AdminCompanyDetailInvalidSapIdBillingMessage);

        /// <summary>
        /// Gets the li library report description.
        /// </summary>
        /// <value>
        /// The li library report description.
        /// </value>
        public static string LILibraryReportDescription => GetResource(TextResourceKeys.LILibraryReportDescription);

        /// <summary>
        /// Gets the li catalog report description.
        /// </summary>
        /// <value>
        /// The li catalog report description.
        /// </value>
        public static string CatalogReportDescription => GetResource(TextResourceKeys.CatalogReportDescription);

        /// <summary>
        /// Gets the li catalog report check in.
        /// </summary>
        /// <value>
        /// The li catalog report check in.
        /// </value>
        public static string CatalogReportCheckIn => GetResource(TextResourceKeys.CatalogReportCheckIn);

        /// <summary>
        /// Gets the li catalog transaction types.
        /// </summary>
        /// <value>
        /// The li catalog transaction types.
        /// </value>
        public static string CatalogTransactionTypes => GetResource(TextResourceKeys.CatalogTransactionTypes);

        /// <summary>
        /// Gets the li catalog report check out.
        /// </summary>
        /// <value>
        /// The li catalog report check out.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        public static string CatalogReportCheckOut => GetResource(TextResourceKeys.CatalogReportCheckOut);

        /// <summary>
        /// Gets the li catalog report check in check out.
        /// </summary>
        /// <value>
        /// The li catalog report check in check out.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        public static string CatalogReportCheckInCheckOut => GetResource(TextResourceKeys.CatalogReportCheckInCheckOut);

        /// <summary>
        /// Gets the li library books usage report title.
        /// </summary>
        /// <value>
        /// The li library books usage report title.
        /// </value>
        public static string LILibraryBooksUsageReportTitle => GetResource(TextResourceKeys.LILibraryBooksUsageReportTitle);

        /// <summary>
        /// Gets the li catalog usage report title.
        /// </summary>
        /// <value>
        /// The li catalog usage report title.
        /// </value>
        public static string CatalogUsageReportTitle => GetResource(TextResourceKeys.CatalogUsageReportTitle);

        /// <summary>
        /// Gets the li catalog check in check out report title.
        /// </summary>
        /// <value>
        /// The li catalog check in check out report title.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CheckOut")]
        public static string CatalogCheckInCheckOutReportTitle => GetResource(TextResourceKeys.CatalogCheckInCheckOutReportTitle);

        /// <summary>
        /// Gets the admin news is upload users.
        /// </summary>
        /// <value>
        /// The admin news is upload users.
        /// </value>
        public static string AdminNewsIsUploadUsers => GetResource(TextResourceKeys.AdminNewsIsUploadUsers);

        /// <summary>
        /// Gets the admin news re upload users.
        /// </summary>
        /// <value>
        /// The admin news re upload users.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Re")]
        public static string AdminNewsReUploadUsers => GetResource(TextResourceKeys.AdminNewsReUploadUsers);

        /// <summary>
        /// Gets the admin news upload file.
        /// </summary>
        /// <value>
        /// The admin news upload file.
        /// </value>
        public static string AdminNewsUploadFile => GetResource(TextResourceKeys.AdminNewsUploadFile);

        /// <summary>
        /// Gets the admin news upload file validation message.
        /// </summary>
        /// <value>
        /// The admin news upload file validation message.
        /// </value>
        public static string AdminNewsUploadFileValidationMessage => GetResource(TextResourceKeys.AdminNewsUploadFileValidationMessage);

        /// <summary>
        /// Gets the sap identifier contact person.
        /// </summary>
        /// <value>
        /// The sap identifier contact person.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string SapIdContactPerson => GetResource(TextResourceKeys.SapIdContactPerson);

        /// <summary>
        /// Gets the sales report sap identifier contact person header.
        /// </summary>
        /// <value>
        /// The sales report sap identifier contact person header.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SapId")]
        public static string SalesReportSapIdContactPersonHeader => GetResource(TextResourceKeys.SalesReportSapIdContactPersonHeader);
        
        /// <summary>
        /// Gets the li library shop purchases report title.
        /// </summary>
        /// <value>
        /// The li library shop purchases report title.
        /// </value>
        public static string ShopPurchasesReportTitle => GetResource(TextResourceKeys.ShopPurchasesReportTitle);

        /// <summary>
        /// Gets the order type overview.
        /// </summary>
        /// <value>
        /// The order type overview.
        /// </value>
        public static string OrderTypeOverview => GetResource(TextResourceKeys.OrderTypeOverview);

        /// <summary>
        /// Gets the order type shopping.
        /// </summary>
        /// <value>
        /// The order type shopping.
        /// </value>
        public static string OrderTypeShopping => GetResource(TextResourceKeys.OrderTypeShopping);

        /// <summary>
        /// Gets the order type shopping credit.
        /// </summary>
        /// <value>
        /// The order type shopping credit.
        /// </value>
        public static string OrderTypeShoppingCredit => GetResource(TextResourceKeys.OrderTypeShoppingCredit);

        /// <summary>
        /// Gets the order type access all in.
        /// </summary>
        /// <value>
        /// The order type access all in.
        /// </value>
        public static string OrderTypeAccessAllIn => GetResource(TextResourceKeys.OrderTypeAccessAllIn);

        /// <summary>
        /// Gets the order type access.
        /// </summary>
        /// <value>
        /// The order type access.
        /// </value>
        public static string OrderTypeAccess => GetResource(TextResourceKeys.OrderTypeAccess);

        /// <summary>
        /// Gets the order type annual package.
        /// </summary>
        /// <value>
        /// The order type annual package.
        /// </value>
        public static string OrderTypeAnnualPackage => GetResource(TextResourceKeys.OrderTypeAnnualPackage);

        /// <summary>
        /// Gets the type of the order.
        /// </summary>
        /// <value>
        /// The type of the order.
        /// </value>
        public static string OrderType => GetResource(TextResourceKeys.OrderType);

        /// <summary>
        /// Gets the admin news download sample file.
        /// </summary>
        /// <value>
        /// The admin news download sample file.
        /// </value>
        public static string AdminNewsDownloadSampleFile => GetResource(TextResourceKeys.AdminNewsDownloadSampleFile);

        /// <summary>
        /// Gets the admin news upload file invalid user message.
        /// </summary>
        /// <value>
        /// The admin news upload file invalid user message.
        /// </value>
        public static string AdminNewsUploadFileInvalidUserMessage => GetResource(TextResourceKeys.AdminNewsUploadFileInvalidUserMessage);

        /// <summary>
        /// Gets the search report search performance header text.
        /// </summary>
        /// <value>
        /// The search report search performance header text.
        /// </value>
        public static string SearchReportSearchPerformanceHeaderText => GetResource(TextResourceKeys.SearchReportSearchPerformanceHeaderText);

        /// <summary>
        /// Gets the subscribe unsubscribe button unsubscribe.
        /// </summary>
        /// <value>
        /// The subscribe unsubscribe button unsubscribe.
        /// </value>
        public static string SubscribeUnsubscribeButtonUnsubscribe => GetResource(TextResourceKeys.SubscribeUnsubscribeButtonUnsubscribe);

        /// <summary>
        /// Gets the search type library.
        /// </summary>
        /// <value>
        /// The search type library.
        /// </value>
        public static string SearchTypeLibrary => GetResource(TextResourceKeys.SearchTypeLibrary);

        /// <summary>
        /// Gets the report export request success.
        /// </summary>
        /// <value>
        /// The report export request success.
        /// </value>
        public static string ReportExportRequestSuccess => GetResource(TextResourceKeys.ReportExportRequestSuccess);

        /// <summary>
        /// Gets the admin news send email information message.
        /// </summary>
        /// <value>
        /// The admin news send email information message.
        /// </value>
        public static string AdminNewsSendEmailInformationMessage => GetResource(TextResourceKeys.AdminNewsSendEmailInformationMessage);

        /// <summary>
        /// Gets the invalid report period select message.
        /// </summary>
        /// <value>
        /// The invalid report period select message.
        /// </value>
        public static string InvalidReportPeriodSelectMessage => GetResource(TextResourceKeys.InvalidReportPeriodSelectMessage);

        /// <summary>
        /// Gets the dossier select multiple.
        /// </summary>
        /// <value>
        /// The dossier select multiple.
        /// </value>
        public static string DossierSelectMultiple => GetResource(TextResourceKeys.DossierSelectMultiple);

        /// <summary>
        /// Gets the alert select multiple.
        /// </summary>
        /// <value>
        /// The alert select multiple.
        /// </value>
        public static string AlertSelectMultiple => GetResource(TextResourceKeys.AlertSelectMultiple);

        /// <summary>
        /// Gets the source select multiple.
        /// </summary>
        /// <value>
        /// The source select multiple.
        /// </value>
        public static string SourceSelectMultiple => GetResource(TextResourceKeys.SourceSelectMultiple);

        /// <summary>
        /// Gets the date placeholder.
        /// </summary>
        /// <value>
        /// The date placeholder.
        /// </value>
        public static string DatePlaceholder => GetResource(TextResourceKeys.DatePlaceholder);

        /// <summary>
        /// Gets the organization telephone.
        /// </summary>
        /// <value>
        /// The organization telephone.
        /// </value>
        public static string OrganizationTelephone => GetResource(TextResourceKeys.OrganizationTelephone);

        /// <summary>
        /// Gets the website tour academic bookshop basic step1.
        /// </summary>
        /// <value>
        /// The website tour academic bookshop basic step1.
        /// </value>
        public static string WebsiteTourAcademicBookshopBasicStep1 => GetResource(TextResourceKeys.WebsiteTourAcademicBookshopBasicStep1);

        /// <summary>
        /// Gets the website tour non academic bookshop validation message.
        /// </summary>
        /// <value>
        /// The website tour non academic bookshop validation message.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "NonAcademic")]
        public static string WebsiteTourNonAcademicBookshopValidationMessage => GetResource(TextResourceKeys.WebsiteTourNonAcademicBookshopValidationMessage);
        
        #endregion
    }
}