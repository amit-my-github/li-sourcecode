using LI.Resources.Localization;

namespace LI.Web.Core.Resources
{
    /// <summary>
    /// Text resources class
    /// </summary>
    public static partial class TextResources
    {
        #region Properties

        /// <summary>
        /// Gets the user satisfaction score report title.
        /// </summary>
        /// <value>
        /// The user satisfaction score report title.
        /// </value>
        public static string UserSatisfactionScoreReportTitle => GetResource(TextResourceKeys.UserSatisfactionScoreReportTitle);

        /// <summary>
        /// Gets the compare with NPS score filter option.
        /// </summary>
        /// <value>
        /// The compare with NPS score filter option.
        /// </value>
        public static string CompareWithNpsScoreFilterOption => GetResource(TextResourceKeys.CompareWithNpsScoreFilterOption);

        /// <summary>
        /// Gets the dossier note success message.
        /// </summary>
        /// <value>
        /// The dossier note success message.
        /// </value>
        public static string DossierNoteCreatedSuccessMessage => GetResource(TextResourceKeys.DossierNoteCreatedSuccessMessage);

        /// <summary>
        /// Gets the dossier note deleted success message.
        /// </summary>
        /// <value>
        /// The dossier note deleted success message.
        /// </value>
        public static string DossierNoteDeletedSuccessMessage => GetResource(TextResourceKeys.DossierNoteDeletedSuccessMessage);

        /// <summary>
        /// Gets the sub dossier renamed success message.
        /// </summary>
        /// <value>
        /// The sub dossier renamed success message.
        /// </value>
        public static string SubDossierRenamedSuccessMessage => GetResource(TextResourceKeys.SubDossierRenamedSuccessMessage);

        /// <summary>
        /// Gets the sub dossier created success message.
        /// </summary>
        /// <value>
        /// The sub dossier created success message.
        /// </value>
        public static string SubDossierCreatedSuccessMessage => GetResource(TextResourceKeys.SubDossierCreatedSuccessMessage);

        /// <summary>
        /// Gets the internal content re-upload old attachment message.
        /// </summary>
        /// <value>
        /// The internal content re-upload old attachment message.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reupload")]
        public static string InternalContentReuploadOldAttachmentMessage => GetResource(TextResourceKeys.InternalContentReuploadOldAttachmentMessage);

        /// <summary>
        /// Gets the internal content unable to perform delete message.
        /// </summary>
        /// <value>
        /// The internal content unable to perform delete message.
        /// </value>
        public static string InternalContentUnableToPerformDeleteMessage => GetResource(TextResourceKeys.InternalContentUnableToPerformDeleteMessage);

        /// <summary>
        /// Gets the internal content incomplete delete operation message.
        /// </summary>
        /// <value>
        /// The internal content incomplete delete operation message.
        /// </value>
        public static string InternalContentIncompleteDeleteOperationMessage => GetResource(TextResourceKeys.InternalContentIncompleteDeleteOperationMessage);

        /// <summary>
        /// Gets the internal content successfully uploaded message.
        /// </summary>
        /// <value>
        /// The internal content successfully uploaded message.
        /// </value>
        public static string InternalContentSuccessfullyUploadedMessage => GetResource(TextResourceKeys.InternalContentSuccessfullyUploadedMessage);

        /// <summary>
        /// Gets the sales report segment title.
        /// </summary>
        /// <value>
        /// The sales report segment title.
        /// </value>
        public static string SalesReportSegmentTitle => GetResource(TextResourceKeys.SalesReportSegmentTitle);

        /// <summary>
        /// Gets the sales report subsegment title.
        /// </summary>
        /// <value>
        /// The sales report subsegment title.
        /// </value>
        public static string SalesReportSubsegmentTitle => GetResource(TextResourceKeys.SalesReportSubsegmentTitle);

        /// <summary>
        /// Gets the sales report contact person title.
        /// </summary>
        /// <value>
        /// The sales report contact person title.
        /// </value>
        public static string SalesReportContactPersonTitle => GetResource(TextResourceKeys.SalesReportContactPersonTitle);

        /// <summary>
        /// Gets the sales report allow all users access to library shop title.
        /// </summary>
        /// <value>
        /// The sales report allow all users access to library shop title.
        /// </value>
        public static string SalesReportAllowAllUsersAccessToLibraryShopTitle => GetResource(TextResourceKeys.SalesReportAllowAllUsersAccessToLibraryShopTitle);

        /// <summary>
        /// Gets the sales report account manager title.
        /// </summary>
        /// <value>
        /// The sales report account manager title.
        /// </value>
        public static string SalesReportAccountManagerTitle => GetResource(TextResourceKeys.SalesReportAccountManagerTitle);

        /// <summary>
        /// Gets the report export schedule option monthly.
        /// </summary>
        /// <value>
        /// The report export schedule option monthly.
        /// </value>
        public static string ReportExportScheduleOptionMonthly => GetResource(TextResourceKeys.ReportExportScheduleOptionMonthly);

        /// <summary>
        /// Gets the report export schedule option weekly.
        /// </summary>
        /// <value>
        /// The report export schedule option weekly.
        /// </value>
        public static string ReportExportScheduleOptionWeekly => GetResource(TextResourceKeys.ReportExportScheduleOptionWeekly);

        /// <summary>
        /// Gets the configure report export text.
        /// </summary>
        /// <value>
        /// The configure report export text.
        /// </value>
        public static string ConfigureReportExportText => GetResource(TextResourceKeys.ConfigureReportExportText);

        /// <summary>
        /// Gets the add schedule title text.
        /// </summary>
        /// <value>
        /// The add schedule title text.
        /// </value>
        public static string AddScheduleTitleText => GetResource(TextResourceKeys.AddScheduleTitleText);

        /// <summary>
        /// Gets the delete report export schedule warning message.
        /// </summary>
        /// <value>
        /// The delete report export schedule warning message.
        /// </value>
        public static string DeleteReportExportScheduleWarningMessage => GetResource(TextResourceKeys.DeleteReportExportScheduleWarningMessage);

        /// <summary>
        /// Gets the schedule type text.
        /// </summary>
        /// <value>
        /// The schedule type text.
        /// </value>
        public static string ScheduleTypeText => GetResource(TextResourceKeys.ScheduleTypeText);

        /// <summary>
        /// Gets the created date text.
        /// </summary>
        /// <value>
        /// The created date text.
        /// </value>
        public static string CreatedDateText => GetResource(TextResourceKeys.CreatedDateText);

        /// <summary>
        /// Gets the last sent on text.
        /// </summary>
        /// <value>
        /// The last sent on text.
        /// </value>
        public static string LastSentOnText => GetResource(TextResourceKeys.LastSentOnText);

        /// <summary>
        /// Gets the criteria text.
        /// </summary>
        /// <value>
        /// The criteria text.
        /// </value>
        public static string CriteriaText => GetResource(TextResourceKeys.CriteriaText);

        /// <summary>
        /// Gets the application type text.
        /// </summary>
        /// <value>
        /// The application type text.
        /// </value>
        public static string ApplicationTypeText => GetResource(TextResourceKeys.ApplicationTypeText);

        /// <summary>
        /// Gets the name required message.
        /// </summary>
        /// <value>
        /// The name required message.
        /// </value>
        public static string NameRequiredMessage => GetResource(TextResourceKeys.NameRequiredMessage);

        /// <summary>
        /// Gets the email address required message.
        /// </summary>
        /// <value>
        /// The email address required message.
        /// </value>
        public static string EmailAddressRequiredMessage => GetResource(TextResourceKeys.EmailAddressRequiredMessage);

        /// <summary>
        /// Gets the schedules text.
        /// </summary>
        /// <value>
        /// The schedules text.
        /// </value>
        public static string SchedulesText => GetResource(TextResourceKeys.SchedulesText);

        /// <summary>
        /// Gets the update schedule text.
        /// </summary>
        /// <value>
        /// The update schedule text.
        /// </value>
        public static string UpdateScheduleText => GetResource(TextResourceKeys.UpdateScheduleText);

        /// <summary>
        /// Gets the report option text.
        /// </summary>
        /// <value>
        /// The report option text.
        /// </value>
        public static string ReportOptionText => GetResource(TextResourceKeys.ReportOptionText);

        /// <summary>
        /// Gets the user profile cancel move to alumni company.
        /// </summary>
        /// <value>
        /// The user profile cancel move to alumni company.
        /// </value>
        public static string UserProfileCancelMoveToAlumniCompany => GetResource(TextResourceKeys.UserProfileCancelMoveToAlumniCompany);

        /// <summary>
        /// Gets the user profile cancel move to alumni company message.
        /// </summary>
        /// <value>
        /// The user profile cancel move to alumni company message.
        /// </value>
        public static string UserProfileCancelMoveToAlumniCompanyMessage => GetResource(TextResourceKeys.UserProfileCancelMoveToAlumniCompanyMessage);

        /// <summary>
        /// Gets the email address placeholder.
        /// </summary>
        /// <value>
        /// The email address placeholder.
        /// </value>
        public static string EmailAddressPlaceholder => GetResource(TextResourceKeys.EmailAddressPlaceholder);

        /// <summary>
        /// Gets the active inactive schedule text.
        /// </summary>
        /// <value>
        /// The active inactive schedule text.
        /// </value>
        public static string ActiveInactiveScheduleText => GetResource(TextResourceKeys.ActiveInactiveScheduleText);

        /// <summary>
        /// Gets the delete schedule text.
        /// </summary>
        /// <value>
        /// The delete schedule text.
        /// </value>
        public static string DeleteScheduleText => GetResource(TextResourceKeys.DeleteScheduleText);

        /// <summary>
        /// Gets the alert overview report description.
        /// </summary>
        /// <value>
        /// The alert overview report description.
        /// </value>
        public static string AlertOverviewReportDescription => GetResource(TextResourceKeys.AlertOverviewReportDescription);

        /// <summary>
        /// Gets the schedule created success message.
        /// </summary>
        /// <value>
        /// The schedule created success message.
        /// </value>
        public static string ScheduleCreatedSuccessMessage => GetResource(TextResourceKeys.ScheduleCreatedSuccessMessage);

        /// <summary>
        /// Gets the schedule modified success message.
        /// </summary>
        /// <value>
        /// The schedule modified success message.
        /// </value>
        public static string ScheduleModifiedSuccessMessage => GetResource(TextResourceKeys.ScheduleModifiedSuccessMessage);

        /// <summary>
        /// Gets the schedule deleted success message.
        /// </summary>
        /// <value>
        /// The schedule deleted success message.
        /// </value>
        public static string ScheduleDeletedSuccessMessage => GetResource(TextResourceKeys.ScheduleDeletedSuccessMessage);

        /// <summary>
        /// Gets the schedule active message.
        /// </summary>
        /// <value>
        /// The schedule active message.
        /// </value>
        public static string ScheduleActiveMessage => GetResource(TextResourceKeys.ScheduleActiveMessage);

        /// <summary>
        /// Gets the schedule inactive message.
        /// </summary>
        /// <value>
        /// The schedule inactive message.
        /// </value>
        public static string ScheduleInactiveMessage => GetResource(TextResourceKeys.ScheduleInactiveMessage);

        /// <summary>
        /// Gets the schedule unavailable text.
        /// </summary>
        /// <value>
        /// The schedule unavailable text.
        /// </value>
        public static string ScheduleUnavailableText => GetResource(TextResourceKeys.ScheduleUnavailableText);

        /// <summary>
        /// Gets the internal content search option generic.
        /// </summary>
        /// <value>
        /// The internal content search option generic.
        /// </value>
        public static string InternalContentSearchOptionGeneric => GetResource(TextResourceKeys.InternalContentSearchOptionGeneric);

        /// <summary>
        /// Gets the internal content search option title.
        /// </summary>
        /// <value>
        /// The internal content search option title.
        /// </value>
        public static string InternalContentSearchOptionTitle => GetResource(TextResourceKeys.InternalContentSearchOptionTitle);

        /// <summary>
        /// Gets the internal content search option generic placeholder.
        /// </summary>
        /// <value>
        /// The internal content search option generic placeholder.
        /// </value>
        public static string InternalContentSearchOptionGenericPlaceholder => GetResource(TextResourceKeys.InternalContentSearchOptionGenericPlaceholder);

        /// <summary>
        /// Gets the internal content search option title placeholder.
        /// </summary>
        /// <value>
        /// The internal content search option title placeholder.
        /// </value>
        public static string InternalContentSearchOptionTitlePlaceholder => GetResource(TextResourceKeys.InternalContentSearchOptionTitlePlaceholder);

        /// <summary>
        /// Gets the internal content empty title message.
        /// </summary>
        /// <value>
        /// The internal content empty title message.
        /// </value>
        public static string InternalContentEmptyTitleMessage => GetResource(TextResourceKeys.InternalContentEmptyTitleMessage);

        /// <summary>
        /// Gets the scheduled report generated file text.
        /// </summary>
        /// <value>
        /// The scheduled report generated file text.
        /// </value>
        public static string ScheduledReportGeneratedFileText => GetResource(TextResourceKeys.ScheduledReportGeneratedFileText);

        /// <summary>
        /// Gets the chat loading text.
        /// </summary>
        /// <value>
        /// The chat loading text.
        /// </value>
        public static string ChatLoadingText => GetResource(TextResourceKeys.ChatLoadingText);

        /// <summary>
        /// Gets the chat default text.
        /// </summary>
        /// <value>
        /// The chat default text.
        /// </value>
        public static string ChatDefaultText => GetResource(TextResourceKeys.ChatDefaultText);

        /// <summary>
        /// Gets the presentation type jurisprudence viewer.
        /// </summary>
        /// <value>
        /// The presentation type jurisprudence viewer.
        /// </value>
        public static string PresentationTypeJurisprudenceViewer => GetResource(TextResourceKeys.PresentationTypeJurisprudenceViewer);

        /// <summary>
        /// Gets the content viewer show references.
        /// </summary>
        /// <value>
        /// The content viewer show references.
        /// </value>
        public static string ContentViewerShowReferences => GetResource(TextResourceKeys.ContentViewerShowReferences);

        /// <summary>
        /// Gets the content viewer hide references.
        /// </summary>
        /// <value>
        /// The content viewer hide references.
        /// </value>
        public static string ContentViewerHideReferences => GetResource(TextResourceKeys.ContentViewerHideReferences);

        /// <summary>
        /// Gets the content viewer other references.
        /// </summary>
        /// <value>
        /// The content viewer other references.
        /// </value>
        public static string ContentViewerOtherReferences => GetResource(TextResourceKeys.ContentViewerOtherReferences);

        /// <summary>
        /// Gets the no references found.
        /// </summary>
        /// <value>
        /// The no references found.
        /// </value>
        public static string NoReferencesFound => GetResource(TextResourceKeys.NoReferencesFound);

        /// <summary>
        /// Gets the highlighted source.
        /// </summary>
        /// <value>
        /// The highlighted source.
        /// </value>
        public static string HighlightedSource => GetResource(TextResourceKeys.HighlightedSource);

        /// <summary>
        /// Gets the search within highlights and notes.
        /// </summary>
        /// <value>
        /// The search within highlights and notes.
        /// </value>
        public static string SearchWithinHighlightsAndNotes => GetResource(TextResourceKeys.SearchWithinHighlightsAndNotes);

        /// <summary>
        /// Gets the no highlighted text found.
        /// </summary>
        /// <value>
        /// The no highlighted text found.
        /// </value>
        public static string NoHighlightedTextFound => GetResource(TextResourceKeys.NoHighlightedTextFound);

        /// <summary>
        /// Gets the highlighted text count plural.
        /// </summary>
        /// <value>
        /// The highlighted text count plural.
        /// </value>
        public static string HighlightedTextCountPlural => GetResource(TextResourceKeys.HighlightedTextCountPlural);

        /// <summary>
        /// Gets the highlighted text count singular.
        /// </summary>
        /// <value>
        /// The highlighted text count singular.
        /// </value>
        public static string HighlightedTextCountSingular => GetResource(TextResourceKeys.HighlightedTextCountSingular);

        /// <summary>
        /// Gets the highlighted text created date.
        /// </summary>
        /// <value>
        /// The highlighted text created date.
        /// </value>
        public static string HighlightedTextCreatedDate => GetResource(TextResourceKeys.HighlightedTextCreatedDate);

        /// <summary>
        /// Gets the highlighted text preview close.
        /// </summary>
        /// <value>
        /// The highlighted text preview close.
        /// </value>
        public static string HighlightedTextPreviewClose => GetResource(TextResourceKeys.HighlightedTextPreviewClose);

        /// <summary>
        /// Gets the highlighted text more features.
        /// </summary>
        /// <value>
        /// The highlighted text more features.
        /// </value>
        public static string HighlightedTextMoreFeatures => GetResource(TextResourceKeys.HighlightedTextMoreFeatures);

        /// <summary>
        /// Gets the highlighted text breadcrumb all.
        /// </summary>
        /// <value>
        /// The highlighted text breadcrumb all.
        /// </value>
        public static string HighlightedTextBreadcrumbAll => GetResource(TextResourceKeys.HighlightedTextBreadcrumbAll);

        /// <summary>
        /// Gets the highlighted text breadcrumb back to source.
        /// </summary>
        /// <value>
        /// The highlighted text breadcrumb back to source.
        /// </value>
        public static string HighlightedTextBreadcrumbBackToSource => GetResource(TextResourceKeys.HighlightedTextBreadcrumbBackToSource);

        /// <summary>
        /// Gets the highlighted text no highlighted text available.
        /// </summary>
        /// <value>
        /// The highlighted text no highlighted text available.
        /// </value>
        public static string HighlightedTextNoHighlightedTextAvailable => GetResource(TextResourceKeys.HighlightedTextNoHighlightedTextAvailable);

        /// <summary>
        /// Gets the wetten document open preference title.
        /// </summary>
        /// <value>
        /// The wetten document open preference title.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceTitle => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceTitle);

        /// <summary>
        /// Gets the wetten document open preference explanatory text.
        /// </summary>
        /// <value>
        /// The wetten document open preference explanatory text.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceExplanatoryText => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceExplanatoryText);

        /// <summary>
        /// Gets the wetten document open preference li.
        /// </summary>
        /// <value>
        /// The wetten document open preference li.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceLI => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceLI);

        /// <summary>
        /// Gets the wetten document open preference in view.
        /// </summary>
        /// <value>
        /// The wetten document open preference in view.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceInView => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceInView);

        /// <summary>
        /// Gets the wetten document open preference source.
        /// </summary>
        /// <value>
        /// The wetten document open preference source.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceSource => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceSource);

        /// <summary>
        /// Gets the wetten document open preference save success message.
        /// </summary>
        /// <value>
        /// The wetten document open preference save success message.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceSaveSuccessMessage => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceSaveSuccessMessage);

        /// <summary>
        /// Gets the dossier note saved success message.
        /// </summary>
        /// <value>
        /// The dossier note saved success message.
        /// </value>
        public static string DossierNoteSavedSuccessMessage => GetResource(TextResourceKeys.DossierNoteSavedSuccessMessage);

        /// <summary>
        /// Gets the dossier overview report description.
        /// </summary>
        /// <value>
        /// The dossier overview report description.
        /// </value>
        public static string DossierOverviewReportDescription => GetResource(TextResourceKeys.DossierOverviewReportDescription);

        /// <summary>
        /// Gets the wetten document open preference setting guideline message.
        /// </summary>
        /// <value>
        /// The wetten document open preference setting guideline message.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceSettingGuidelineMessage => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceSettingGuidelineMessage);

        /// <summary>
        /// Gets the query assistant title.
        /// </summary>
        /// <value>
        /// The query assistant title.
        /// </value>
        public static string QueryAssistantTitle => GetResource(TextResourceKeys.QueryAssistantTitle);

        /// <summary>
        /// Gets the query assistant description.
        /// </summary>
        /// <value>
        /// The query assistant description.
        /// </value>
        public static string QueryAssistantDescription => GetResource(TextResourceKeys.QueryAssistantDescription);

        /// <summary>
        /// Gets the query assistant user search description.
        /// </summary>
        /// <value>
        /// The query assistant user search description.
        /// </value>
        public static string QueryAssistantUserSearchDescription => GetResource(TextResourceKeys.QueryAssistantUserSearchDescription);

        /// <summary>
        /// Gets the generate query.
        /// </summary>
        /// <value>
        /// The generate query.
        /// </value>
        public static string GenerateQuery => GetResource(TextResourceKeys.GenerateQuery);

        /// <summary>
        /// Gets the query assistant result title.
        /// </summary>
        /// <value>
        /// The query assistant result title.
        /// </value>
        public static string QueryAssistantResultTitle => GetResource(TextResourceKeys.QueryAssistantResultTitle);

        /// <summary>
        /// Gets the no filter message.
        /// </summary>
        /// <value>
        /// The no filter message.
        /// </value>
        public static string NoFilterMessage => GetResource(TextResourceKeys.NoFilterMessage);

        /// <summary>
        /// Gets the show all.
        /// </summary>
        /// <value>
        /// The show all.
        /// </value>
        public static string ShowAll => GetResource(TextResourceKeys.ShowAll);

        /// <summary>
        /// Gets the query assistant view boolean query.
        /// </summary>
        /// <value>
        /// The query assistant view boolean query.
        /// </value>
        public static string QueryAssistantViewBooleanQuery => GetResource(TextResourceKeys.QueryAssistantViewBooleanQuery);

        /// <summary>
        /// Gets the query assistant view search terms.
        /// </summary>
        /// <value>
        /// The query assistant view search terms.
        /// </value>
        public static string QueryAssistantViewSearchTerms => GetResource(TextResourceKeys.QueryAssistantViewSearchTerms);

        /// <summary>
        /// Gets the query assistant jurisdiction filter title.
        /// </summary>
        /// <value>
        /// The query assistant jurisdiction filter title.
        /// </value>
        public static string QueryAssistantJurisdictionFilterTitle => GetResource(TextResourceKeys.QueryAssistantJurisdictionFilterTitle);

        /// <summary>
        /// Gets the perform search.
        /// </summary>
        /// <value>
        /// The perform search.
        /// </value>
        public static string PerformSearch => GetResource(TextResourceKeys.PerformSearch);

        /// <summary>
        /// Gets the query assistant no term derived message.
        /// </summary>
        /// <value>
        /// The query assistant no term derived message.
        /// </value>
        public static string QueryAssistantNoTermDerivedMessage => GetResource(TextResourceKeys.QueryAssistantNoTermDerivedMessage);

        /// <summary>
        /// Gets the exceeded maximum allowed characters message.
        /// </summary>
        /// <value>
        /// The exceeded maximum allowed characters message.
        /// </value>
        public static string ExceededMaxAllowedCharactersMessage => GetResource(TextResourceKeys.ExceededMaxAllowedCharactersMessage);

        /// <summary>
        /// Gets the query assistant add your story message.
        /// </summary>
        /// <value>
        /// The query assistant add your story message.
        /// </value>
        public static string QueryAssistantAddYourStoryMessage => GetResource(TextResourceKeys.QueryAssistantAddYourStoryMessage);

        /// <summary>
        /// Gets the query assistant required boolean query message.
        /// </summary>
        /// <value>
        /// The query assistant required boolean query message.
        /// </value>
        public static string QueryAssistantRequiredBooleanQueryMessage => GetResource(TextResourceKeys.QueryAssistantRequiredBooleanQueryMessage);

        /// <summary>
        /// Gets the query assistant.
        /// </summary>
        /// <value>
        /// The query assistant.
        /// </value>
        public static string QueryAssistant => GetResource(TextResourceKeys.QueryAssistant);

        /// <summary>
        /// Gets the citation highlighted PDF download text.
        /// </summary>
        /// <value>
        /// The citation highlighted PDF download text.
        /// </value>
        public static string CitationHighlightedPdfDownloadText => GetResource(TextResourceKeys.CitationHighlightedPdfDownloadText);

        /// <summary>
        /// Gets the highlighted PDF not found text.
        /// </summary>
        /// <value>
        /// The highlighted PDF not found text.
        /// </value>
        public static string HighlightedPdfNotFoundText => GetResource(TextResourceKeys.HighlightedPdfNotFoundText);

        /// <summary>
        /// Gets the citation extraction optional dossier text.
        /// </summary>
        /// <value>
        /// The citation extraction optional dossier text.
        /// </value>
        public static string CitationExtractionOptionalDossierText => GetResource(TextResourceKeys.CitationExtractionOptionalDossierText);

        /// <summary>
        /// Gets the query assistant remove term.
        /// </summary>
        /// <value>
        /// The query assistant remove term.
        /// </value>
        public static string QueryAssistantRemoveTerm => GetResource(TextResourceKeys.QueryAssistantRemoveTerm);

        /// <summary>
        /// Gets the query assistant no search term found.
        /// </summary>
        /// <value>
        /// The query assistant no search term found.
        /// </value>
        public static string QueryAssistantNoSearchTermFound => GetResource(TextResourceKeys.QueryAssistantNoSearchTermFound);

        /// <summary>
        /// Gets the user profile rechtspraak document open.
        /// </summary>
        /// <value>
        /// The user profile rechtspraak document open.
        /// </value>
        public static string UserProfileRechtspraakDocumentOpen => GetResource(TextResourceKeys.UserProfileRechtspraakDocumentOpen);

        /// <summary>
        /// Gets the user profile invalid jurisprudence document open preference selection.
        /// </summary>
        /// <value>
        /// The user profile invalid jurisprudence document open preference selection.
        /// </value>
        public static string UserProfileInvalidJurisprudenceDocumentOpenPreferenceSelection => GetResource(TextResourceKeys.UserProfileInvalidJurisprudenceDocumentOpenPreferenceSelection);

        /// <summary>
        /// Gets the website tour justi bot step1.
        /// </summary>
        /// <value>
        /// The website tour justi bot step1.
        /// </value>
        public static string WebsiteTourJustiBotStep1 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep1);

        /// <summary>
        /// Gets the website tour justi bot step2.
        /// </summary>
        /// <value>
        /// The website tour justi bot step2.
        /// </value>
        public static string WebsiteTourJustiBotStep2 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep2);

        /// <summary>
        /// Gets the website tour justi bot step3.
        /// </summary>
        /// <value>
        /// The website tour justi bot step3.
        /// </value>
        public static string WebsiteTourJustiBotStep3 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep3);

        /// <summary>
        /// Gets the website tour justi bot step4.
        /// </summary>
        /// <value>
        /// The website tour justi bot step4.
        /// </value>
        public static string WebsiteTourJustiBotStep4 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep4);

        /// <summary>
        /// Gets the website tour justi bot step5.
        /// </summary>
        /// <value>
        /// The website tour justi bot step5.
        /// </value>
        public static string WebsiteTourJustiBotStep5 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep5);

        /// <summary>
        /// Gets the website tour justi bot step6.
        /// </summary>
        /// <value>
        /// The website tour justi bot step6.
        /// </value>
        public static string WebsiteTourJustiBotStep6 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep6);

        /// <summary>
        /// Gets the website tour justi bot step7.
        /// </summary>
        /// <value>
        /// The website tour justi bot step7.
        /// </value>
        public static string WebsiteTourJustiBotStep7 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep7);

        /// <summary>
        /// Gets the website tour justi bot step8.
        /// </summary>
        /// <value>
        /// The website tour justi bot step8.
        /// </value>
        public static string WebsiteTourJustiBotStep8 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep8);

        /// <summary>
        /// Gets the website tour justi bot step9.
        /// </summary>
        /// <value>
        /// The website tour justi bot step9.
        /// </value>
        public static string WebsiteTourJustiBotStep9 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep9);

        /// <summary>
        /// Gets the website tour justi bot step10.
        /// </summary>
        /// <value>
        /// The website tour justi bot step10.
        /// </value>
        public static string WebsiteTourJustiBotStep10 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep10);

        /// <summary>
        /// Gets the reference checker text.
        /// </summary>
        /// <value>
        /// The reference checker text.
        /// </value>
        public static string ReferenceCheckerText => GetResource(TextResourceKeys.ReferenceCheckerText);

        /// <summary>
        /// Gets the advance jurisprudence find similar title case step 1.
        /// </summary>
        /// <value>
        /// The advance jurisprudence find similar title case step 1.
        /// </value>
        public static string AdvanceJurisprudenceFindSimilarCaseTitleStep1 => GetResource(TextResourceKeys.AdvanceJurisprudenceFindSimilarCaseTitleStep1);

        /// <summary>
        /// Gets the advance jurisprudence similar case search description step 1.
        /// </summary>
        /// <value>
        /// The advance jurisprudence similar case search description step 1.
        /// </value>
        public static string AdvanceJurisprudenceSimilarCaseSearchDescriptionStep1 => GetResource(TextResourceKeys.AdvanceJurisprudenceSimilarCaseSearchDescriptionStep1);

        /// <summary>
        /// Gets the advance jurisprudence other references.
        /// </summary>
        /// <value>
        /// The advance jurisprudence other references.
        /// </value>
        public static string AdvanceJurisprudenceOtherReferences => GetResource(TextResourceKeys.AdvanceJurisprudenceOtherReferences);

        /// <summary>
        /// Gets the advance jurisprudence show highlighting.
        /// </summary>
        /// <value>
        /// The advance jurisprudence show highlighting.
        /// </value>
        public static string AdvanceJurisprudenceShowHighlighting => GetResource(TextResourceKeys.AdvanceJurisprudenceShowHighlighting);

        /// <summary>
        /// Gets the advance jurisprudence legal grounds.
        /// </summary>
        /// <value>
        /// The advance jurisprudence legal grounds.
        /// </value>
        public static string AdvanceJurisprudenceLegalGrounds => GetResource(TextResourceKeys.AdvanceJurisprudenceLegalGrounds);

        /// <summary>
        /// Gets the advance jurisprudence facts.
        /// </summary>
        /// <value>
        /// The advance jurisprudence facts.
        /// </value>
        public static string AdvanceJurisprudenceFacts => GetResource(TextResourceKeys.AdvanceJurisprudenceFacts);

        /// <summary>
        /// Gets the advance jurisprudence refine selection.
        /// </summary>
        /// <value>
        /// The advance jurisprudence refine selection.
        /// </value>
        public static string AdvanceJurisprudenceRefineSelection => GetResource(TextResourceKeys.AdvanceJurisprudenceRefineSelection);

        /// <summary>
        /// Gets the advance jurisprudence select item for search.
        /// </summary>
        /// <value>
        /// The advance jurisprudence select item for search.
        /// </value>
        public static string AdvanceJurisprudenceSelectItemForSearch => GetResource(TextResourceKeys.AdvanceJurisprudenceSelectItemForSearch);

        /// <summary>
        /// Gets the advance jurisprudence items selected.
        /// </summary>
        /// <value>
        /// The advance jurisprudence items selected.
        /// </value>
        public static string AdvanceJurisprudenceItemsSelected => GetResource(TextResourceKeys.AdvanceJurisprudenceItemsSelected);

        /// <summary>
        /// Gets the advance jurisprudence validation for selecting large text.
        /// </summary>
        /// <value>
        /// The advance jurisprudence validation for selecting large text.
        /// </value>
        public static string AdvanceJurisprudenceValidationForSelectingLargeText => GetResource(TextResourceKeys.AdvanceJurisprudenceValidationForSelectingLargeText);

        /// <summary>
        /// Gets the advance jurisprudence legal ground required.
        /// </summary>
        /// <value>
        /// The advance jurisprudence legal ground required.
        /// </value>
        public static string AdvanceJurisprudenceLegalGroundRequired => GetResource(TextResourceKeys.AdvanceJurisprudenceLegalGroundRequired);

        /// <summary>
        /// Gets the advance jurisprudence selection out of range.
        /// </summary>
        /// <value>
        /// The advance jurisprudence selection out of range.
        /// </value>
        public static string AdvanceJurisprudenceSelectionOutOfRange => GetResource(TextResourceKeys.AdvanceJurisprudenceSelectionOutOfRange);

        /// <summary>
        /// Gets the copy source title.
        /// </summary>
        /// <value>
        /// The copy source title.
        /// </value>
        public static string CopySourceTitle => GetResource(TextResourceKeys.CopySourceTitle);

        /// <summary>
        /// Gets the copy source description.
        /// </summary>
        /// <value>
        /// The copy source description.
        /// </value>
        public static string CopySourceDescription => GetResource(TextResourceKeys.CopySourceDescription);

        /// <summary>
        /// Gets the copy source reference.
        /// </summary>
        /// <value>
        /// The copy source reference.
        /// </value>
        public static string CopySourceReference => GetResource(TextResourceKeys.CopySourceReference);

        /// <summary>
        /// Gets the NPS email unsubscribed success text.
        /// </summary>
        /// <value>
        /// The NPS email unsubscribed success text.
        /// </value>
        public static string NpsEmailUnsubscribedSuccessText => GetResource(TextResourceKeys.NpsEmailUnsubscribedSuccessText);

        /// <summary>
        /// Gets the NPS email unsubscribed failure text.
        /// </summary>
        /// <value>
        /// The NPS email unsubscribed failure text.
        /// </value>
        public static string NpsEmailUnsubscribedFailureText => GetResource(TextResourceKeys.NpsEmailUnsubscribedFailureText);

        /// <summary>
        /// Gets the beta version.
        /// </summary>
        /// <value>
        /// The beta version.
        /// </value>
        public static string BetaVersion => GetResource(TextResourceKeys.BetaVersion);

        /// <summary>
        /// Gets the advance jurisprudence similar case initial search information.
        /// </summary>
        /// <value>
        /// The advance jurisprudence similar case initial search information.
        /// </value>
        public static string AdvanceJurisprudenceSimilarCaseInitialSearchInformation => GetResource(TextResourceKeys.AdvanceJurisprudenceSimilarCaseInitialSearchInformation);

        /// <summary>
        /// Gets the advance jurisprudence similar case refined search information.
        /// </summary>
        /// <value>
        /// The advance jurisprudence similar case refined search information.
        /// </value>
        public static string AdvanceJurisprudenceSimilarCaseRefinedSearchInformation => GetResource(TextResourceKeys.AdvanceJurisprudenceSimilarCaseRefinedSearchInformation);

        /// <summary>
        /// Gets the advance jurisprudence other reference not found message.
        /// </summary>
        /// <value>
        /// The advance jurisprudence other reference not found message.
        /// </value>
        public static string AdvanceJurisprudenceOtherReferenceNotFoundMessage => GetResource(TextResourceKeys.AdvanceJurisprudenceOtherReferenceNotFoundMessage);

        /// <summary>
        /// Gets the advance jurisprudence find similar case button label step1.
        /// </summary>
        /// <value>
        /// The advance jurisprudence find similar case button label step1.
        /// </value>
        public static string AdvanceJurisprudenceFindSimilarCaseButtonLabelStep1 => GetResource(TextResourceKeys.AdvanceJurisprudenceFindSimilarCaseButtonLabelStep1);
        /// <summary>
        /// Gets the advance jurisprudence find similar case title step2.
        /// </summary>
        /// <value>
        /// The advance jurisprudence find similar case title step2.
        /// </value>
        public static string AdvanceJurisprudenceFindSimilarCaseTitleStep2 => GetResource(TextResourceKeys.AdvanceJurisprudenceFindSimilarCaseTitleStep2);
        /// <summary>
        /// Gets the advance jurisprudence similar case search description step2.
        /// </summary>
        /// <value>
        /// The advance jurisprudence similar case search description step2.
        /// </value>
        public static string AdvanceJurisprudenceSimilarCaseSearchDescriptionStep2 => GetResource(TextResourceKeys.AdvanceJurisprudenceSimilarCaseSearchDescriptionStep2);
        /// <summary>
        /// Gets the advance jurisprudence find similar case button label step2.
        /// </summary>
        /// <value>
        /// The advance jurisprudence find similar case button label step2.
        /// </value>
        public static string AdvanceJurisprudenceFindSimilarCaseButtonLabelStep2 => GetResource(TextResourceKeys.AdvanceJurisprudenceFindSimilarCaseButtonLabelStep2);

        /// <summary>
        /// Gets the advance jurisprudence other.
        /// </summary>
        /// <value>
        /// The advance jurisprudence other.
        /// </value>
        public static string AdvanceJurisprudenceOther => GetResource(TextResourceKeys.AdvanceJurisprudenceOther);

        /// <summary>
        /// Gets the advance jurisprudence selected items.
        /// </summary>
        /// <value>
        /// The advance jurisprudence selected items.
        /// </value>
        public static string AdvanceJurisprudenceSelectedItems => GetResource(TextResourceKeys.AdvanceJurisprudenceSelectedItems);

        /// <summary>
        /// Gets the advance jurisprudence no items selected for category.
        /// </summary>
        /// <value>
        /// The advance jurisprudence no items selected for category.
        /// </value>
        public static string AdvanceJurisprudenceNoItemsSelectedForCategory => GetResource(TextResourceKeys.AdvanceJurisprudenceNoItemsSelectedForCategory);

        /// <summary>
        /// Gets the advance jurisprudence view selected items.
        /// </summary>
        /// <value>
        /// The advance jurisprudence view selected items.
        /// </value>
        public static string AdvanceJurisprudenceViewSelectedItems => GetResource(TextResourceKeys.AdvanceJurisprudenceViewSelectedItems);

        /// <summary>
        /// Gets the advance jurisprudence deselect all items.
        /// </summary>
        /// <value>
        /// The advance jurisprudence deselect all items.
        /// </value>
        public static string AdvanceJurisprudenceDeselectAllItems => GetResource(TextResourceKeys.AdvanceJurisprudenceDeselectAllItems);

        /// <summary>
        /// Gets the law conversion table InView link.
        /// </summary>
        /// <value>
        /// The law conversion table InView link.
        /// </value>
        public static string LawConversionTableInViewLink => GetResource(TextResourceKeys.LawConversionTableInViewLink);

        /// <summary>
        /// Gets the user profile document open preference Navigator.
        /// </summary>
        /// <value>
        /// The user profile document open preference Navigator.
        /// </value>
        public static string UserProfileDocumentOpenPreferenceNavigator => GetResource(TextResourceKeys.UserProfileDocumentOpenPreferenceNavigator);

        /// <summary>
        /// Gets the wetten document open preference Navigator.
        /// </summary>
        /// <value>
        /// The wetten document open preference Navigator.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static string WettenDocumentOpenPreferenceNavigator => GetResource(TextResourceKeys.WettenDocumentOpenPreferenceNavigator);

        /// <summary>
        /// Gets the user activity metrics report title.
        /// </summary>
        /// <value>
        /// The user activity metrics report title.
        /// </value>
        public static string UserActivityMetricsReportTitle => GetResource(TextResourceKeys.UserActivityMetricsReportTitle);

        /// <summary>
        /// Gets the query assistant configuration.
        /// </summary>
        /// <value>
        /// The query assistant configuration.
        /// </value>
        public static string QueryAssistantConfiguration => GetResource(TextResourceKeys.QueryAssistantConfiguration);

        /// <summary>
        /// Gets the name of the query assistant configuration model.
        /// </summary>
        /// <value>
        /// The name of the query assistant configuration model.
        /// </value>
        public static string QueryAssistantConfigurationModelName => GetResource(TextResourceKeys.QueryAssistantConfigurationModelName);

        /// <summary>
        /// Gets the query assistant configuration temperature.
        /// </summary>
        /// <value>
        /// The query assistant configuration temperature.
        /// </value>
        public static string QueryAssistantConfigurationTemperature => GetResource(TextResourceKeys.QueryAssistantConfigurationTemperature);

        /// <summary>
        /// Gets the query assistant configuration maximum tokens.
        /// </summary>
        /// <value>
        /// The query assistant configuration maximum tokens.
        /// </value>
        public static string QueryAssistantConfigurationMaxTokens => GetResource(TextResourceKeys.QueryAssistantConfigurationMaxTokens);

        /// <summary>
        /// Gets the query assistant configuration top p.
        /// </summary>
        /// <value>
        /// The query assistant configuration top p.
        /// </value>
        public static string QueryAssistantConfigurationTopP => GetResource(TextResourceKeys.QueryAssistantConfigurationTopP);

        /// <summary>
        /// Gets the query assistant configuration frequency penalty.
        /// </summary>
        /// <value>
        /// The query assistant configuration frequency penalty.
        /// </value>
        public static string QueryAssistantConfigurationFrequencyPenalty => GetResource(TextResourceKeys.QueryAssistantConfigurationFrequencyPenalty);

        /// <summary>
        /// Gets the query assistant configuration presence penalty.
        /// </summary>
        /// <value>
        /// The query assistant configuration presence penalty.
        /// </value>
        public static string QueryAssistantConfigurationPresencePenalty => GetResource(TextResourceKeys.QueryAssistantConfigurationPresencePenalty);

        /// <summary>
        /// Gets the content of the query assistant configuration system.
        /// </summary>
        /// <value>
        /// The content of the query assistant configuration system.
        /// </value>
        public static string QueryAssistantConfigurationSystemContent => GetResource(TextResourceKeys.QueryAssistantConfigurationSystemContent);

        /// <summary>
        /// Gets the content of the query assistant configuration assistant.
        /// </summary>
        /// <value>
        /// The content of the query assistant configuration assistant.
        /// </value>
        public static string QueryAssistantConfigurationAssistantContent => GetResource(TextResourceKeys.QueryAssistantConfigurationAssistantContent);

        /// <summary>
        /// Gets the query assistant configuration add parameters.
        /// </summary>
        /// <value>
        /// The query assistant configuration add parameters.
        /// </value>
        public static string QueryAssistantConfigurationAddParameters => GetResource(TextResourceKeys.QueryAssistantConfigurationAddParameters);

        /// <summary>
        /// Gets the query assistant configuration save success message.
        /// </summary>
        /// <value>
        /// The query assistant configuration save success message.
        /// </value>
        public static string QueryAssistantConfigurationSaveSuccessMessage => GetResource(TextResourceKeys.QueryAssistantConfigurationSaveSuccessMessage);

        /// <summary>
        /// Gets the query assistant configuration activated message.
        /// </summary>
        /// <value>
        /// The query assistant configuration activated message.
        /// </value>
        public static string QueryAssistantConfigurationActivatedMessage => GetResource(TextResourceKeys.QueryAssistantConfigurationActivatedMessage);

        /// <summary>
        /// Gets the query assistant configuration deactivation error message.
        /// </summary>
        /// <value>
        /// The query assistant configuration deactivation error message.
        /// </value>
        public static string QueryAssistantConfigurationDeactivationErrorMessage => GetResource(TextResourceKeys.QueryAssistantConfigurationDeactivationErrorMessage);

        /// <summary>
        /// Gets the query assistant configuration invalid input.
        /// </summary>
        /// <value>
        /// The query assistant configuration invalid input.
        /// </value>
        public static string QueryAssistantConfigurationInvalidInput => GetResource(TextResourceKeys.QueryAssistantConfigurationInvalidInput);

        /// <summary>
        /// Gets the query assistant configuration invalid number.
        /// </summary>
        /// <value>
        /// The query assistant configuration invalid number.
        /// </value>
        public static string QueryAssistantConfigurationInvalidNumber => GetResource(TextResourceKeys.QueryAssistantConfigurationInvalidNumber);

        /// <summary>
        /// Gets the query assistant configuration note.
        /// </summary>
        /// <value>
        /// The query assistant configuration note.
        /// </value>
        public static string QueryAssistantConfigurationNote => GetResource(TextResourceKeys.QueryAssistantConfigurationNote);

        /// <summary>
        /// Gets the query assistant configuration no change.
        /// </summary>
        /// <value>
        /// The query assistant configuration no change.
        /// </value>
        public static string QueryAssistantConfigurationNoChange => GetResource(TextResourceKeys.QueryAssistantConfigurationNoChange);

        /// <summary>
        /// Gets the query assistant configuration not found.
        /// </summary>
        /// <value>
        /// The query assistant configuration not found.
        /// </value>
        public static string QueryAssistantConfigurationNotFound => GetResource(TextResourceKeys.QueryAssistantConfigurationNotFound);

        /// <summary>
        /// Gets the selected text.
        /// </summary>
        /// <value>
        /// The selected text.
        /// </value>
        public static string SelectedText => GetResource(TextResourceKeys.SelectedText);

        /// <summary>
        /// Gets the copy library document information header.
        /// </summary>
        /// <value>
        /// The copy library document information header.
        /// </value>
        public static string CopyLibraryDocumentInfoHeader => GetResource(TextResourceKeys.CopyLibraryDocumentInfoHeader);

        /// <summary>
        /// Gets the copy library document information description.
        /// </summary>
        /// <value>
        /// The copy library document information description.
        /// </value>
        public static string CopyLibraryDocumentInfoDescription => GetResource(TextResourceKeys.CopyLibraryDocumentInfoDescription);

        /// <summary>
        /// Gets the copy library document information button.
        /// </summary>
        /// <value>
        /// The copy library document information button.
        /// </value>
        public static string CopyLibraryDocumentInfoButton => GetResource(TextResourceKeys.CopyLibraryDocumentInfoButton);

        /// <summary>
        /// Gets the copy library document information success message.
        /// </summary>
        /// <value>
        /// The copy library document information success message.
        /// </value>
        public static string CopyLibraryDocumentInfoSuccessMessage => GetResource(TextResourceKeys.CopyLibraryDocumentInfoSuccessMessage);

        /// <summary>
        /// Gets the copy library document information failure message.
        /// </summary>
        /// <value>
        /// The copy library document information failure message.
        /// </value>
        public static string CopyLibraryDocumentInfoFailureMessage => GetResource(TextResourceKeys.CopyLibraryDocumentInfoFailureMessage);

        /// <summary>
        /// Gets the advance jurisprudence find similar case not found.
        /// </summary>
        /// <value>
        /// The advance jurisprudence find similar case not found.
        /// </value>
        public static string AdvanceJurisprudenceFindSimilarCaseNotFound => GetResource(TextResourceKeys.AdvanceJurisprudenceFindSimilarCaseNotFound);

        /// <summary>
        /// Gets the website tour justi bot step11.
        /// </summary>
        /// <value>
        /// The website tour justi bot step11.
        /// </value>
        public static string WebsiteTourJustiBotStep11 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep11);

        /// <summary>
        /// Gets the query assistant add new keyword.
        /// </summary>
        /// <value>
        /// The query assistant add new keyword.
        /// </value>
        public static string QueryAssistantAddNewKeyword => GetResource(TextResourceKeys.QueryAssistantAddNewKeyword);

        /// <summary>
        /// Gets the query assistant configuration add remarks.
        /// </summary>
        /// <value>
        /// The query assistant configuration add remarks.
        /// </value>
        public static string QueryAssistantConfigurationRemark => GetResource(TextResourceKeys.QueryAssistantConfigurationRemark);

        /// <summary>
        /// Gets the query assistant feedback campaign.
        /// </summary>
        /// <value>
        /// The query assistant feedback campaign.
        /// </value>
        public static string QueryAssistantFeedbackCampaign => GetResource(TextResourceKeys.QueryAssistantFeedbackCampaign);

        /// <summary>
        /// Gets the query assistant feedback options text.
        /// </summary>
        /// <value>
        /// The query assistant feedback options text.
        /// </value>
        public static string QueryAssistantFeedbackCampaignOptionsText => GetResource(TextResourceKeys.QueryAssistantFeedbackCampaignOptionsText);

        /// <summary>
        /// Gets the query assistant feedback campaign comment.
        /// </summary>
        /// <value>
        /// The query assistant feedback campaign comment.
        /// </value>
        public static string QueryAssistantFeedbackCampaignComment => GetResource(TextResourceKeys.QueryAssistantFeedbackCampaignComment);


        /// <summary>
        /// Gets the NPS feedback product experience ease.
        /// </summary>
        /// <value>
        /// The NPS feedback product experience ease.
        /// </value>
        public static string QueryAssistantFeedbackTooSpecificText => GetResource(TextResourceKeys.QueryAssistantFeedbackTooSpecificText);

        /// <summary>
        /// Gets the query assistant feedback not specific enough text.
        /// </summary>
        /// <value>
        /// The query assistant feedback not specific enough text.
        /// </value>
        public static string QueryAssistantFeedbackNotSpecificEnoughText => GetResource(TextResourceKeys.QueryAssistantFeedbackNotSpecificEnoughText);

        /// <summary>
        /// Gets the query assistant feedback exactly right text.
        /// </summary>
        /// <value>
        /// The query assistant feedback exactly right text.
        /// </value>
        public static string QueryAssistantFeedbackExactlyRightText => GetResource(TextResourceKeys.QueryAssistantFeedbackExactlyRightText);

        /// <summary>
        /// Gets the admin access right contact email.
        /// </summary>
        /// <value>
        /// The admin access right contact email.
        /// </value>
        public static string AdminAccessRightContactEmail => GetResource(TextResourceKeys.AdminAccessRightContactEmail);

        /// <summary>
        /// Gets the reset all.
        /// </summary>
        /// <value>
        /// The reset all.
        /// </value>
        public static string ResetAll => GetResource(TextResourceKeys.ResetAll);

        /// <summary>
        /// Gets the website tour justi bot step12.
        /// </summary>
        /// <value>
        /// The website tour justi bot step12.
        /// </value>
        public static string WebsiteTourJustiBotStep12 => GetResource(TextResourceKeys.WebsiteTourJustiBotStep12);
   
        /// <summary>
        /// Gets the select company.
        /// </summary>
        /// <value>
        /// The select company.
        /// </value>
        public static string SelectCompany => GetResource(TextResourceKeys.SelectCompany);

        /// <summary>
        /// Gets the parallel precedents campaign score popup title.
        /// </summary>
        /// <value>
        /// The parallel precedents campaign score popup title.
        /// </value>
        public static string ParallelPrecedentsCampaignScorePopupTitle => GetResource(TextResourceKeys.ParallelPrecedentsCampaignScorePopupTitle);

        /// <summary>
        /// Gets the parallel precedents campaign feedback popup title.
        /// </summary>
        /// <value>
        /// The parallel precedents campaign feedback popup title.
        /// </value>
        public static string ParallelPrecedentsCampaignFeedbackPopupTitle => GetResource(TextResourceKeys.ParallelPrecedentsCampaignFeedbackPopupTitle);

        /// <summary>
        /// Gets the book order button text.
        /// </summary>
        /// <value>
        /// The book order button text.
        /// </value>
        public static string BookOrderButtonText => GetResource(TextResourceKeys.BookOrderButtonText);

        /// <summary>
        /// Gets the book order confirm button text.
        /// </summary>
        /// <value>
        /// The book order confirm button text.
        /// </value>
        public static string BookOrderConfirmButtonText => GetResource(TextResourceKeys.BookOrderConfirmButtonText);

        /// <summary>
        /// Gets the book order label message.
        /// </summary>
        /// <value>
        /// The book order label message.
        /// </value>
        public static string BookOrderLabelMessage => GetResource(TextResourceKeys.BookOrderLabelMessage);

        /// <summary>
        /// Gets the book order success message.
        /// </summary>
        /// <value>
        /// The book order success message.
        /// </value>
        public static string BookOrderSuccessMessage => GetResource(TextResourceKeys.BookOrderSuccessMessage);

        /// <summary>
        /// Gets the book order contact email not found message.
        /// </summary>
        /// <value>
        /// The book order contact email not found message.
        /// </value>
        public static string BookOrderContactEmailNotFoundMessage => GetResource(TextResourceKeys.BookOrderContactEmailNotFoundMessage);

        /// <summary>
        /// Gets the book order light box header.
        /// </summary>
        /// <value>
        /// The book order light box header.
        /// </value>
        public static string BookOrderLightBoxHeader => GetResource(TextResourceKeys.BookOrderLightBoxHeader);

        /// <summary>
        /// Gets the book order note.
        /// </summary>
        /// <value>
        /// The book order note.
        /// </value>
        public static string BookOrderNote => GetResource(TextResourceKeys.BookOrderNote);

        #endregion
    }
}