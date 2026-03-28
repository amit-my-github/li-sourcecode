namespace ParliamentHistoryAlertMigrationTool.Data
{
    /// <summary>
    /// Special feature migration class
    /// </summary>
    public class SpecialFeatureMigration
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document link type identifier.
        /// </summary>
        /// <value>
        /// The document link type identifier.
        /// </value>
        public string DocumentLinkTypeId { get; set; }

        /// <summary>
        /// Gets or sets the old name of the link.
        /// </summary>
        /// <value>
        /// The old name of the link.
        /// </value>
        public string OldLinkName { get; set; }

        /// <summary>
        /// Creates new link name.
        /// </summary>
        /// <value>
        /// The new name of the link.
        /// </value>
        public string NewLinkName { get; set; }

        /// <summary>
        /// Gets or sets the reason for not migrate.
        /// </summary>
        /// <value>
        /// The reason for not migrate.
        /// </value>
        public string ReasonForNotMigrate { get; set; }

        #endregion
    }
}
