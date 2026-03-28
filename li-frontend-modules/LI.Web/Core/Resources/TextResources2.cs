using LI.Resources.Localization;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Resources
{
    public static partial class TextResources
    {
        #region Properties

        /// <summary>
        /// Gets the delete dossier header.
        /// </summary>
        /// <value>
        /// The delete dossier header.
        /// </value>
        public static string DeleteDossierHeader => GetResource(TextResourceKeys.DeleteDossierHeader);

        /// <summary>
        /// Gets the warning message for single dossier delete which contains a private note.
        /// </summary>
        /// <value>
        /// The warning message for single dossier delete which contains a private note.
        /// </value>
        public static string DeleteDossierSingleDossierWarningMessage => GetResource(TextResourceKeys.DeleteDossierSingleDossierWarningMessage);

        /// <summary>
        /// Gets the Edit Dossier Pop Up header.
        /// </summary>
        /// <value>
        /// The Edit Dossier Header.
        /// </value>
        public static string EditDossierHeader => GetResource(TextResourceKeys.EditDossierHeader);

        /// <summary>
        /// Gets the button value to save dossier.
        /// </summary>
        /// <value>
        /// The button value to save dossier.
        /// </value>
        public static string EditDossierButtonSaveDossier => GetResource(TextResourceKeys.EditDossierButtonSaveDossier);

        /// <summary>
        /// Gets the dossier results share header.
        /// </summary>
        /// <value>
        /// The dossier results share header.
        /// </value>
        public static string DossierResultsShareHeader => GetResource(TextResourceKeys.DossierResultsShareHeader);

        /// <summary>
        /// Gets the name of the dossier results share dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier results share dossier.
        /// </value>
        public static string DossierResultsShareDossierName => GetResource(TextResourceKeys.DossierResultsShareDossierName);

        /// <summary>
        /// Gets the dossier result sub dossier preview last linked date.
        /// </summary>
        /// <value>
        /// The dossier result sub dossier preview last linked date.
        /// </value>
        public static string DossierResultSubDossierPreviewLastLinkedDate => GetResource(TextResourceKeys.DossierResultSubDossierPreviewLastLinkedDate);

        /// <summary>
        /// Gets the name of the save alert LightBox dossier.
        /// </summary>
        /// <value>
        /// The name of the save alert LightBox dossier.
        /// </value>
        public static string SaveAlertDossierName => GetResource(TextResourceKeys.SaveAlertDossierName);

        /// <summary>
        /// Gets the newsletter plan ship date.
        /// </summary>
        /// <value>
        /// The newsletter plan ship date.
        /// </value>
        public static string NewsletterPlanShipDate => GetResource(TextResourceKeys.NewsletterPlanShipDate);

        /// <summary>
        /// Gets the newsletter repeat.
        /// </summary>
        /// <value>
        /// The newsletter repeat.
        /// </value>
        public static string NewsletterRepeat => GetResource(TextResourceKeys.NewsletterRepeat);

        /// <summary>
        /// Gets the newsletter subscribe from.
        /// </summary>
        /// <value>
        /// The newsletter subscribe from.
        /// </value>
        public static string NewsletterSubscribeFrom => GetResource(TextResourceKeys.NewsletterSubscribeFrom);

        /// <summary>
        /// Gets the newsletter repeat weekly.
        /// </summary>
        /// <value>
        /// The newsletter repeat weekly.
        /// </value>
        public static string NewsletterRepeatWeekly => GetResource(TextResourceKeys.NewsletterRepeatWeekly);

        /// <summary>
        /// Gets the newsletter repeat after two weeks.
        /// </summary>
        /// <value>
        /// The newsletter repeat after two weeks.
        /// </value>
        public static string NewsletterRepeatAfterTwoWeeks => GetResource(TextResourceKeys.NewsletterRepeatAfterTwoWeeks);

        /// <summary>
        /// Gets the newsletter repeat after month.
        /// </summary>
        /// <value>
        /// The newsletter repeat after month.
        /// </value>
        public static string NewsletterRepeatAfterMonth => GetResource(TextResourceKeys.NewsletterRepeatAfterMonth);

        /// <summary>
        /// Gets the newsletter never repeat.
        /// </summary>
        /// <value>
        /// The newsletter never repeat.
        /// </value>
        public static string NewsletterNeverRepeat => GetResource(TextResourceKeys.NewsletterNeverRepeat);

        /// <summary>
        /// Gets the newsletter subscription date require message.
        /// </summary>
        /// <value>
        /// The newsletter subscription date require message.
        /// </value>
        public static string NewsletterSubscriptionDateRequireMessage => GetResource(TextResourceKeys.NewsletterSubscriptionDateRequireMessage);

        /// <summary>
        /// Gets the dossier contain private note message.
        /// </summary>
        /// <value>
        /// The dossier contain private note message.
        /// </value>
        public static string DossierContainPrivateNoteMessage => GetResource(TextResourceKeys.DossierContainPrivateNoteMessage);

        /// <summary>
        /// Gets the dossier copy document formatted URL.
        /// </summary>
        /// <value>
        /// The dossier copy document formatted URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string DossierCopyDocumentFormattedUrl => GetResource(TextResourceKeys.DossierCopyDocumentFormattedUrl);

        /// <summary>
        /// Gets the dossier list single item sort by.
        /// </summary>
        /// <value>
        /// The dossier list single item sort by.
        /// </value>
        public static string DossierListSingleItemSortBy => GetResource(TextResourceKeys.DossierListSingleItemSortBy);

        /// <summary>
        /// Gets the dossier list multiple item sort by.
        /// </summary>
        /// <value>
        /// The dossier list multiple item sort by.
        /// </value>
        public static string DossierListMultipleItemSortBy => GetResource(TextResourceKeys.DossierListMultipleItemSortBy);

        /// <summary>
        /// Gets the dossier list placeholder search.
        /// </summary>
        /// <value>
        /// The dossier list placeholder search.
        /// </value>
        public static string DossierListPlaceholderSearch => GetResource(TextResourceKeys.DossierListPlaceholderSearch);

        /// <summary>
        /// Gets the dossier list link change features.
        /// </summary>
        /// <value>
        /// The dossier list link change features.
        /// </value>
        public static string DossierListLinkChangeFeatures => GetResource(TextResourceKeys.DossierListLinkChangeFeatures);

        /// <summary>
        /// Gets the dossier list link share.
        /// </summary>
        /// <value>
        /// The dossier list link share.
        /// </value>
        public static string DossierListLinkShare => GetResource(TextResourceKeys.DossierListLinkShare);

        /// <summary>
        /// Gets the copy link.
        /// </summary>
        /// <value>
        /// The copy link.
        /// </value>
        public static string CopyLink => GetResource(TextResourceKeys.CopyLink);

        /// <summary>
        /// Gets the dossier list link PDF.
        /// </summary>
        /// <value>
        /// The dossier list link PDF.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Pdf")]
        public static string DossierListLinkPdf => GetResource(TextResourceKeys.DossierListLinkPdf);

        /// <summary>
        /// Gets the dossier list link XML.
        /// </summary>
        /// <value>
        /// The dossier list link XML.
        /// </value>
        public static string DossierListLinkXml => GetResource(TextResourceKeys.DossierListLinkXml);

        /// <summary>
        /// Gets the properties.
        /// </summary>
        /// <value>
        /// The properties.
        /// </value>
        public static string Properties => GetResource(TextResourceKeys.Properties);

        /// <summary>
        /// Gets the dossier list owner.
        /// </summary>
        /// <value>
        /// The dossier list owner.
        /// </value>
        public static string DossierListOwner => GetResource(TextResourceKeys.DossierListOwner);

        /// <summary>
        /// Gets the dossier list shared owner.
        /// </summary>
        /// <value>
        /// The dossier list shared owner.
        /// </value>
        public static string DossierListSharedOwner => GetResource(TextResourceKeys.DossierListSharedOwner);

        /// <summary>
        /// Gets the dossier list not shared.
        /// </summary>
        /// <value>
        /// The dossier list not shared.
        /// </value>
        public static string DossierListNotShared => GetResource(TextResourceKeys.DossierListNotShared);

        /// <summary>
        /// Gets the dossier list tag.
        /// </summary>
        /// <value>
        /// The dossier list tag.
        /// </value>
        public static string DossierListTag => GetResource(TextResourceKeys.DossierListTag);

        /// <summary>
        /// Gets the type of the dossier list dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier list dossier.
        /// </value>
        public static string DossierListDossierType => GetResource(TextResourceKeys.DossierListDossierType);

        /// <summary>
        /// Gets the dossier list add to my files.
        /// </summary>
        /// <value>
        /// The dossier list add to my files.
        /// </value>
        public static string DossierListAddToMyFiles => GetResource(TextResourceKeys.DossierListAddToMyFiles);

        /// <summary>
        /// Gets the dossier preview link dossier on homepage.
        /// </summary>
        /// <value>
        /// The dossier preview link dossier on homepage.
        /// </value>
        public static string DossierPreviewLinkDossierOnHomepage => GetResource(TextResourceKeys.DossierPreviewLinkDossierOnHomepage);

        /// <summary>
        /// Gets the dossier preview shared with another company.
        /// </summary>
        /// <value>
        /// The dossier preview shared with another company.
        /// </value>
        public static string DossierPreviewSharedWithAnotherCompany => GetResource(TextResourceKeys.DossierPreviewSharedWithAnotherCompany);

        /// <summary>
        /// Gets the dossier list public dossier.
        /// </summary>
        /// <value>
        /// The dossier list public dossier.
        /// </value>
        public static string DossierListPublicDossier => GetResource(TextResourceKeys.DossierListPublicDossier);

        /// <summary>
        /// Gets the dossier preview archive owner.
        /// </summary>
        /// <value>
        /// The dossier preview archive owner.
        /// </value>
        public static string DossierPreviewArchiveOwner => GetResource(TextResourceKeys.DossierPreviewArchiveOwner);

        /// <summary>
        /// Gets the header of delete document in dossier in pop up.
        /// </summary>
        /// <value>
        /// The header of  delete document in dossier in pop up.
        /// </value>
        public static string DeleteDocumentInDossierDeleteDocumentInHeader => GetResource(TextResourceKeys.DeleteDocumentInDossierDeleteDocumentInHeader);

        /// <summary>
        /// Gets the selected documents count.
        /// </summary>
        /// <value>
        /// The selected documents count.
        /// </value>
        public static string SelectedDocumentsCount => GetResource(TextResourceKeys.SelectedDocumentsCount);

        /// <summary>
        /// Gets the warning text of delete document in dossier in pop up.
        /// </summary>
        /// <value>
        /// The warning text of delete document in dossier in pop up.
        /// </value>
        public static string DeleteDocumentInDossierWarningText => GetResource(TextResourceKeys.DeleteDocumentInDossierWarningText);

        /// <summary>
        /// Gets the delete pending note warning message.
        /// </summary>
        /// <value>
        /// The delete pending note warning message.
        /// </value>
        public static string DeletePendingNoteWarningMessage => GetResource(TextResourceKeys.DeletePendingNoteWarningMessage);

        /// <summary>
        /// Gets the header of dossier note pop up.
        /// </summary>
        /// <value>
        /// The header of dossier note pop up.
        /// </value>
        public static string DossierNoteHeader => GetResource(TextResourceKeys.DossierNoteHeader);

        /// <summary>
        /// Gets the label of radio button for private dossier note pop up.
        /// </summary>
        /// <value>
        /// The label of radio button for private dossier note pop up.
        /// </value>
        public static string DossierNotePrivateNote => GetResource(TextResourceKeys.DossierNotePrivateNote);

        /// <summary>
        /// Gets the label of radio button for share dossier note pop up.
        /// </summary>
        /// <value>
        /// The label of radio button for share dossier note pop up.
        /// </value>
        public static string DossierNoteShareDossierNote => GetResource(TextResourceKeys.DossierNoteShareDossierNote);

        /// <summary>
        /// Gets the value of button for save dossier note pop up.
        /// </summary>
        /// <value>
        /// The value of button for save dossier note pop up.
        /// </value>
        public static string DossierNoteButtonSave => GetResource(TextResourceKeys.DossierNoteButtonSave);

        /// <summary>
        /// Gets the value of button for increasing the size of dossier note pop up.
        /// </summary>
        /// <value>
        /// The value of button for save dossier note pop up.
        /// </value>
        public static string DossierNoteButtonIncreaseSize => GetResource(TextResourceKeys.DossierNoteButtonIncreaseSize);

        /// <summary>
        /// Gets the value of button for decreasing the size of dossier note pop up.
        /// </summary>
        /// <value>
        /// The value of button for save dossier note pop up.
        /// </value>
        public static string DossierNoteButtonDecreaseSize => GetResource(TextResourceKeys.DossierNoteButtonDecreaseSize);

        /// <summary>
        /// Gets the more options.
        /// </summary>
        /// <value>
        /// The more options.
        /// </value>
        public static string MoreOptions => GetResource(TextResourceKeys.MoreOptions);

        /// <summary>
        /// Gets the dossier note url placeholder.
        /// </summary>
        /// <value>
        /// The dossier note url placeholder.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string DossierNoteUrlPlaceholder => GetResource(TextResourceKeys.DossierNoteUrlPlaceholder);

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public static string Authors => GetResource(TextResourceKeys.Authors);

        /// <summary>
        /// Gets the dossier note Url.
        /// </summary>
        /// <value>
        /// The dossier note Url.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string DossierNoteUrl => GetResource(TextResourceKeys.DossierNoteUrl);

        /// <summary>
        /// Gets text for the checkbox related to save document in dossier option.
        /// </summary>
        /// <value>
        /// The add note text for save document in dossier option.
        /// </value>
        public static string SaveDocumentInDossierCheckBoxAddNote => GetResource(TextResourceKeys.SaveDocumentInDossierCheckBoxAddNote);

        /// <summary>
        /// Gets the header of detach dossier note pop up.
        /// </summary>
        /// <value>
        /// The header of detach dossier note pop up.
        /// </value>
        public static string DetachDossierNoteHeader => GetResource(TextResourceKeys.DetachDossierNoteHeader);

        /// <summary>
        /// Gets the rename.
        /// </summary>
        /// <value>
        /// The rename.
        /// </value>
        public static string Rename => GetResource(TextResourceKeys.Rename);

        /// <summary>
        /// Gets the name of the dossier results sub dossier  rename .
        /// </summary>
        /// <value>
        /// The name of the dossier results sub dossier  rename header.
        /// </value>
        public static string DossierResultsSubDossierRename => GetResource(TextResourceKeys.DossierResultsSubDossierRename);

        /// <summary>
        /// Gets the header of delete sub dossier pop up.
        /// </summary>
        /// <value>
        /// The header of delete sub dossier pop up.
        /// </value>
        public static string DeleteSubDossierHeader => GetResource(TextResourceKeys.DeleteSubDossierHeader);

        /// <summary>
        /// Gets the single linked alert count.
        /// </summary>
        /// <value>
        /// The single linked alert count.
        /// </value>
        public static string SingleLinkedAlertCount => GetResource(TextResourceKeys.SingleLinkedAlertCount);

        /// <summary>
        /// Gets the multiple linked alert count.
        /// </summary>
        /// <value>
        /// The multiple linked alert count.
        /// </value>
        public static string MultipleLinkedAlertCount => GetResource(TextResourceKeys.MultipleLinkedAlertCount);

        /// <summary>
        /// Gets the breadcrumb search text.
        /// </summary>
        /// <value>
        /// The breadcrumb search text.
        /// </value>
        public static string BreadcrumbSearchText => GetResource(TextResourceKeys.BreadcrumbSearchText);

        /// <summary>
        /// Gets the dossier result sub dossier preview property heading.
        /// </summary>
        /// <value>
        /// The dossier result sub dossier preview property heading.
        /// </value>
        public static string DossierResultSubDossierPreviewPropertyHeading => GetResource(TextResourceKeys.DossierResultSubDossierPreviewPropertyHeading);

        /// <summary>
        /// Gets the dossier result sub dossier preview last date.
        /// </summary>
        /// <value>
        /// The dossier result sub dossier preview last date.
        /// </value>
        public static string DossierResultSubDossierPreviewLastDate => GetResource(TextResourceKeys.DossierResultSubDossierPreviewLastDate);

        /// <summary>
        /// Gets the dossier result search in dossier place holder.
        /// </summary>
        /// <value>
        /// The dossier result search in dossier place holder.
        /// </value>
        public static string DossierResultSearchInDossierPlaceholder => GetResource(TextResourceKeys.DossierResultSearchInDossierPlaceholder);

        /// <summary>
        /// Gets the dossier result sub dossier title.
        /// </summary>
        /// <value>
        /// The dossier result sub dossier title.
        /// </value>
        public static string DossierResultSubDossierTitle => GetResource(TextResourceKeys.DossierResultSubDossierTitle);

        /// <summary>
        /// Gets the dossier result move place holder text.
        /// </summary>
        /// <value>
        /// The dossier result move place holder text.
        /// </value>
        public static string DossierResultMovePlaceholderText => GetResource(TextResourceKeys.DossierResultMovePlaceholderText);

        /// <summary>
        /// Gets the dossier result attached place holder text.
        /// </summary>
        /// <value>
        /// The dossier result attached place holder text.
        /// </value>
        public static string DossierResultAttachedPlaceholderText => GetResource(TextResourceKeys.DossierResultAttachedPlaceholderText);

        /// <summary>
        /// Gets the dossier result change note.
        /// </summary>
        /// <value>
        /// The dossier result change note.
        /// </value>
        public static string DossierResultChangeNote => GetResource(TextResourceKeys.DossierResultChangeNote);

        /// <summary>
        /// Gets the dossier result remove note.
        /// </summary>
        /// <value>
        /// The dossier result remove note.
        /// </value>
        public static string DossierResultRemoveNote => GetResource(TextResourceKeys.DossierResultRemoveNote);

        /// <summary>
        /// Gets the dossier result detach note.
        /// </summary>
        /// <value>
        /// The dossier result detach note.
        /// </value>
        public static string DossierResultDetachNote => GetResource(TextResourceKeys.DossierResultDetachNote);

        /// <summary>
        /// Gets the dossier result move note.
        /// </summary>
        /// <value>
        /// The dossier result move note.
        /// </value>
        public static string DossierResultMoveNote => GetResource(TextResourceKeys.DossierResultMoveNote);
        /// <summary>
        /// Gets the brief.
        /// </summary>
        /// <value>
        /// The brief.
        /// </value>
        public static string Brief => GetResource(TextResourceKeys.Brief);

        /// <summary>
        /// Gets the dossier result note preview created date.
        /// </summary>
        /// <value>
        /// The dossier result note preview created date.
        /// </value>
        public static string DossierResultNotePreviewCreatedDate => GetResource(TextResourceKeys.DossierResultNotePreviewCreatedDate);

        /// <summary>
        /// Gets the dossier result note preview last updated date.
        /// </summary>
        /// <value>
        /// The dossier result note preview last updated date.
        /// </value>
        public static string DossierResultNotePreviewLastUpdatedDate => GetResource(TextResourceKeys.DossierResultNotePreviewLastUpdatedDate);

        /// <summary>
        /// Gets the dossier result note preview created by.
        /// </summary>
        /// <value>
        /// The dossier result note preview created by.
        /// </value>
        public static string DossierResultNotePreviewCreatedBy => GetResource(TextResourceKeys.DossierResultNotePreviewCreatedBy);

        /// <summary>
        /// Gets the dossier result note preview last updated by.
        /// </summary>
        /// <value>
        /// The dossier result note preview last updated by.
        /// </value>
        public static string DossierResultNotePreviewLastUpdatedBy => GetResource(TextResourceKeys.DossierResultNotePreviewLastUpdatedBy);

        /// <summary>
        /// Gets the dossier result note preview note link.
        /// </summary>
        /// <value>
        /// The dossier result note preview note link.
        /// </value>
        public static string DossierResultNotePreviewNoteLink => GetResource(TextResourceKeys.DossierResultNotePreviewNoteLink);

        /// <summary>
        /// Gets the dossier result add note.
        /// </summary>
        /// <value>
        /// The dossier result add note.
        /// </value>
        public static string DossierResultAddNote => GetResource(TextResourceKeys.DossierResultAddNote);

        /// <summary>
        /// Gets the dossier result add section.
        /// </summary>
        /// <value>
        /// The dossier result add section.
        /// </value>
        public static string DossierResultAddSection => GetResource(TextResourceKeys.DossierResultAddSection);

        /// <summary>
        /// Gets the dossier result rename section.
        /// </summary>
        /// <value>
        /// The dossier result rename section.
        /// </value>
        public static string DossierResultRenameSection => GetResource(TextResourceKeys.DossierResultRenameSection);

        /// <summary>
        /// Gets the dossier result remove section.
        /// </summary>
        /// <value>
        /// The dossier result remove section.
        /// </value>
        public static string DossierResultRemoveSection => GetResource(TextResourceKeys.DossierResultRemoveSection);

        /// <summary>
        /// Gets the dossier result move sub dossier.
        /// </summary>
        /// <value>
        /// The dossier result move sub dossier.
        /// </value>
        public static string DossierResultMoveSubDossier => GetResource(TextResourceKeys.DossierResultMoveSubDossier);

        /// <summary>
        /// Gets the dossier result disconnect alert.
        /// </summary>
        /// <value>
        /// The dossier result disconnect alert.
        /// </value>
        public static string DossierResultDisconnectAlert => GetResource(TextResourceKeys.DossierResultDisconnectAlert);

        /// <summary>
        /// Gets the dossier result move document.
        /// </summary>
        /// <value>
        /// The dossier result move document.
        /// </value>
        public static string DossierResultMoveDocument => GetResource(TextResourceKeys.DossierResultMoveDocument);

        /// <summary>
        /// Gets the dossier result print summary.
        /// </summary>
        /// <value>
        /// The dossier result print summary.
        /// </value>
        public static string DossierResultPrintSummary => GetResource(TextResourceKeys.DossierResultPrintSummary);

        /// <summary>
        /// Gets the dossier collection result print summary.
        /// </summary>
        /// <value>
        /// The dossier collection result print summary.
        /// </value>
        public static string DossierCollectionResultPrintSummary => GetResource(TextResourceKeys.DossierCollectionResultPrintSummary);

        /// <summary>
        /// Gets the dossier result print total count plural.
        /// </summary>
        /// <value>
        /// The dossier result print total count plural.
        /// </value>
        public static string DossierResultPrintTotalCountPlural => GetResource(TextResourceKeys.DossierResultPrintTotalCountPlural);

        /// <summary>
        /// Gets the dossier result print total count singular.
        /// </summary>
        /// <value>
        /// The dossier result print total count singular.
        /// </value>
        public static string DossierResultPrintTotalCountSingular => GetResource(TextResourceKeys.DossierResultPrintTotalCountSingular);

        /// <summary>
        /// Gets the print dossier date.
        /// </summary>
        /// <value>
        /// The print dossier date.
        /// </value>
        public static string PrintDossierDate => GetResource(TextResourceKeys.PrintDossierDate);

        /// <summary>
        /// Gets the print collection date.
        /// </summary>
        /// <value>
        /// The print collection date.
        /// </value>
        public static string PrintCollectionDate => GetResource(TextResourceKeys.PrintCollectionDate);

        /// <summary>
        /// Gets the dossier result breadcrumb all result.
        /// </summary>
        /// <value>
        /// The dossier result breadcrumb all result.
        /// </value>
        public static string DossierResultBreadcrumbAllResult => GetResource(TextResourceKeys.DossierResultBreadcrumbAllResult);

        /// <summary>
        /// Gets the dossier result connect alert.
        /// </summary>
        /// <value>
        /// The dossier result connect alert.
        /// </value>
        public static string DossierResultConnectAlert => GetResource(TextResourceKeys.DossierResultConnectAlert);

        /// <summary>
        /// Gets the dossier result alert linked by user.
        /// </summary>
        /// <value>
        /// The dossier result alert linked by user.
        /// </value>
        public static string DossierResultAlertLinkedByUser => GetResource(TextResourceKeys.DossierResultAlertLinkedByUser);

        /// <summary>
        /// Gets the tooltip for Add Note icon
        /// </summary>
        /// <value>
        /// The tooltip for Add Note icon
        /// </value>
        public static string DossierResultsAddNoteTooltip => GetResource(TextResourceKeys.DossierResultsAddNoteTooltip);

        /// <summary>
        /// Gets the dossier result move place holder for sub dossier text.
        /// </summary>
        /// <value>
        /// The dossier result move place holder for sub dossier text.
        /// </value>
        public static string DossierResultSubDossierMovePlaceholderText => GetResource(TextResourceKeys.DossierResultSubDossierMovePlaceholderText);

        /// <summary>
        /// Gets the dossier result move within sub dossier place holder text.
        /// </summary>
        /// <value>
        /// The dossier result move within sub dossier place holder text.
        /// </value>
        public static string DossierResultMoveWithinSubDossierPlaceholderText => GetResource(TextResourceKeys.DossierResultMoveWithinSubDossierPlaceholderText);

        /// <summary>
        /// Gets the dossier results tool tip for edit mailing list.
        /// </summary>
        /// <value>
        /// The dossier results tool tip for edit mailing list.
        /// </value>
        public static string DossierResultsToolTipEditMailingList => GetResource(TextResourceKeys.DossierResultsToolTipEditMailingList);

        /// <summary>
        /// Gets the dossier result print collection total count plural.
        /// </summary>
        /// <value>
        /// The dossier result print collection total count plural.
        /// </value>
        public static string DossierResultPrintCollectionTotalCountPlural => GetResource(TextResourceKeys.DossierResultPrintCollectionTotalCountPlural);

        /// <summary>
        /// Gets the dossier result print collection total count singular.
        /// </summary>
        /// <value>
        /// The dossier result print collection total count singular.
        /// </value>
        public static string DossierResultPrintCollectionTotalCountSingular => GetResource(TextResourceKeys.DossierResultPrintCollectionTotalCountSingular);

        /// <summary>
        /// Gets the name of the dossier result print collection.
        /// </summary>
        /// <value>
        /// The name of the dossier result print collection.
        /// </value>
        public static string DossierResultPrintCollectionName => GetResource(TextResourceKeys.DossierResultPrintCollectionName);

        /// <summary>
        /// Gets the reports.
        /// </summary>
        /// <value>
        /// The reports.
        /// </value>
        public static string Reports => GetResource(TextResourceKeys.Reports);

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <value>
        /// The dossiers.
        /// </value>
        public static string Dossiers => GetResource(TextResourceKeys.Dossiers);

        /// <summary>
        /// Gets the name of the dossier overview report dossier.
        /// </summary>
        /// <value>
        /// The name of the dossier overview report dossier.
        /// </value>
        public static string DossierOverviewReportDossierName => GetResource(TextResourceKeys.DossierOverviewReportDossierName);

        /// <summary>
        /// Gets the name of the dossier overview report owner.
        /// </summary>
        /// <value>
        /// The name of the dossier overview report owner.
        /// </value>
        public static string DossierOverviewReportOwnerName => GetResource(TextResourceKeys.DossierOverviewReportOwnerName);

        /// <summary>
        /// Gets the dossier overview report document count.
        /// </summary>
        /// <value>
        /// The dossier overview report document count.
        /// </value>
        public static string DossierOverviewReportDocumentCount => GetResource(TextResourceKeys.DossierOverviewReportDocumentCount);

        /// <summary>
        /// Gets the dossier overview report owner.
        /// </summary>
        /// <value>
        /// The dossier overview report owner.
        /// </value>
        public static string DossierOverviewReportOwner => GetResource(TextResourceKeys.DossierOverviewReportOwner);

        /// <summary>
        /// Gets the type of the dossier overview report sharing.
        /// </summary>
        /// <value>
        /// The type of the dossier overview report sharing.
        /// </value>
        public static string DossierOverviewReportSharingType => GetResource(TextResourceKeys.DossierOverviewReportSharingType);

        /// <summary>
        /// Gets the dossier overview report last updated.
        /// </summary>
        /// <value>
        /// The dossier overview report last updated.
        /// </value>
        public static string DossierOverviewReportLastUpdated => GetResource(TextResourceKeys.DossierOverviewReportLastUpdated);

        /// <summary>
        /// Gets the dossier overview report all departments.
        /// </summary>
        /// <value>
        /// The dossier overview report all departments.
        /// </value>
        public static string DossierOverviewReportAllDepartments => GetResource(TextResourceKeys.DossierOverviewReportAllDepartments);

        /// <summary>
        /// Gets the no department.
        /// </summary>
        /// <value>
        /// The no department.
        /// </value>
        public static string NoDepartment => GetResource(TextResourceKeys.NoDepartment);

        /// <summary>
        /// Gets the dossier overview header.
        /// </summary>
        /// <value>
        /// The dossier overview header.
        /// </value>
        public static string DossierOverviewHeader => GetResource(TextResourceKeys.DossierOverviewHeader);

        /// <summary>
        /// Gets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public static string SearchText => GetResource(TextResourceKeys.SearchText);

        /// <summary>
        /// Gets the search text inside lexicon.
        /// </summary>
        /// <value>
        /// The search text inside lexicon.
        /// </value>
        public static string SearchTextInsideLexicon => GetResource(TextResourceKeys.SearchTextInsideLexicon);

        /// <summary>
        /// Gets the report submenu dossiers.
        /// </summary>
        /// <value>
        /// The report submenu dossiers.
        /// </value>
        public static string ReportSubmenuExternalDossiers => GetResource(TextResourceKeys.ReportSubmenuExternalDossiers);


        /// <summary>
        /// Gets the external dossier overview report approval status.
        /// </summary>
        /// <value>
        /// The external dossier overview report approval status.
        /// </value>
        public static string ExternalDossierOverviewReportApprovalStatus => GetResource(TextResourceKeys.ExternalDossierOverviewReportApprovalStatus);

        /// <summary>
        /// Gets the dossier overview report options.
        /// </summary>
        /// <value>
        /// The dossier overview report options.
        /// </value>
        public static string ExternalDossierOverviewReportOptions => GetResource(TextResourceKeys.ExternalDossierOverviewReportOptions);

        /// <summary>
        /// Gets the external dossier overview header.
        /// </summary>
        /// <value>
        /// The external dossier overview header.
        /// </value>
        public static string ExternalDossierOverviewHeader => GetResource(TextResourceKeys.ExternalDossierOverviewHeader);

        /// <summary>
        /// Gets the name of the external dossier overview report dossier.
        /// </summary>
        /// <value>
        /// The name of the external dossier overview report dossier.
        /// </value>
        public static string ExternalDossierOverviewReportDossierName => GetResource(TextResourceKeys.ExternalDossierOverviewReportDossierName);

        /// <summary>
        /// Gets the external dossier overview report owner.
        /// </summary>
        /// <value>
        /// The external dossier overview report owner.
        /// </value>
        public static string ExternalDossierOverviewReportOwner => GetResource(TextResourceKeys.ExternalDossierOverviewReportOwner);

        /// <summary>
        /// Gets the external dossier overview report shared to.
        /// </summary>
        /// <value>
        /// The external dossier overview report shared to.
        /// </value>
        public static string ExternalDossierOverviewReportSharedUser => GetResource(TextResourceKeys.ExternalDossierOverviewReportSharedUser);

        /// <summary>
        /// Gets the external dossier overview report awaited.
        /// </summary>
        /// <value>
        /// The external dossier overview report awaited.
        /// </value>
        public static string ExternalDossierOverviewReportAwaited => GetResource(TextResourceKeys.ExternalDossierOverviewReportAwaited);

        /// <summary>
        /// Gets the external dossier overview report accepted.
        /// </summary>
        /// <value>
        /// The external dossier overview report accepted.
        /// </value>
        public static string ExternalDossierOverviewReportAccepted => GetResource(TextResourceKeys.ExternalDossierOverviewReportAccepted);

        /// <summary>
        /// Gets the external dossier overview report rejected.
        /// </summary>
        /// <value>
        /// The external dossier overview report rejected.
        /// </value>
        public static string ExternalDossierOverviewReportRejected => GetResource(TextResourceKeys.ExternalDossierOverviewReportRejected);

        /// <summary>
        /// Gets the name of the external dossier overview report company.
        /// </summary>
        /// <value>
        /// The name of the external dossier overview report company.
        /// </value>
        public static string ExternalDossierOverviewReportSharedUserCompanyName => GetResource(TextResourceKeys.ExternalDossierOverviewReportSharedUserCompanyName);

        /// <summary>
        /// Gets the external dossier overview report action.
        /// </summary>
        /// <value>
        /// The external dossier overview report action.
        /// </value>
        public static string ExternalDossierOverviewReportAction => GetResource(TextResourceKeys.ExternalDossierOverviewReportAction);

        /// <summary>
        /// Gets the admin reports print warning.
        /// </summary>
        /// <value>
        /// The admin reports print warning.
        /// </value>
        public static string AdminReportsPrintWarning => GetResource(TextResourceKeys.AdminReportsPrintWarning);

        /// <summary>
        /// Gets the dossier sharing confirmed message.
        /// </summary>
        /// <value>
        /// The dossier sharing confirmed message.
        /// </value>
        public static string DossierSharingConfirmedMessage => GetResource(TextResourceKeys.DossierSharingConfirmedMessage);

        /// <summary>
        /// Gets the no documents message.
        /// </summary>
        /// <value>
        /// The no documents message.
        /// </value>
        public static string NoDocuments => GetResource(TextResourceKeys.NoDocuments);

        /// <summary>
        /// Gets the sub dossier document count message for more than one document.
        /// </summary>
        /// <value>
        /// The sub dossier document count message for more than one document.
        /// </value>
        public static string SubDossierDocumentCountMultipleMessage => GetResource(TextResourceKeys.SubDossierDocumentCountMultipleMessage);

        /// <summary>
        /// Gets the delete dossier confirmation message for multiple selection.
        /// </summary>
        /// <value>
        /// The delete dossier confirmation message for multiple selection.
        /// </value>
        public static string DeleteDossierConfirmationMessageForMultipleSelection => GetResource(TextResourceKeys.DeleteDossierConfirmationMessageForMultipleSelection);

        /// <summary>
        /// Gets the delete dossier confirmation message for owner shared.
        /// </summary>
        /// <value>
        /// The delete dossier confirmation message for owner shared.
        /// </value>
        public static string DeleteDossierConfirmationMessageForOwnerShared => GetResource(TextResourceKeys.DeleteDossierConfirmationMessageForOwnerShared);

        /// <summary>
        /// Gets the delete dossier confirmation message for owner private.
        /// </summary>
        /// <value>
        /// The delete dossier confirmation message for owner private.
        /// </value>
        public static string DeleteDossierConfirmationMessageForOwnerPrivate => GetResource(TextResourceKeys.DeleteDossierConfirmationMessageForOwnerPrivate);

        /// <summary>
        /// Gets the delete dossier confirmation message for shared user.
        /// </summary>
        /// <value>
        /// The delete dossier confirmation message for shared user.
        /// </value>
        public static string DeleteDossierConfirmationMessageForSharedUser => GetResource(TextResourceKeys.DeleteDossierConfirmationMessageForSharedUser);

        /// <summary>
        /// Gets the success message of dossier updated in pop up.
        /// </summary>
        /// <value>
        /// The success message of dossier updated in pop up.
        /// </value>
        public static string EditDossierDossierUpdated => GetResource(TextResourceKeys.EditDossierDossierUpdated);

        /// <summary>
        /// Gets the edit dossier not found.
        /// </summary>
        /// <value>
        /// The edit dossier not found.
        /// </value>
        public static string EditDossierNotFound => GetResource(TextResourceKeys.EditDossierNotFound);

        /// <summary>
        /// Gets the dossier list no filter found.
        /// </summary>
        /// <value>
        /// The dossier list no filter found.
        /// </value>
        public static string DossierListNoFilterFound => GetResource(TextResourceKeys.DossierListNoFilterFound);

        /// <summary>
        /// Gets the dossier list no result found.
        /// </summary>
        /// <value>
        /// The dossier list no result found.
        /// </value>
        public static string DossierListNoResultFound => GetResource(TextResourceKeys.DossierListNoResultFound);

        /// <summary>
        /// Gets the confirmation message of delete document in dossier in pop up.
        /// </summary>
        /// <value>
        /// The confirmation message of delete document in dossier in pop up.
        /// </value>
        public static string DeleteDocumentInDossierConfirmation => GetResource(TextResourceKeys.DeleteDocumentInDossierConfirmation);

        /// <summary>
        /// Gets the info message of user have no rights to change owner of selected dossier(s) in pop up.
        /// </summary>
        /// <value>
        /// The info message of user have no rights to change owner of selected dossier(s) in pop up.
        /// </value>
        public static string ChangeOwnerUserNotOwnerOfDossiers => GetResource(TextResourceKeys.ChangeOwnerUserNotOwnerOfDossiers);

        /// <summary>
        /// Gets the info message for user to select the new owner of selected dossier(s) in pop up.
        /// </summary>
        /// <value>
        /// The info message for user to select the new owner of selected dossier(s) in pop up.
        /// </value>
        public static string ChangeOwnerSelectNewOwnerOfDossier => GetResource(TextResourceKeys.ChangeOwnerSelectNewOwnerOfDossier);

        /// <summary>
        /// Gets the warning message to select owner for at least one selected dossier(s) in pop up.
        /// </summary>
        /// <value>
        /// The warning message to select owner for at least one selected dossier(s) in pop up.
        /// </value>
        // ReSharper disable once IdentifierTypo
        public static string ChangeOwnerSelectOwnerForAtleastOneDossier => GetResource(TextResourceKeys.ChangeOwnerSelectOwnerForAtleastOneDossier);

        /// <summary>
        /// Gets the change owner alert ownership.
        /// </summary>
        /// <value>
        /// The change owner alert ownership.
        /// </value>
        public static string ChangeOwnerAlertOwnership => GetResource(TextResourceKeys.ChangeOwnerAlertOwnership);

        /// <summary>
        /// Gets the save empty dossier dossier added.
        /// </summary>
        /// <value>
        /// The save empty dossier dossier added.
        /// </value>
        public static string SaveEmptyDossierDossierAdded => GetResource(TextResourceKeys.SaveEmptyDossierDossierAdded);

        /// <summary>
        /// Gets the confirmation message in delete sub dossier pop up.
        /// </summary>
        /// <value>
        /// The confirmation message in delete sub dossier pop up.
        /// </value>
        public static string DeleteSubDossierConfirmationMessage => GetResource(TextResourceKeys.DeleteSubDossierConfirmationMessage);

        /// <summary>
        /// Gets the detach dossier note confirmation message.
        /// </summary>
        /// <value>
        /// The detach dossier note confirmation message.
        /// </value>
        public static string DetachDossierNoteConfirmationMessage => GetResource(TextResourceKeys.DetachDossierNoteConfirmationMessage);

        /// <summary>
        /// Gets the dossier note incorrect date main.
        /// </summary>
        /// <value>
        /// The dossier note incorrect date main.
        /// </value>
        public static string DossierNoteIncorrectDateMain => GetResource(TextResourceKeys.DossierNoteIncorrectDateMain);

        /// <summary>
        /// Gets the dossier results share sharing changed.
        /// </summary>
        /// <value>
        /// The dossier results share sharing changed.
        /// </value>
        public static string DossierResultsShareSharingChanged => GetResource(TextResourceKeys.DossierResultsShareSharingChanged);

        /// <summary>
        /// Gets the sharing access automatic complete name help.
        /// </summary>
        /// <value>
        /// The sharing access automatic complete name help.
        /// </value>
        public static string SharingAccessAutoCompleteNameHelp => GetResource(TextResourceKeys.SharingAccessAutoCompleteNameHelp);

        /// <summary>
        /// Gets the email not exist.
        /// </summary>
        /// <value>
        /// The email not exist.
        /// </value>
        public static string DossierSharingEmailNotExist => GetResource(TextResourceKeys.DossierSharingEmailNotExist);

        /// <summary>
        /// Gets the dossier sharing some email address are invalid.
        /// </summary>
        /// <value>
        /// The dossier sharing some email address are invalid.
        /// </value>
        public static string DossierSharingSomeEmailAddressAreInvalid => GetResource(TextResourceKeys.DossierSharingSomeEmailAddressAreInvalid);

        /// <summary>
        /// Gets the dossier sharing email request sent successfully.
        /// </summary>
        /// <value>
        /// The dossier sharing email request sent successfully.
        /// </value>
        public static string DossierSharingEmailRequestSentSuccessfully => GetResource(TextResourceKeys.DossierSharingEmailRequestSentSuccessfully);

        /// <summary>
        /// Gets the move sub dossier sub dossier can not move.
        /// </summary>
        /// <value>
        /// The move sub dossier sub dossier can not move.
        /// </value>
        public static string MoveSubDossierSubDossierCannotMove => GetResource(TextResourceKeys.MoveSubDossierSubDossierCannotMove);

        /// <summary>
        /// Gets the dossier result only subsection exists.
        /// </summary>
        /// <value>
        /// The dossier result only subsection exists.
        /// </value>
        public static string DossierResultOnlySubsectionExists => GetResource(TextResourceKeys.DossierResultOnlySubsectionExists);

        /// <summary>
        /// Gets the dossier result no result exists.
        /// </summary>
        /// <value>
        /// The dossier result no result exists.
        /// </value>
        public static string DossierResultNoResultExists => GetResource(TextResourceKeys.DossierResultNoResultExists);

        /// <summary>
        /// Gets the dossier result no access.
        /// </summary>
        /// <value>
        /// The dossier result no access.
        /// </value>
        public static string DossierResultNoAccess => GetResource(TextResourceKeys.DossierResultNoAccess);

        /// <summary>
        /// Gets the dossier result maximum dossier document limit.
        /// </summary>
        /// <value>
        /// The dossier result maximum dossier document limit.
        /// </value>
        public static string DossierResultMaxNewsletterDocumentLimit => GetResource(TextResourceKeys.DossierResultMaxNewsletterDocumentLimit);

        /// <summary>
        /// Gets the save dossier note time out message.
        /// </summary>
        /// <value>
        /// The save dossier note time out message.
        /// </value>
        public static string SaveDossierNoteTimeoutMessage => GetResource(TextResourceKeys.SaveDossierNoteTimeoutMessage);

        /// <summary>
        /// Gets the export dossier to PDF no document found or no access message.
        /// </summary>
        /// <value>
        /// The export dossier to PDF no document found or no access message.
        /// </value>
        public static string ExportDossierToPdfNoDocumentFoundOrNoAccessMessage => GetResource(TextResourceKeys.ExportDossierToPdfNoDocumentFoundOrNoAccessMessage);

        /// <summary>
        /// Gets the dossier already confirmed text.
        /// </summary>
        /// <value>
        /// The dossier already confirmed text.
        /// </value>
        public static string DossierAlreadyConfirmedText => GetResource(TextResourceKeys.DossierAlreadyConfirmedText);

        /// <summary>
        /// Gets the dossier share confirmed text.
        /// </summary>
        /// <value>
        /// The dossier share confirmed text.
        /// </value>
        public static string DossierShareConfirmedText => GetResource(TextResourceKeys.DossierShareConfirmedText);

        /// <summary>
        /// Gets the dossier not accessible text.
        /// </summary>
        /// <value>
        /// The dossier not accessible text.
        /// </value>
        public static string DossierNotAccessibleText => GetResource(TextResourceKeys.DossierNotAccessibleText);

        /// <summary>
        /// Gets the admin user import bottom text.
        /// </summary>
        /// <value>
        /// The admin user import bottom text.
        /// </value>
        public static string AdminUserImportBottomText => GetResource(TextResourceKeys.AdminUserImportBottomText);

        /// <summary>
        /// Gets the admin user import select file.
        /// </summary>
        /// <value>
        /// The admin user import select file.
        /// </value>
        public static string AdminUserImportSelectFile => GetResource(TextResourceKeys.AdminUserImportSelectFile);

        /// <summary>
        /// Gets the type of the admin user import invalid file.
        /// </summary>
        /// <value>
        /// The type of the admin user import invalid file.
        /// </value>
        public static string AdminUserImportInvalidFileType => GetResource(TextResourceKeys.AdminUserImportInvalidFileType);

        /// <summary>
        /// Gets the admin user import successfully.
        /// </summary>
        /// <value>
        /// The admin user import successfully.
        /// </value>
        public static string AdminUserImportSuccessfully => GetResource(TextResourceKeys.AdminUserImportSuccessfully);

        /// <summary>
        /// Gets the admin user import invalid data.
        /// </summary>
        /// <value>
        /// The admin user import invalid data.
        /// </value>
        public static string AdminUserImportInvalidData => GetResource(TextResourceKeys.AdminUserImportInvalidData);

        /// <summary>
        /// Gets the admin user import file supported.
        /// </summary>
        /// <value>
        /// The admin user import file supported.
        /// </value>
        public static string AdminUserImportFileSupported => GetResource(TextResourceKeys.AdminUserImportFileSupported);

        /// <summary>
        /// Gets the digibieb import file supported.
        /// </summary>
        /// <value>
        /// The digibieb import file supported.
        /// </value>
        public static string AdminDigibiebImportFileSupported => GetResource(TextResourceKeys.AdminDigibiebImportFileSupported);

        /// <summary>
        /// Gets the admin user import invalid file format.
        /// </summary>
        /// <value>
        /// The admin user import invalid file format.
        /// </value>
        public static string AdminUserImportInvalidFileFormat => GetResource(TextResourceKeys.AdminUserImportInvalidFileFormat);

        /// <summary>
        /// Gets the admin excluded public source save success message.
        /// </summary>
        /// <value>
        /// The admin excluded public source save success message.
        /// </value>
        public static string AdminExcludedPublicSourceSaveSuccessMessage => GetResource(TextResourceKeys.AdminExcludedPublicSourceSaveSuccessMessage);

        /// <summary>
        /// Gets the admin excluded public source save invalid data.
        /// </summary>
        /// <value>
        /// The admin excluded public source save invalid data.
        /// </value>
        public static string AdminExcludedPublicSourceSaveInvalidData => GetResource(TextResourceKeys.AdminExcludedPublicSourceSaveInvalidData);

        /// <summary>
        /// Gets the admin public source sub site mapping no data found.
        /// </summary>
        /// <value>
        /// The admin public source sub site mapping no data found.
        /// </value>
        public static string AdminPublicSourceSubSiteMappingNoDataFound => GetResource(TextResourceKeys.AdminPublicSourceSubSiteMappingNoDataFound);

        /// <summary>
        /// Gets the admin public source sub site mapping save success.
        /// </summary>
        /// <value>
        /// The admin public source sub site mapping save success.
        /// </value>
        public static string AdminPublicSourceSubSiteMappingSaveSuccess => GetResource(TextResourceKeys.AdminPublicSourceSubSiteMappingSaveSuccess);

        /// <summary>
        /// Gets the admin public source sub site mapping save failed.
        /// </summary>
        /// <value>
        /// The admin public source sub site mapping save failed.
        /// </value>
        public static string AdminPublicSourceSubSiteMappingSaveFailed => GetResource(TextResourceKeys.AdminPublicSourceSubSiteMappingSaveFailed);

        /// <summary>
        /// Gets the admin public source sub site mapping no access.
        /// </summary>
        /// <value>
        /// The admin public source sub site mapping no access.
        /// </value>
        public static string AdminPublicSourceSubSiteMappingNoAccessMessage => GetResource(TextResourceKeys.AdminPublicSourceSubSiteMappingNoAccessMessage);

        /// <summary>
        /// Gets the change owner user not owner of custom filter.
        /// </summary>
        /// <value>
        /// The change owner user not owner of custom filter.
        /// </value>
        public static string ChangeOwnerUserNotOwnerOfCustomFilter => GetResource(TextResourceKeys.ChangeOwnerUserNotOwnerOfCustomFilter);

        /// <summary>
        /// Gets the change owner select new owner of custom filter.
        /// </summary>
        /// <value>
        /// The change owner select new owner of custom filter.
        /// </value>
        public static string ChangeOwnerSelectNewOwnerOfCustomFilter => GetResource(TextResourceKeys.ChangeOwnerSelectNewOwnerOfCustomFilter);

        /// <summary>
        /// Gets the change owner select owner for at least one custom filter.
        /// </summary>
        /// <value>
        /// The change owner select owner for at least one custom filter.
        /// </value>
        public static string ChangeOwnerSelectOwnerForAtleastOneCustomFilter => GetResource(TextResourceKeys.ChangeOwnerSelectOwnerForAtleastOneCustomFilter);

        /// <summary>
        /// Gets the admin paid access code sub site mapping save success message.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping save success message.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingSaveSuccessMessage => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingSaveSuccessMessage);

        /// <summary>
        /// Gets the admin paid access code sub site mapping save data not found.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping save data not found.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingSaveDataNotFound => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingSaveDataNotFound);

        /// <summary>
        /// Gets the admin paid access code sub site mapping no access code assign.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping no access code assign.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingNoAccessCodeAssign => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingNoAccessCodeAssign);

        /// <summary>
        /// Gets the admin publisher contract no access code assigned message.
        /// </summary>
        /// <value>
        /// The admin publisher contract no access code assigned message.
        /// </value>
        public static string AdminPublisherContractNoAccessCodeAssignedMessage => GetResource(TextResourceKeys.AdminPublisherContractNoAccessCodeAssignedMessage);

        /// <summary>
        /// Gets the admin publisher contract invalid data message.
        /// </summary>
        /// <value>
        /// The admin publisher contract invalid data message.
        /// </value>
        public static string AdminPublisherContractInvalidDataMessage => GetResource(TextResourceKeys.AdminPublisherContractInvalidDataMessage);

        /// <summary>
        /// Gets the admin publisher contract invalid data sub message.
        /// </summary>
        /// <value>
        /// The admin publisher contract invalid data sub message.
        /// </value>
        public static string AdminPublisherContractInvalidDataSubMessage => GetResource(TextResourceKeys.AdminPublisherContractInvalidDataSubMessage);

        /// <summary>
        /// Gets the admin publisher contract save success message.
        /// </summary>
        /// <value>
        /// The admin publisher contract save success message.
        /// </value>
        public static string AdminPublisherContractSaveSuccessMessage => GetResource(TextResourceKeys.AdminPublisherContractSaveSuccessMessage);

        /// <summary>
        /// Gets the admin publisher contract save success sub message.
        /// </summary>
        /// <value>
        /// The admin publisher contract save success sub message.
        /// </value>
        public static string AdminPublisherContractSaveSuccessSubMessage => GetResource(TextResourceKeys.AdminPublisherContractSaveSuccessSubMessage);

        /// <summary>
        /// Gets the alert overview report message when open from user detail.
        /// </summary>
        /// <value>
        /// The alert overview report message when open from user detail.
        /// </value>
        public static string AlertOverviewReportFromUserDetailPage => GetResource(TextResourceKeys.AlertOverviewReportFromUserDetailPage);

        /// <summary>
        /// Gets the admin company publisher sso button standard settings.
        /// </summary>
        /// <value>
        /// The admin company publisher sso button standard settings.
        /// </value>
        public static string AdminCompanyPublisherSsoButtonStandardSettings => GetResource(TextResourceKeys.AdminCompanyPublisherSsoButtonStandardSettings);

        /// <summary>
        /// Gets the administrator company publisher sso subscription header.
        /// </summary>
        /// <value>
        /// The administrator company publisher sso subscription header.
        /// </value>
        public static string AdministratorCompanyPublisherSsoSubscriptionHeader => GetResource(TextResourceKeys.AdministratorCompanyPublisherSsoSubscriptionHeader);

        /// <summary>
        /// Gets the administrator company publisher sso setting header.
        /// </summary>
        /// <value>
        /// The administrator company publisher sso setting header.
        /// </value>
        public static string AdministratorCompanyPublisherSsoSettingHeader => GetResource(TextResourceKeys.AdministratorCompanyPublisherSsoSettingHeader);

        /// <summary>
        /// Gets the site.
        /// </summary>
        /// <value>
        /// The site.
        /// </value>
        public static string Site => GetResource(TextResourceKeys.Site);

        /// <summary>
        /// Gets the partial access.
        /// </summary>
        /// <value>
        /// The partial access.
        /// </value>
        public static string PartialAccess => GetResource(TextResourceKeys.PartialAccess);

        /// <summary>
        /// Gets the full access.
        /// </summary>
        /// <value>
        /// The full access.
        /// </value>
        public static string FullAccess => GetResource(TextResourceKeys.FullAccess);

        /// <summary>
        /// Gets the publication access report publisher name column header.
        /// </summary>
        /// <value>
        /// The publication access report publisher name column header.
        /// </value>
        public static string PublicationAccessReportPublisherName => GetResource(TextResourceKeys.PublicationAccessReportPublisherName);

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public static string Sources => GetResource(TextResourceKeys.Sources);

        /// <summary>
        /// Gets the admin submenu paid access code sub site mapping.
        /// </summary>
        /// <value>
        /// The admin submenu paid access code sub site mapping.
        /// </value>
        public static string AdminSubmenuPaidAccessCodeSubSiteMapping => GetResource(TextResourceKeys.AdminSubmenuPaidAccessCodeSubSiteMapping);

        /// <summary>
        /// Gets the admin paid access code sub site mapping not assigned.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping not assigned.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingNotAssigned => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingNotAssigned);

        /// <summary>
        /// Gets the admin paid access code sub site mapping menu.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping menu.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingMenu => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingMenu);

        /// <summary>
        /// Gets the admin paid access code sub site mapping select criteria.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping select criteria.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingSelectCriteria => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingSelectCriteria);

        /// <summary>
        /// Gets the admin paid access code sub site mapping automatic complete text.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping automatic complete text.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingAutoCompleteText => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingAutoCompleteText);

        /// <summary>
        /// Gets the admin paid access code sub site mapping all.
        /// </summary>
        /// <value>
        /// The admin paid access code sub site mapping all.
        /// </value>
        public static string AdminPaidAccessCodeSubSiteMappingAll => GetResource(TextResourceKeys.AdminPaidAccessCodeSubSiteMappingAll);

        /// <summary>
        /// Gets the admin publisher contract breadcrumb.
        /// </summary>
        /// <value>
        /// The admin publisher contract breadcrumb.
        /// </value>
        public static string AdminPublisherContractBreadcrumb => GetResource(TextResourceKeys.AdminPublisherContractBreadcrumb);

        /// <summary>
        /// Gets the admin publisher contract start.
        /// </summary>
        /// <value>
        /// The admin publisher contract contract start.
        /// </value>
        public static string AdminPublisherContractStart => GetResource(TextResourceKeys.AdminPublisherContractStart);

        /// <summary>
        /// Gets the admin publisher contract end.
        /// </summary>
        /// <value>
        /// The admin publisher contract contract end.
        /// </value>
        public static string AdminPublisherContractEnd => GetResource(TextResourceKeys.AdminPublisherContractEnd);

        /// <summary>
        /// Gets the admin publisher contract.
        /// </summary>
        /// <value>
        /// The admin publisher contract contract.
        /// </value>
        public static string AdminPublisherContract => GetResource(TextResourceKeys.AdminPublisherContract);

        /// <summary>
        /// Gets the admin publisher contract no contract.
        /// </summary>
        /// <value>
        /// The admin publisher contract no contract.
        /// </value>
        public static string AdminPublisherContractNoContract => GetResource(TextResourceKeys.AdminPublisherContractNoContract);

        /// <summary>
        /// Gets the type of the admin publisher contract contract.
        /// </summary>
        /// <value>
        /// The type of the admin publisher contract contract.
        /// </value>
        public static string AdminPublisherContractType => GetResource(TextResourceKeys.AdminPublisherContractType);

        /// <summary>
        /// Gets the admin publisher contract no access codes assignment.
        /// </summary>
        /// <value>
        /// The admin publisher contract no access codes assignment.
        /// </value>
        public static string AdminPublisherContractNoAccessCodesAssignment => GetResource(TextResourceKeys.AdminPublisherContractNoAccessCodesAssignment);

        /// <summary>
        /// Gets the admin preview color selection button gray background.
        /// </summary>
        /// <value>
        /// The admin preview color selection button gray background.
        /// </value>
        public static string AdminPreviewColorSelectionButtonGrayBackground => GetResource(TextResourceKeys.AdminPreviewColorSelectionButtonGrayBackground);

        /// <summary>
        /// Gets the admin preview color selection button white background.
        /// </summary>
        /// <value>
        /// The admin preview color selection button white background.
        /// </value>
        public static string AdminPreviewColorSelectionButtonWhiteBackground => GetResource(TextResourceKeys.AdminPreviewColorSelectionButtonWhiteBackground);

        /// <summary>
        /// Gets the admin preview color selection label gray background.
        /// </summary>
        /// <value>
        /// The admin preview color selection label gray background.
        /// </value>
        public static string AdminPreviewColorSelectionLabelGrayBackground => GetResource(TextResourceKeys.AdminPreviewColorSelectionLabelGrayBackground);

        /// <summary>
        /// Gets the admin preview color selection label white background.
        /// </summary>
        /// <value>
        /// The admin preview color selection label white background.
        /// </value>
        public static string AdminPreviewColorSelectionLabelWhiteBackground => GetResource(TextResourceKeys.AdminPreviewColorSelectionLabelWhiteBackground);

        /// <summary>
        /// Gets the admin preview color selection menu item one.
        /// </summary>
        /// <value>
        /// The admin preview color selection menu item one.
        /// </value>
        public static string AdminPreviewColorSelectionMenuItemOne => GetResource(TextResourceKeys.AdminPreviewColorSelectionMenuItemOne);

        /// <summary>
        /// Gets the admin preview color selection menu item three.
        /// </summary>
        /// <value>
        /// The admin preview color selection menu item three.
        /// </value>
        public static string AdminPreviewColorSelectionMenuItemThree => GetResource(TextResourceKeys.AdminPreviewColorSelectionMenuItemThree);

        /// <summary>
        /// Gets the admin preview color selection menu item two.
        /// </summary>
        /// <value>
        /// The admin preview color selection menu item two.
        /// </value>
        public static string AdminPreviewColorSelectionMenuItemTwo => GetResource(TextResourceKeys.AdminPreviewColorSelectionMenuItemTwo);

        /// <summary>
        /// Gets the admin preview color selection menu one.
        /// </summary>
        /// <value>
        /// The admin preview color selection menu one.
        /// </value>
        public static string AdminPreviewColorSelectionMenuOne => GetResource(TextResourceKeys.AdminPreviewColorSelectionMenuOne);

        /// <summary>
        /// Gets the admin preview color selection menu three.
        /// </summary>
        /// <value>
        /// The admin preview color selection menu three.
        /// </value>
        public static string AdminPreviewColorSelectionMenuThree => GetResource(TextResourceKeys.AdminPreviewColorSelectionMenuThree);

        /// <summary>
        /// Gets the admin preview color selection menu two.
        /// </summary>
        /// <value>
        /// The admin preview color selection menu two.
        /// </value>
        public static string AdminPreviewColorSelectionMenuTwo => GetResource(TextResourceKeys.AdminPreviewColorSelectionMenuTwo);

        /// <summary>
        /// Gets the admin preview color selection first selection.
        /// </summary>
        /// <value>
        /// The admin preview color selection first selection.
        /// </value>
        public static string AdminPreviewColorSelectionFirstSelection => GetResource(TextResourceKeys.AdminPreviewColorSelectionFirstSelection);

        /// <summary>
        /// Gets the admin preview color selection second selection.
        /// </summary>
        /// <value>
        /// The admin preview color selection second selection.
        /// </value>
        public static string AdminPreviewColorSelectionSecondSelection => GetResource(TextResourceKeys.AdminPreviewColorSelectionSecondSelection);

        /// <summary>
        /// Gets the admin preview color selection third selection.
        /// </summary>
        /// <value>
        /// The admin preview color selection third selection.
        /// </value>
        public static string AdminPreviewColorSelectionThirdSelection => GetResource(TextResourceKeys.AdminPreviewColorSelectionThirdSelection);

        /// <summary>
        /// Gets the add text.
        /// </summary>
        /// <value>
        /// The add text.
        /// </value>
        public static string AddText => GetResource(TextResourceKeys.AddText);

        /// <summary>
        /// Gets the deactivated.
        /// </summary>
        /// <value>
        /// The deactivated.
        /// </value>
        public static string Deactivated => GetResource(TextResourceKeys.Deactivated);

        /// <summary>
        /// Gets the warning message of invalid RSS feed URL.
        /// </summary>
        /// <value>
        /// The warning message of invalid RSS feed URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AddRssFeedInvalidUrlMessage => GetResource(TextResourceKeys.AddRssFeedInvalidUrlMessage);

        /// <summary>
        /// Gets the warning message of RSS feed URL already exist.
        /// </summary>
        /// <value>
        /// The warning message of RSS feed URL already exist.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AddRssFeedUrlAlreadyExistMessage => GetResource(TextResourceKeys.AddRssFeedUrlAlreadyExistMessage);

        /// <summary>
        /// Gets the warning message of RSS feed URL maximum limit reached.
        /// </summary>
        /// <value>
        /// The warning message of RSS feed URL maximum limit reached.
        /// </value>
        public static string AddRssFeedMaximumLimitReachedMessage => GetResource(TextResourceKeys.AddRssFeedMaximumLimitReachedMessage);

        /// <summary>
        /// Gets the add RSS feed invalid URL.
        /// </summary>
        /// <value>
        /// The warning message of RSS feed invalid URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string AddRssFeedInvalidUrl => GetResource(TextResourceKeys.AddRssFeedInvalidUrl);

        /// <summary>
        /// Gets the admin menu features list.
        /// </summary>
        /// <value>
        /// The admin menu features list.
        /// </value>
        public static string AdminMenuFeaturesList => GetResource(TextResourceKeys.AdminMenuFeaturesList);

        /// <summary>
        /// Gets the admin feature page header.
        /// </summary>
        /// <value>
        /// The admin feature page header.
        /// </value>
        public static string AdminFeaturePageHeader => GetResource(TextResourceKeys.AdminFeaturePageHeader);

        /// <summary>
        /// Gets the admin menu feature access setting.
        /// </summary>
        /// <value>
        /// The admin menu feature access setting.
        /// </value>
        public static string AdminMenuFeatureAccessSetting => GetResource(TextResourceKeys.AdminMenuFeatureAccessSetting);

        /// <summary>
        /// Gets the admin feature access company.
        /// </summary>
        /// <value>
        /// The admin feature access company.
        /// </value>
        public static string AdminFeatureAccessCompany => GetResource(TextResourceKeys.AdminFeatureAccessCompany);

        /// <summary>
        /// Gets the admin feature access user.
        /// </summary>
        /// <value>
        /// The admin feature access user.
        /// </value>
        public static string AdminFeatureAccessUser => GetResource(TextResourceKeys.AdminFeatureAccessUser);

        /// <summary>
        /// Gets the admin feature access role.
        /// </summary>
        /// <value>
        /// The admin feature access role.
        /// </value>
        public static string AdminFeatureAccessRole => GetResource(TextResourceKeys.AdminFeatureAccessRole);

        /// <summary>
        /// Gets the admin feature access is enabled.
        /// </summary>
        /// <value>
        /// The admin feature access is enabled.
        /// </value>
        public static string AdminFeatureAccessIsEnabled => GetResource(TextResourceKeys.AdminFeatureAccessIsEnabled);

        /// <summary>
        /// Gets the button add.
        /// </summary>
        /// <value>
        /// The button add.
        /// </value>
        public static string ButtonAdd => GetResource(TextResourceKeys.ButtonAdd);

        /// <summary>
        /// Gets the admin feature access edit header text.
        /// </summary>
        /// <value>
        /// The admin feature access edit header text.
        /// </value>
        public static string AdminFeatureAccessEditHeaderText => GetResource(TextResourceKeys.AdminFeatureAccessEditHeaderText);

        /// <summary>
        /// Gets the admin feature access delete text.
        /// </summary>
        /// <value>
        /// The admin feature access delete text.
        /// </value>
        public static string AdminFeatureAccessDeleteText => GetResource(TextResourceKeys.AdminFeatureAccessDeleteText);

        /// <summary>
        /// Gets the admin feature access delete header.
        /// </summary>
        /// <value>
        /// The admin feature access delete header.
        /// </value>
        public static string AdminFeatureAccessDeleteHeader => GetResource(TextResourceKeys.AdminFeatureAccessDeleteHeader);

        /// <summary>
        /// Gets the role list header.
        /// </summary>
        /// <value>
        /// The role list header.
        /// </value>
        public static string AdminFeatureRoleListHeader => GetResource(TextResourceKeys.AdminFeatureRoleListHeader);

        /// <summary>
        /// Gets the admin feature access feature text.
        /// </summary>
        /// <value>
        /// The admin feature access feature text.
        /// </value>
        public static string AdminFeatureAccessFeatureText => GetResource(TextResourceKeys.AdminFeatureAccessFeatureText);

        /// <summary>
        /// Gets the admin feature role all companies access.
        /// </summary>
        /// <value>
        /// The admin feature role all companies access.
        /// </value>
        public static string AdminFeatureRoleAllCompaniesAccess => GetResource(TextResourceKeys.AdminFeatureRoleAllCompaniesAccess);

        /// <summary>
        /// Gets the admin find user placeholder.
        /// </summary>
        /// <value>
        /// The admin find user placeholder.
        /// </value>
        public static string AdminFindUserPlaceholder => GetResource(TextResourceKeys.AdminFindUserPlaceholder);

        /// <summary>
        /// Gets the admin features not found.
        /// </summary>
        /// <value>
        /// The admin features not found.
        /// </value>
        public static string AdminFeaturesNotFound => GetResource(TextResourceKeys.AdminFeaturesNotFound);

        /// <summary>
        /// Gets the admin feature save unsuccessful.
        /// </summary>
        /// <value>
        /// The admin feature save unsuccessful.
        /// </value>
        public static string AdminFeatureSaveUnsuccessful => GetResource(TextResourceKeys.AdminFeatureSaveUnsuccessful);

        /// <summary>
        /// Gets the admin feature access role required.
        /// </summary>
        /// <value>
        /// The admin feature access role required.
        /// </value>
        public static string AdminFeatureAccessRoleRequired => GetResource(TextResourceKeys.AdminFeatureAccessRoleRequired);


        /// <summary>
        /// Gets the admin feature access user required.
        /// </summary>
        /// <value>
        /// The admin feature access user required.
        /// </value>
        public static string AdminFeatureAccessUserRequired => GetResource(TextResourceKeys.AdminFeatureAccessUserRequired);

        /// <summary>
        /// Gets the no records.
        /// </summary>
        /// <value>
        /// The no records.
        /// </value>
        public static string NoRecords => GetResource(TextResourceKeys.NoRecords);

        /// <summary>
        /// Gets the edit.
        /// </summary>
        /// <value>
        /// The edit.
        /// </value>
        public static string Edit => GetResource(TextResourceKeys.Edit);

        /// <summary>
        /// Gets the company detail option log visited document and source.
        /// </summary>
        /// <value>
        /// The company detail option log visited document and source.
        /// </value>
        public static string CompanyDetailOptionLogVisitedDocumentAndSource => GetResource(TextResourceKeys.CompanyDetailOptionLogVisitedDocumentAndSource);

        /// <summary>
        /// Gets the is show separate widget for company internal news.
        /// </summary>
        /// <value>
        /// The is show separate widget for company internal news.
        /// </value>
        public static string IsShowSeparateWidgetForCompanyInternalNews => GetResource(TextResourceKeys.IsShowSeparateWidgetForCompanyInternalNews);

        /// <summary>
        /// Gets the admin feature activate for all users.
        /// </summary>
        /// <value>
        /// The admin feature activate for all users.
        /// </value>
        public static string AdminFeatureActivateForAllUsers => GetResource(TextResourceKeys.AdminFeatureActivateForAllUsers);

        /// <summary>
        /// Gets the admin feature remarks.
        /// </summary>
        /// <value>
        /// The admin feature remarks.
        /// </value>
        public static string AdminFeatureRemarks => GetResource(TextResourceKeys.AdminFeatureRemarks);

        /// <summary>
        /// Gets the admin feature code.
        /// </summary>
        /// <value>
        /// The admin feature code.
        /// </value>
        public static string AdminFeatureCode => GetResource(TextResourceKeys.AdminFeatureCode);

        /// <summary>
        /// Gets the name of the admin feature.
        /// </summary>
        /// <value>
        /// The name of the admin feature.
        /// </value>
        public static string AdminFeatureName => GetResource(TextResourceKeys.AdminFeatureName);

        /// <summary>
        /// Gets the admin company detail option panel.
        /// </summary>
        /// <value>
        /// The admin company detail option panel.
        /// </value>
        public static string AdminCompanyDetailOptionPanel => GetResource(TextResourceKeys.AdminCompanyDetailOptionPanel);

        /// <summary>
        /// Gets the audit trail graph report left y axis.
        /// </summary>
        /// <value>
        /// The audit trail graph report left y axis.
        /// </value>
        public static string AuditTrailGraphReportLeftYAxis => GetResource(TextResourceKeys.AuditTrailGraphReportLeftYAxis);

        /// <summary>
        /// Gets the audit trail graph report right y axis.
        /// </summary>
        /// <value>
        /// The audit trail graph report right y axis.
        /// </value>
        public static string AuditTrailGraphReportRightYAxis => GetResource(TextResourceKeys.AuditTrailGraphReportRightYAxis);

        /// <summary>
        /// Gets the audit trail graph report free series.
        /// </summary>
        /// <value>
        /// The audit trail graph report free series.
        /// </value>
        public static string AuditTrailGraphReportFreeSeries => GetResource(TextResourceKeys.AuditTrailGraphReportFreeSeries);

        /// <summary>
        /// Gets the audit trail graph report paid series.
        /// </summary>
        /// <value>
        /// The audit trail graph report paid series.
        /// </value>
        public static string AuditTrailGraphReportPaidSeries => GetResource(TextResourceKeys.AuditTrailGraphReportPaidSeries);

        /// <summary>
        /// Gets the audit trail graph report maximum series.
        /// </summary>
        /// <value>
        /// The audit trail graph report maximum series.
        /// </value>
        public static string AuditTrailGraphReportMaxSeries => GetResource(TextResourceKeys.AuditTrailGraphReportMaxSeries);

        /// <summary>
        /// Gets the audit trail graph report free users.
        /// </summary>
        /// <value>
        /// The audit trail graph report free users.
        /// </value>
        public static string AuditTrailGraphReportFreeUsers => GetResource(TextResourceKeys.AuditTrailGraphReportFreeUsers);

        /// <summary>
        /// Gets the audit trail graph report paid users.
        /// </summary>
        /// <value>
        /// The audit trail graph report paid users.
        /// </value>
        public static string AuditTrailGraphReportPaidUsers => GetResource(TextResourceKeys.AuditTrailGraphReportPaidUsers);

        /// <summary>
        /// Gets the audit trail graph report maximum users.
        /// </summary>
        /// <value>
        /// The audit trail graph report maximum users.
        /// </value>
        public static string AuditTrailGraphReportMaxUsers => GetResource(TextResourceKeys.AuditTrailGraphReportMaxUsers);

        /// <summary>
        /// Gets the type of the publisher contract.
        /// </summary>
        /// <value>
        /// The type of the publisher contract.
        /// </value>
        public static string PublisherContractType => GetResource(TextResourceKeys.PublisherContractType);

        /// <summary>
        /// Gets the chart report users.
        /// </summary>
        /// <value>
        /// The chart report users.
        /// </value>
        public static string ChartReportUsers => GetResource(TextResourceKeys.ChartReportUsers);

        /// <summary>
        /// Gets the chart report view tooltip text.
        /// </summary>
        /// <value>
        /// The chart report view tooltip text.
        /// </value>
        public static string ChartReportViewTooltipText => GetResource(TextResourceKeys.ChartReportViewTooltipText);

        /// <summary>
        /// Gets the chart report watch tooltip text.
        /// </summary>
        /// <value>
        /// The chart report watch tooltip text.
        /// </value>
        public static string ChartReportWatchTooltipText => GetResource(TextResourceKeys.ChartReportWatchTooltipText);

        /// <summary>
        /// Gets the chart report go back text.
        /// </summary>
        /// <value>
        /// The chart report go back text.
        /// </value>
        public static string ChartReportGoBackText => GetResource(TextResourceKeys.ChartReportGoBackText);

        /// <summary>
        /// Gets the chart report view details message.
        /// </summary>
        /// <value>
        /// The chart report view details message.
        /// </value>
        public static string ChartReportViewDetailsMessage => GetResource(TextResourceKeys.ChartReportViewDetailsMessage);

        /// <summary>
        /// Gets the chart report users text.
        /// </summary>
        /// <value>
        /// The chart report users text.
        /// </value>
        public static string ChartReportUsersText => GetResource(TextResourceKeys.ChartReportUsersText);

        /// <summary>
        /// Gets the chart report views text.
        /// </summary>
        /// <value>
        /// The chart report views text.
        /// </value>
        public static string ChartReportViewsText => GetResource(TextResourceKeys.ChartReportViewsText);

        /// <summary>
        /// Gets the chart report views lowercase text.
        /// </summary>
        /// <value>
        /// The chart report views lowercase text.
        /// </value>
        public static string ChartReportViewsLowercaseText => GetResource(TextResourceKeys.ChartReportViewsLowercaseText);

        /// <summary>
        /// Gets the report period year.
        /// </summary>
        /// <value>
        /// The report period year.
        /// </value>
        public static string ReportPeriodYear => GetResource(TextResourceKeys.ReportPeriodYear);

        /// <summary>
        /// Gets the report period quarter.
        /// </summary>
        /// <value>
        /// The report period quarter.
        /// </value>
        public static string ReportPeriodQuarter => GetResource(TextResourceKeys.ReportPeriodQuarter);

        /// <summary>
        /// Gets the report period month.
        /// </summary>
        /// <value>
        /// The report period month.
        /// </value>
        public static string ReportPeriodMonth => GetResource(TextResourceKeys.ReportPeriodMonth);

        /// <summary>
        /// Gets the report period week.
        /// </summary>
        /// <value>
        /// The report period week.
        /// </value>
        public static string ReportPeriodWeek => GetResource(TextResourceKeys.ReportPeriodWeek);

        /// <summary>
        /// Gets the admin publisher sso authentication field definitions.
        /// </summary>
        /// <value>
        /// The admin publisher sso authentication field definitions.
        /// </value>
        public static string AdminPublisherSsoOAuthFieldDefinitions => GetResource(TextResourceKeys.AdminPublisherSsoOAuthFieldDefinitions);

        /// <summary>
        /// Gets the admin publisher sso authentication scope.
        /// </summary>
        /// <value>
        /// The admin publisher sso authentication scope.
        /// </value>
        public static string AdminPublisherSsoOAuthScope => GetResource(TextResourceKeys.AdminPublisherSsoOAuthScope);

        /// <summary>
        /// Gets the name of the admin publisher sso authentication user.
        /// </summary>
        /// <value>
        /// The name of the admin publisher sso authentication user.
        /// </value>
        public static string AdminPublisherSsoOAuthUserName => GetResource(TextResourceKeys.AdminPublisherSsoOAuthUserName);

        /// <summary>
        /// Gets the admin publisher sso authentication password.
        /// </summary>
        /// <value>
        /// The admin publisher sso authentication password.
        /// </value>
        public static string AdminPublisherSsoOAuthPassword => GetResource(TextResourceKeys.AdminPublisherSsoOAuthPassword);

        /// <summary>
        /// Gets the admin publisher sso oauth scope required.
        /// </summary>
        /// <value>
        /// The admin publisher sso oauth scope required.
        /// </value>
        public static string AdminPublisherSsoOAuthScopeRequired => GetResource(TextResourceKeys.AdminPublisherSsoOAuthScopeRequired);

        /// <summary>
        /// Gets the admin publisher sso authentication user name required.
        /// </summary>
        /// <value>
        /// The admin publisher sso authentication user name required.
        /// </value>
        public static string AdminPublisherSsoOAuthUserNameRequired => GetResource(TextResourceKeys.AdminPublisherSsoOAuthUserNameRequired);

        /// <summary>
        /// Gets the admin publisher sso authentication password required.
        /// </summary>
        /// <value>
        /// The admin publisher sso authentication password required.
        /// </value>
        public static string AdminPublisherSsoOAuthPasswordRequired => GetResource(TextResourceKeys.AdminPublisherSsoOAuthPasswordRequired);

        /// <summary>
        /// Gets the admin publisher sso protocol or method.
        /// </summary>
        /// <value>
        /// The admin publisher sso protocol or method.
        /// </value>
        public static string AdminPublisherSsoProtocolOrMethod => GetResource(TextResourceKeys.AdminPublisherSsoProtocolOrMethod);

        /// <summary>
        /// Gets the admin publisher sso JWT secret.
        /// </summary>
        /// <value>
        /// The admin publisher sso JWT secret.
        /// </value>
        public static string AdminPublisherSsoJwtSecret => GetResource(TextResourceKeys.AdminPublisherSsoJwtSecret);

        /// <summary>
        /// Gets the admin publisher sso JWT issuer.
        /// </summary>
        /// <value>
        /// The admin publisher sso JWT issuer.
        /// </value>
        public static string AdminPublisherSsoJwtIssuer => GetResource(TextResourceKeys.AdminPublisherSsoJwtIssuer);

        /// <summary>
        /// Gets the internal.
        /// </summary>
        /// <value>
        /// The internal.
        /// </value>
        public static string Internal => GetResource(TextResourceKeys.Internal);

        /// <summary>
        /// Gets the not.
        /// </summary>
        /// <value>
        /// The not.
        /// </value>
        public static string Not => GetResource(TextResourceKeys.Not);

        /// <summary>
        /// Gets the type of the admin company detail pilot.
        /// </summary>
        /// <value>
        /// The type of the admin company detail pilot.
        /// </value>
        public static string AdminCompanyDetailPilotType => GetResource(TextResourceKeys.AdminCompanyDetailPilotType);

        /// <summary>
        /// Gets the admin report export and email.
        /// </summary>
        /// <value>
        /// The admin report export and email.
        /// </value>
        public static string AdminReportExportAndEmail => GetResource(TextResourceKeys.AdminReportExportAndEmail);

        /// <summary>
        /// Gets the admin report print.
        /// </summary>
        /// <value>
        /// The admin report print.
        /// </value>
        public static string AdminReportPrint => GetResource(TextResourceKeys.AdminReportPrint);

        /// <summary>
        /// Gets the admin website tours not found.
        /// </summary>
        /// <value>
        /// The admin website tours not found.
        /// </value>
        public static string AdminWebsiteToursNotFound => GetResource(TextResourceKeys.AdminWebsiteToursNotFound);

        /// <summary>
        /// Gets the website tour.
        /// </summary>
        /// <value>
        /// The website tour.
        /// </value>
        public static string AdminMenuWebsiteTour => GetResource(TextResourceKeys.AdminMenuWebsiteTour);

        /// <summary>
        /// Gets the admin website tour page title.
        /// </summary>
        /// <value>
        /// The admin website tour page title.
        /// </value>
        public static string AdminWebsiteTourPageTitle => GetResource(TextResourceKeys.AdminWebsiteTourPageTitle);

        /// <summary>
        /// Gets the admin website tour preview.
        /// </summary>
        /// <value>
        /// The admin website tour preview.
        /// </value>
        public static string AdminWebsiteTourPreview => GetResource(TextResourceKeys.AdminWebsiteTourPreview);

        /// <summary>
        /// Gets the admin website tour is enabled.
        /// </summary>
        /// <value>
        /// The admin website tour is enabled.
        /// </value>
        public static string AdminWebsiteTourIsEnabled => GetResource(TextResourceKeys.AdminWebsiteTourIsEnabled);

        /// <summary>
        /// Gets the admin website tour is new feature.
        /// </summary>
        /// <value>
        /// The admin website tour is new feature.
        /// </value>
        public static string AdminWebsiteTourIsNewFeature => GetResource(TextResourceKeys.AdminWebsiteTourIsNewFeature);

        /// <summary>
        /// Gets the admin website tour automatic trigger.
        /// </summary>
        /// <value>
        /// The admin website tour automatic trigger.
        /// </value>
        public static string AdminWebsiteTourAutoTrigger => GetResource(TextResourceKeys.AdminWebsiteTourAutoTrigger);

        /// <summary>
        /// Gets the admin digibieb access right.
        /// </summary>
        /// <value>
        /// The admin digibieb access right.
        /// </value>
        public static string AdminDigibiebAccessRight => GetResource(TextResourceKeys.AdminDigibiebAccessRight);

        /// <summary>
        /// Gets the admin digibieb import select file.
        /// </summary>
        /// <value>
        /// The admin digibieb import select file.
        /// </value>
        public static string AdminDigibiebImportSelectFile => GetResource(TextResourceKeys.AdminDigibiebImportSelectFile);

        /// <summary>
        /// Gets the type of the admin digibieb import invalid file.
        /// </summary>
        /// <value>
        /// The type of the admin digibieb import invalid file.
        /// </value>
        public static string AdminDigibiebImportInvalidFileType => GetResource(TextResourceKeys.AdminDigibiebImportInvalidFileType);

        /// <summary>
        /// Gets the admin digibieb import invalid format.
        /// </summary>
        /// <value>
        /// The admin digibieb import invalid format.
        /// </value>
        public static string AdminDigibiebImportInvalidFormat => GetResource(TextResourceKeys.AdminDigibiebImportInvalidFormat);

        /// <summary>
        /// Gets the admin digibieb import.
        /// </summary>
        /// <value>
        /// The admin digibieb import.
        /// </value>
        public static string AdminDigibiebImport => GetResource(TextResourceKeys.AdminDigibiebImport);

        /// <summary>
        /// Gets the admin digibieb upload successfully.
        /// </summary>
        /// <value>
        /// The admin digibieb upload successfully.
        /// </value>
        public static string AdminDigibiebUploadSuccessfully => GetResource(TextResourceKeys.AdminDigibiebUploadSuccessfully);

        /// <summary>
        /// Gets the admin digibieb Mandatory field missing.
        /// </summary>
        /// <value>
        /// The admin digibieb Mandatory field missing.
        /// </value>
        public static string AdminDigibiebMandatoryFieldMissing => GetResource(TextResourceKeys.AdminDigibiebMandatoryFieldMissing);

        /// <summary>
        /// Gets the admin digibieb shop.
        /// </summary>
        /// <value>
        /// The admin digibieb shop.
        /// </value>
        public static string AdminDigibiebShop => GetResource(TextResourceKeys.AdminDigibiebShop);

        /// <summary>
        /// Gets the admin digibieb book list no book found.
        /// </summary>
        /// <value>
        /// The admin digibieb book list no book found.
        /// </value>
        public static string AdminDigibiebBooklistNoBookFound => GetResource(TextResourceKeys.AdminDigibiebBooklistNoBookFound);

        /// <summary>
        /// Gets the admin digibieb book list search book.
        /// </summary>
        /// <value>
        /// The admin digibieb book list search book.
        /// </value>
        public static string AdminDigibiebBooklistSearchBook => GetResource(TextResourceKeys.AdminDigibiebBooklistSearchBook);

        /// <summary>
        /// Gets the admin digibieb book list information.
        /// </summary>
        /// <value>
        /// The admin digibieb book list information.
        /// </value>
        public static string AdminDigibiebBooklistInformation => GetResource(TextResourceKeys.AdminDigibiebBooklistInformation);

        /// <summary>
        /// Gets the admin digibieb book list books found.
        /// </summary>
        /// <value>
        /// The admin digibieb book list books found.
        /// </value>
        public static string AdminDigibiebBooklistBooksFound => GetResource(TextResourceKeys.AdminDigibiebBooklistBooksFound);

        /// <summary>
        /// Gets the admin digibieb book list default search.
        /// </summary>
        /// <value>
        /// The admin digibieb book list default search.
        /// </value>
        public static string AdminDigibiebBooklistDefaultSearch => GetResource(TextResourceKeys.AdminDigibiebBooklistDefaultSearch);


        /// <summary>
        /// Gets the admin library alert default search.
        /// </summary>
        /// <value>
        /// The admin library alert default search.
        /// </value>
        public static string AdminLibraryAlertDefaultSearch => GetResource(TextResourceKeys.AdminLibraryAlertDefaultSearch);

        /// <summary>
        /// Gets the admin library alert multiple result.
        /// </summary>
        /// <value>
        /// The admin library alert multiple result.
        /// </value>
        public static string AdminLibraryAlertMultipleResult => GetResource(TextResourceKeys.AdminLibraryAlertMultipleResult);


        /// <summary>
        /// Gets the admin library alert single result.
        /// </summary>
        /// <value>
        /// The admin library alert single result.
        /// </value>
        public static string AdminLibraryAlertSingleResult => GetResource(TextResourceKeys.AdminLibraryAlertSingleResult);

        /// <summary>
        /// Gets the digibieb export.
        /// </summary>
        /// <value>
        /// The digibieb export.
        /// </value>
        public static string DigibiebExport => GetResource(TextResourceKeys.DigibiebExport);

        /// <summary>
        /// Gets the admin digibieb status.
        /// </summary>
        /// <value>
        /// The admin digibieb status.
        /// </value>
        public static string AdminDigibiebStatus => GetResource(TextResourceKeys.AdminDigibiebStatus);

        /// <summary>
        /// Gets the admin digibieb extend license.
        /// </summary>
        /// <value>
        /// The admin digibieb extend license.
        /// </value>
        public static string AdminDigibiebExtendLicense => GetResource(TextResourceKeys.AdminDigibiebExtendLicense);

        /// <summary>
        /// Gets the admin digibieb blocked.
        /// </summary>
        /// <value>
        /// The admin digibieb blocked.
        /// </value>
        public static string AdminDigibiebBlocked => GetResource(TextResourceKeys.AdminDigibiebBlocked);

        /// <summary>
        /// Gets the admin digibieb library converter.
        /// </summary>
        /// <value>
        /// The admin digibieb library converter.
        /// </value>
        public static string AdminDigibiebLibraryConverter => GetResource(TextResourceKeys.AdminDigibiebLibraryConverter);


        /// <summary>
        /// Gets the administrator menu digibieb shop.
        /// </summary>
        /// <value>
        /// The administrator menu digibieb shop.
        /// </value>
        public static string AdministratorMenuDigibiebShop => GetResource(TextResourceKeys.AdministratorMenuDigibiebShop);

        /// <summary>
        /// Gets the admin digibieb no book selected.
        /// </summary>
        /// <value>
        /// The admin digibieb no book selected.
        /// </value>
        public static string AdminDigibiebNoBookSelected => GetResource(TextResourceKeys.AdminDigibiebNoBookSelected);

        /// <summary>
        /// Gets the admin digibieb no book selected.
        /// </summary>
        /// <value>
        /// The admin digibieb no book selected.
        /// </value>
        public static string AdminDigibiebSingleBookSelected => GetResource(TextResourceKeys.AdminDigibiebSingleBookSelected);


        /// <summary>
        /// Gets the admin digibieb source.
        /// </summary>
        /// <value>
        /// The admin digibieb source.
        /// </value>
        public static string AdminDigibiebSource => GetResource(TextResourceKeys.AdminDigibiebSource);

        /// <summary>
        /// Gets the administrator release book user lock header.
        /// </summary>
        /// <value>
        /// The administrator release book user lock header.
        /// </value>
        public static string AdministratorReleaseBookUserLockHeader => GetResource(TextResourceKeys.AdministratorReleaseBookUserLockHeader);

        /// <summary>
        /// Gets the administrator release book user lock message.
        /// </summary>
        /// <value>
        /// The administrator release book user lock message.
        /// </value>
        public static string AdministratorReleaseBookUserLockMessage => GetResource(TextResourceKeys.AdministratorReleaseBookUserLockMessage);

        /// <summary>
        /// Gets the admin digibieb access right delete confirmation.
        /// </summary>
        /// <value>
        /// The admin digibieb access right delete confirmation.
        /// </value>
        public static string AdminDigibiebAccessRightDeleteConfirmation => GetResource(TextResourceKeys.AdminDigibiebAccessRightDeleteConfirmation);

        /// <summary>
        /// Gets the administrator menu digibieb order.
        /// </summary>
        /// <value>
        /// The administrator menu digibieb order.
        /// </value>
        public static string AdministratorMenuDigibiebOrder => GetResource(TextResourceKeys.AdministratorMenuDigibiebOrder);

        /// <summary>
        /// Gets the administrator menu digibieb notification.
        /// </summary>
        /// <value>
        /// The administrator menu digibieb notification.
        /// </value>
        public static string AdministratorMenuDigibiebNotification => GetResource(TextResourceKeys.AdministratorMenuDigibiebNotification);

        /// <summary>
        /// Gets the administrator digibieb total book.
        /// </summary>
        /// <value>
        /// The administrator digibieb total book.
        /// </value>
        public static string AdminDigibiebTotalBook => GetResource(TextResourceKeys.AdminDigibiebTotalBook);

        /// <summary>
        /// Gets the administrator digibieb purchase.
        /// </summary>
        /// <value>
        /// The administrator digibieb purchase.
        /// </value>
        public static string AdminDigibiebPurchase => GetResource(TextResourceKeys.AdminDigibiebPurchase);

        /// <summary>
        /// Gets the admin digibieb summary.
        /// </summary>
        /// <value>
        /// The admin digibieb summary.
        /// </value>
        public static string AdminDigibiebSummary => GetResource(TextResourceKeys.AdminDigibiebSummary);

        /// <summary>
        /// Gets the admin digibieb purchased message.
        /// </summary>
        /// <value>
        /// The admin digibieb purchased message.
        /// </value>
        public static string AdminDigibiebPurchasedMessage => GetResource(TextResourceKeys.AdminDigibiebPurchasedMessage);

        /// <summary>
        /// Gets the admin digibieb order.
        /// </summary>
        /// <value>
        /// The admin digibieb order.
        /// </value>
        public static string AdminDigibiebOrder => GetResource(TextResourceKeys.AdminDigibiebOrder);

        /// <summary>
        /// Gets the admin digibieb order agreement.
        /// </summary>
        /// <value>
        /// The admin digibieb order agreement.
        /// </value>
        public static string AdminDigibiebOrderAgreement => GetResource(TextResourceKeys.AdminDigibiebOrderAgreement);

        /// <summary>
        /// Gets the digibieb print watermark.
        /// </summary>
        /// <value>
        /// The digibieb print watermark.
        /// </value>
        public static string DigibiebPrintWatermark => GetResource(TextResourceKeys.DigibiebPrintWatermark);

        /// <summary>
        /// Gets the admin digibieb save order message.
        /// </summary>
        /// <value>
        /// The admin digibieb save order message.
        /// </value>
        public static string AdminDigibiebSaveOrderMessage => GetResource(TextResourceKeys.AdminDigibiebSaveOrderMessage);


        /// <summary>
        /// Gets the admin digibieb sub menu order.
        /// </summary>
        /// <value>
        /// The admin digibieb sub menu order.
        /// </value>
        public static string AdminDigibiebSubmenuOrder => GetResource(TextResourceKeys.AdminDigibiebSubmenuOrder);

        /// <summary>
        /// Gets the admin digibieb submenu my order.
        /// </summary>
        /// <value>
        /// The admin digibieb submenu my order.
        /// </value>
        public static string AdminDigibiebSubmenuMyOrder => GetResource(TextResourceKeys.AdminDigibiebSubmenuMyOrder);

        /// <summary>
        /// Gets the admin digibieb submenu upload book.
        /// </summary>
        /// <value>
        /// The admin digibieb submenu upload book.
        /// </value>
        public static string AdminDigibiebSubmenuUploadBook => GetResource(TextResourceKeys.AdminDigibiebSubmenuUploadBook);

        /// <summary>
        /// Gets the admin digibieb start date.
        /// </summary>
        /// <value>
        /// The admin digibieb start date.
        /// </value>
        public static string AdminDigibiebStartDate => GetResource(TextResourceKeys.AdminDigibiebStartDate);

        /// <summary>
        /// Gets the admin digibieb end date.
        /// </summary>
        /// <value>
        /// The admin digibieb end date.
        /// </value>
        public static string AdminDigibiebEndDate => GetResource(TextResourceKeys.AdminDigibiebEndDate);

        /// <summary>
        /// Gets the admin digibieb order message.
        /// </summary>
        /// <value>
        /// The admin digibieb order message.
        /// </value>
        public static string AdminDigibiebOrderMessage => GetResource(TextResourceKeys.AdminDigibiebOrderMessage);

        /// <summary>
        /// Gets the admin digibieb order sub message.
        /// </summary>
        /// <value>
        /// The admin digibieb order sub message.
        /// </value>
        public static string AdminDigibiebOrderSubMessage => GetResource(TextResourceKeys.AdminDigibiebOrderSubMessage);

        /// <summary>
        /// Gets the admin digibieb order note.
        /// </summary>
        /// <value>
        /// The admin digibieb order note.
        /// </value>
        public static string AdminDigibiebOrderNote => GetResource(TextResourceKeys.AdminDigibiebOrderNote);

        /// <summary>
        /// Gets the administrator move user.
        /// </summary>
        /// <value>
        /// The administrator move user.
        /// </value>
        public static string AdministratorMoveUser => GetResource(TextResourceKeys.AdministratorMoveUser);

        /// <summary>
        /// Gets the issbn.
        /// </summary>
        /// <value>
        /// The issbn.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Issn")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string IsbnIssn => GetResource(TextResourceKeys.IsbnIssn);

        /// <summary>
        /// Gets the admin digibieb import no data.
        /// </summary>
        /// <value>
        /// The admin digibieb import no data.
        /// </value>
        public static string AdminDigibiebImportNoData => GetResource(TextResourceKeys.AdminDigibiebImportNoData);

        /// <summary>
        /// Gets the admin digibieb import invalid isbn.
        /// </summary>
        /// <value>
        /// The admin digibieb import invalid isbn.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string AdminDigibiebImportInvalidIsbn => GetResource(TextResourceKeys.AdminDigibiebImportInvalidIsbn);

        /// <summary>
        /// Gets the admin digibieb import duplicate isbn.
        /// </summary>
        /// <value>
        /// The admin digibieb import duplicate isbn.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Isbn")]
        public static string AdminDigibiebImportDuplicateIsbn => GetResource(TextResourceKeys.AdminDigibiebImportDuplicateIsbn);

        /// <summary>
        /// Gets the admin digibieb license value.
        /// </summary>
        /// <value>
        /// The admin digibieb license value.
        /// </value>
        public static string AdminDigibiebLicenseValue => GetResource(TextResourceKeys.AdminDigibiebLicenseValue);

        /// <summary>
        /// Gets the admin library reference.
        /// </summary>
        /// <value>
        /// The admin library reference.
        /// </value>
        public static string AdminLibraryReference => GetResource(TextResourceKeys.AdminLibraryReference);

        /// <summary>
        /// Gets the admin library placeholder reference.
        /// </summary>
        /// <value>
        /// The admin library placeholder reference.
        /// </value>
        public static string AdminLibraryPlaceholderReference => GetResource(TextResourceKeys.AdminLibraryPlaceholderReference);

        #endregion
    }
}