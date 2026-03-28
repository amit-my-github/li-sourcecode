using LI.Resources.Localization;
using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Resources
{
    public static partial class TextResources
    {
        #region Properties

        /// <summary>
        /// Gets the publication number.
        /// </summary>
        /// <value>
        /// The publication number.
        /// </value>
        public static string PublicationNumber => GetResource(TextResourceKeys.PublicationNumber);

        /// <summary>
        /// Gets the search sorting relevance.
        /// </summary>
        /// <value>
        /// The search sorting relevance.
        /// </value>
        public static string SearchSortingRelevance => GetResource(TextResourceKeys.SearchSortingRelevance);

        /// <summary>
        /// Gets the search sorting publication date.
        /// </summary>
        /// <value>
        /// The search sorting publication date.
        /// </value>
        public static string SearchSortingPublicationDate => GetResource(TextResourceKeys.SearchSortingPublicationDate);

        /// <summary>
        /// Gets the search sorting enactment date.
        /// </summary>
        /// <value>
        /// The search sorting enactment date.
        /// </value>
        public static string SearchSortingEnactmentDate => GetResource(TextResourceKeys.SearchSortingEnactmentDate);

        /// <summary>
        /// Gets the search sorting publication date asc.
        /// </summary>
        /// <value>
        /// The search sorting publication date asc.
        /// </value>
        public static string SearchSortingPublicationDateAsc => GetResource(TextResourceKeys.SearchSortingPublicationDateAsc);

        /// <summary>
        /// Gets the document preview metadata reference case numbers.
        /// </summary>
        /// <value>
        /// The document preview metadata reference case numbers.
        /// </value>
        public static string DocumentPreviewMetadataReferenceCaseNumbers => GetResource(TextResourceKeys.DocumentPreviewMetadataReferenceCaseNumbers);

        /// <summary>
        /// Gets the document preview metadata reference.
        /// </summary>
        /// <value>
        /// The document preview metadata reference.
        /// </value>
        // ReSharper disable once IdentifierTypo
        public static string DocumentPreviewMetadataReferenceEclis => GetResource(TextResourceKeys.DocumentPreviewMetadataReferenceEclis);

        /// <summary>
        /// Gets the search power filter parliament dossier number text.
        /// </summary>
        /// <value>
        /// The search power filter parliament dossier number text.
        /// </value>
        public static string SearchPowerFilterParliamentDossierNumberText => GetResource(TextResourceKeys.SearchPowerFilterParliamentDossierNumberText);

        /// <summary>
        /// Gets the search inside place holder.
        /// </summary>
        /// <value>
        /// The search inside place holder.
        /// </value>
        public static string SearchInsidePlaceholder => GetResource(TextResourceKeys.SearchInsidePlaceholder);


        /// <summary>
        /// Gets the document preview link show in original source.
        /// </summary>
        /// <value>
        /// The document preview link show in original source.
        /// </value>
        public static string DocumentPreviewLinkShowInOriginalSource => GetResource(TextResourceKeys.DocumentPreviewLinkShowInOriginalSource);

        /// <summary>
        /// Gets the search profile header.
        /// </summary>
        /// <value>
        /// The search profile header.
        /// </value>
        public static string SearchProfileHeader => GetResource(TextResourceKeys.SearchProfileHeader);

        /// <summary>
        /// Gets the search profile filters used.
        /// </summary>
        /// <value>
        /// The search profile filters used.
        /// </value>
        public static string SearchProfileFiltersUsed => GetResource(TextResourceKeys.SearchProfileFiltersUsed);

        /// <summary>
        /// Gets the search profile thesaurus terms.
        /// </summary>
        /// <value>
        /// The search profile thesaurus terms.
        /// </value>
        public static string SearchProfileThesaurusTerms => GetResource(TextResourceKeys.SearchProfileThesaurusTerms);

        /// <summary>
        /// Gets the search profile other search terms.
        /// </summary>
        /// <value>
        /// The search profile other search terms.
        /// </value>
        public static string SearchProfileOtherSearchTerms => GetResource(TextResourceKeys.SearchProfileOtherSearchTerms);

        /// <summary>
        /// Gets the search profile underlying terms.
        /// </summary>
        /// <value>
        /// The search profile underlying terms.
        /// </value>
        public static string SearchProfileUnderlyingTerms => GetResource(TextResourceKeys.SearchProfileUnderlyingTerms);

        /// <summary>
        /// Gets the search profile not text data.
        /// </summary>
        /// <value>
        /// The search profile not text data.
        /// </value>
        public static string SearchProfileNotTextData => GetResource(TextResourceKeys.SearchProfileNotTextData);

        /// <summary>
        /// Gets the search profile advance search header.
        /// </summary>
        /// <value>
        /// The search profile advance search header.
        /// </value>
        public static string SearchProfileAdvanceSearchHeader => GetResource(TextResourceKeys.SearchProfileAdvanceSearchHeader);

        /// <summary>
        /// Gets the search profile advance search message.
        /// </summary>
        /// <value>
        /// The search profile advance search message.
        /// </value>
        public static string SearchProfileAdvanceSearchMessage => GetResource(TextResourceKeys.SearchProfileAdvanceSearchMessage);

        /// <summary>
        /// Gets the search profile power filter.
        /// </summary>
        /// <value>
        /// The search profile power filter.
        /// </value>
        public static string SearchProfilePowerFilter => GetResource(TextResourceKeys.SearchProfilePowerFilter);

        /// <summary>
        /// Gets the search profile automatic filter.
        /// </summary>
        /// <value>
        /// The search profile automatic filter.
        /// </value>
        public static string SearchProfileAutoFilter => GetResource(TextResourceKeys.SearchProfileAutoFilter);

        /// <summary>
        /// Gets the comprehensive search add filter text.
        /// </summary>
        /// <value>
        /// The comprehensive search add filter text.
        /// </value>
        public static string ComprehensiveSearchAddFilterText => GetResource(TextResourceKeys.ComprehensiveSearchAddFilterText);

        /// <summary>
        /// Gets the comprehensive search add filter pad to.
        /// </summary>
        /// <value>
        /// The comprehensive search add filter pad to.
        /// </value>
        public static string ComprehensiveSearchAddFilterPadTo => GetResource(TextResourceKeys.ComprehensiveSearchAddFilterPadTo);

        /// <summary>
        /// Gets the comprehensive search search option.
        /// </summary>
        /// <value>
        /// The comprehensive search search option.
        /// </value>
        public static string ComprehensiveSearchSearchOption => GetResource(TextResourceKeys.ComprehensiveSearchSearchOption);

        /// <summary>
        /// Gets the comprehensive search title text.
        /// </summary>
        /// <value>
        /// The comprehensive search title text.
        /// </value>
        public static string ComprehensiveSearchTitleText => GetResource(TextResourceKeys.ComprehensiveSearchTitleText);

        /// <summary>
        /// Gets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public static string NotText => GetResource(TextResourceKeys.NotText);

        /// <summary>
        /// Gets the comprehensive search date from.
        /// </summary>
        /// <value>
        /// The comprehensive search date from.
        /// </value>
        public static string ComprehensiveSearchDateFrom => GetResource(TextResourceKeys.ComprehensiveSearchDateFrom);

        /// <summary>
        /// Gets the comprehensive search date to.
        /// </summary>
        /// <value>
        /// The comprehensive search date to.
        /// </value>
        public static string ComprehensiveSearchDateTo => GetResource(TextResourceKeys.ComprehensiveSearchDateTo);

        /// <summary>
        /// Gets the comprehensive search save alert.
        /// </summary>
        /// <value>
        /// The comprehensive search save alert.
        /// </value>
        public static string ComprehensiveSearchSaveAlert => GetResource(TextResourceKeys.ComprehensiveSearchSaveAlert);

        /// <summary>
        /// Gets the comprehensive search restart filter.
        /// </summary>
        /// <value>
        /// The comprehensive search restart filter.
        /// </value>
        public static string ComprehensiveSearchRestartFilter => GetResource(TextResourceKeys.ComprehensiveSearchRestartFilter);

        /// <summary>
        /// Gets the comprehensive search clear all.
        /// </summary>
        /// <value>
        /// The comprehensive search clear all.
        /// </value>
        public static string ComprehensiveSearchClearAll => GetResource(TextResourceKeys.ComprehensiveSearchClearAll);

        /// <summary>
        /// Gets the comprehensive search source mode single select.
        /// </summary>
        /// <value>
        /// The comprehensive search source mode single select.
        /// </value>
        public static string ComprehensiveSearchSourceModeSingleSelect => GetResource(TextResourceKeys.ComprehensiveSearchSourceModeSingleSelect);

        /// <summary>
        /// Gets the comprehensive search source mode multi select.
        /// </summary>
        /// <value>
        /// The comprehensive search source mode multi select.
        /// </value>
        public static string ComprehensiveSearchSourceModeMultipleSelect => GetResource(TextResourceKeys.ComprehensiveSearchSourceModeMultipleSelect);

        /// <summary>
        /// Gets the comprehensive search source mode all.
        /// </summary>
        /// <value>
        /// The comprehensive search source mode all.
        /// </value>
        public static string ComprehensiveSearchSourceModeAll => GetResource(TextResourceKeys.ComprehensiveSearchSourceModeAll);

        /// <summary>
        /// Gets the comprehensive search source sort by title.
        /// </summary>
        /// <value>
        /// The comprehensive search source sort by title.
        /// </value>
        public static string ComprehensiveSearchSourceSortByTitle => GetResource(TextResourceKeys.ComprehensiveSearchSourceSortByTitle);

        /// <summary>
        /// Gets the comprehensive search source sort by only law area.
        /// </summary>
        /// <value>
        /// The comprehensive search source sort by only law area.
        /// </value>
        public static string ComprehensiveSearchSourceSortByOnlyLawArea => GetResource(TextResourceKeys.ComprehensiveSearchSourceSortByOnlyLawArea);

        /// <summary>
        /// Gets the type of the comprehensive search source sort by only pub.
        /// </summary>
        /// <value>
        /// The type of the comprehensive search source sort by only pub.
        /// </value>
        public static string ComprehensiveSearchSourceSortByOnlyPubType => GetResource(TextResourceKeys.ComprehensiveSearchSourceSortByOnlyPubType);

        /// <summary>
        /// Gets the comprehensive search source sort by naslagwerken.
        /// </summary>
        /// <value>
        /// The comprehensive search source sort by naslagwerken.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Naslagwerken")]
        public static string ComprehensiveSearchSourceSortByNaslagwerken => GetResource(TextResourceKeys.ComprehensiveSearchSourceSortByNaslagwerken);

        /// <summary>
        /// Gets the comprehensive search search date options publication date.
        /// </summary>
        /// <value>
        /// The comprehensive search search date options publication date.
        /// </value>
        public static string ComprehensiveSearchSearchDateOptionsPublicationDate => GetResource(TextResourceKeys.ComprehensiveSearchSearchDateOptionsPublicationDate);

        /// <summary>
        /// Gets the comprehensive search search date options enactment date.
        /// </summary>
        /// <value>
        /// The comprehensive search search date options enactment date.
        /// </value>
        public static string ComprehensiveSearchSearchDateOptionsEnactmentDate => GetResource(TextResourceKeys.ComprehensiveSearchSearchDateOptionsEnactmentDate);

        /// <summary>
        /// Gets the comprehensive search search date options date added.
        /// </summary>
        /// <value>
        /// The comprehensive search search date options date added.
        /// </value>
        public static string ComprehensiveSearchSearchDateOptionsDateAdded => GetResource(TextResourceKeys.ComprehensiveSearchSearchDateOptionsDateAdded);

        /// <summary>
        /// Gets the comprehensive search breadcrumb link choice text.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb link choice text.
        /// </value>
        public static string ComprehensiveSearchBreadcrumbLinkChoiceText => GetResource(TextResourceKeys.ComprehensiveSearchBreadcrumbLinkChoiceText);

        /// <summary>
        /// Gets the comprehensive search top breadcrumb text.
        /// </summary>
        /// <value>
        /// The comprehensive search top breadcrumb text.
        /// </value>
        public static string ComprehensiveSearchTopBreadcrumbText => GetResource(TextResourceKeys.ComprehensiveSearchTopBreadcrumbText);

        /// <summary>
        /// Gets the comprehensive search all sources in.
        /// </summary>
        /// <value>
        /// The comprehensive search all sources in.
        /// </value>
        public static string ComprehensiveSearchAllSourcesIn => GetResource(TextResourceKeys.ComprehensiveSearchAllSourcesIn);

        /// <summary>
        /// Gets the comprehensive search pre-selection breadcrumb label.
        /// </summary>
        /// <value>
        /// The comprehensive search pre-selection breadcrumb label.
        /// </value>
        public static string ComprehensiveSearchPreSelectionBreadcrumbLabel => GetResource(TextResourceKeys.ComprehensiveSearchPreSelectionBreadcrumbLabel);

        /// <summary>
        /// Gets the comprehensive search pre-selection breadcrumb more option.
        /// </summary>
        /// <value>
        /// The comprehensive search pre-selection breadcrumb more option.
        /// </value>
        public static string ComprehensiveSearchPreSelectionBreadcrumbMoreOption => GetResource(TextResourceKeys.ComprehensiveSearchPreSelectionBreadcrumbMoreOption);

        /// <summary>
        /// Gets the comprehensive search add pre-selection search option.
        /// </summary>
        /// <value>
        /// The comprehensive search add pre-selection search option.
        /// </value>
        public static string ComprehensiveSearchAddPreSelectionSearchOption => GetResource(TextResourceKeys.ComprehensiveSearchAddPreSelectionSearchOption);

        /// <summary>
        /// Gets the comprehensive search pre-selection title.
        /// </summary>
        /// <value>
        /// The comprehensive search pre-selection title.
        /// </value>
        public static string ComprehensiveSearchPreSelectionTitle => GetResource(TextResourceKeys.ComprehensiveSearchPreSelectionTitle);

        /// <summary>
        /// Gets the comprehensive search display add pre-selection message.
        /// </summary>
        /// <value>
        /// The comprehensive search display add pre-selection message.
        /// </value>
        public static string ComprehensiveSearchDisplayAddPreSelectionMessage => GetResource(TextResourceKeys.ComprehensiveSearchDisplayAddPreSelectionMessage);

        /// <summary>
        /// Gets the comprehensive search display add more pre-selection message.
        /// </summary>
        /// <value>
        /// The comprehensive search display add more pre-selection message.
        /// </value>
        public static string ComprehensiveSearchDisplayAddMorePreSelectionMessage => GetResource(TextResourceKeys.ComprehensiveSearchDisplayAddMorePreSelectionMessage);

        /// <summary>
        /// Gets the comprehensive search add more pre-selection.
        /// </summary>
        /// <value>
        /// The comprehensive search add more pre-selection.
        /// </value>
        public static string ComprehensiveSearchAddMorePreSelection => GetResource(TextResourceKeys.ComprehensiveSearchAddMorePreSelection);

        /// <summary>
        /// Gets the name of the comprehensive search personal filter.
        /// </summary>
        /// <value>
        /// The name of the comprehensive search personal filter.
        /// </value>
        public static string ComprehensiveSearchPersonalFilterName => GetResource(TextResourceKeys.ComprehensiveSearchPersonalFilterName);


        /// <summary>
        /// Gets the comprehensive search switch to personal filter.
        /// </summary>
        /// <value>
        /// The comprehensive search switch to personal filter.
        /// </value>
        public static string ComprehensiveSearchSwitchToPersonalFilter => GetResource(TextResourceKeys.ComprehensiveSearchSwitchToPersonalFilter);

        /// <summary>
        /// Gets the comprehensive search switch to search.
        /// </summary>
        /// <value>
        /// The comprehensive search switch to search.
        /// </value>
        public static string ComprehensiveSearchSwitchToSearch => GetResource(TextResourceKeys.ComprehensiveSearchSwitchToSearch);

        /// <summary>
        /// Gets the search result no result found.
        /// </summary>
        /// <value>
        /// The search result no result found.
        /// </value>
        public static string SearchResultNoResultFound => GetResource(TextResourceKeys.SearchResultNoResultFound);

        /// <summary>
        /// Gets the search result no filter found.
        /// </summary>
        /// <value>
        /// The search result no filter found.
        /// </value>
        public static string SearchResultNoFilterFound => GetResource(TextResourceKeys.SearchResultNoFilterFound);

        /// <summary>
        /// Gets the search result blank phrase.
        /// </summary>
        /// <value>
        /// The search result blank phrase.
        /// </value>
        public static string SearchResultBlankPhrase => GetResource(TextResourceKeys.SearchResultBlankPhrase);

        /// <summary>
        /// Gets the search result invalid word clusters.
        /// </summary>
        /// <value>
        /// The search result invalid word clusters.
        /// </value>
        public static string SearchResultInvalidWordClusters => GetResource(TextResourceKeys.SearchResultInvalidWordClusters);

        /// <summary>
        /// Gets the search result invalid not text.
        /// </summary>
        /// <value>
        /// The search result invalid not text.
        /// </value>
        public static string SearchResultInvalidNotText => GetResource(TextResourceKeys.SearchResultInvalidNotText);

        /// <summary>
        /// Gets the search result invalid search text.
        /// </summary>
        /// <value>
        /// The search result invalid search text.
        /// </value>
        public static string SearchResultInvalidSearchText => GetResource(TextResourceKeys.SearchResultInvalidSearchText);

        /// <summary>
        /// Gets the search result no search text.
        /// </summary>
        /// <value>
        /// The search result no search text.
        /// </value>
        public static string SearchResultNoSearchText => GetResource(TextResourceKeys.SearchResultNoSearchText);

        /// <summary>
        /// Gets the search result reference message.
        /// </summary>
        /// <value>
        /// The search result reference message.
        /// </value>
        public static string SearchResultReferenceMessage => GetResource(TextResourceKeys.SearchResultReferenceMessage);

        /// <summary>
        /// Gets the search results replay alert site changed.
        /// </summary>
        /// <value>
        /// The search results replay alert site changed.
        /// </value>
        public static string SearchResultsReplayAlertSiteChanged => GetResource(TextResourceKeys.SearchResultsReplayAlertSiteChanged);

        /// <summary>
        /// Gets the search results replay alert criteria changed.
        /// </summary>
        /// <value>
        /// The search results replay alert criteria changed.
        /// </value>
        public static string SearchResultsReplayAlertCriteriaChanged => GetResource(TextResourceKeys.SearchResultsReplayAlertCriteriaChanged);

        /// <summary>
        /// Gets the search results replay alert denied.
        /// </summary>
        /// <value>
        /// The search results replay alert denied.
        /// </value>
        public static string SearchResultsReplayAlertDenied => GetResource(TextResourceKeys.SearchResultsReplayAlertDenied);

        /// <summary>
        /// Gets the search result ph no result message.
        /// </summary>
        /// <value>
        /// The search result ph no result message.
        /// </value>
        public static string SearchResultParliamentHistoryNoResultMessage => GetResource(TextResourceKeys.SearchResultParliamentHistoryNoResultMessage);

        /// <summary>
        /// Gets the comprehensive search date filter required.
        /// </summary>
        /// <value>
        /// The comprehensive search date filter required.
        /// </value>
        public static string ComprehensiveSearchDateFilterRequired => GetResource(TextResourceKeys.ComprehensiveSearchDateFilterRequired);

        /// <summary>
        /// Gets the comprehensive search invalid date selection.
        /// </summary>
        /// <value>
        /// The comprehensive search invalid date selection.
        /// </value>
        public static string ComprehensiveSearchInvalidDateSelection => GetResource(TextResourceKeys.ComprehensiveSearchInvalidDateSelection);

        /// <summary>
        /// Gets the comprehensive search invalid author text.
        /// </summary>
        /// <value>
        /// The comprehensive search invalid author text.
        /// </value>
        public static string ComprehensiveSearchInvalidAuthorText => GetResource(TextResourceKeys.ComprehensiveSearchInvalidAuthorText);

        /// <summary>
        /// Gets the comprehensive search blank phrases in title text.
        /// </summary>
        /// <value>
        /// The comprehensive search blank phrases in title text.
        /// </value>
        public static string ComprehensiveSearchBlankPhrasesInTitleText => GetResource(TextResourceKeys.ComprehensiveSearchBlankPhrasesInTitleText);

        /// <summary>
        /// Gets the comprehensive search invalid cluster in title text.
        /// </summary>
        /// <value>
        /// The comprehensive search invalid cluster in title text.
        /// </value>
        public static string ComprehensiveSearchInvalidClusterInTitleText => GetResource(TextResourceKeys.ComprehensiveSearchInvalidClusterInTitleText);

        /// <summary>
        /// Gets the comprehensive search not text in title text.
        /// </summary>
        /// <value>
        /// The comprehensive search not text in title text.
        /// </value>
        public static string ComprehensiveSearchNotTextInTitleText => GetResource(TextResourceKeys.ComprehensiveSearchNotTextInTitleText);

        /// <summary>
        /// Gets the comprehensive search required pre-selection.
        /// </summary>
        /// <value>
        /// The comprehensive search required pre-selection.
        /// </value>
        public static string ComprehensiveSearchRequiredPreSelection => GetResource(TextResourceKeys.ComprehensiveSearchRequiredPreSelection);

        /// <summary>
        /// Gets the comprehensive search required search text.
        /// </summary>
        /// <value>
        /// The comprehensive search required search text.
        /// </value>
        public static string ComprehensiveSearchRequiredSearchText => GetResource(TextResourceKeys.ComprehensiveSearchRequiredSearchText);

        /// <summary>
        /// Gets the comprehensive search custom filter no access.
        /// </summary>
        /// <value>
        /// The comprehensive search custom filter no access.
        /// </value>
        public static string ComprehensiveSearchCustomFilterNoAccess => GetResource(TextResourceKeys.ComprehensiveSearchCustomFilterNoAccess);

        /// <summary>
        /// Gets the search result alert sent.
        /// </summary>
        /// <value>
        /// The search result alert sent.
        /// </value>
        public static string SearchResultAlertSent => GetResource(TextResourceKeys.SearchResultAlertSent);

        /// <summary>
        /// Gets the author optional plural form.
        /// </summary>
        /// <value>
        /// The author optional plural form.
        /// </value>
        public static string AuthorOptionalPluralForm => GetResource(TextResourceKeys.AuthorOptionalPluralForm);

        /// <summary>
        /// Gets the jurisdiction.
        /// </summary>
        /// <value>
        /// The jurisdiction.
        /// </value>
        public static string Jurisdiction => GetResource(TextResourceKeys.Jurisdiction);

        /// <summary>
        /// Gets the source path.
        /// </summary>
        /// <value>
        /// The source path.
        /// </value>
        public static string SourcePath => GetResource(TextResourceKeys.SourcePath);

        /// <summary>
        /// Gets the reference number.
        /// </summary>
        /// <value>
        /// The reference number.
        /// </value>
        public static string ReferenceNumber => GetResource(TextResourceKeys.ReferenceNumber);

        /// <summary>
        /// Gets the case number.
        /// </summary>
        /// <value>
        /// The case number.
        /// </value>
        public static string CaseNumber => GetResource(TextResourceKeys.CaseNumber);

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public static string Topic => GetResource(TextResourceKeys.Topic);

        /// <summary>
        /// Gets the issuing institution.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        public static string IssuingInstitution => GetResource(TextResourceKeys.IssuingInstitution);

        /// <summary>
        /// Gets the enactment date.
        /// </summary>
        /// <value>
        /// The enactment date.
        /// </value>
        public static string EnactmentDate => GetResource(TextResourceKeys.EnactmentDate);

        /// <summary>
        /// Gets the date published.
        /// </summary>
        /// <value>
        /// The date published.
        /// </value>
        public static string DatePublished => GetResource(TextResourceKeys.DatePublished);

        /// <summary>
        /// Gets the commencement date.
        /// </summary>
        /// <value>
        /// The commencement date.
        /// </value>
        public static string CommencementDate => GetResource(TextResourceKeys.CommencementDate);

        /// <summary>
        /// Gets the withdrawal date.
        /// </summary>
        /// <value>
        /// The withdrawal date.
        /// </value>
        public static string WithdrawalDate => GetResource(TextResourceKeys.WithdrawalDate);

        /// <summary>
        /// Gets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public static string DateAdded => GetResource(TextResourceKeys.DateAdded);

        /// <summary>
        /// Gets the comprehensive must occur search text.
        /// </summary>
        /// <value>
        /// The comprehensive must occur search text.
        /// </value>
        public static string ComprehensiveMustOccurSearchText => GetResource(TextResourceKeys.ComprehensiveMustOccurSearchText);

        /// <summary>
        /// Gets the comprehensive should occur search text.
        /// </summary>
        /// <value>
        /// The comprehensive should occur search text.
        /// </value>
        public static string ComprehensiveShouldOccurSearchText => GetResource(TextResourceKeys.ComprehensiveShouldOccurSearchText);

        /// <summary>
        /// Gets the comprehensive not occur search text.
        /// </summary>
        /// <value>
        /// The comprehensive not occur search text.
        /// </value>
        public static string ComprehensiveNotOccurSearchText => GetResource(TextResourceKeys.ComprehensiveNotOccurSearchText);

        /// <summary>
        /// Gets the comprehensive words option.
        /// </summary>
        /// <value>
        /// The comprehensive words option.
        /// </value>
        public static string ComprehensiveWordsOption => GetResource(TextResourceKeys.ComprehensiveWordsOption);

        /// <summary>
        /// Gets the comprehensive phrase option.
        /// </summary>
        /// <value>
        /// The comprehensive phrase option.
        /// </value>
        public static string ComprehensivePhraseOption => GetResource(TextResourceKeys.ComprehensivePhraseOption);

        /// <summary>
        /// Gets the search result select multiple.
        /// </summary>
        /// <value>
        /// The search result select multiple.
        /// </value>
        public static string SearchResultSelectMultiple => GetResource(TextResourceKeys.SearchResultSelectMultiple);

        /// <summary>
        /// Gets the search result close multiple select.
        /// </summary>
        /// <value>
        /// The search result close multiple select.
        /// </value>
        public static string SearchResultCloseMultipleSelect => GetResource(TextResourceKeys.SearchResultCloseMultipleSelect);

        /// <summary>
        /// Gets the search result choose an action.
        /// </summary>
        /// <value>
        /// The search result choose an action.
        /// </value>
        public static string SearchResultChooseAnAction => GetResource(TextResourceKeys.SearchResultChooseAnAction);

        /// <summary>
        /// Gets the search result more features.
        /// </summary>
        /// <value>
        /// The search result more features.
        /// </value>
        public static string SearchResultMoreFeatures => GetResource(TextResourceKeys.SearchResultMoreFeatures);

        /// <summary>
        /// Gets the search profile thesaurus synonyms.
        /// </summary>
        /// <value>
        /// The search profile thesaurus synonyms.
        /// </value>
        public static string SearchProfileThesaurusSynonyms => GetResource(TextResourceKeys.SearchProfileThesaurusSynonyms);

        /// <summary>
        /// Gets the search profile search term synonym.
        /// </summary>
        /// <value>
        /// The search profile search term synonym.
        /// </value>
        public static string SearchProfileSearchTermSynonym => GetResource(TextResourceKeys.SearchProfileSearchTermSynonym);

        /// <summary>
        /// Gets the search profile terms synonym.
        /// </summary>
        /// <value>
        /// The search profile terms synonym.
        /// </value>
        public static string SearchProfileTermsSynonym => GetResource(TextResourceKeys.SearchProfileTermsSynonym);

        /// <summary>
        /// Gets the search result automatic filter applied for.
        /// </summary>
        /// <value>
        /// The search result automatic filter applied for.
        /// </value>
        public static string SearchResultAutoFilterAppliedFor => GetResource(TextResourceKeys.SearchResultAutoFilterAppliedFor);

        /// <summary>
        /// Gets the search result automatic filter message.
        /// </summary>
        /// <value>
        /// The search result automatic filter message.
        /// </value>
        public static string SearchResultAutoFilterMessage => GetResource(TextResourceKeys.SearchResultAutoFilterMessage);

        /// <summary>
        /// Gets the search keywords.
        /// </summary>
        /// <value>
        /// The search keywords.
        /// </value>
        public static string SearchKeywords => GetResource(TextResourceKeys.SearchKeywords);

        /// <summary>
        /// Gets the term.
        /// </summary>
        /// <value>
        /// The term.
        /// </value>
        public static string Term => GetResource(TextResourceKeys.Term);

        /// <summary>
        /// Gets the special feature alternative publications.
        /// </summary>
        /// <value>
        /// The special feature alternative publications.
        /// </value>
        public static string SpecialFeatureAlternativePublications => GetResource(TextResourceKeys.SpecialFeatureAlternativePublications);

        /// <summary>
        /// Gets the administrator content menu.
        /// </summary>
        /// <value>
        /// The administrator content menu.
        /// </value>
        public static string AdministratorMenuContent => GetResource(TextResourceKeys.AdministratorMenuContent);

        /// <summary>
        /// Gets the administrator menu library catalog.
        /// </summary>
        /// <value>
        /// The administrator menu library catalog.
        /// </value>
        public static string AdministratorMenuLibraryCatalog => GetResource(TextResourceKeys.AdministratorMenuLibraryCatalog);

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <value>
        /// The customer segment.
        /// </value>
        public static string CustomerSegment => GetResource(TextResourceKeys.CustomerSegment);

        /// <summary>
        /// Gets the overview.
        /// </summary>
        /// <value>
        /// The overview.
        /// </value>
        public static string Overview => GetResource(TextResourceKeys.Overview);

        /// <summary>
        /// Gets the company submenu contract.
        /// </summary>
        /// <value>
        /// The company submenu contract.
        /// </value>
        public static string CompanySubmenuContract => GetResource(TextResourceKeys.CompanySubmenuContract);

        /// <summary>
        /// Gets the company submenu personal homepage template.
        /// </summary>
        /// <value>
        /// The company submenu personal homepage template.
        /// </value>
        public static string CompanySubmenuPersonalHomepageTemplate => GetResource(TextResourceKeys.CompanySubmenuPersonalHomepageTemplate);

        /// <summary>
        /// Gets the knowhow.
        /// </summary>
        /// <value>
        /// The knowhow.
        /// </value>
        public static string Knowhow => GetResource(TextResourceKeys.Knowhow);

        /// <summary>
        /// Gets the knowhow panel contact.
        /// </summary>
        /// <value>
        /// The knowhow panel contact.
        /// </value>
        public static string KnowhowPanelContact => GetResource(TextResourceKeys.KnowhowPanelContact);

        /// <summary>
        /// Gets the knowhow panel integration.
        /// </summary>
        /// <value>
        /// The knowhow panel integration.
        /// </value>
        public static string KnowhowPanelIntegration => GetResource(TextResourceKeys.KnowhowPanelIntegration);

        /// <summary>
        /// Gets the knowhow add new integration.
        /// </summary>
        /// <value>
        /// The knowhow add new integration.
        /// </value>
        public static string KnowhowAddNewIntegration => GetResource(TextResourceKeys.KnowhowAddNewIntegration);

        /// <summary>
        /// Gets the knowhow panel synchronize program.
        /// </summary>
        /// <value>
        /// The knowhow panel synchronize program.
        /// </value>
        public static string KnowhowPanelSyncProgram => GetResource(TextResourceKeys.KnowhowPanelSyncProgram);

        /// <summary>
        /// Gets the name of the knowhow account.
        /// </summary>
        /// <value>
        /// The name of the knowhow account.
        /// </value>
        public static string KnowhowAccountName => GetResource(TextResourceKeys.KnowhowAccountName);

        /// <summary>
        /// Gets the knowhow account password.
        /// </summary>
        /// <value>
        /// The knowhow account password.
        /// </value>
        public static string KnowhowAccountPassword => GetResource(TextResourceKeys.KnowhowAccountPassword);

        /// <summary>
        /// Gets the knowhow remote path.
        /// </summary>
        /// <value>
        /// The knowhow remote path.
        /// </value>
        public static string KnowhowRemotePath => GetResource(TextResourceKeys.KnowhowRemotePath);

        /// <summary>
        /// Gets the knowhow customer base URL.
        /// </summary>
        /// <value>
        /// The knowhow customer base URL.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string KnowhowCustomerBaseUrl => GetResource(TextResourceKeys.KnowhowCustomerBaseUrl);

        /// <summary>
        /// Gets the knowhow priority.
        /// </summary>
        /// <value>
        /// The knowhow priority.
        /// </value>
        public static string KnowhowPriority => GetResource(TextResourceKeys.KnowhowPriority);

        /// <summary>
        /// Gets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        public static string AccessCode => GetResource(TextResourceKeys.AccessCode);

        /// <summary>
        /// Gets the name of the knowhow library.
        /// </summary>
        /// <value>
        /// The name of the knowhow library.
        /// </value>
        public static string KnowhowLibraryName => GetResource(TextResourceKeys.KnowhowLibraryName);

        /// <summary>
        /// Gets the admin company billing method.
        /// </summary>
        /// <value>
        /// The admin company billing method.
        /// </value>
        public static string AdminCompanyBillingMethod => GetResource(TextResourceKeys.AdminCompanyBillingMethod);

        /// <summary>
        /// Gets the admin company billing method type1.
        /// </summary>
        /// <value>
        /// The admin company billing method type1.
        /// </value>
        public static string AdminCompanyBillingMethodType1 => GetResource(TextResourceKeys.AdminCompanyBillingMethodType1);

        /// <summary>
        /// Gets the admin company billing method type2.
        /// </summary>
        /// <value>
        /// The admin company billing method type2.
        /// </value>
        public static string AdminCompanyBillingMethodType2 => GetResource(TextResourceKeys.AdminCompanyBillingMethodType2);

        /// <summary>
        /// Gets the type of the admin company metadata format.
        /// </summary>
        /// <value>
        /// The type of the admin company metadata format.
        /// </value>
        public static string AdminCompanyMetadataFormatType => GetResource(TextResourceKeys.AdminCompanyMetadataFormatType);

        /// <summary>
        /// Gets the admin company show source usage report to publisher admin.
        /// </summary>
        /// <value>
        /// The admin company show source usage report to publisher admin.
        /// </value>
        public static string AdminCompanyShowSourceUsageReportToPublisherAdmin => GetResource(TextResourceKeys.AdminCompanyShowSourceUsageReportToPublisherAdmin);

        /// <summary>
        /// Gets the admin company billing email address.
        /// </summary>
        /// <value>
        /// The admin company billing email address.
        /// </value>
        public static string AdminCompanyBillingEmailAddress => GetResource(TextResourceKeys.AdminCompanyBillingEmailAddress);

        /// <summary>
        /// Gets the active.
        /// </summary>
        /// <value>
        /// The active.
        /// </value>
        public static string Active => GetResource(TextResourceKeys.Active);

        /// <summary>
        /// Gets the knowhow registration code.
        /// </summary>
        /// <value>
        /// The knowhow registration code.
        /// </value>
        public static string KnowhowRegistrationCode => GetResource(TextResourceKeys.KnowhowRegistrationCode);

        /// <summary>
        /// Gets the knowhow panel sub title contact.
        /// </summary>
        /// <value>
        /// The knowhow panel sub title contact.
        /// </value>
        public static string KnowhowPanelSubtitleContact => GetResource(TextResourceKeys.KnowhowPanelSubtitleContact);

        /// <summary>
        /// Gets the administrator.
        /// </summary>
        /// <value>
        /// The administrator.
        /// </value>
        public static string Administrator => GetResource(TextResourceKeys.Administrator);

        /// <summary>
        /// Gets the company setting submenu personal homepage template.
        /// </summary>
        /// <value>
        /// The company setting submenu personal homepage template.
        /// </value>
        public static string CompanySettingSubmenuPersonalHomepageTemplate => GetResource(TextResourceKeys.CompanySettingSubmenuPersonalHomepageTemplate);

        /// <summary>
        /// Gets the company setting external dossier approval.
        /// </summary>
        /// <value>
        /// The company setting submenu external dossier approval.
        /// </value>
        public static string CompanySettingSubmenuExternalDossierApproval => GetResource(TextResourceKeys.CompanySettingSubmenuExternalDossierApproval);

        /// <summary>
        /// Gets the type of the knowhow library.
        /// </summary>
        /// <value>
        /// The type of the knowhow library.
        /// </value>
        public static string KnowhowLibraryType => GetResource(TextResourceKeys.KnowhowLibraryType);

        /// <summary>
        /// Gets the download.
        /// </summary>
        /// <value>
        /// The download.
        /// </value>
        public static string Download => GetResource(TextResourceKeys.Download);

        /// <summary>
        /// Gets the knowhow send mail.
        /// </summary>
        /// <value>
        /// The knowhow send mail.
        /// </value>
        public static string KnowhowSendMail => GetResource(TextResourceKeys.KnowhowSendMail);

        /// <summary>
        /// Gets the delete knowhow header.
        /// </summary>
        /// <value>
        /// The delete knowhow header.
        /// </value>
        public static string DeleteKnowhowHeader => GetResource(TextResourceKeys.DeleteKnowhowHeader);

        /// <summary>
        /// Gets the knowhow edit.
        /// </summary>
        /// <value>
        /// The knowhow edit.
        /// </value>
        public static string KnowhowEditItem => GetResource(TextResourceKeys.KnowhowEditItem);

        /// <summary>
        /// Gets the user submenu role assignment.
        /// </summary>
        /// <value>
        /// The user submenu role assignment.
        /// </value>
        public static string UserSubmenuRoleAssignment => GetResource(TextResourceKeys.UserSubmenuRoleAssignment);

        /// <summary>
        /// Gets the user submenu import.
        /// </summary>
        /// <value>
        /// The user submenu import.
        /// </value>
        public static string UserSubmenuImport => GetResource(TextResourceKeys.UserSubmenuImport);

        /// <summary>
        /// Gets the user list button add user.
        /// </summary>
        /// <value>
        /// The user list button add user.
        /// </value>
        public static string UserListButtonAddUser => GetResource(TextResourceKeys.UserListButtonAddUser);

        /// <summary>
        /// Gets the user list button import users.
        /// </summary>
        /// <value>
        /// The user list button import users.
        /// </value>
        public static string UserListButtonImportUsers => GetResource(TextResourceKeys.UserListButtonImportUsers);

        /// <summary>
        /// Gets the user list search user.
        /// </summary>
        /// <value>
        /// The user list search user.
        /// </value>
        public static string UserListSearchUser => GetResource(TextResourceKeys.UserListSearchUser);

        /// <summary>
        /// Gets the admin user list select user.
        /// </summary>
        /// <value>
        /// The admin user list select user.
        /// </value>
        public static string AdminUserListSelectUser => GetResource(TextResourceKeys.AdminUserListSelectUser);

        /// <summary>
        /// Gets the user list search user note.
        /// </summary>
        /// <value>
        /// The user list search user note.
        /// </value>
        public static string UserListSearchUserNote => GetResource(TextResourceKeys.UserListSearchUserNote);

        /// <summary>
        /// Gets the user list section users data.
        /// </summary>
        /// <value>
        /// The user list section users data.
        /// </value>
        public static string UserListSectionUsersData => GetResource(TextResourceKeys.UserListSectionUsersData);

        /// <summary>
        /// Gets the user list header user contract.
        /// </summary>
        /// <value>
        /// The user list header user contract.
        /// </value>
        public static string UserListHeaderUserContract => GetResource(TextResourceKeys.UserListHeaderUserContract);

        /// <summary>
        /// Gets the user list header activity date.
        /// </summary>
        /// <value>
        /// The user list header activity date.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static string UserListHeaderUserLastActivity => GetResource(TextResourceKeys.UserListHeaderUserLastActivity);

        /// <summary>
        /// Gets the administrators.
        /// </summary>
        /// <value>
        /// The administrators.
        /// </value>
        public static string Administrators => GetResource(TextResourceKeys.Administrators);

        /// <summary>
        /// Gets the user list filter by not used yet.
        /// </summary>
        /// <value>
        /// The user list filter by not used yet.
        /// </value>
        public static string UserListFilterByNotUsedYet => GetResource(TextResourceKeys.UserListFilterByNotUsedYet);

        /// <summary>
        /// Gets the user list filter by last used more than30 days.
        /// </summary>
        /// <value>
        /// The user list filter by last used more than30 days.
        /// </value>
        public static string UserListFilterByLastUsedMoreThan30Days => GetResource(TextResourceKeys.UserListFilterByLastUsedMoreThan30Days);

        /// <summary>
        /// Gets the user list filter by all username.
        /// </summary>
        /// <value>
        /// The user list filter by all username.
        /// </value>
        public static string UserListFilterByAllUserName => GetResource(TextResourceKeys.UserListFilterByAllUserName);

        /// <summary>
        /// Gets the user list filter by active username.
        /// </summary>
        /// <value>
        /// The user list filter by active username.
        /// </value>
        public static string UserListFilterByActiveUserName => GetResource(TextResourceKeys.UserListFilterByActiveUserName);

        /// <summary>
        /// Gets the user list logged in user.
        /// </summary>
        /// <value>
        /// The user list logged in user.
        /// </value>
        public static string UserListLoggedInUser => GetResource(TextResourceKeys.UserListLoggedInUser);

        /// <summary>
        /// Gets the user list not logged in user.
        /// </summary>
        /// <value>
        /// The user list not logged in user.
        /// </value>
        public static string UserListNotLoggedInUser => GetResource(TextResourceKeys.UserListNotLoggedInUser);

        /// <summary>
        /// Gets the user list free contract.
        /// </summary>
        /// <value>
        /// The user list free contract.
        /// </value>
        public static string UserListFreeContract => GetResource(TextResourceKeys.UserListFreeContract);

        /// <summary>
        /// Gets the user list filter by administrators.
        /// </summary>
        /// <value>
        /// The user list filter by administrators.
        /// </value>
        public static string UserListAdministratorsCount => GetResource(TextResourceKeys.UserListAdministratorsCount);

        /// <summary>
        /// Gets the user list active users count.
        /// </summary>
        /// <value>
        /// The user list active users count.
        /// </value>
        public static string UserListActiveUsersCount => GetResource(TextResourceKeys.UserListActiveUsersCount);

        /// <summary>
        /// Gets the user list maximum users count.
        /// </summary>
        /// <value>
        /// The user list maximum users count.
        /// </value>
        public static string UserListMaximumUsersCount => GetResource(TextResourceKeys.UserListMaximumUsersCount);

        /// <summary>
        /// Gets the user list released user status.
        /// </summary>
        /// <value>
        /// The user list released user status.
        /// </value>
        public static string UserListReleasedUserStatus => GetResource(TextResourceKeys.UserListReleasedUserStatus);

        /// <summary>
        /// Gets the user list filter by.
        /// </summary>
        /// <value>
        /// The user list filter by.
        /// </value>
        public static string UserListFilterBy => GetResource(TextResourceKeys.UserListFilterBy);

        /// <summary>
        /// Gets the user list group email selected users.
        /// </summary>
        /// <value>
        /// The user list group email selected users.
        /// </value>
        public static string UserListGroupEmailSelectedUsers => GetResource(TextResourceKeys.UserListGroupEmailSelectedUsers);

        /// <summary>
        /// Gets the user list move selected users.
        /// </summary>
        /// <value>
        /// The user list move selected users.
        /// </value>
        public static string UserListMoveSelectedUsers => GetResource(TextResourceKeys.UserListMoveSelectedUsers);

        /// <summary>
        /// Gets the user list create password selected users.
        /// </summary>
        /// <value>
        /// The user list create password selected users.
        /// </value>
        public static string UserListCreatePasswordSelectedUsers => GetResource(TextResourceKeys.UserListCreatePasswordSelectedUsers);

        /// <summary>
        /// Gets the user list no user selected.
        /// </summary>
        /// <value>
        /// The user list no user selected.
        /// </value>
        public static string UserListNoUserSelected => GetResource(TextResourceKeys.UserListNoUserSelected);

        /// <summary>
        /// Gets the user list single user selected.
        /// </summary>
        /// <value>
        /// The user list single user selected.
        /// </value>
        public static string UserListSingleUserSelected => GetResource(TextResourceKeys.UserListSingleUserSelected);

        /// <summary>
        /// Gets the user list multiple user selected.
        /// </summary>
        /// <value>
        /// The user list multiple user selected.
        /// </value>
        public static string UserListMultipleUserSelected => GetResource(TextResourceKeys.UserListMultipleUserSelected);

        /// <summary>
        /// Gets the activate user share confirmation message.
        /// </summary>
        /// <value>
        /// The activate user share confirmation message.
        /// </value>
        public static string ActivateUserShareConfirmationMessage => GetResource(TextResourceKeys.ActivateUserShareConfirmationMessage);

        /// <summary>
        /// Gets the admin user detail allow API access to deactivated user.
        /// </summary>
        /// <value>
        /// The admin user detail allow API access to deactivated user.
        /// </value>
        public static string AdminUserDetailAllowApiAccessToDeactivatedUser => GetResource(TextResourceKeys.AdminUserDetailAllowApiAccessToDeactivatedUser);

        /// <summary>
        /// Gets the invalid billing email.
        /// </summary>
        /// <value>
        /// The invalid billing email.
        /// </value>
        public static string InvalidBillingEmail => GetResource(TextResourceKeys.InvalidBillingEmail);

        /// <summary>Gets the dossier contain pending note message.</summary>
        /// <value>The dossier contain pending note message.</value>
        public static string DossierContainPendingNoteMessage => GetResource(TextResourceKeys.DossierContainPendingNoteMessage);

        /// <summary>
        /// Gets the archive dossier note message.
        /// </summary>
        /// <value>
        /// The archive dossier note message.
        /// </value>
        public static string DossierResultArchiveDossierNoteProcessMessage => GetResource(TextResourceKeys.DossierResultArchiveDossierNoteProcessMessage);

        /// <summary>
        /// Gets the company account manager.
        /// </summary>
        /// <value>
        /// The company account manager.
        /// </value>
        public static string CompanyAccountManager => GetResource(TextResourceKeys.CompanyAccountManager);

        /// <summary>
        /// Gets the admin digibieb year package.
        /// </summary>
        /// <value>
        /// The admin digibieb year package.
        /// </value>
        public static string AdminDigibiebYearPackage => GetResource(TextResourceKeys.AdminDigibiebYearPackage);

        /// <summary>
        /// Gets the HTML tag error message.
        /// </summary>
        /// <value>
        /// The HTML tag error message.
        /// </value>
        public static string HtmlTagErrorMessage => GetResource(TextResourceKeys.HtmlTagErrorMessage);

        /// <summary>
        /// Gets the invalid querystring sub.
        /// </summary>
        /// <value>
        /// The invalid querystring sub.
        /// </value>
        public static string InvalidQueryStringSub => GetResource(TextResourceKeys.InvalidQueryStringSub);

        /// <summary>
        /// Gets the invalid querystring main.
        /// </summary>
        /// <value>
        /// The invalid querystring main.
        /// </value>
        public static string InvalidQueryStringMain => GetResource(TextResourceKeys.InvalidQueryStringMain);

        /// <summary>
        /// Gets the query string expired main.
        /// </summary>
        /// <value>
        /// The query string expired main.
        /// </value>
        public static string QueryStringExpiredMain => GetResource(TextResourceKeys.QueryStringExpiredMain);

        /// <summary>
        /// Gets the query string expired sub.
        /// </summary>
        /// <value>
        /// The query string expired sub.
        /// </value>
        public static string QueryStringExpiredSub => GetResource(TextResourceKeys.QueryStringExpiredSub);

        /// <summary>
        /// Gets the user not found main.
        /// </summary>
        /// <value>
        /// The user not found main.
        /// </value>
        public static string UserNotFoundMain => GetResource(TextResourceKeys.UserNotFoundMain);

        /// <summary>
        /// Gets the user not found sub.
        /// </summary>
        /// <value>
        /// The user not found sub.
        /// </value>
        public static string UserNotFoundSub => GetResource(TextResourceKeys.UserNotFoundSub);

        /// <summary>
        /// Gets the invalid captcha.
        /// </summary>
        /// <value>
        /// The invalid captcha.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public static string InvalidCaptcha => GetResource(TextResourceKeys.InvalidCaptcha);

        /// <summary>
        /// Gets the email already exist main.
        /// </summary>
        /// <value>
        /// The email already exist main.
        /// </value>
        public static string EmailAlreadyExistMain => GetResource(TextResourceKeys.EmailAlreadyExistMain);

        /// <summary>
        /// Gets the email already exist sub.
        /// </summary>
        /// <value>
        /// The email already exist sub.
        /// </value>
        public static string EmailAlreadyExistSub => GetResource(TextResourceKeys.EmailAlreadyExistSub);

        /// <summary>
        /// Gets the welcome to.
        /// </summary>
        /// <value>
        /// The welcome to.
        /// </value>
        public static string WelcomeTo => GetResource(TextResourceKeys.WelcomeTo);

        /// <summary>
        /// Gets the tag message tag name already exist.
        /// </summary>
        /// <value>
        /// The tag message tag name already exist.
        /// </value>
        public static string TagMessageTagNameAlreadyExist => GetResource(TextResourceKeys.TagMessageTagNameAlreadyExist);


        /// <summary>
        /// Gets the maximum length of the tag message tag name more than.
        /// </summary>
        /// <value>
        /// The maximum length of the tag message tag name more than.
        /// </value>
        public static string TagMessageTagNameMoreThanMaxLength => GetResource(TextResourceKeys.TagMessageTagNameMoreThanMaxLength);


        /// <summary>
        /// Gets the name of the tag message duplicate tag.
        /// </summary>
        /// <value>
        /// The name of the tag message duplicate tag.
        /// </value>
        public static string TagMessageDuplicateTagName => GetResource(TextResourceKeys.TagMessageDuplicateTagName);

        /// <summary>
        /// Gets the session expired message.
        /// </summary>
        /// <value>
        /// The session expired message.
        /// </value>
        public static string SessionExpiredMessage => GetResource(TextResourceKeys.SessionExpiredMessage);

        /// <summary>
        /// Gets the incorrect date error message.
        /// </summary>
        /// <value>
        /// The incorrect date error message.
        /// </value>
        public static string IncorrectDateErrorMessage => GetResource(TextResourceKeys.IncorrectDateErrorMessage);

        /// <summary>
        /// Gets the maximum results allowed to multi select limit reached message.
        /// </summary>
        /// <value>
        /// The maximum results allowed to multi select limit reached message.
        /// </value>
        public static string MultipleSelectMaxResultsAllowedLimitReachedMessage => GetResource(TextResourceKeys.MultipleSelectMaxResultsAllowedLimitReachedMessage);

        /// <summary>
        /// Gets the invalid email from added shared list.
        /// </summary>
        /// <value>
        /// The invalid email from added shared list.
        /// </value>
        public static string ShareInvalidEmailsMessage => GetResource(TextResourceKeys.ShareInvalidEmailsMessage);

        /// <summary>
        /// Gets the valid email from added shared list.
        /// </summary>
        /// <value>
        /// The valid email from added shared list.
        /// </value>
        public static string ShareValidEmailsMessage => GetResource(TextResourceKeys.ShareValidEmailsMessage);

        /// <summary>
        /// Gets the feedback successful submission main.
        /// </summary>
        /// <value>
        /// The feedback successful submission main.
        /// </value>
        public static string FeedbackSuccessfulSubmissionMain => GetResource(TextResourceKeys.FeedbackSuccessfulSubmissionMain);

        /// <summary>
        /// Gets the feedback successful submission sub.
        /// </summary>
        /// <value>
        /// The feedback successful submission sub.
        /// </value>
        public static string FeedbackSuccessfulSubmissionSub => GetResource(TextResourceKeys.FeedbackSuccessfulSubmissionSub);

        /// <summary>
        /// Gets the error page title.
        /// </summary>
        /// <value>
        /// The error page title.
        /// </value>
        public static string ErrorPageTitle => GetResource(TextResourceKeys.ErrorPageTitle);

        /// <summary>
        /// Gets the error page message.
        /// </summary>
        /// <value>
        /// The error page message.
        /// </value>
        public static string ErrorPageMessage => GetResource(TextResourceKeys.ErrorPageMessage);

        /// <summary>
        /// Gets the error page sub message homepage.
        /// </summary>
        /// <value>
        /// The error page sub message homepage.
        /// </value>
        public static string ErrorPageSubMessageHomepage => GetResource(TextResourceKeys.ErrorPageSubMessageHomepage);

        /// <summary>
        /// Gets the main permalink invalid URL error message.
        /// </summary>
        /// <value>
        /// Main permalink invalid URL error message.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string PermalinkInvalidUrlErrorMain => GetResource(TextResourceKeys.PermalinkInvalidUrlErrorMain);

        /// <summary>
        /// Gets the sub permalink invalid URL error message.
        /// </summary>
        /// <value>
        /// Sub permalink invalid URL error message.
        /// </value>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string PermalinkInvalidUrlErrorSub => GetResource(TextResourceKeys.PermalinkInvalidUrlErrorSub);

        /// <summary>
        /// Gets the main document not found or no access error message.
        /// </summary>
        /// <value>
        /// Main document not found or no access error message.
        /// </value>
        public static string DocumentNotFoundOrNoAccessErrorMain => GetResource(TextResourceKeys.DocumentNotFoundOrNoAccessErrorMain);

        /// <summary>
        /// Gets the sub document not found or no access error message.
        /// </summary>
        /// <value>
        /// Sub document not found or no access error message.
        /// </value>
        public static string DocumentNotFoundOrNoAccessErrorSub => GetResource(TextResourceKeys.DocumentNotFoundOrNoAccessErrorSub);

        /// <summary>
        /// Gets main replay alerts data unavailable message.
        /// </summary>
        /// <value>
        /// Main replay alerts data unavailable message.
        /// </value>
        public static string ReplayAlertsDataUnavailableMain => GetResource(TextResourceKeys.ReplayAlertsDataUnavailableMain);

        /// <summary>
        /// Gets sub replay alerts data unavailable message.
        /// </summary>
        /// <value>
        /// Sub replay alerts data unavailable message.
        /// </value>
        public static string ReplayAlertsDataUnavailableSub => GetResource(TextResourceKeys.ReplayAlertsDataUnavailableSub);

        /// <summary>
        /// Gets main replay alerts no access message.
        /// </summary>
        /// <value>
        /// Main replay alerts no access message.
        /// </value>
        public static string ReplayAlertsNoAccessMain => GetResource(TextResourceKeys.ReplayAlertsNoAccessMain);

        /// <summary>
        /// Gets sub replay alerts no access message.
        /// </summary>
        /// <value>
        /// Sub replay alerts no access message.
        /// </value>
        public static string ReplayAlertsNoAccessSub => GetResource(TextResourceKeys.ReplayAlertsNoAccessSub);

        /// <summary>
        /// Gets the sub message related to 'no-access'
        /// </summary>
        /// <value>
        /// The sub message related to 'no-access'
        /// </value>
        public static string NoAccessErrorSub => GetResource(TextResourceKeys.NoAccessErrorSub);

        /// <summary>
        /// Gets the sso email domain invalid error main.
        /// </summary>
        /// <value>
        /// The sso email domain invalid error main.
        /// </value>
        public static string SsoEmailDomainInvalidErrorMain => GetResource(TextResourceKeys.SsoEmailDomainInvalidErrorMain);

        /// <summary>
        /// Gets the sso email domain invalid error sub.
        /// </summary>
        /// <value>
        /// The sso email domain invalid error sub.
        /// </value>
        public static string SsoEmailDomainInvalidErrorSub => GetResource(TextResourceKeys.SsoEmailDomainInvalidErrorSub);

        /// <summary>
        /// Gets the view log directory not exist.
        /// </summary>
        /// <value>
        /// The view log directory not exist.
        /// </value>
        public static string ViewLogDirectoryNotExist => GetResource(TextResourceKeys.ViewLogDirectoryNotExist);

        /// <summary>
        /// Gets the view log file archived successfully.
        /// </summary>
        /// <value>
        /// The view log file archived successfully.
        /// </value>
        public static string ViewLogFileArchivedSuccessfully => GetResource(TextResourceKeys.ViewLogFileArchivedSuccessfully);

        /// <summary>
        /// Gets the view log file not exist.
        /// </summary>
        /// <value>
        /// The view log file not exist.
        /// </value>
        public static string ViewLogFileNotExist => GetResource(TextResourceKeys.ViewLogFileNotExist);

        /// <summary>
        /// Gets the successfully submission main.
        /// </summary>
        /// <value>
        /// The successfully submission main.
        /// </value>
        public static string ForgotPasswordSuccessfulSubmissionMain => GetResource(TextResourceKeys.ForgotPasswordSuccessfulSubmissionMain);

        /// <summary>
        /// Gets the successfully submission sub.
        /// </summary>
        /// <value>
        /// The successfully submission sub.
        /// </value>
        public static string ForgotPasswordSuccessfulSubmissionSub => GetResource(TextResourceKeys.ForgotPasswordSuccessfulSubmissionSub);

        /// <summary>
        /// Gets the forgot password deactivate account main.
        /// </summary>
        /// <value>
        /// The forgot password deactivate account main.
        /// </value>
        public static string ForgotPasswordDeactivateAccountMain => GetResource(TextResourceKeys.ForgotPasswordDeactivateAccountMain);

        /// <summary>
        /// Gets the forgot password deactivate account sub.
        /// </summary>
        /// <value>
        /// The forgot password deactivate account sub.
        /// </value>
        public static string ForgotPasswordDeactivateAccountSub => GetResource(TextResourceKeys.ForgotPasswordDeactivateAccountSub);

        /// <summary>
        /// Gets the forgot password warning for sso user.
        /// </summary>
        /// <value>
        /// The forgot password warning for sso user.
        /// </value>
        public static string ForgotPasswordWarningForSsoUser => GetResource(TextResourceKeys.ForgotPasswordWarningForSsoUser);

        /// <summary>
        /// Gets the registration processed.
        /// </summary>
        /// <value>
        /// The  registration processed.
        /// </value>
        public static string RegistrationProcessed => GetResource(TextResourceKeys.RegistrationProcessed);

        /// <summary>
        /// Gets Generate password successfully submission main Message.
        /// </summary>
        /// <value>
        /// The successfully submission main Message
        /// </value>
        public static string GeneratePasswordSuccessfulSubmissionMain => GetResource(TextResourceKeys.GeneratePasswordSuccessfulSubmissionMain);

        /// <summary>
        /// Gets Generate password successfully submission sub Message.
        /// </summary>
        /// <value>
        /// The successfully submission sub.
        /// </value>
        public static string GeneratePasswordSuccessfulSubmissionSub => GetResource(TextResourceKeys.GeneratePasswordSuccessfulSubmissionSub);

        /// <summary>
        /// Gets the generate password link expired main.
        /// </summary>
        /// <value>
        /// The generate password link expired main.
        /// </value>
        public static string GeneratePasswordLinkExpiredMain => GetResource(TextResourceKeys.GeneratePasswordLinkExpiredMain);

        /// <summary>
        /// Gets the generate password link expired sub.
        /// </summary>
        /// <value>
        /// The generate password link expired sub.
        /// </value>
        public static string GeneratePasswordLinkExpiredSub => GetResource(TextResourceKeys.GeneratePasswordLinkExpiredSub);

        /// <summary>
        /// Gets the confirm registration confirm main.
        /// </summary>
        /// <value>
        /// The confirm registration confirm main.
        /// </value>
        public static string ConfirmRegistrationConfirmMain => GetResource(TextResourceKeys.ConfirmRegistrationConfirmMain);

        /// <summary>
        /// Gets the confirm registration confirm sub.
        /// </summary>
        /// <value>
        /// The confirm registration confirm sub.
        /// </value>
        public static string ConfirmRegistrationConfirmSub => GetResource(TextResourceKeys.ConfirmRegistrationConfirmSub);

        /// <summary>
        /// Gets the confirm registration unsuccessful main.
        /// </summary>
        /// <value>
        /// The confirm registration unsuccessful main.
        /// </value>
        public static string ConfirmRegistrationUnsuccessfulMain => GetResource(TextResourceKeys.ConfirmRegistrationUnsuccessfulMain);

        /// <summary>
        /// Gets the confirm registration unsuccessful sub.
        /// </summary>
        /// <value>
        /// The confirm registration unsuccessful sub.
        /// </value>
        public static string ConfirmRegistrationUnsuccessfulSub => GetResource(TextResourceKeys.ConfirmRegistrationUnsuccessfulSub);

        /// <summary>
        /// Gets the confirm registration user already registered main.
        /// </summary>
        /// <value>
        /// The confirm registration user already registered main.
        /// </value>
        public static string ConfirmRegistrationUserAlreadyRegisteredMain => GetResource(TextResourceKeys.ConfirmRegistrationUserAlreadyRegisteredMain);


        /// <summary>
        /// Gets the confirm registration user already registered sub.
        /// </summary>
        /// <value>
        /// The confirm registration user already registered sub.
        /// </value>
        public static string ConfirmRegistrationUserAlreadyRegisteredSub => GetResource(TextResourceKeys.ConfirmRegistrationUserAlreadyRegisteredSub);

        /// <summary>
        /// Gets the confirm registration user reactivated main.
        /// </summary>
        /// <value>
        /// The confirm registration user reactivated main.
        /// </value>
        public static string ConfirmRegistrationUserReactivatedMain => GetResource(TextResourceKeys.ConfirmRegistrationUserReactivatedMain);

        /// <summary>
        /// Gets the confirm registration user reactivated sub.
        /// </summary>
        /// <value>
        /// The confirm registration user reactivated sub.
        /// </value>
        public static string ConfirmRegistrationUserReactivatedSub => GetResource(TextResourceKeys.ConfirmRegistrationUserReactivatedSub);

        /// <summary>
        /// Gets the confirm registration user already activated main.
        /// </summary>
        /// <value>
        /// The confirm registration user already activated main.
        /// </value>
        public static string ConfirmRegistrationUserAlreadyActivatedMain => GetResource(TextResourceKeys.ConfirmRegistrationUserAlreadyActivatedMain);

        /// <summary>
        /// Gets the confirm registration user already activated sub.
        /// </summary>
        /// <value>
        /// The confirm registration user already activated sub.
        /// </value>
        public static string ConfirmRegistrationUserAlreadyActivatedSub => GetResource(TextResourceKeys.ConfirmRegistrationUserAlreadyActivatedSub);

        /// <summary>
        /// Gets the minimum length of the password.
        /// </summary>
        /// <value>
        /// The minimum length of the password.
        /// </value>
        public static string PasswordMinLength => GetResource(TextResourceKeys.PasswordMinLength);

        /// <summary>
        /// Gets the password like email main.
        /// </summary>
        /// <value>
        /// The password like email main.
        /// </value>
        public static string PasswordLikeEmailMain => GetResource(TextResourceKeys.PasswordLikeEmailMain);

        /// <summary>
        /// Gets the change password login conditions not accepted.
        /// </summary>
        /// <value>
        /// The change password login conditions not accepted.
        /// </value>
        public static string ChangePasswordLogOnConditionsNotAccepted => GetResource(TextResourceKeys.ChangePasswordLogOnConditionsNotAccepted);

        /// <summary>
        /// Gets the Current password not correct
        /// </summary>
        /// <value>
        /// The current password entered is not correct
        /// </value>
        public static string UserPasswordCurrentPasswordNotCorrect => GetResource(TextResourceKeys.UserPasswordCurrentPasswordNotCorrect);

        /// <summary>
        /// Gets the Password changed successfully
        /// </summary>
        /// <value>
        /// The password is changed successfully
        /// </value>
        public static string UserPasswordPasswordChangedSuccessfully => GetResource(TextResourceKeys.UserPasswordPasswordChangedSuccessfully);

        /// <summary>
        /// Gets the user password new password confirm password not match.
        /// </summary>
        /// <value>
        /// The user password new password confirm password not match.
        /// </value>
        public static string UserPasswordNewPasswordConfirmPasswordNotMatch => GetResource(TextResourceKeys.UserPasswordNewPasswordConfirmPasswordNotMatch);

        /// <summary>
        /// Gets the email verified email already verified main.
        /// </summary>
        /// <value>
        /// The email verified email already verified main.
        /// </value>
        public static string EmailVerifiedEmailAlreadyVerifiedMain => GetResource(TextResourceKeys.EmailVerifiedEmailAlreadyVerifiedMain);

        /// <summary>
        /// Gets the email verified email already verified sub.
        /// </summary>
        /// <value>
        /// The email verified email already verified sub.
        /// </value>
        public static string EmailVerifiedEmailAlreadyVerifiedSub => GetResource(TextResourceKeys.EmailVerifiedEmailAlreadyVerifiedSub);

        /// <summary>
        /// Gets the Already Cache Cleared  Message
        /// </summary>
        public static string ExpiryCacheAlreadyCleared => GetResource(TextResourceKeys.ExpiryCacheAlreadyCleared);

        /// <summary>
        /// Gets the Cache Cleared Successfully Message
        /// </summary>
        public static string ExpiryCacheCacheCleared => GetResource(TextResourceKeys.ExpiryCacheCacheCleared);

        /// <summary>
        /// Gets the Selected Cache Cleared Message
        /// </summary>
        public static string ExpiryCacheSelectedCacheCleared => GetResource(TextResourceKeys.ExpiryCacheSelectedCacheCleared);

        /// <summary>
        /// Gets the Invalid Entered Company Id Message
        /// </summary>
        public static string ExpiryCacheInvalidCompanyId => GetResource(TextResourceKeys.ExpiryCacheInvalidCompanyId);

        /// <summary>
        /// Gets the expiry cache company identifier required.
        /// </summary>
        /// <value>
        /// The expiry cache company identifier required.
        /// </value>
        public static string ExpiryCacheCompanyIdRequired => GetResource(TextResourceKeys.ExpiryCacheCompanyIdRequired);

        /// <summary>
        /// Gets the delete alert confirmation message for multiple selection.
        /// </summary>
        /// <value>
        /// The delete alert confirmation message for multiple selection.
        /// </value>
        public static string DeleteAlertConfirmationMessageForMultipleSelection => GetResource(TextResourceKeys.DeleteAlertConfirmationMessageForMultipleSelection);

        /// <summary>
        /// Gets the delete alert confirmation message for owner private.
        /// </summary>
        /// <value>
        /// The delete alert confirmation message for owner private.
        /// </value>
        public static string DeleteAlertConfirmationMessageForOwnerPrivate => GetResource(TextResourceKeys.DeleteAlertConfirmationMessageForOwnerPrivate);

        /// <summary>
        /// Gets the delete alert confirmation message.
        /// </summary>
        /// <value>
        /// The delete alert confirmation message.
        /// </value>
        public static string DeleteAlertConfirmationMessageForSharedUser => GetResource(TextResourceKeys.DeleteAlertConfirmationMessageForSharedUser);

        /// <summary>
        /// Gets the delete alert confirmation message for owner shared.
        /// </summary>
        /// <value>
        /// The delete alert confirmation message for owner shared.
        /// </value>
        public static string DeleteAlertConfirmationMessageForOwnerShared => GetResource(TextResourceKeys.DeleteAlertConfirmationMessageForOwnerShared);

        /// <summary>
        /// Gets the delete custom filter confirmation message for multiple selection.
        /// </summary>
        /// <value>
        /// The delete custom filter confirmation message for multiple selection.
        /// </value>
        public static string DeleteCustomFilterConfirmationMessageForMultipleSelection => GetResource(TextResourceKeys.DeleteCustomFilterConfirmationMessageForMultipleSelection);

        /// <summary>
        /// Gets the delete custom filter confirmation message for shared user.
        /// </summary>
        /// <value>
        /// The delete custom filter confirmation message for shared user.
        /// </value>
        public static string DeleteCustomFilterConfirmationMessageForSharedUser => GetResource(TextResourceKeys.DeleteCustomFilterConfirmationMessageForSharedUser);

        /// <summary>
        /// Gets the delete custom filter confirmation message for owner private.
        /// </summary>
        /// <value>
        /// The delete custom filter confirmation message for owner private.
        /// </value>
        public static string DeleteCustomFilterConfirmationMessageForOwnerPrivate => GetResource(TextResourceKeys.DeleteCustomFilterConfirmationMessageForOwnerPrivate);

        /// <summary>
        /// Gets the delete custom filter confirmation message for owner shared.
        /// </summary>
        /// <value>
        /// The delete custom filter confirmation message for owner shared.
        /// </value>
        public static string DeleteCustomFilterConfirmationMessageForOwnerShared => GetResource(TextResourceKeys.DeleteCustomFilterConfirmationMessageForOwnerShared);

        /// <summary>
        /// Gets the search results email search results light box email is validation.
        /// </summary>
        /// <value>
        /// The search results email search results light box email is validation.
        /// </value>
        public static string SearchResultsEmailSearchResultsEmailIsValidation => GetResource(TextResourceKeys.SearchResultsEmailSearchResultsEmailIsValidation);

        /// <summary>
        /// Gets the search results email search results email not blank.
        /// </summary>
        /// <value>
        /// The search results email search results email not blank.
        /// </value>
        public static string SearchResultsEmailSearchResultsEmailNotBlank => GetResource(TextResourceKeys.SearchResultsEmailSearchResultsEmailNotBlank);

        /// <summary>
        /// Gets the search results email search results email format description.
        /// </summary>
        /// <value>
        /// The search results email search results email format description.
        /// </value>
        public static string SearchResultsEmailSearchResultsEmailFormatDescription => GetResource(TextResourceKeys.SearchResultsEmailSearchResultsEmailFormatDescription);

        /// <summary>
        /// Gets the save document in file document added to.
        /// </summary>
        /// <value>
        /// The save document in file document added to.
        /// </value>
        public static string SaveDocumentInFileDocumentAddedTo => GetResource(TextResourceKeys.SaveDocumentInFileDocumentAddedTo);

        /// <summary>
        /// Gets the save document in dossier maximum dossier main.
        /// </summary>
        /// <value>
        /// The save document in dossier maximum dossier main.
        /// </value>
        public static string SaveDocumentInDossierMaxDossierMain => GetResource(TextResourceKeys.SaveDocumentInDossierMaxDossierMain);

        /// <summary>
        /// Gets the save document in dossier maximum collection main.
        /// </summary>
        /// <value>
        /// The save document in dossier maximum collection main.
        /// </value>
        public static string SaveDocumentInDossierMaxCollectionMain => GetResource(TextResourceKeys.SaveDocumentInDossierMaxCollectionMain);

        /// <summary>
        /// Gets the save document in dossier duplicate dossier document main.
        /// </summary>
        /// <value>
        /// The save document in dossier duplicate dossier document main.
        /// </value>
        public static string SaveDocumentInDossierDuplicateDossierDocMain => GetResource(TextResourceKeys.SaveDocumentInDossierDuplicateDossierDocMain);

        /// <summary>
        /// Gets the save document in dossier duplicate collection document main.
        /// </summary>
        /// <value>
        /// The save document in dossier duplicate collection document main.
        /// </value>
        public static string SaveDocumentInDossierDuplicateCollectionDocMain => GetResource(TextResourceKeys.SaveDocumentInDossierDuplicateCollectionDocMain);

        /// <summary>
        /// Gets the save document in file dossier save with duplicates main.
        /// </summary>
        /// <value>
        /// The save document in file dossier save with duplicates main.
        /// </value>
        public static string SaveDocumentInFileDossierSaveWithDuplicatesMain => GetResource(TextResourceKeys.SaveDocumentInFileDossierSaveWithDuplicatesMain);

        /// <summary>
        /// Gets the save document in dossier no dossier exist.
        /// </summary>
        /// <value>
        /// The save document in dossier no dossier exist.
        /// </value>
        public static string SaveDocumentInDossierNoDossierExist => GetResource(TextResourceKeys.SaveDocumentInDossierNoDossierExist);

        /// <summary>
        /// Gets the save document in dossier no collection exist.
        /// </summary>
        /// <value>
        /// The save document in dossier no collection exist.
        /// </value>
        public static string SaveDocumentInDossierNoCollectionExist => GetResource(TextResourceKeys.SaveDocumentInDossierNoCollectionExist);

        /// <summary>
        /// Gets the save document in dossier one or more sources not saved.
        /// </summary>
        /// <value>
        /// The save document in dossier one or more sources not saved.
        /// </value>
        public static string SaveDocumentInDossierOneOrMoreSourcesNotSaved => GetResource(TextResourceKeys.SaveDocumentInDossierOneOrMoreSourcesNotSaved);

        /// <summary>
        /// Gets the search result filter preference message.
        /// </summary>
        /// <value>
        /// The search result filter preference message.
        /// </value>
        public static string SearchResultFilterPreferenceMessage => GetResource(TextResourceKeys.SearchResultFilterPreferenceMessage);

        /// <summary>
        /// Gets the search result edit search profile message.
        /// </summary>
        /// <value>
        /// The search result edit search profile message.
        /// </value>
        public static string SearchResultEditSearchProfileMessage => GetResource(TextResourceKeys.SearchResultEditSearchProfileMessage);

        /// <summary>
        /// Gets the save document in dossier document already exist but note saved.
        /// </summary>
        /// <value>
        /// The save document in dossier document already exist but note saved.
        /// </value>
        public static string SaveDocumentInDossierDocumentAlreadyExistButNoteSaved => GetResource(TextResourceKeys.SaveDocumentInDossierDocumentAlreadyExistButNoteSaved);

        /// <summary>
        /// Gets the send newsletter no document in newsletter or no access MSG.
        /// </summary>
        /// <value>
        /// The send newsletter no document in newsletter or no access MSG.
        /// </value>
        public static string SendNewsletterNoDocumentInNewsletterOrNoAccessMessage => GetResource(TextResourceKeys.SendNewsletterNoDocumentInNewsletterOrNoAccessMessage);

        /// <summary>
        /// Gets the message to show when Preview operation for sending newsletter is a success
        /// </summary>
        /// <value>
        /// The message to show when Preview operation for sending newsletter is a success
        /// </value>
        public static string SendNewsletterPreviewSuccess => GetResource(TextResourceKeys.SendNewsletterPreviewSuccess);

        /// <summary>
        /// Gets the permalink document not found or no access.
        /// </summary>
        /// <value>
        /// The permalink document not found or no access.
        /// </value>
        public static string PermalinkDocNotFoundOrNoAccess => GetResource(TextResourceKeys.PermalinkDocNotFoundOrNoAccess);

        /// <summary>
        /// Gets the document open no access on document MSG.
        /// </summary>
        /// <value>
        /// The document open no access on document MSG.
        /// </value>
        public static string DocumentOpenNoAccessOnDocumentMessage => GetResource(TextResourceKeys.DocumentOpenNoAccessOnDocumentMessage);

        /// <summary>
        /// Gets the document open document not found MSG.
        /// </summary>
        /// <value>
        /// The document open document not found MSG.
        /// </value>
        public static string DocumentOpenDocumentNotFoundMessage => GetResource(TextResourceKeys.DocumentOpenDocumentNotFoundMessage);

        /// <summary>
        /// Gets the publisher sso error.
        /// </summary>
        /// <value>
        /// The publisher sso error.
        /// </value>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static string PublisherSsoError => GetResource(TextResourceKeys.PublisherSsoError);

        /// <summary>
        /// Gets the document open unable to open document MSG.
        /// </summary>
        /// <value>
        /// The document open unable to open document MSG.
        /// </value>
        public static string DocumentOpenUnableToOpenDocumentMessage => GetResource(TextResourceKeys.DocumentOpenUnableToOpenDocumentMessage);

        /// <summary>
        /// Gets the message for custom filter maximum limit reached.
        /// </summary>
        /// <value>
        /// The message for custom filter maximum limit reached.
        /// </value>
        public static string CustomFilterMaxLimitReached => GetResource(TextResourceKeys.CustomFilterMaxLimitReached);

        /// <summary>
        /// Gets the message for custom filter at least one sub site require.
        /// </summary>
        /// <value>
        /// The message for custom filter at least one sub site require.
        /// </value>
        public static string CustomFilterSelectAtleastOneSubSite => GetResource(TextResourceKeys.CustomFilterSelectAtleastOneSubSite);

        /// <summary>
        /// Gets the warning message of at least one recipient is required.
        /// </summary>
        /// <value>
        /// The warning message of at least one recipient is required.
        /// </value>
        public static string SendNewsletterAtleastOneRecipientRequired => GetResource(TextResourceKeys.SendNewsletterAtleastOneRecipientRequired);

        /// <summary>
        /// Gets the add recipient some email are invalid.
        /// </summary>
        /// <value>
        /// The add recipient some email are invalid.
        /// </value>
        public static string AddRecipientSomeEmailAreInvalid => GetResource(TextResourceKeys.AddRecipientSomeEmailAreInvalid);

        /// <summary>
        /// Gets the sharing dossier with existing user message.
        /// </summary>
        /// <value>
        /// The sharing dossier with existing user message.
        /// </value>
        public static string SharingDossierWithExistingUserMessage => GetResource(TextResourceKeys.SharingDossierWithExistingUserMessage);

        /// <summary>
        /// Gets the sharing newsletter distribution email not exist message.
        /// </summary>
        /// <value>
        /// The sharing newsletter distribution email not exist message.
        /// </value>
        public static string SharingNewsletterDistributionEmailNotExistMessage => GetResource(TextResourceKeys.SharingNewsletterDistributionEmailNotExistMessage);

        /// <summary>
        /// Gets the content of the law browser no tree.
        /// </summary>
        /// <value>
        /// The content of the law browser no tree.
        /// </value>
        public static string LawBrowserNoTreeContent => GetResource(TextResourceKeys.LawBrowserNoTreeContent);

        /// <summary>
        /// Gets the admin email placeholder not found.
        /// </summary>
        /// <value>
        /// The admin email placeholder not found.
        /// </value>
        public static string AdminEmailPlaceholderNotFound => GetResource(TextResourceKeys.AdminEmailPlaceholderNotFound);

        /// <summary>
        /// Gets the admin email placeholder duplicate message
        /// </summary>
        /// <value>
        /// The admin email placeholder duplicate message
        /// </value>
        public static string AdminEmailPlaceholderDuplicateMessage => GetResource(TextResourceKeys.AdminEmailPlaceholderDuplicateMessage);

        /// <summary>
        /// Gets the admin email template not found.
        /// </summary>
        /// <value>
        /// The admin email template not found.
        /// </value>
        public static string AdminEmailTemplateNotFound => GetResource(TextResourceKeys.AdminEmailTemplateNotFound);

        /// <summary>
        /// Gets the admin email template duplicate message.
        /// </summary>
        /// <value>
        /// The admin email template duplicate message.
        /// </value>
        public static string AdminEmailTemplateDuplicateMessage => GetResource(TextResourceKeys.AdminEmailTemplateDuplicateMessage);

        /// <summary>
        /// Gets the annotation delete confirmation.
        /// </summary>
        /// <value>
        /// The annotation delete confirmation.
        /// </value>
        public static string AnnotationDeleteConfirmation => GetResource(TextResourceKeys.AnnotationDeleteConfirmation);

        /// <summary>
        /// Gets the annotation cross range warning.
        /// </summary>
        /// <value>
        /// The annotation cross range warning.
        /// </value>
        public static string AnnotationCrossRangeWarning => GetResource(TextResourceKeys.AnnotationCrossRangeWarning);

        /// <summary>
        /// Gets the annotation outside range warning.
        /// </summary>
        /// <value>
        /// The annotation outside range warning.
        /// </value>
        public static string AnnotationOutsideRangeWarning => GetResource(TextResourceKeys.AnnotationOutsideRangeWarning);

        /// <summary>
        /// Gets the annotation out date warning.
        /// </summary>
        /// <value>
        /// The annotation out date warning.
        /// </value>
        public static string AnnotationOutdateWarning => GetResource(TextResourceKeys.AnnotationOutdateWarning);

        /// <summary>
        /// Gets the annotation overlap warning.
        /// </summary>
        /// <value>
        /// The annotation overlap warning.
        /// </value>
        public static string AnnotationOverlapWarning => GetResource(TextResourceKeys.AnnotationOverlapWarning);

        /// <summary>
        /// Gets the annotation highlight exist warning.
        /// </summary>
        /// <value>
        /// The annotation highlight exist warning.
        /// </value>
        public static string AnnotationHighlightExistWarning => GetResource(TextResourceKeys.AnnotationHighlightExistWarning);

        /// <summary>
        /// Gets the annotation not exist.
        /// </summary>
        /// <value>
        /// The annotation not exist.
        /// </value>
        public static string AnnotationNotExist => GetResource(TextResourceKeys.AnnotationNotExist);

        /// <summary>
        /// Gets the annotation cross reference technical error message.
        /// </summary>
        /// <value>
        /// The annotation cross reference technical error message.
        /// </value>
        public static string AnnotationCrossReferenceTechnicalErrorMessage => GetResource(TextResourceKeys.AnnotationCrossReferenceTechnicalErrorMessage);

        /// <summary>
        /// Gets the share via link dossier identifier invalid.
        /// </summary>
        /// <value>
        /// The share via link dossier identifier invalid.
        /// </value>
        public static string ShareViaLinkDossierIdInvalid => GetResource(TextResourceKeys.ShareViaLinkDossierIdInvalid);

        /// <summary>
        /// Gets the share via link invalid title.
        /// </summary>
        /// <value>
        /// The share via link invalid title.
        /// </value>
        public static string ShareViaLinkMandatoryParametersMissing => GetResource(TextResourceKeys.ShareViaLinkMandatoryParametersMissing);

        /// <summary>
        /// Gets the user profile show three columns on PHP.
        /// </summary>
        /// <value>
        /// The user profile show three columns on PHP.
        /// </value>
        public static string UserProfileShowThreeColumnsOnPhp => GetResource(TextResourceKeys.UserProfileShowThreeColumnsOnPhp);

        /// <summary>
        /// Gets the user profile change layout message.
        /// </summary>
        /// <value>
        /// The user profile change layout message.
        /// </value>
        public static string UserProfileChangeLayoutMessage => GetResource(TextResourceKeys.UserProfileChangeLayoutMessage);

        /// <summary>
        /// Gets the user profile show internal knowhow widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show internal knowhow widget on PHP.
        /// </value>
        public static string UserProfileShowInternalKnowhowWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowInternalKnowhowWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show source widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show source widget on PHP.
        /// </value>
        public static string UserProfileShowSourceWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowSourceWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show alert widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show alert widget on PHP.
        /// </value>
        public static string UserProfileShowAlertWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowAlertWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show dossier widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show dossier widget on PHP.
        /// </value>
        public static string UserProfileShowDossierWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowDossierWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show last search widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show last search widget on PHP.
        /// </value>
        public static string UserProfileShowLastSearchWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowLastSearchWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show custom filter widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show custom filter widget on PHP.
        /// </value>
        public static string UserProfileShowCustomFilterWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowCustomFilterWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show RSS feed widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show RSS feed widget on PHP.
        /// </value>
        public static string UserProfileShowRssFeedWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowRssFeedWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show custom link widget on PHP.
        /// </summary>
        /// <value>
        /// The user profile show custom link widget on PHP.
        /// </value>
        public static string UserProfileShowCustomLinkWidgetOnPhp => GetResource(TextResourceKeys.UserProfileShowCustomLinkWidgetOnPhp);

        /// <summary>
        /// Gets the user profile show two columns.
        /// </summary>
        /// <value>
        /// The user profile show two columns.
        /// </value>
        public static string UserProfileShowTwoColumns => GetResource(TextResourceKeys.UserProfileShowTwoColumns);

        /// <summary>
        /// Gets the user profile show three columns.
        /// </summary>
        /// <value>
        /// The user profile show three columns.
        /// </value>
        public static string UserProfileShowThreeColumns => GetResource(TextResourceKeys.UserProfileShowThreeColumns);

        /// <summary>
        /// Gets the is show result numbers on result pages.
        /// </summary>
        /// <value>
        /// The is show result numbers on result pages.
        /// </value>
        public static string IsShowResultNumber => GetResource(TextResourceKeys.IsShowResultNumber);

        /// <summary>
        /// Gets the user profile generate API key message.
        /// </summary>
        /// <value>
        /// The user profile generate API key message.
        /// </value>
        public static string UserProfileGenerateApiKeyMessage => GetResource(TextResourceKeys.UserProfileGenerateApiKeyMessage);

        /// <summary>
        /// Gets the invalid document reference link.
        /// </summary>
        /// <value>
        /// The invalid document reference link.
        /// </value>
        public static string InvalidDocumentReferenceLink => GetResource(TextResourceKeys.InvalidDocumentReferenceLink);

        /// <summary>
        /// Gets the invalid email link main.
        /// </summary>
        /// <value>
        /// The invalid email link main.
        /// </value>
        public static string InvalidEmailLinkMain => GetResource(TextResourceKeys.InvalidEmailLinkMain);

        /// <summary>
        /// Gets the invalid email link sub.
        /// </summary>
        /// <value>
        /// The invalid email link sub.
        /// </value>
        public static string InvalidEmailLinkSub => GetResource(TextResourceKeys.InvalidEmailLinkSub);

        /// <summary>
        /// Gets the document from.
        /// </summary>
        /// <value>
        /// The document from.
        /// </value>
        public static string DocumentFrom => GetResource(TextResourceKeys.DocumentFrom);

        /// <summary>
        /// Gets the documents from.
        /// </summary>
        /// <value>
        /// The documents from.
        /// </value>
        public static string DocumentsFrom => GetResource(TextResourceKeys.DocumentsFrom);

        /// <summary>
        /// Gets the timestamp.
        /// </summary>
        /// <value>
        /// The timestamp.
        /// </value>
        public static string Timestamp => GetResource(TextResourceKeys.Timestamp);

        /// <summary>
        /// Gets the error identifier.
        /// </summary>
        /// <value>
        /// The error identifier.
        /// </value>
        public static string ErrorId => GetResource(TextResourceKeys.ErrorId);

        /// <summary>
        /// Gets the type of the error.
        /// </summary>
        /// <value>
        /// The type of the error.
        /// </value>
        public static string ErrorType => GetResource(TextResourceKeys.ErrorType);

        /// <summary>
        /// Gets the helpdesk message.
        /// </summary>
        /// <value>
        /// The helpdesk message.
        /// </value>
        public static string HelpdeskMessage => GetResource(TextResourceKeys.HelpdeskMessage);

        /// <summary>
        /// Gets the since.
        /// </summary>
        /// <value>
        /// The since.
        /// </value>
        public static string Since => GetResource(TextResourceKeys.Since);

        /// <summary>
        /// Gets the zoom in.
        /// </summary>
        /// <value>
        /// The zoom in.
        /// </value>
        public static string ZoomIn => GetResource(TextResourceKeys.ZoomIn);

        /// <summary>
        /// Gets the zoom out.
        /// </summary>
        /// <value>
        /// The zoom out.
        /// </value>
        public static string ZoomOut => GetResource(TextResourceKeys.ZoomOut);

        /// <summary>
        /// Gets the registration denied message.
        /// </summary>
        /// <value>
        /// The registration denied message.
        /// </value>
        public static string RegistrationDeniedMessage => GetResource(TextResourceKeys.RegistrationDeniedMessage);

        /// <summary>
        /// Gets the send email for news categories.
        /// </summary>
        /// <value>
        /// The send email for news categories.
        /// </value>
        public static string SendEmailForNewsCategories => GetResource(TextResourceKeys.SendEmailForNewsCategories);

        /// <summary>
        /// Gets the release information.
        /// </summary>
        /// <value>
        /// The release information.
        /// </value>
        public static string ReleaseInformation => GetResource(TextResourceKeys.ReleaseInformation);

        /// <summary>
        /// Gets the internal news email preference news category.
        /// </summary>
        /// <value>
        /// The internal news email preference news category.
        /// </value>
        public static string InternalNewsEmailPreferenceNewsCategory => GetResource(TextResourceKeys.InternalNewsEmailPreferenceNewsCategory);

        /// <summary>
        /// Gets the internal news email preference content category.
        /// </summary>
        /// <value>
        /// The internal news email preference content category.
        /// </value>
        public static string InternalNewsEmailPreferenceContentCategory => GetResource(TextResourceKeys.InternalNewsEmailPreferenceContentCategory);

        /// <summary>
        /// Gets the internal news email preference website category.
        /// </summary>
        /// <value>
        /// The internal news email preference website category.
        /// </value>
        public static string InternalNewsEmailPreferenceWebsiteCategory => GetResource(TextResourceKeys.InternalNewsEmailPreferenceWebsiteCategory);

        /// <summary>
        /// Gets the internal news email preference release category.
        /// </summary>
        /// <value>
        /// The internal news email preference release category.
        /// </value>
        public static string InternalNewsEmailPreferenceReleaseCategory => GetResource(TextResourceKeys.InternalNewsEmailPreferenceReleaseCategory);

        /// <summary>
        /// Gets the customer sub segment.
        /// </summary>
        /// <value>
        /// The customer sub segment.
        /// </value>
        public static string CustomerSubsegment => GetResource(TextResourceKeys.CustomerSubsegment);

        #endregion
    }
}