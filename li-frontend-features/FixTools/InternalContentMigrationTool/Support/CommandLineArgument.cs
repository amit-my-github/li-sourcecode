using System.Collections.Generic;

namespace InternalContentMigrationTool.Support
{
    /// <summary>
    /// Command line argument class
    /// </summary>
    public static class CommandLineArgument
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public static ICollection<int> CompanyIds  { get; private set; } = new List<int>();

        /// <summary>
        /// Gets the ignore company ids.
        /// </summary>
        /// <value>
        /// The ignore company ids.
        /// </value>
        public static ICollection<int> IgnoreCompanyIds { get; private set; } = new List<int>();

        /// <summary>
        /// Gets or sets a value indicating whether to allow update migrated internal content documents.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow to update migrated internal content documents; otherwise, <c>false</c>.
        /// </value>
        public static bool AllowUpdate { get; set; }

        #endregion
    }
}
