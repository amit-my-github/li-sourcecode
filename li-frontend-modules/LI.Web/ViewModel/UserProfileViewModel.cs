using LI.Core.Common.RegularExpressions;
using LI.Model.BusinessModel.Language;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MaximumLengthValue = LI.Core.Database.Tables.AppUser;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// User Profile ViewModel Class 
    /// </summary>
    public class UserProfileViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserProfileViewModel"/> class.
        /// </summary>
        public UserProfileViewModel()
        {
            Languages = new List<LanguageDetail>();
        }

        #region Properties

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.CompanyName))]
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.FullName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [Mandatory]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources),
            ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(MaximumLengthValue.Email)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the phone no.
        /// </summary>
        /// <value>
        /// The phone no.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TelephoneNumber))]
        [MaximumLength(MaximumLengthValue.Telephone)]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        public string PhoneNo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is alert summary.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is alert summary; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileAlertSummary))]
        public bool IsAlertSummary { get; set; }

        /// <summary>
        /// Gets or sets the sort results by.
        /// </summary>
        /// <value>
        /// The sort results by.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileSortResultsBy))]
        public string SortResultsBy { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [notify internal news].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [notify internal news]; otherwise, <c>false</c>.
        /// </value>
        public bool NotifyInternalNews { get; set; }

        /// <summary>
        /// Gets or sets the is show PHP suggestion.
        /// </summary>
        /// <value>
        /// The is show PHP suggestion.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowPhpSuggestion))]
        public bool IsShowPhpSuggestion { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show three columns on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show three columns on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowThreeColumnsOnPhp))]
        public bool IsShowThreeColumnsOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show internal knowhow widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show internal knowhow widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowInternalKnowhowWidgetOnPhp))]
        public bool IsShowInternalKnowhowWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show source widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show source widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowSourceWidgetOnPhp))]
        public bool IsShowSourceWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show alert widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show alert widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowAlertWidgetOnPhp))]
        public bool IsShowAlertWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show dossier widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show dossier widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowDossierWidgetOnPhp))]
        public bool IsShowDossierWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show last search widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show last search widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowLastSearchWidgetOnPhp))]
        public bool IsShowLastSearchWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show custom filter widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show custom filter widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowCustomFilterWidgetOnPhp))]
        public bool IsShowCustomFilterWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show RSS feed widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show RSS feed widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowRssFeedWidgetOnPhp))]
        public bool IsShowRssFeedWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show resultnumbers on result pages.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show resultnumbers on result pages; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.IsShowResultNumber))]
        public bool IsShowResultNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show custom link widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show custom link widget on PHP; otherwise, false.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowCustomLinkWidgetOnPhp))]
        public bool IsShowCustomLinkWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [display knowhow on PHP].
        /// </summary>
        /// <value>
        /// <c>true</c> if [display knowhow on PHP]; otherwise, <c>false</c>.
        /// </value>
        public bool DisplayKnowhowOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the is open generate API light box.
        /// </summary>
        /// <value>
        /// The is open generate API light box.
        /// </value>
        public bool IsOpenGenerateApiLightBox { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether content type news is selected.
        /// </summary>
        /// <value>
        /// <c>true, if content type news is selected to send email; else, false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.InternalNewsEmailPreferenceContentCategory))]
        public bool SendInternalNewsEmailForContentCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether website type news is selected.
        /// </summary>
        /// <value>
        /// <c>true, if website type news is selected to send email; else, false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.InternalNewsEmailPreferenceWebsiteCategory))]
        public bool SendInternalNewsEmailForWebsiteCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether release type news is selected.
        /// </summary>
        /// <value>
        /// <c>true, if release type news is selected to send email; else, false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.InternalNewsEmailPreferenceReleaseCategory))]
        public bool SendInternalNewsEmailForReleaseCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether news is selected.
        /// </summary>
        /// <value>
        /// <c>true, if only news is selected to send email; else, false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.InternalNewsEmailPreferenceNewsCategory))]
        public bool SendInternalNewsEmailForNewsCategory { get; set; }

        /// <summary>
        /// Gets the languages.
        /// </summary>
        /// <value>
        /// The languages.
        /// </value>
        public ICollection<LanguageDetail> Languages { get; }

        /// <summary>
        /// Gets or sets the default language.
        /// </summary>
        /// <value>
        /// The default language.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileLanguageSelection))]
        public string DefaultLanguage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show RSS feed widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show RSS feed widget on PHP; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowLibraryCatalogWidgetOnPhp))]
        public bool IsShowLibraryCatalogOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the type of the affiliation.
        /// </summary>
        /// <value>
        /// The type of the affiliation.
        /// </value>
        public string AffiliationType { get; set; }

        /// <summary>
        /// Gets or sets the type of the university employee.
        /// </summary>
        /// <value>
        /// The type of the university employee.
        /// </value>
        public string UniversityEmployeeType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show move to alumni option.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show move to alumni option; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowMoveToAlumniOption { get; set; }

        /// <summary>
        /// Gets or sets the is show last visited documents on PHP.
        /// </summary>
        /// <value>
        /// The is show last visited documents on PHP.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileShowLastVisitedDocumentsOnPhp))]
        public bool IsShowLastVisitedDocumentsOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show move to alumni cancel option.
        /// </summary>
        /// <value>
        /// true if this instance is show move to alumni cancel option; otherwise, false.
        /// </value>
        public bool IsShowMoveToAlumniCancelOption { get; set; }

        /// <summary>
        /// Gets or sets the Wetten document open preference.
        /// </summary>
        /// <value>
        /// The Wetten document open preference.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileLawDocumentOpenPreference))]
        public string WettenDocumentOpenPreference { get; set; }

        /// <summary>
        /// Gets or sets the rechtspraak document open preference.
        /// </summary>
        /// <value>
        /// The rechtspraak document open preference.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfileRechtspraakDocumentOpen))]
        public string RechtspraakDocumentOpenPreference { get; set; }

        #endregion
    }
}