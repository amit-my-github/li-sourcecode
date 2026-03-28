using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company option view model class.
    /// </summary>
    public class CompanyOptionViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether send block notification.
        /// </summary>
        /// <value>
        /// <c>true</c> if send block notification; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionSendBlockNotification))]
        public bool SendBlockNotification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [enable enhanced internal knowhow access].
        /// </summary>
        /// <value>
        /// <c>true</c> if [enable enhanced internal knowhow access]; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionEnableEnhancedInternalKnowhowAccess))]
        public bool EnableEnhancedInternalKnowhowAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is display knowhow on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is display knowhow on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsDisplayKnowhowOnPhp))]
        public bool IsDisplayKnowhowOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send user mails for pilot.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send user mails for pilot; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsSendUserMailsForPilot))]
        public bool IsSendUserMailsForPilot { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is exclude kluwer access rights check.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is exclude kluwer access rights check; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsExcludeKluwerAccessRightsCheck))]
        public bool IsExcludeKluwerAccessRightsCheck { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow internal content.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow internal content; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsAllowInternalContent))]
        public bool IsAllowInternalContent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow self service.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow self service; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsAllowSelfService))]
        public bool IsAllowSelfService { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable helpdesk chat.
        /// </summary>
        /// <value>
        ///   <c>true</c> if enable helpdesk chat; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionEnableHelpdeskChat))]
        public bool EnableHelpdeskChat { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow reporting to publisher; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsAllowReportingToPublisher))]
        public bool IsAllowReportingToPublisher { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher sdu.
        /// </summary>
        /// <value>
        ///   true, if this instance is allow reporting to publisher sdu; otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsAllowReportingToPublisherSdu))]
        public bool IsAllowReportingToPublisherSdu { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow reporting to publisher bju.
        /// </summary>
        /// <value>
        ///   true, if this instance is allow reporting to publisher bju; otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsAllowReportingToPublisherBju))]
        public bool IsAllowReportingToPublisherBju { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is no autocorrect kluwer access rights.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is no autocorrect kluwer access rights; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsNoAutocorrectKluwerAccessRights))]
        public bool IsNoAutocorrectKluwerAccessRights { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether notify internal news.
        /// </summary>
        /// <value>
        ///   <c>true</c> if notify internal news; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionNotifyInternalNews))]
        public bool NotifyInternalNews { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is use kluwer eip.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is use kluwer eip; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsUseKluwerEip))]
        public bool IsUseKluwerEip { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is mailto admins.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mailto admins; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsMailtoAdmins))]
        public bool IsMailtoAdmins { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow account deactivation.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow account deactivation; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsAllowAccountDeactivation))]
        public bool IsAllowAccountDeactivation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow inter company dossier sharing.
        /// </summary>
        /// <value>
        /// <c>true</c> if allow inter company dossier sharing; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InterCompany")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionAllowInterCompanyDossierSharing))]
        public bool AllowInterCompanyDossierSharing { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is internal company.
        /// </summary>
        /// <value>
        /// True if this instance is internal company; otherwise false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailOptionIsInternalCompany))]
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
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionLogVisitedDocumentAndSource))]
        public bool LogVisitedDocumentAndSource { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable nps feedback campaign.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is enable nps feedback campaign; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionEnableNpsFeedbackCampaign))]
        public bool EnableNpsFeedbackCampaign { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow librarybooksvia API.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow librarybooksvia API; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAllowLibraryBooksViaApi))]
        public bool IsAllowLibraryBooksViaApi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow access to library catalog.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow access to library catalog; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAllowLibraryCatalog))]
        public bool IsAllowAccessToLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [enable NPS dashboard].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [enable NPS dashboard]; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionShowNpsDashboard))]
        public bool EnableNpsDashboard { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is allowed to borrow library catalog.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allowed to borrow library catalog; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources),Name = nameof(TextResources.CompanyDetailOptionAllowToBorrowLibraryCatalog))]
        public bool IsAllowToBorrowLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to allow access of source usage report to publisher admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow access of source usage report to publisher admin; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyShowSourceUsageReportToPublisherAdmin))]
        public bool AllowAccessOfSourceUsageReportToPublisherAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to use document API.
        /// </summary>
        /// <value>
        /// True if this instance is allow to use document API; otherwise, False.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAllowToUseDocumentApi))]
        public bool IsAllowToUseDocumentApi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow access to content API.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow access to content API; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAllowToUseContentApi))]
        public bool IsAllowAccessToContentApi { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow to login using automatic login token.
        /// </summary>
        /// <value>
        ///   true,if allow to login using automatic login token otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAllowAutoLogOnToken))]
        public bool AllowToLoginViaAutoLoginToken { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow check in for user.
        /// </summary>
        /// <value>
        /// True, if this instance is allow check in for user; otherwise, False.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAllowCheckInForUser))]
        public bool IsAllowCheckInForUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to generate automatic book code.
        /// </summary>
        /// <value>
        /// True, If allow to generate automatic book code; otherwise, False.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAutoFillBookCode))]
        public bool IsAllowToGenerateAutomaticBookCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow multiple login sessions.
        /// </summary>
        /// <value>
        /// True, If allow multiple login sessions; otherwise, False.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailRestrictMultipleLoginSessions))]
        public bool RestrictMultipleLoginSessions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow all users access to library shop.
        /// </summary>
        /// <value>
        /// True, if allow all users access to library shop; otherwise, false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyDetailOptionAllowAllUsersAccessToLibraryShop))]
        public bool AllowAllUsersAccessToLibraryShop { get; set; }

    }
}