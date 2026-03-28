using LI.Web.Infrastructure.SessionState;
using StructureMap;
using System;
using System.Collections.Generic;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Session manager class
    /// </summary>
    public static class SessionManager
    {
        #region Member variables

        /// <summary>
        /// The session data
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("LI.Naming", "LI004:StaticFieldNamesShouldBeInPascalCase")]
        private static ISessionFactory _sessionData = ObjectFactory.Container.GetInstance<ISessionFactory>();

        #endregion

        #region Properties

        /// <summary>
        /// Gets the session identifier.
        /// </summary>
        /// <value>
        /// The session identifier.
        /// </value>
        public static string SessionId
        {
            get { return _sessionData.SessionId; }
        }

        /// <summary>
        /// Gets or sets the timeout.
        /// </summary>
        /// <value>
        /// The timeout.
        /// </value>
        public static int Timeout
        {
            get { return _sessionData.Timeout; }
            set { _sessionData.Timeout = value; }
        }

        #endregion

        #region Session Properties

        /// <summary>
        /// Gets or sets the current sub site.
        /// </summary>
        /// <value>
        /// The current sub site.
        /// </value>
        public static string CurrentSubSite
        {
            get { return _sessionData.GetItem<string>("CurrentSubSite"); }
            set { _sessionData.SetItem("CurrentSubSite", value); }
        }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public static int? UserId
        {
            get { return _sessionData.GetItem<int?>("UserId"); }
            set { _sessionData.SetItem("UserId", value); }
        }

        /// <summary>
        /// Gets or sets the user email address.
        /// </summary>
        /// <value>
        /// The user email address.
        /// </value>
        public static string UserEmailAddress
        {
            get { return _sessionData.GetItem<string>("UserEmailAddress"); }
            set { _sessionData.SetItem("UserEmailAddress", value); }
        }

        /// <summary>
        /// Gets or sets the full name of the user.
        /// </summary>
        /// <value>
        /// The full name of the user.
        /// </value>
        public static string UserFullName
        {
            get { return _sessionData.GetItem<string>("UserFullName"); }
            set { _sessionData.SetItem("UserFullName", value); }
        }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public static string CompanyName
        {
            get { return _sessionData.GetItem<string>("CompanyName"); }
            set { _sessionData.SetItem("CompanyName", value); }
        }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public static int? CompanyId
        {
            get { return _sessionData.GetItem<int?>("CompanyId"); }
            set { _sessionData.SetItem("CompanyId", value); }
        }

        /// <summary>
        /// Gets or sets the current UI culture code.
        /// </summary>
        /// <value>
        /// The current UI culture code.
        /// </value>
        public static string CurrentUiCultureCode
        {
            get { return _sessionData.GetItem<string>("CurrentUiCultureCode"); }
            set { _sessionData.SetItem("CurrentUiCultureCode", value); }
        }

        /// <summary>
        /// Gets or sets the user status.
        /// </summary>
        /// <value>
        /// The user status.
        /// </value>
        public static string UserStatus
        {
            get { return _sessionData.GetItem<string>("UserStatus"); }
            set { _sessionData.SetItem("UserStatus", value); }
        }

        /// <summary>
        /// Gets or sets the user department.
        /// </summary>
        /// <value>
        /// The user department.
        /// </value>
        public static string UserDepartment
        {
            get { return _sessionData.GetItem<string>("UserDepartment"); }
            set { _sessionData.SetItem("UserDepartment", value); }
        }

        /// <summary>
        /// Gets or sets the user function area.
        /// </summary>
        /// <value>
        /// The user function area.
        /// </value>
        public static string UserFunctionArea
        {
            get { return _sessionData.GetItem<string>("UserFunctionArea"); }
            set { _sessionData.SetItem("UserFunctionArea", value); }
        }

        /// <summary>
        /// Gets or sets the user log on token.
        /// </summary>
        /// <value>
        /// The user log on token.
        /// </value>
        public static string UserLogOnToken
        {
            get
            {
                var token = _sessionData.GetItem<string>("UserLogOnToken");
                if (string.IsNullOrWhiteSpace(token))
                {
                    token = Guid.NewGuid().ToString();
                    _sessionData.SetItem("UserLogOnToken", token);
                }
                return token;
            }
            set { _sessionData.SetItem("UserLogOnToken", value); }
        }

        /// <summary>
        /// Gets or sets the is sso log on.
        /// </summary>
        /// <value>
        /// The is sso log on.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static bool? IsSsoLogOn
        {
            get { return _sessionData.GetItem<bool?>("IsSsoLogOn"); }
            set { _sessionData.SetItem("IsSsoLogOn", value); }
        }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public static string CompanyType
        {
            get { return _sessionData.GetItem<string>("CompanyType"); }
            set { _sessionData.SetItem("CompanyType", value); }
        }

        /// <summary>
        /// Gets or sets the should use alternative user identification.
        /// </summary>
        /// <value>
        /// The should use alternative user identification.
        /// </value>
        public static bool? ShouldUseAlternativeUserIdentification
        {
            get { return _sessionData.GetItem<bool?>("ShouldUseAlternativeUserIdentification"); }
            set { _sessionData.SetItem("ShouldUseAlternativeUserIdentification", value); }
        }

        /// <summary>
        /// Gets or sets the last activity log date time.
        /// </summary>
        /// <value>
        /// The last activity log date time.
        /// </value>
        public static DateTime? LastActivityLogDateTime
        {
            get { return _sessionData.GetItem<DateTime?>("LastActivityLogDateTime"); }
            set { _sessionData.SetItem("LastActivityLogDateTime", value); }
        }

        /// <summary>
        /// Gets or sets the customer segment.
        /// </summary>
        /// <value>
        /// The customer segment.
        /// </value>
        public static string CustomerSegment
        {
            get { return _sessionData.GetItem<string>("CustomerSegment"); }
            set { _sessionData.SetItem("CustomerSegment", value); }
        }

        /// <summary>
        /// Gets or sets the customer segment unit.
        /// </summary>
        /// <value>
        /// The customer segment unit.
        /// </value>
        public static string CustomerSegmentUnit
        {
            get { return _sessionData.GetItem<string>("CustomerSegmentUnit"); }
            set { _sessionData.SetItem("CustomerSegmentUnit", value); }
        }

        /// <summary>
        /// Gets or sets the is ignore sso.
        /// </summary>
        /// <value>
        /// The is ignore sso.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso")]
        public static bool? IsIgnoreSso
        {
            get { return _sessionData.GetItem<bool?>("IsIgnoreSso"); }
            set { _sessionData.SetItem("IsIgnoreSso", value); }
        }

        /// <summary>
        /// Gets or sets the is allow to borrow library catalog.
        /// </summary>
        /// <value>
        /// The is allow to borrow library catalog.
        /// </value>
        public static bool? IsAllowToBorrowLibraryCatalog
        {
            get { return _sessionData.GetItem<bool?>("IsAllowToBorrowLibraryCatalog"); }
            set { _sessionData.SetItem("IsAllowToBorrowLibraryCatalog", value); }
        }

        /// <summary>
        /// Gets or sets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public static List<string> UserRoles
        {
            get { return _sessionData.GetItem<List<string>>("UserRoles"); }
            set { _sessionData.SetItem("UserRoles", value); }
        }

        /// <summary>
        /// Gets or sets the content of the is allow internal.
        /// </summary>
        /// <value>
        /// The content of the is allow internal.
        /// </value>
        public static bool? IsAllowInternalContent
        {
            get { return _sessionData.GetItem<bool?>("IsAllowInternalContent"); }
            set { _sessionData.SetItem("IsAllowInternalContent", value); }
        }

        /// <summary>
        /// Gets or sets the sorting preference.
        /// </summary>
        /// <value>
        /// The sorting preference.
        /// </value>
        public static string SortingPreference
        {
            get { return _sessionData.GetItem<string>("SortingPreference"); }
            set { _sessionData.SetItem("SortingPreference", value); }
        }

        /// <summary>
        /// Gets or sets the kluwer eip enabled.
        /// </summary>
        /// <value>
        /// The kluwer eip enabled.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Eip")]
        public static bool? KluwerEipEnabled
        {
            get { return _sessionData.GetItem<bool?>("KluwerEipEnabled"); }
            set { _sessionData.SetItem("KluwerEipEnabled", value); }
        }

        /// <summary>
        /// Gets or sets the allow password generation.
        /// </summary>
        /// <value>
        /// The allow password generation.
        /// </value>
        public static bool? AllowPasswordGeneration
        {
            get { return _sessionData.GetItem<bool?>("AllowPasswordGeneration"); }
            set { _sessionData.SetItem("AllowPasswordGeneration", value); }
        }

        /// <summary>
        /// Gets or sets the is sso password generated.
        /// </summary>
        /// <value>
        /// The is sso password generated.
        /// </value>
        public static bool? IsSsoPasswordGenerated
        {
            get { return _sessionData.GetItem<bool?>("IsSsoPasswordGenerated"); }
            set { _sessionData.SetItem("IsSsoPasswordGenerated", value); }
        }

        /// <summary>
        /// Gets or sets the session fixation token.
        /// </summary>
        /// <value>
        /// The session fixation token.
        /// </value>
        public static string SessionFixationToken
        {
            get { return _sessionData.GetItem<string>("SessionFixationToken"); }
            set { _sessionData.SetItem("SessionFixationToken", value); }
        }

        /// <summary>
        /// Gets or sets the health check session storage status.
        /// </summary>
        /// <value>
        /// The health check session storage status.
        /// </value>
        public static string HealthCheckSessionStorageStatus
        {
            get { return _sessionData.GetItem<string>("HealthCheckSessionStorageStatus"); }
            set { _sessionData.SetItem("HealthCheckSessionStorageStatus", value); }
        }

        /// <summary>
        /// Gets or sets the source page sorting preference.
        /// </summary>
        /// <value>
        /// The source page sorting preference.
        /// </value>
        public static string SourcePageSortingPreference
        {
            get { return _sessionData.GetItem<string>("SourcePageSortingPreference"); }
            set { _sessionData.SetItem("SourcePageSortingPreference", value); }
        }

        /// <summary>
        /// Gets or sets the is publisher log on.
        /// </summary>
        /// <value>
        /// The is publisher log on.
        /// </value>
        public static bool? IsPublisherLogOn
        {
            get { return _sessionData.GetItem<bool?>("IsPublisherLogOn"); }
            set { _sessionData.SetItem("IsPublisherLogOn", value); }
        }

        /// <summary>
        /// Gets or sets the enable helpdesk chat.
        /// </summary>
        /// <value>
        /// The enable helpdesk chat.
        /// </value>
        public static bool? EnableHelpdeskChat
        {
            get { return _sessionData.GetItem<bool?>("EnableHelpdeskChat"); }
            set { _sessionData.SetItem("EnableHelpdeskChat", value); }
        }

        /// <summary>
        /// Gets or sets the color of the primary theme.
        /// </summary>
        /// <value>
        /// The color of the primary theme.
        /// </value>
        public static string PrimaryThemeColor
        {
            get { return _sessionData.GetItem<string>("PrimaryThemeColor"); }
            set { _sessionData.SetItem("PrimaryThemeColor", value); }
        }

        /// <summary>
        /// Gets or sets the color of the secondary theme.
        /// </summary>
        /// <value>
        /// The color of the secondary theme.
        /// </value>
        public static string SecondaryThemeColor
        {
            get { return _sessionData.GetItem<string>("SecondaryThemeColor"); }
            set { _sessionData.SetItem("SecondaryThemeColor", value); }
        }

        /// <summary>
        /// Gets or sets the modified on.
        /// </summary>
        /// <value>
        /// The modified on.
        /// </value>
        public static DateTime? ModifiedOn
        {
            get { return _sessionData.GetItem<DateTime?>("ModifiedOn"); }
            set { _sessionData.SetItem("ModifiedOn", value); }
        }

        /// <summary>
        /// Gets or sets the fore color of the secondary theme.
        /// </summary>
        /// <value>
        /// The fore color of the secondary theme.
        /// </value>
        public static string SecondaryThemeForeColor
        {
            get { return _sessionData.GetItem<string>("SecondaryThemeForeColor"); }
            set { _sessionData.SetItem("SecondaryThemeForeColor", value); }
        }

        /// <summary>
        /// Gets or sets the log visited document and source.
        /// </summary>
        /// <value>
        /// The log visited document and source.
        /// </value>
        public static bool? LogVisitedDocumentAndSource
        {
            get { return _sessionData.GetItem<bool?>("LogVisitedDocumentAndSource"); }
            set { _sessionData.SetItem("LogVisitedDocumentAndSource", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show result numbers on result pages.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show result numbers on result pages; otherwise, <c>false</c>.
        /// </value>
        public static bool? IsShowResultNumber
        {
            get { return _sessionData.GetItem<bool?>("IsShowResultNumber"); }
            set { _sessionData.SetItem("IsShowResultNumber", value); }
        }

        /// <summary>
        /// Gets or sets the automatic launch main page tour check done.
        /// </summary>
        /// <value>
        /// The automatic launch main page tour check done.
        /// </value>
        public static bool? IsAutoLaunchMainPageTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchMainPageTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchMainPageTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets the automatic launch search tour check done.
        /// </summary>
        /// <value>
        /// The automatic launch search tour check done.
        /// </value>
        public static bool? IsAutoLaunchSearchTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchSearchTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchSearchTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch dossiers tour check done.
        /// </summary>
        /// <value>
        /// The is automatic launch dossiers tour check done.
        /// </value>
        public static bool? IsAutoLaunchDossiersTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchDossiersTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchDossiersTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch alerts tour check done.
        /// </summary>
        /// <value>
        /// True if the is automatic launch alerts tour check done.
        /// </value>
        public static bool? IsAutoLaunchAlertsTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchAlertsTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchAlertsTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets the unvisited tours count.
        /// </summary>
        /// <value>
        /// The unvisited tours count.
        /// </value>
        public static int? UnvisitedToursCount
        {
            get { return _sessionData.GetItem<int?>("UnvisitedToursCount"); }
            set { _sessionData.SetItem("UnvisitedToursCount", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch sources tour check done.
        /// </summary>
        /// <value>
        /// The is automatic launch sources tour check done.
        /// </value>
        public static bool? IsAutoLaunchSourcesTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchSourcesTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchSourcesTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch advanced search tour check done.
        /// </summary>
        /// <value>
        /// True if the is automatic launch advanced search tour check done.
        /// </value>
        public static bool? IsAutoLaunchAdvancedSearchTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchAdvancedSearchTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchAdvancedSearchTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch personal homepage tour check done.
        /// </summary>
        /// <value>
        /// The is automatic launch personal homepage tour check done.
        /// </value>
        public static bool? IsAutoLaunchPersonalHomepageTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchPersonalHomepageTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchPersonalHomepageTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch newsletters tour check done.
        /// </summary>
        /// <value>
        /// The is automatic launch newsletters tour check done.
        /// </value>
        public static bool? IsAutoLaunchNewslettersTourCheckDone
        {
            get { return _sessionData.GetItem<bool?>("IsAutoLaunchNewslettersTourCheckDone"); }
            set { _sessionData.SetItem("IsAutoLaunchNewslettersTourCheckDone", value); }
        }

        /// <summary>
        /// Gets or sets more like this feature.
        /// </summary>
        /// <value>
        /// <c>true</c> if more like this feature is enable; otherwise, <c>false</c>.
        /// </value>
        public static bool? IsEnableMoreLikeThis
        {
            get { return _sessionData.GetItem<bool?>("IsEnableMoreLikeThis"); }
            set { _sessionData.SetItem("IsEnableMoreLikeThis", value); }
        }

        /// <summary>
        /// Gets or sets the is eligible for nps feedback campaign.
        /// </summary>
        /// <value>
        /// The is eligible for nps feedback campaign.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static bool? IsEligibleForNpsFeedbackCampaign
        {
            get { return _sessionData.GetItem<bool?>("IsEligibleForNpsFeedbackCampaign"); }
            set { _sessionData.SetItem("IsEligibleForNpsFeedbackCampaign", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is display all help center contents.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is display all help center contents; otherwise, <c>false</c>.
        /// </value>
        public static bool IsDisplayAllHelpCenterContents
        {
            get { return _sessionData.GetItem<bool>("IsDisplayAllHelpCenterContents"); }
            set { _sessionData.SetItem("IsDisplayAllHelpCenterContents", value); }
        }

        /// <summary>
        /// Gets or sets the save dossier sorting preference.
        /// </summary>
        /// <value>
        /// The save dossier sorting preference.
        /// </value>
        public static string DossierSortingPreference
        {
            get { return _sessionData.GetItem<string>("DossierSortingPreference"); }
            set { _sessionData.SetItem("DossierSortingPreference", value); }
        }

        /// <summary>
        /// Gets or sets the save alert sorting preference.
        /// </summary>
        /// <value>
        /// The save alert sorting preference.
        /// </value>
        public static string AlertSortingPreference
        {
            get { return _sessionData.GetItem<string>("AlertSortingPreference"); }
            set { _sessionData.SetItem("AlertSortingPreference", value); }
        }

        /// <summary>
        /// Gets or sets the is allow access to library catalog.
        /// </summary>
        /// <value>
        /// The is allow access to library catalog.
        /// </value>
        public static bool? IsAllowAccessToLibraryCatalog
        {
            get { return _sessionData.GetItem<bool?>("IsAllowAccessToLibraryCatalog"); }
            set { _sessionData.SetItem("IsAllowAccessToLibraryCatalog", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow NPS dashboard to company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow NPS dashboard to company admin; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static bool IsAllowNpsDashboardToCompanyAdmin
        {
            get { return _sessionData.GetItem<bool>("IsAllowNpsDashboardToCompanyAdmin"); }
            set { _sessionData.SetItem("IsAllowNpsDashboardToCompanyAdmin", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether allow access of source usage report to publisher admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow access of source usage report to publisher admin; otherwise, <c>false</c>.
        /// </value>
        public static bool AllowAccessOfSourceUsageReportToPublisherAdmin
        {
            get { return _sessionData.GetItem<bool>("AllowAccessOfSourceUsageReportToPublisherAdmin"); }
            set { _sessionData.SetItem("AllowAccessOfSourceUsageReportToPublisherAdmin", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether logged in user company is internal company.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this logged in user company is internal company; otherwise, <c>false</c>.
        /// </value>
        public static bool IsInternalCompany
        {
            get { return _sessionData.GetItem<bool>("IsInternalCompany"); }
            set { _sessionData.SetItem("IsInternalCompany", value); }
        }

        /// <summary>
        /// Gets or sets the is allow to borrow library catalog.
        /// </summary>
        /// <value>
        /// The is allow to borrow library catalog.
        /// </value>
        public static bool? IsAllowCheckInForUser
        {
            get { return _sessionData.GetItem<bool?>("IsAllowCheckInForUser"); }
            set { _sessionData.SetItem("IsAllowCheckInForUser", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch information panel tour check done.
        /// </summary>
        /// <value>
        /// The is automatic launch information panel tour check done.
        /// </value>
        public static bool? IsAutoLaunchInfoPanelTour
        {
            get { return _sessionData.GetItem<bool?>(" IsAutoLaunchInfoPanelTour"); }
            set { _sessionData.SetItem(" IsAutoLaunchInfoPanelTour", value); }
        }

        /// <summary>
        /// Gets or sets the is enable display in application message.
        /// </summary>
        /// <value>
        /// The is enable display in application message.
        /// </value>
        public static bool? IsEnableDisplayInAppMessage
        {
            get => _sessionData.GetItem<bool?>("IsEnableDisplayInAppMessage");
            set => _sessionData.SetItem("IsEnableDisplayInAppMessage", value);
        }


        /// <summary>
        /// Gets or sets the restrict multiple login sessions.
        /// </summary>
        /// <value>
        /// The restrict multiple login sessions.
        /// </value>
        public static bool RestrictMultipleLogOnSessions
        {
            get => _sessionData.GetItem<bool>("RestrictMultipleLogOnSessions");
            set => _sessionData.SetItem("RestrictMultipleLogOnSessions", value);
        }

        /// <summary>
        /// Gets or sets the checkout session timeout.
        /// </summary>
        /// <value>
        /// The checkout session timeout.
        /// </value>
        public static DateTime CheckoutSessionTimeout
        {
            get { return _sessionData.GetItem<DateTime>("CheckoutSessionTimeout"); }
            set { _sessionData.SetItem("CheckoutSessionTimeout", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch academic bookshop basic tour.
        /// </summary>
        /// <value>
        /// The is automatic launch academic bookshop basic tour.
        /// </value>
        public static bool? IsAutoLaunchAcademicBookshopBasicTour
        {
            get => _sessionData.GetItem<bool?>(" IsAutoLaunchAcademicBookshopBasicTour");
            set => _sessionData.SetItem(" IsAutoLaunchAcademicBookshopBasicTour", value);
        }

        /// <summary>
        /// Gets or sets the is automatic launch academic bookshop tour.
        /// </summary>
        /// <value>
        /// The is automatic launch academic bookshop tour.
        /// </value>
        public static bool? IsAutoLaunchAcademicBookshopTour
        {
            get => _sessionData.GetItem<bool?>(" IsAutoLaunchAcademicBookshopTour");
            set => _sessionData.SetItem(" IsAutoLaunchAcademicBookshopTour", value);
        }

        /// <summary>
        /// Gets or sets the is enable citation extraction.
        /// </summary>
        /// <value>
        /// The is enable Citation Extraction.
        /// </value>
        public static bool? IsEnableCitationExtraction
        {
            get { return _sessionData.GetItem<bool?>("IsEnableCitationExtraction"); }
            set { _sessionData.SetItem("IsEnableCitationExtraction", value); }
        }

        /// <summary>
        /// Gets or sets the alumni company feature.
        /// </summary>
        /// <value>
        /// The alumni company feature is enabled.
        /// </value>
        public static bool? IsAlumniCompanyFeatureEnabled
        {
            get { return _sessionData.GetItem<bool?>("IsAlumniCompanyFeatureEnabled"); }
            set { _sessionData.SetItem("IsAlumniCompanyFeatureEnabled", value); }
        }

        /// <summary>
        /// Gets or sets the is enable thumbnail on dossier result page.
        /// </summary>
        /// <value>
        /// The is enable thumbnail on dossier result page.
        /// </value>
        public static bool? IsEnableThumbnailOnDossierResultPage
        {
            get { return _sessionData.GetItem<bool?>("ThumbnailOnDossierResultPage"); }
            set { _sessionData.SetItem("ThumbnailOnDossierResultPage", value); }
        }

        /// <summary>
        /// Gets or sets the multi view preference.
        /// </summary>
        /// <value>
        /// The multi view preference.
        /// </value>
        public static string MultiviewOptionPreference
        {
            get { return _sessionData.GetItem<string>("MultiviewOptionPreference"); }
            set { _sessionData.SetItem("MultiviewOptionPreference", value); }
        }

        /// <summary>
        /// Gets or sets the cart item count.
        /// </summary>
        /// <value>
        /// The cart item count.
        /// </value>
        public static int? CartItemCount
        {
            get { return _sessionData.GetItem<int?>("CartItemCount"); }
            set { _sessionData.SetItem("CartItemCount", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether allow all users access to library shop.
        /// </summary>
        /// <value>
        /// True, if allow all users access to library shop; otherwise, false.
        /// </value>
        public static bool AllowAllUsersAccessToLibraryShop
        {
            get => _sessionData.GetItem<bool>("AllowAllUsersAccessToLibraryShop");
            set => _sessionData.SetItem("AllowAllUsersAccessToLibraryShop", value);
        }

        /// <summary>
        /// Gets or sets the is show document highlighted annotation feature enabled.
        /// </summary>
        /// <value>
        /// The is show document highlighted annotation feature enabled.
        /// </value>
        public static bool? IsShowDocumentHighlightedAnnotationFeatureEnabled
        {
            get { return _sessionData.GetItem<bool?>("IsShowDocumentHighlightedAnnotationFeatureEnabled"); }
            set { _sessionData.SetItem("IsShowDocumentHighlightedAnnotationFeatureEnabled", value); }
        }

        /// <summary>
        /// Gets or sets the law document open preference enabled.
        /// </summary>
        /// <value>
        /// The law document open preference is enabled.
        /// </value>
        public static bool? IsLawDocumentOpenPreferenceEnabled
        {
            get { return _sessionData.GetItem<bool?>("IsLawDocumentOpenPreferenceEnabled"); }
            set { _sessionData.SetItem("IsLawDocumentOpenPreferenceEnabled", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is wetten document open preference set.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is wetten document open preference set; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public static bool? IsWettenDocumentOpenPreferenceSet
        {
            get { return _sessionData.GetItem<bool?>("IsWettenDocumentOpenPreferenceSet"); }
            set { _sessionData.SetItem("IsWettenDocumentOpenPreferenceSet", value); }
        }

        /// <summary>
        /// Gets or sets justi bot feature.
        /// </summary>
        /// <value>
        /// <c>true</c> if justi bot feature is enable; otherwise, <c>false</c>.
        /// </value>
        public static bool? IsEnableJustiBot
        {
            get { return _sessionData.GetItem<bool?>("IsEnableJustiBot"); }
            set { _sessionData.SetItem("IsEnableJustiBot", value); }
        }

        /// <summary>
        /// Gets or sets the query assistant search session identifier.
        /// </summary>
        /// <value>
        /// The query assistant search session identifier.
        /// </value>
        public static string QueryAssistantSearchSessionId
        {
            get { return _sessionData.GetItem<string>("QueryAssistantSearchSessionId"); }
            set { _sessionData.SetItem("QueryAssistantSearchSessionId", value); }
        }

        /// <summary>
        /// Gets or sets the query assistant search.
        /// </summary>
        /// <value>
        /// The query assistant search.
        /// </value>
        public static QueryAssistantSearch QueryAssistantSearch
        {
            get { return _sessionData.GetItem<QueryAssistantSearch>("QueryAssistantSearch"); }
            set { _sessionData.SetItem("QueryAssistantSearch", value); }
        }

        /// <summary>
        /// Gets or sets the is rechtspraak document open preference enabled.
        /// </summary>
        /// <value>
        /// The is rechtspraak document open preference enabled.
        /// </value>
        public static bool? IsJurisprudenceDocumentOpenPreferenceEnabled
        {
            get { return _sessionData.GetItem<bool?>("IsJurisprudenceDocumentOpenPreferenceEnabled"); }
            set { _sessionData.SetItem("IsJurisprudenceDocumentOpenPreferenceEnabled", value); }
        }

        /// <summary>
        /// Gets or sets the is automatic launch justi bot tour.
        /// </summary>
        /// <value>
        /// The is automatic launch justi bot tour.
        /// </value>
        public static bool? IsAutoLaunchJustiBotTour
        {
            get => _sessionData.GetItem<bool?>("IsAutoLaunchJustiBotTour");
            set => _sessionData.SetItem("IsAutoLaunchJustiBotTour", value);
        }

        /// <summary>
        /// Gets or sets the is enhanced jurisprudence viewer enabled.
        /// </summary>
        /// <value>
        /// The is enhanced jurisprudence viewer enabled.
        /// </value>
        public static bool? IsEnhancedJurisprudenceViewerEnabled
        {
            get { return _sessionData.GetItem<bool?>("IsEnhancedJurisprudenceViewerEnabled"); }
            set { _sessionData.SetItem("IsEnhancedJurisprudenceViewerEnabled", value); }
        }

        /// <summary>
        /// Gets or sets the is InView label change feature enabled.
        /// </summary>
        /// <value>
        /// The is InView label change feature enabled.
        /// </value>
        public static bool? IsInViewLabelChangeFeatureEnabled
        {
            get { return _sessionData.GetItem<bool?>("IsInViewLabelChangeFeatureEnabled"); }
            set { _sessionData.SetItem("IsInViewLabelChangeFeatureEnabled", value); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the session factory.
        /// </summary>
        /// <param name="factory">The factory.</param>
        public static void SetSessionFactory(ISessionFactory factory)
        {
            _sessionData = factory;
        }

        /// <summary>
        /// Removes the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        public static void Remove(string key)
        {
            _sessionData.Remove(key);
        }

        /// <summary>
        /// Abandons the session instance.
        /// </summary>
        public static void Abandon()
        {
            _sessionData.Abandon();
            CookieManager.RemoveSessionCookie();
            if (!Configuration.ConfigurationParameter.DisableSessionFixationValidation)
            {
                CookieManager.RemoveSessionFixationToken();
            }
        }

        /// <summary>
        /// Clears this instance.
        /// </summary>
        public static void Clear()
        {
            _sessionData.Clear();
        }

        /// <summary>
        /// Determines whether current session state is read only.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if current session state is read only; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsReadOnly()
        {
            return _sessionData.IsReadOnly();
        }

        #endregion
    }
}