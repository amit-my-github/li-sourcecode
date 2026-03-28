using System.Collections.Generic;

namespace LibraryCatalogReindexTool
{
    /// <summary>
    /// Interface for the command line parser.
    /// </summary>
    public interface ICommandLineParser
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns true, if success; Otherwise, false.
        /// </returns>
        bool Parse(IEnumerable<string> args);

        #endregion
    }
}
