namespace LI.Web.Areas.Administrator.Models
{
    /// <summary>
    /// Menu visibility class
    /// </summary>
    public class MenuVisibility
    {
        /// <summary>
        /// Gets or sets a value indicating whether show companies.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show companies; otherwise, <c>false</c>.
        /// </value>
        public bool ShowCompanies { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show users.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show users; otherwise, <c>false</c>.
        /// </value>
        public bool ShowUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show company users.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show company users; otherwise, <c>false</c>.
        /// </value>
        public bool ShowCompanyUsers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show reports.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show reports; otherwise, <c>false</c>.
        /// </value>
        public bool ShowReports { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show settings.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show settings; otherwise, <c>false</c>.
        /// </value>
        public bool ShowSettings { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show company settings.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show company settings; otherwise, <c>false</c>.
        /// </value>
        public bool ShowCompanySettings { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show news.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show news; otherwise, <c>false</c>.
        /// </value>
        public bool ShowNews { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show content.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show content; otherwise, <c>false</c>.
        /// </value>
        public bool ShowContent { get; set; }


        /// <summary>
        /// Gets or sets the show digibieb shop.
        /// </summary>
        /// <value>
        /// The show digibieb shop.
        /// </value>
        public bool ShowDigibiebShop { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show publisher menu.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show publisher menu; otherwise, <c>false</c>.
        /// </value>
        public bool ShowPublisherMenu { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show library catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool ShowLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether it shows public library catalog or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if it shows public library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool ShowPublicLibraryCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show sales reports.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show sales reports; otherwise, <c>false</c>.
        /// </value>
        public bool ShowSalesReports { get; set; }

        /// <summary>
        /// Gets or sets the settings menu.
        /// </summary>
        /// <value>
        /// The settings menu.
        /// </value>
        public SettingsMenuVisibility SettingsMenu { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is only company admin.
        /// </summary>
        /// <value>
        /// true if this instance is only company admin; otherwise, false.
        /// </value>
        public bool IsOnlyCompanyAdmin { get; set; }
    }
}