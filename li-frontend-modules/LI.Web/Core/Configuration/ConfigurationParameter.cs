using System.Diagnostics.CodeAnalysis;

namespace LI.Web.Core.Configuration
{
    /// <summary>
    /// Class, maintaining configuration parameters
    /// </summary>
    [ExcludeFromCodeCoverage]
    public static class ConfigurationParameter
    {
        #region Member variables

        /// <summary>
        /// The self service activation link validity period
        /// </summary>
        public const int SelfServiceActivationLinkValidityPeriod = 7;

        /// <summary>
        /// The update user activity after minutes
        /// </summary>
        public const int UpdateUserActivityAfterMinutes = 10;

        /// <summary>
        /// The increase character maximum length by
        /// </summary>
        public const int IncreaseCharMaxLengthBy = 4;

        /// <summary>
        /// The social linked in text maximum length
        /// </summary>
        public const int SocialLinkedInTextMaxLength = 242;

        /// <summary>
        /// The social twitter text maximum length
        /// </summary>
        public const int SocialTwitterTextMaxLength = 115;

        /// <summary>
        /// The social facebook text maximum length
        /// </summary>
        public const int SocialFacebookTextMaxLength = 500;

        /// <summary>
        /// The front end page size
        /// </summary>
        public const int FrontEndPageSize = 10;

        /// <summary>
        /// The navigation more link threshold
        /// </summary>
        public const int NavigationMoreLinkThreshold = 5;

        /// <summary>
        /// The navigation all link threshold
        /// </summary>
        public const int NavigationAllLinkThreshold = 30;

        /// <summary>
        /// The search result title character length
        /// </summary>
        public const int SearchResultTitleCharLength = 160;

        /// <summary>
        /// The search result subtitle character length
        /// </summary>
        public const int SearchResultSubtitleCharLength = 250;

        /// <summary>
        /// The tag maximum length
        /// </summary>
        public const int TagMaxLength = 50;

        /// <summary>
        /// The maximum doss overview remarks length
        /// </summary>
        public const int MaxDossOverviewRemarksLength = 200;

        /// <summary>
        /// The document preview summary length1
        /// </summary>
        public const int DocumentPreviewSummaryLength1 = 200;

        /// <summary>
        /// The document preview summary length2
        /// </summary>
        public const int DocumentPreviewSummaryLength2 = 500;

        /// <summary>
        /// The automatic complete pause time
        /// </summary>
        public const int AutoCompletePauseTime = 200;

        /// <summary>
        /// The automatic complete minimum letters before lookup
        /// </summary>
        public const int AutoCompleteMinimumLettersBeforeLookup = 2;

        /// <summary>
        /// The dossier and tag display link limit
        /// </summary>
        public const int DossierAndTagDisplayLinkLimit = 3;
        
        /// <summary>
        /// The maximum threshold narrow term
        /// </summary>
        public const int MaxThresholdNarrowTerm = 10;
        
        /// <summary>
        /// The local presentation tree node maximum length
        /// </summary>
        public const int LocalPresentationTreeNodeMaxLength = 100;

        /// <summary>
        /// The alert preview shared information maximum length
        /// </summary>
        public const int AlertPreviewSharedInfoMaxLength = 100;

        /// <summary>
        /// The law browser show cross reference link start milliseconds
        /// </summary>
        public const int LawBrowserShowCrossRefLinkStartMilliseconds = 2000;

        /// <summary>
        /// The source list display count on search page
        /// </summary>
        public const int SourceListDisplayCountOnSearchPage = 5;

        /// <summary>
        /// The source preview title maximum length
        /// </summary>
        public const int SourcePreviewTitleMaxLength = 50;

        /// <summary>
        /// The source preview law area maximum length
        /// </summary>
        public const int SourcePreviewLawAreaMaxLength = 30;

        /// <summary>
        /// The navigation increase by limit
        /// </summary>
        public const int NavigationIncreaseByLimit = 3;

        /// <summary>
        /// The maximum results allowed to multiple selection
        /// </summary>
        public const int MaxResultsAllowedToMultipleSelection = 500;

        /// <summary>
        /// The maximum days for report export
        /// </summary>
        public const int MaxDaysForReportExport = 365;

        /// <summary>
        /// The maximum year for reporting
        /// </summary>
        public const int MaxYearForReporting = 11;

        /// <summary>
        /// The access right text maximum length
        /// </summary>
        public const int AccessRightTextMaxLength = 100;

        /// <summary>
        /// The sharing text maximum length
        /// </summary>
        public const int SharingTextMaxLength = 100;

        /// <summary>
        /// The access right maximum allowed titles
        /// </summary>
        public const int AccessRightMaxAllowedTitles = 50;

        /// <summary>
        /// The administrator page size.This configuration parameter must be sync with LI.BusinessLayer.Configuration.ConfigurationParameter.PageSizeForAdminModule
        /// </summary>
        public const int AdministratorPageSize = 50;

        /// <summary>
        /// The publisher contract title maximum length
        /// </summary>
        public const int PublisherContractTitleMaxLength = 100;

        /// <summary>
        /// The dossier and tag display length
        /// </summary>
        public const int DossierAndTagDisplayLength = 25;
        
        /// <summary>
        /// The disable session fixation validation
        /// </summary>
        public static readonly bool DisableSessionFixationValidation = false;

        /// <summary>
        /// The date fields
        /// </summary>
        public const string DateFields = "DatePublication,DateEnactment,DateAdd,PublicationDateYear,IssueYear,PublicationYearGroup";

        /// <summary>
        /// The internal content navigation name
        /// </summary>
        public const string InternalContentNavigationName = "Intern";
        
        /// <summary>
        /// The unsafe characters
        /// </summary>
        private static readonly string[] UnsafeCharacters = { "<", ">" };

        /// <summary>
        /// The input validation regex
        /// </summary>
        public const string InputValidationRegex = "<(a|script|iframe)[^<]*>";
        
        /// <summary>
        /// The maximum export or print document size
        /// </summary>
        public const int MaxExportOrPrintDocSize = 30;

        /// <summary>
        /// The digibieb maximum allowed summary
        /// </summary>
        public const int DigibiebMaxAllowedSummary = 500;
        
        /// <summary>
        /// The page size for search results
        /// </summary>
        public const int PageSizeForSearchResults = 20;

        /// <summary>
        /// The maximum knowhow filter child nodes; -1 will allow infinite number of nodes.
        /// </summary>
        public const int MaxKnowhowFilterChildNodes = 2;

        /// <summary>
        /// The log user visit after minutes
        /// </summary>
        public const int LogUserVisitAfterMinutes = 30;

        /// <summary>
        /// The help center breadcrumb title character length
        /// </summary>
        public const int HelpCenterBreadcrumbTitleCharacterLength = 100;

        /// <summary>
        /// The help center step description length
        /// </summary>
        public const int HelpCenterStepDescriptionLength = 420;


        /// <summary>
        /// The reference description length
        /// </summary>
        public const int ReferenceDescriptionLength = 40;

        /// <summary>
        /// The page size for academic bookshop
        /// </summary>
        public const int PageSizeForAcademicBookshop = 20;

        /// <summary>
        /// The custom filter more link threshold
        /// </summary>
        public const int CustomFilterMoreLinkThreshold = 5;

        #endregion

        #region Methods

        /// <summary>
        /// Gets the unsafe characters.
        /// </summary>
        /// <returns>
        /// Returns unsafe characters.
        /// </returns>
        public static string[] GetUnsafeCharacters()
        {
            return UnsafeCharacters;
        }

        #endregion
    }
}