namespace LI.Core.Common.Constants
{
    /// <summary>
    /// Event type class.
    /// </summary>
    public static class EventType
    {
        /// <summary>
        /// The invalid event.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        public const int InValid = 0;

        /// <summary>
        /// The log on failed
        /// </summary>
        public const int LogOnFailed = 1;

        /// <summary>
        /// The log on success
        /// </summary>
        public const int LogOnSuccess = 2;

        /// <summary>
        /// The log off
        /// </summary>
        public const int LogOff = 3;

        /// <summary>
        /// The account blocked
        /// </summary>
        public const int AccountBlocked = 4;

        /// <summary>
        /// The company created
        /// </summary>
        public const int CompanyCreated = 5;

        /// <summary>
        /// The company edited
        /// </summary>
        public const int CompanyEdited = 6;

        /// <summary>
        /// The company deleted
        /// </summary>
        public const int CompanyDeleted = 7;

        /// <summary>
        /// The user created
        /// </summary>
        public const int UserCreated = 8;

        /// <summary>
        /// The user edited
        /// </summary>
        public const int UserEdited = 9;

        /// <summary>
        /// The user deleted
        /// </summary>
        public const int UserDeleted = 10;

        /// <summary>
        /// The unblock user
        /// </summary>
        public const int UnblockUser = 11;

        /// <summary>
        /// The password changed
        /// </summary>
        public const int PasswordChanged = 14;

        /// <summary>
        /// The search data
        /// </summary>
        public const int SearchData = 23;

        /// <summary>
        /// The document accessed
        /// </summary>
        public const int DocumentAccessed = 27;

        /// <summary>
        /// The session expiry log off
        /// </summary>
        public const int SessionExpiryLogOff = 42;

        /// <summary>
        /// The search text
        /// </summary>
        public const int SearchText = 73;

        /// <summary>
        /// The content created
        /// </summary>
        public const int ContentCreated = 91;

        /// <summary>
        /// The content edited
        /// </summary>
        public const int ContentEdited = 92;

        /// <summary>
        /// The search text modified
        /// </summary>
        public const int SearchTextModified = 94;

        /// <summary>
        /// The open document browser with source selection
        /// </summary>
        public const int OpenDocumentBrowserWithSourceSelection = 95;

        /// <summary>
        /// The forgot password
        /// </summary>
        public const int ForgotPassword = 99;

        /// <summary>
        /// The view dossier contents
        /// </summary>
        public const int ViewDossierContents = 105;

        /// <summary>
        /// The modify alert
        /// </summary>
        public const int ModifyAlert = 111;

        /// <summary>
        /// The alert replay
        /// </summary>
        public const int AlertReplay = 113;

        /// <summary>
        /// The cross reference query
        /// </summary>
        public const int CrossReferenceQuery = 114;

        /// <summary>
        /// The sso unsuccess login
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unsuccess")]
        public const int SsoUnsuccessLogOn = 115;

        /// <summary>
        /// The sso success login
        /// </summary>
        public const int SsoSuccessLogOn = 116;

        /// <summary>
        /// The sso user log off
        /// </summary>
        public const int SsoUserLogOff = 117;

        /// <summary>
        /// The sso user account created
        /// </summary>
        public const int SsoUserAccountCreated = 118;

        /// <summary>
        /// The sso automatic create not allowed
        /// </summary>
        public const int SsoAutoCreateNotAllowed = 120;

        /// <summary>
        /// The sso user limit exceeded
        /// </summary>
        public const int SsoUserLimitExceeded = 121;

        /// <summary>
        /// The sso automatic create not allowed to user
        /// </summary>
        public const int SsoAutoCreateNotAllowedToUser = 123;

        /// <summary>
        /// The open current content with source selection
        /// </summary>
        public const int OpenCurrentContentWithSourceSelection = 124;

        /// <summary>
        /// The new password generated
        /// </summary>
        public const int NewPasswordGenerated = 127;

        /// <summary>
        /// The force log off by application
        /// </summary>
        public const int ForceLogOffByApplication = 129;

        /// <summary>
        /// The publisher subscription API invoked
        /// </summary>
        public const int PublisherSubscriptionApiInvoked = 130;

        /// <summary>
        /// The word cluster addition by sru XML operation
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sru")]
        public const int WordClusterAdditionBySruXmlOperation = 131;

        /// <summary>
        /// The deactivate account
        /// </summary>
        public const int DeactivateAccount = 134;

        /// <summary>
        /// The sso user account activated
        /// </summary>
        public const int SsoUserAccountActivated = 135;

        /// <summary>
        /// The PHP open homepage
        /// </summary>
        public const int PhpOpenHomepage = 136;

        /// <summary>
        /// The PHP add new item
        /// </summary>
        public const int PhpAddNewItem = 137;

        /// <summary>
        /// The PHP remove item
        /// </summary>
        public const int PhpRemoveItem = 138;

        /// <summary>
        /// The PHP click item
        /// </summary>
        public const int PhpClickItem = 139;

        /// <summary>
        /// The search from ipad
        /// </summary>
        public const int SearchFromIpad = 149;

        /// <summary>
        /// The ipad open cross reference page
        /// </summary>
        public const int IpadOpenCrossReferencePage = 150;

        /// <summary>
        /// The ipad open document
        /// </summary>
        public const int IpadOpenDocument = 152;

        /// <summary>
        /// The change contract details
        /// </summary>
        public const int ChangeContractDetails = 153;

        /// <summary>
        /// The change primary contact details
        /// </summary>
        public const int ChangePrimaryContactDetails = 154;

        /// <summary>
        /// The change publisher contract
        /// </summary>
        public const int ChangePublisherContract = 155;

        /// <summary>
        /// The change publication title contract
        /// </summary>
        public const int ChangePublicationTitleContract = 156;

        /// <summary>
        /// The change company access rights
        /// </summary>
        public const int ChangeCompanyAccessRights = 157;

        /// <summary>
        /// The change user access rights
        /// </summary>
        public const int ChangeUserAccessRights = 158;

        /// <summary>
        /// The user account blocked and new password generated
        /// </summary>
        public const int UserAccountBlockedAndNewPasswordGenerated = 160;

        /// <summary>
        /// The user account new password generated
        /// </summary>
        public const int UserAccountNewPasswordGenerated = 161;

        /// <summary>
        /// The accept terms and conditions
        /// </summary>
        public const int AcceptTermsAndConditions = 162;

        /// <summary>
        /// The perform search
        /// </summary>
        public const int PerformSearch = 164;

        /// <summary>
        /// The forgot password request fail
        /// </summary>
        public const int ForgotPasswordRequestFail = 165;

        /// <summary>
        /// The PHP pinned item
        /// </summary>
        public const int PhpPinnedItem = 169;

        /// <summary>
        /// The PHP unpinned item
        /// </summary>
        public const int PhpUnpinnedItem = 170;

        /// <summary>
        /// The change company options details
        /// </summary>
        public const int ChangeCompanyOptionsDetails = 171;

        /// <summary>
        /// The API token request success
        /// </summary>
        public const int ApiTokenRequestSuccess = 172;

        /// <summary>
        /// The API token request fail
        /// </summary>
        public const int ApiTokenRequestFail = 173;

        /// <summary>
        /// The API execute search
        /// </summary>
        public const int ApiExecuteSearch = 174;

        /// <summary>
        /// The API get sources
        /// </summary>
        public const int ApiGetSources = 175;

        /// <summary>
        /// The user role management
        /// </summary>
        public const int UserRoleManagement = 189;

        /// <summary>
        /// The document share via twitter
        /// </summary>
        public const int DocumentShareViaTwitter = 191;

        /// <summary>
        /// The document share via linked in
        /// </summary>
        public const int DocumentShareViaLinkedIn = 192;

        /// <summary>
        /// The document share via facebook
        /// </summary>
        public const int DocumentShareViaFacebook = 193;

        /// <summary>
        /// The document share via email
        /// </summary>
        public const int DocumentShareViaEmail = 195;

        /// <summary>
        /// The PHP automatic unpinned item removed
        /// </summary>
        public const int PhpAutomaticUnpinnedItemRemoved = 196;

        /// <summary>
        /// The public document open URL created
        /// </summary>
        public const int PublicDocumentOpenUrlCreated = 197;

        /// <summary>
        /// The invalid public document open URL token
        /// </summary>
        public const int InvalidPublicDocumentOpenUrlToken = 198;

        /// <summary>
        /// The public document open URL expired
        /// </summary>
        public const int PublicDocumentOpenUrlExpired = 199;

        /// <summary>
        /// The public document open URL limit exceeded
        /// </summary>
        public const int PublicDocumentOpenUrlLimitExceeded = 200;

        /// <summary>
        /// The public document open URL accessed
        /// </summary>
        public const int PublicDocumentOpenUrlAccessed = 201;

        /// <summary>
        /// The document accessed via awareness
        /// </summary>
        public const int DocumentAccessedViaAwareness = 202;

        /// <summary>
        /// The invalid public document open URL identifier
        /// </summary>
        public const int InvalidPublicDocumentOpenUrlId = 203;

        /// <summary>
        /// The customer sso settings updated
        /// </summary>
        public const int CustomerSsoSettingsUpdated = 205;

        /// <summary>
        /// The log on share via link request
        /// </summary>
        public const int ShareViaLinkRequest = 204;

        /// <summary>
        /// The PHP edit item
        /// </summary>
        public const int PhpEditItem = 206;

        /// <summary>
        /// The visited document from text search
        /// </summary>
        public const int VisitedDocument = 207;

        /// <summary>
        /// The visited source
        /// </summary>
        public const int VisitedSource = 209;

        /// <summary>
        /// The dossier created
        /// </summary>
        public const int DossierCreated = 210;

        /// <summary>
        /// The API key generated
        /// </summary>
        public const int ApiKeyGenerated = 211;

        /// <summary>
        /// The automatic log on document open URL with invalid token
        /// </summary>
        public const int AutoLogOnDocumentOpenUrlWithInvalidToken = 212;

        /// <summary>
        /// The automatic log on document open URL expired
        /// </summary>
        public const int AutoLogOnDocumentOpenUrlExpired = 213;

        /// <summary>
        /// The automatic log on document open URL accessed
        /// </summary>
        public const int AutoLogOnDocumentOpenUrlAccessed = 214;

        /// <summary>
        /// The perform search from API
        /// </summary>
        public const int SearchDataFromApi = 215;

        /// <summary>
        /// The search text API
        /// </summary>
        public const int SearchTextFromApi = 216;

        /// <summary>
        /// The document accessed from API
        /// </summary>
        public const int DocumentAccessedFromApi = 217;

        /// <summary>
        /// The fall back setting on
        /// </summary>
        public const int FallbackSettingOn = 218;

        /// <summary>
        /// The fall back setting off
        /// </summary>
        public const int FallbackSettingOff = 219;

        /// <summary>
        /// The search session search query
        /// </summary>
        public const int SearchSessionSearchQuery = 220;

        /// <summary>
        /// The search session filter
        /// </summary>
        public const int SearchSessionFilter = 223;

        /// <summary>
        /// The search session click
        /// </summary>
        public const int SearchSessionClick = 224;

        /// <summary>
        /// The search session click dwell start
        /// </summary>
        public const int SearchSessionClickDwellStart = 225;

        /// <summary>
        /// The search session click dwell end
        /// </summary>
        public const int SearchSessionClickDwellEnd = 226;

        /// <summary>
        /// The search session query reformulation
        /// </summary>
        public const int SearchSessionQueryReformulation = 227;

        /// <summary>
        /// The search session pagination
        /// </summary>
        public const int SearchSessionPagination = 228;

        /// <summary>
        /// The search with more like this term
        /// </summary>
        public const int SearchWithMoreLikeThisTerm = 229;

        /// <summary>
        /// The automatic complete usage log
        /// </summary>
        public const int AutoCompleteUsageLog = 230;

        /// <summary>
        /// The user visits
        /// </summary>
        public const int UserVisits = 231;

        /// <summary>
        /// The search response
        /// </summary>
        public const int SearchResponse = 232;

        /// <summary>
        /// The search session score
        /// </summary>
        public const int SearchSessionScore = 233;

        /// <summary>
        /// The batch job on
        /// </summary>
        public const int BatchJobOn = 234;

        /// <summary>
        /// The batch job off
        /// </summary>
        public const int BatchJobOff = 235;

        /// <summary>
        /// The library credit
        /// </summary>
        public const int LibraryCredit = 236;

        /// <summary>
        /// The library catalog
        /// </summary>
        public const int LibraryCatalog = 237;

        /// <summary>
        /// The help center detail viewed
        /// </summary>
        public const int HelpCenterDetailViewed = 238;

        /// <summary>
        /// The help center email requested
        /// </summary>
        public const int HelpCenterEmailRequested = 239;

        /// <summary>
        /// The library catalog check in
        /// </summary>
        public const int LibraryCatalogCheckIn = 240;

        /// <summary>
        /// The library catalog check out
        /// </summary>
        public const int LibraryCatalogCheckout = 241;

        /// <summary>
        /// The document content requested via API
        /// </summary>
        public const int DocumentContentRequestedViaApi = 242;

        /// <summary>
        /// The log source search text
        /// </summary>
        public const int LogSourceSearchText = 243;

        /// <summary>
        /// The alert created
        /// </summary>
        public const int AlertCreated = 244;

        /// <summary>
        /// The custom filter created
        /// </summary>
        public const int CustomFilterCreated = 245;

        /// <summary>
        /// The regular view selected
        /// </summary>
        public const int RegularViewSelected = 246;

        /// <summary>
        /// The large view selected
        /// </summary>
        public const int LargeViewSelected = 247;

        /// <summary>
        /// The text search in library bookshop
        /// </summary>
        public const int TextSearchInLibraryBookshop = 248;

        /// <summary>
        /// The email sent
        /// </summary>
        public const int EmailSent = 249;

        /// <summary>
        /// The generate automatic login token
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const int GenerateAutoLoginToken = 250;

        /// <summary>
        /// The invalid automatic login token
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const int InvalidAutoLoginToken = 251;

        /// <summary>
        /// The unknown website access via token
        /// </summary>
        public const int UnknownWebsiteAccessViaToken = 252;

        /// <summary>
        /// The successfully automatic login via token
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const int SuccessfullyAutoLoginViaToken = 253;

        /// <summary>
        /// The unauthorized attempt of automatic login
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public const int UnauthorizedAttemptOfAutoLogin = 254;

        /// <summary>
        /// The sso account validation required
        /// </summary>
        public const int SsoAccountValidationRequired = 255;

        /// <summary>
        /// The update library book price
        /// </summary>
        public const int UpdateLibraryBookPrice = 256;

        /// <summary>
        /// The information panel click
        /// </summary>
        public const int InfoPanelClick = 257;

        /// <summary>
        /// The documents requested via API
        /// </summary>
        public const int DocumentsRequestedViaApi = 258;

        /// <summary>
        /// The document metadata requested via API
        /// </summary>
        public const int DocumentMetadataRequestedViaApi = 259;

        /// <summary>
        /// The deleted documents requested via API
        /// </summary>
        public const int DeletedDocumentsRequestedViaApi = 260;

        /// <summary>
        /// The dossier ownership change
        /// </summary>
        public const int DossierOwnershipChange = 261;

        /// <summary>
        /// The open library book
        /// </summary>
        public const int OpenLibraryBook = 262;

        /// <summary>
        /// The lexicon button click
        /// </summary>
        public const int LexiconButtonClick = 263;

        /// <summary>
        /// The alert ownership change
        /// </summary>
        public const int AlertOwnershipChange = 265;

        /// <summary>
        /// The library book purchase
        /// </summary>
        public const int LibraryBookPurchase = 264;

        /// <summary>
        /// The link alert to dossier
        /// </summary>
        public const int LinkAlertToDossier = 266;

        /// <summary>
        /// The remove alert mapping from dossier
        /// </summary>
        public const int RemoveAlertMappingFromDossier = 267;

        /// <summary>
        /// The relevance profile usage
        /// </summary>
        public const int RelevanceProfileUsage = 268;

        /// <summary>
        /// The email delivery failure
        /// </summary>
        public const int EmailDeliveryFailure = 269;

        /// <summary>
        /// The product added to cart
        /// </summary>
        public const int ProductAddedToCart = 275;

        /// <summary>
        /// The user visits academic bookshop order page
        /// </summary>
        public const int UserVisitsAcademicBookshopOrderPage = 274;

        /// <summary>
        /// The filter applied from bookshop order page
        /// </summary>
        public const int FilterAppliedFromBookshopOrderPage = 277;

        /// <summary>
        /// The continue shopping
        /// </summary>
        public const int ContinueShopping = 278;

        /// <summary>
        /// The go to cart
        /// </summary>
        public const int GoToCart = 279;

        /// <summary>
        /// The product removed from cart
        /// </summary>
        public const int ProductRemovedFromCart = 270;

        /// <summary>
        /// The perform search from bookshop order page
        /// </summary>
        public const int PerformSearchFromBookshopOrderPage = 276;

        /// <summary>
        /// The order checkout initiated
        /// </summary>
        public const int OrderCheckoutInitiated = 271;

        /// <summary>
        /// The order payment initiated
        /// </summary>
        public const int OrderPaymentInitiated = 273;

        /// <summary>
        /// The order status updated
        /// </summary>
        public const int OrderStatusUpdated = 272;

        /// <summary>
        /// The open access book added
        /// </summary>
        public const int OpenAccessBookAdded = 280;

        /// <summary>
        /// The open access book deleted
        /// </summary>
        public const int OpenAccessBookDeleted = 281;

        /// <summary>
        /// The academic bookshop free access
        /// </summary>
        public const int AcademicBookshopFreeAccessAdded = 282;

        /// <summary>
        /// The decaf in view link click
        /// </summary>
        public const int DecafInViewLinkClick = 283;

        /// <summary>
        /// The document preview button click
        /// </summary>
        public const int DocumentPreviewButtonClick = 284;

        /// <summary>
        /// The source preview button click
        /// </summary>
        public const int SourcePreviewButtonClick = 285;

        /// <summary>
        /// The dossier preview button click
        /// </summary>
        public const int DossierPreviewButtonClick = 286;

        /// <summary>
        /// The alert preview button click
        /// </summary>
        public const int AlertPreviewButtonClick = 287;

        /// <summary>
        /// The custom filter preview button click
        /// </summary>
        public const int CustomFilterPreviewButtonClick = 288;

        /// <summary>
        /// The sub dossier preview button click
        /// </summary>
        public const int SubDossierPreviewButtonClick = 289;

        /// <summary>
        /// The added internal content document
        /// </summary>
        public const int AddedInternalContentDocument = 290;

        /// <summary>
        /// The updated internal content document
        /// </summary>
        public const int UpdatedInternalContentDocument = 291;

        /// <summary>
        /// The deleted internal content document
        /// </summary>
        public const int DeletedInternalContentDocument = 292;

        /// <summary>
        /// The account validation email sent
        /// </summary>
        public const int AccountValidationEmailSent = 293;

        /// <summary>
        /// The account validation success
        /// </summary>
        public const int AccountValidationSuccess = 294;

        /// <summary>
        /// The account validation fail
        /// </summary>
        public const int AccountValidationFail = 295;

        /// <summary>
        /// The move to alumni company email address verified
        /// </summary>
        public const int MoveToAlumniCompanyEmailAddressVerified = 296;

        /// <summary>
        /// The move to alumni company email address verification failed
        /// </summary>
        public const int MoveToAlumniCompanyEmailAddressVerificationFailed = 297;

        /// <summary>
        /// The move to alumni company account moved
        /// </summary>
        public const int MoveToAlumniCompanyAccountMoved = 298;

        /// <summary>
        /// The changed billing information
        /// </summary>
        public const int ChangedBillingInformation = 299;

        /// <summary>
        /// The sso automatic create not allowed to alumni company user
        /// </summary>
        public const int SsoAutoCreateNotAllowedToAlumniCompanyUser = 303;
        
        /// <summary>
        /// The search result page combine filters click
        /// </summary>
        public const int SearchResultPageCombineFiltersClick = 300;

        /// <summary>
        /// The dossier result page combine filters click
        /// </summary>
        public const int DossierResultPageCombineFiltersClick = 301;

        /// <summary>
        /// The sources page combine filters click
        /// </summary>
        public const int SourcesPageCombineFiltersClick = 302;

        /// <summary>
        /// The report schedule modified
        /// </summary>
        public const int ReportScheduleModified = 304;

        /// <summary>
        /// The academic bookshop error information
        /// </summary>
        public const int AcademicBookshopErrorInformation = 305;

        /// <summary>
        /// The query assistant generate query
        /// </summary>
        public const int QueryAssistantGenerateQuery = 306;

        /// <summary>
        /// The query assistant modify API output
        /// </summary>
        public const int QueryAssistantModifyApiOutput = 307;

        /// <summary>
        /// The refine search parallel precedents
        /// </summary>
        public const int RefineSearchParallelPrecedents = 308;
    }
}

