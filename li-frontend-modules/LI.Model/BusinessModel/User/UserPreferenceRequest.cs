namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User preference request class
    /// </summary>
    public class UserPreferenceRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the sorting preference.
        /// </summary>
        /// <value>
        /// The sorting preference.
        /// </value>
        public string SortingPreference { get; set; }

        /// <summary>
        /// Gets or sets the sorting bronnen.
        /// </summary>
        /// <value>
        /// The sorting bronnen.
        /// </value>
        public string SortingBronnen { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send combine alert email.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is send combine alert email; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendCombineAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether suggestion will be shown on PHP or not.
        /// </summary>
        /// <value>
        /// Is show PHP suggestion.
        /// </value>
        public bool IsShowPhpSuggestion { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show three columns on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show three columns on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowThreeColumnsOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show internal knowhow widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show internal knowhow widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowInternalKnowhowWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show source widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show source widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowSourceWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show alert widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show alert widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowAlertWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show dossier widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show dossier widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowDossierWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show last search widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show last search widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowLastSearchWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show custom filter widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show custom filter widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowCustomFilterWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show RSS feed widget on PHP.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show RSS feed widget on PHP; otherwise, <c>false</c>.
        /// </value>
        public bool IsShowRssFeedWidgetOnPhp { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is show result numbers on result pages.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is show result numbers on result pages; otherwise, <c>false</c>.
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
        /// Gets or sets a value indicating whether this instance is send internal news email for news category.
        /// </summary>
        /// <value>
        /// <c>true, if email for type news is checked; else, false.</c>.
        /// </value>
        public bool IsSendInternalNewsEmailForNewsCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send internal news email for content category.
        /// </summary>
        /// <value>
        /// <c>true, if email for content type news is checked; else, false.</c>.
        /// </value>
        public bool IsSendInternalNewsEmailForContentCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send internal news email for website category.
        /// </summary>
        /// <value>
        /// <c>true, if email for website type news is checked; else, false.</c>.
        /// </value>
        public bool IsSendInternalNewsEmailForWebsiteCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send internal news email for release category.
        /// </summary>
        /// <value>
        /// <c>true, if email for release type news is checked; else, false.</c>.
        /// </value>
        public bool IsSendInternalNewsEmailForReleaseCategory { get; set; }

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
        /// Gets or sets the law document open preference.
        /// </summary>
        /// <value>
        /// The law document open preference.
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