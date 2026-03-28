namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company option class.
    /// </summary>
    public class CompanyOption
    {
        /// <summary>
        /// Gets or sets a value indicating whether send block notification.
        /// </summary>
        /// <value>
        /// <c>true</c> if send block notification; otherwise, <c>false</c>.
        /// </value>
        public bool SendBlockNotification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable enhanced internal know how access.
        /// </summary>
        /// <value>
        /// <c>true</c> if enable enhanced internal know how access; otherwise, <c>false</c>.
        /// </value>
        public bool EnableEnhancedInternalKnowhowAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is display knowhow on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is display knowhow on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsDisplayKnowhowOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send user mails for pilot.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send user mails for pilot; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendUserMailsForPilot { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is exclude kluwer access rights check.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is exclude kluwer access rights check; otherwise, <c>false</c>.
        /// </value>
        public bool IsExcludeKluwerAccessRightsCheck { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow internal content.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow internal content; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowInternalContent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow self service.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow self service; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowSelfService { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable helpdesk chat.
        /// </summary>
        /// <value>
        ///   <c>true</c> if enable helpdesk chat; otherwise, <c>false</c>.
        /// </value>
        public bool EnableHelpdeskChat { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow reporting to publisher; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowReportingToPublisher { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher sdu.
        /// </summary>
        /// <value>
        ///  true, if this instance is allow reporting to publisher sdu; otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        public bool IsAllowReportingToPublisherSdu { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher bju.
        /// </summary>
        /// <value>
        ///  true, if this instance is allow reporting to publisher bju; otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        public bool IsAllowReportingToPublisherBju { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is no auto correct kluwer access rights.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is no autocorrect kluwer access rights; otherwise, <c>false</c>.
        /// </value>
        public bool IsNoAutocorrectKluwerAccessRights { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether notify internal news.
        /// </summary>
        /// <value>
        ///   <c>true</c> if notify internal news; otherwise, <c>false</c>.
        /// </value>
        public bool NotifyInternalNews { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is use kluwer eip.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is use kluwer eip; otherwise, <c>false</c>.
        /// </value>
        public bool IsUseKluwerEip { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mailto admins.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mailto admins; otherwise, <c>false</c>.
        /// </value>
        public bool IsMailtoAdmins { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow account deactivation.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow account deactivation; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowAccountDeactivation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow inter company dossier sharing.
        /// </summary>
        /// <value>
        /// <c>true</c> if allow inter company dossier sharing; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InterCompany")]
        public bool AllowInterCompanyDossierSharing { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is internal company.
        /// </summary>
        /// <value>
        /// True if this instance is internal company; otherwise false.
        /// </value>
        public bool IsInternalCompany { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is user mails sent.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is user mails sent; otherwise, <c>false</c>.
        /// </value>
        public bool IsUserMailsSent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether log visited document and source.
        /// </summary>
        /// <value>
        /// <c>true</c> if log visited document and source; otherwise, <c>false</c>.
        /// </value>
        public bool LogVisitedDocumentAndSource { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable nps feedback campaign.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enable nps feedback campaign; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public bool EnableNpsFeedbackCampaign { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow library books via API.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow library books via API; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowLibraryBooksViaApi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow access to library catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow access to library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowAccessToLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable NPS dashboard its allow access to NPS dashboard
        /// </summary>
        /// <value>
        ///   <c>true</c> if enable NPS dashboard then its allow access to NPS dashboard; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public bool EnableNpsDashboard { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allowed to borrow library catalog.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allowed to borrow library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowToBorrowLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to allow access of source usage report to publisher admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow access of source usage report to publisher admin; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAccessOfSourceUsageReportToPublisherAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to use document API.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow to use document API; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowToUseDocumentApi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow access to content API.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow access to content API; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowAccessToContentApi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to login using automatic login token.
        /// </summary>
        /// <value>
        ///   true,if allow to login using automatic login token otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public bool AllowToLoginViaAutoLoginToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow check in for user.
        /// </summary>
        /// <value>
        /// True, if this instance is allow check in for user; otherwise, False.
        /// </value>
        public bool IsAllowCheckInForUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to generate automatic book code.
        /// </summary>
        /// <value>
        /// True, If allow to generate automatic book code; otherwise, False.
        /// </value>
        public bool IsAllowToGenerateAutomaticBookCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow multiple login sessions.
        /// </summary>
        /// <value>
        /// True, If allow multiple login sessions; otherwise, False.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public bool RestrictMultipleLoginSessions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow all users access to library shop.
        /// </summary>
        /// <value>
        /// True, if allow all users access to library shop; otherwise, false.
        /// </value>
        public bool AllowAllUsersAccessToLibraryShop { get; set; }

    }
}
