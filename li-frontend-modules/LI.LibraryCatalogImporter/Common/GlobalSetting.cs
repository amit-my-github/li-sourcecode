namespace LI.LibraryCatalogImporter.Common
{
    /// <summary>
    /// Global setting class
    /// </summary>
    public static class GlobalSetting
    {
        /// <summary>
        /// Gets or sets the default site code.
        /// </summary>
        /// <value>
        /// The default site code.
        /// </value>
        public static string DefaultSiteCode { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public static int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public static string CompanyName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public static int UserId { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        public static string UserEmail { get; set; } = string.Empty;

    }
}