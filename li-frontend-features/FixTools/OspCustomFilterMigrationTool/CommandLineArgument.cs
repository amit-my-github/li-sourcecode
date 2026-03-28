using System.Collections.Generic;

namespace OspCustomFilterMigrationTool
{
    /// <summary>
    /// Command line argument class
    /// </summary>
    public static class CommandLineArgument
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is process mode.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is process mode; otherwise, <c>false</c>.
        /// </value>
        public static bool IsProcessMode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is remigrate mode.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is remigrate mode; otherwise, <c>false</c>.
        /// </value>
        public static bool IsRemigrateMode { get; set; }

        /// <summary>
        /// Gets or sets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public static ICollection<int> CompanyIds  { get; set; } = new List<int>();

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public static ICollection<int> UserIds { get; set; } = new List<int>();

        /// <summary>
        /// Gets or sets the custom filter ids.
        /// </summary>
        /// <value>
        /// The custom filter ids.
        /// </value>
        public static ICollection<int> CustomFilterIds { get; set; } = new List<int>();

        #endregion
    }
}
