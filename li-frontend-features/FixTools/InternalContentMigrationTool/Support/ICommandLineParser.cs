using System.Collections.Generic;

namespace InternalContentMigrationTool.Support
{
    /// <summary>
    /// Command line parser interface
    /// </summary>
    public interface ICommandLineParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>Returns true if success; otherwise false</returns>
        bool Parse(IEnumerable<string> args);

        #endregion
    }
}