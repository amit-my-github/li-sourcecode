using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User session detail class
    /// </summary>
    public class UserSessionDetail
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSessionDetail"/> class.
        /// </summary>
        public UserSessionDetail()
        {
            UserRoles = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public ICollection<string> UserRoles { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ignore sso].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ignore sso]; otherwise, <c>false</c>.
        /// </value>
        public bool IgnoreSso { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publisher.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is publisher; otherwise, <c>false</c>.
        /// </value>
        public bool? IsPublisher { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [kluwer eip enabled].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [kluwer eip enabled]; otherwise, <c>false</c>.
        /// </value>
        public bool KluwerEipEnabled { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow internal content.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow internal content; otherwise, <c>false</c>.
        /// </value>
        public bool AllowInternalContent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use alternative user identification].
        /// </summary>
        /// <value>
        /// <c>true</c> if [use alternative user identification]; otherwise, <c>false</c>.
        /// </value>
        public bool? UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets the is sso company.
        /// </summary>
        /// <value>
        /// The is sso company.
        /// </value>
        public bool? IsSsoCompany { get; set; }

        /// <summary>
        /// Gets or sets the sorting preference.
        /// </summary>
        /// <value>
        /// The sorting preference.
        /// </value>
        public string SortingPreference { get; set; }

        /// <summary>
        /// Gets or sets the source page sorting preference.
        /// </summary>
        /// <value>
        /// The source page sorting preference.
        /// </value>
        public string SourcePageSortingPreference { get; set; }

        /// <summary>
        /// Gets or sets the allow password generation.
        /// </summary>
        /// <value>
        /// The allow password generation.
        /// </value>
        public bool? AllowPasswordGeneration { get; set; }

        /// <summary>
        /// Gets or sets the is sso password generated.
        /// </summary>
        /// <value>
        /// The is sso password generated.
        /// </value>
        public bool? IsSsoPasswordGenerated { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the enable helpdesk chat.
        /// </summary>
        /// <value>
        /// The enable helpdesk chat.
        /// </value>
        public bool? EnableHelpdeskChat { get; set; }

        /// <summary>
        /// Gets or sets the color of the primary theme.
        /// </summary>
        /// <value>
        /// The color of the primary theme.
        /// </value>
        public string PrimaryThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the color of the secondary theme.
        /// </summary>
        /// <value>
        /// The color of the secondary theme.
        /// </value>
        public string SecondaryThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the modified on.
        /// </summary>
        /// <value>
        /// The modified on.
        /// </value>
        public DateTime? ModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets the fore color of the secondary theme.
        /// </summary>
        /// <value>
        /// The fore color of the secondary theme.
        /// </value>
        public string SecondaryThemeForeColor { get; set; }

        /// <summary>
        /// Gets or sets the log visited document and source.
        /// </summary>
        /// <value>
        /// The log visited document and source.
        /// </value>
        public bool? LogVisitedDocumentAndSource { get; set; }

        /// <summary>
        /// Gets or sets the is show result numbers on result pages.
        /// </summary>
        /// <value>
        /// The is show result numbers on result pages.
        /// </value>
        public bool? IsShowResultNumber { get; set; }

        /// <summary>
        /// Gets or sets the customer segment.
        /// </summary>
        /// <value>
        /// The customer segment.
        /// </value>
        public string CustomerSegment { get; set; }

        /// <summary>
        /// Gets or sets the customer segment unit.
        /// </summary>
        /// <value>
        /// The customer segment unit.
        /// </value>
        public string CustomerSegmentUnit { get; set; }

        /// <summary>
        /// Gets or sets the sorting dossier.
        /// </summary>
        /// <value>
        /// The sorting dossier.
        /// </value>
        public string SortingDossier { get; set; }

        /// <summary>
        /// Gets or sets the sorting alert.
        /// </summary>
        /// <value>
        /// The sorting alert.
        /// </value>
        public string SortingAlert { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow access to library catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is allow access to library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowAccessToLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow to borrow library catalog.
        /// </summary>
        /// <value>
        ///   true, if this instance is allow to borrow library catalog; otherwise, false.
        /// </value>
        public bool IsAllowToBorrowLibraryCatalog { get; set; }


        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow check in for user.
        /// </summary>
        /// <value>
        /// True, if this instance is allow check in for user; otherwise, False>.
        /// </value>
        public bool IsAllowCheckInForUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow NPS dashboard to company admin.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow NPS dashboard to company admin; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public bool IsAllowNpsDashboardToCompanyAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow access of source usage report to publisher admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow access of source usage report to publisher admin; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAccessOfSourceUsageReportToPublisherAdmin { get; set; }


        /// <summary>
        /// Gets or sets the multi view option preference.
        /// </summary>
        /// <value>
        /// The multi view option preference.
        /// </value>
        public string MultiviewOptionPreference { get; set; }

        /// <summary>
        /// Gets or sets the default language.
        /// </summary>
        /// <value>
        /// The default language.
        /// </value>
        public string DefaultLanguage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this user company is internal company.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this user company is internal company; otherwise, <c>false</c>.
        /// </value>
        public bool IsInternalCompany { get; set; }

        /// <summary>
        /// Gets or sets the restrict multiple login sessions.
        /// </summary>
        /// <value>
        /// The restrict multiple login sessions.
        /// </value>
        public bool RestrictMultipleLogOnSessions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow all users access to library shop.
        /// </summary>
        /// <value>
        /// True, if allow all users access to library shop; otherwise, false.
        /// </value>
        public bool AllowAllUsersAccessToLibraryShop { get; set; }

        #endregion
    }
}
