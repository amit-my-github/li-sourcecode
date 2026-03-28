using System.Collections.Generic;

namespace LI.AlertsSender
{
    /// <summary>
    /// Interface for the command line parser.
    /// </summary>
    public interface ICommandLineParser
    {
        #region Properties

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        List<int> AlertIds { get; set; }

        /// <summary>
        /// Gets or sets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        List<int> UserIds { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the command line arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        bool Parser(string[] args);

        #endregion
    }
}