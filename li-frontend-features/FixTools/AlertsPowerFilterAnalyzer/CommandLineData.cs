namespace AlertsPowerFilterAnalyzer
{
    /// <summary>
    /// Command line data class
    /// </summary>
    public class CommandLineData
    {
        #region Properties

        /// <summary>
        /// Specifies whether this instance of alert migrated or not.
        /// </summary>
        /// <value>
        /// Returns true if alert is migrated else false.
        /// </value>
        public static bool IsMigrateAlert { get; set; }

        #endregion
    }
}
