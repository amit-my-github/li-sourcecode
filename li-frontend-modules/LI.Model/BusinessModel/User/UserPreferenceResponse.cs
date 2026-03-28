
namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User preference response class
    /// </summary>
    public class UserPreferenceResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether send combine alert email.
        /// </summary>
        /// <value>
        /// True, if send combine alert email, otherwise false.
        /// </value>
        public bool SendCombineAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show PHP suggestion.
        /// </summary>
        /// <value>
        /// True, if this instance is show PHP suggestion, otherwise false.
        /// </value>
        public bool IsShowPhpSuggestion { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show three columns on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show three columns on PHP, otherwise false.
        /// </value>
        public bool IsShowThreeColumnsOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show internal knowhow widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show internal knowhow widget on PHP, otherwise false.
        /// </value>
        public bool IsShowInternalKnowhowWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show source widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show source widget on PHP, otherwise false.
        /// </value>
        public bool IsShowSourceWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show alert widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show alert widget on PHP, otherwise false.
        /// </value>
        public bool IsShowAlertWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show dossier widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show dossier widget on PHP, otherwise false.
        /// </value>
        public bool IsShowDossierWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show last search widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show last search widget on PHP, otherwise false.
        /// </value>
        public bool IsShowLastSearchWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show custom filter widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show custom filter widget on PHP, otherwise false.
        /// </value>
        public bool IsShowCustomFilterWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show RSS feed widget on PHP.
        /// </summary>
        /// <value>
        /// True if this instance is show RSS feed widget on PHP, otherwise false.
        /// </value>
        public bool IsShowRssFeedWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show resultnumbers on result pages.
        /// </summary>
        /// <value>
        /// True, if this instance is show resultnumbers on result pages, otherwise false.
        /// </value>
        public bool IsShowResultNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show custom link widget on PHP.
        /// </summary>
        /// <value>
        /// True, if this instance is show custom link widget on PHP; otherwise, false.
        /// </value>
        public bool IsShowCustomLinkWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send internal news email for news category].
        /// </summary>
        /// <value>
        /// <c>true, if new category is selected else false.</c>.
        /// </value>
        public bool SendInternalNewsEmailForNewsCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send internal news email for content category].
        /// </summary>
        /// <value>
        /// <c>true, if new category content is selected else false.</c>.
        /// </value>
        public bool SendInternalNewsEmailForContentCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send internal news email for website category].
        /// </summary>
        /// <value>
        /// <c>true, if new category website is selected else false.</c>.
        /// </value>
        public bool SendInternalNewsEmailForWebsiteCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send internal news email for release category].
        /// </summary>
        /// <value>
        /// <c>true, if new category release is selected else false.</c>.
        /// </value>
        public bool SendInternalNewsEmailForReleaseCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show add knowhow link on PHP.
        /// </summary>
        /// <value>
        /// True, if is show add knowhow link on PHP; otherwise, false.
        /// </value>
        public bool IsShowAddKnowhowLinkOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the default language.
        /// </summary>
        /// <value>
        /// The default language.
        /// </value>
        public string DefaultLanguage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show library catalog widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show library catalog widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowLibraryCatalogWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the is show last visited documents on PHP.
        /// </summary>
        /// <value>
        /// The is show last visited documents on PHP.
        /// </value>
        public bool IsShowLastVisitedDocumentsOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the wetten document open preference.
        /// </summary>
        /// <value>
        /// The wetten document open preference.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        public string WettenDocumentOpenPreference { get; set; }

        /// <summary>
        /// Gets or sets the rechtspraak document open preference.
        /// </summary>
        /// <value>
        /// The rechtspraak document open preference.
        /// </value>
        public string RechtspraakDocumentOpenPreference { get; set; }

        #endregion
    }
}