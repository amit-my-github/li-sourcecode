using System.Collections.Generic;

namespace PublisherCorrectionTool
{
    /// <summary>
    /// Interface for the command line parser.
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
