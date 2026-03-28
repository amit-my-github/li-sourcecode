using System;
using System.Collections.Generic;

namespace LI.AlertsSelector
{
    /// <summary>
    /// Interface for command line parser.
    /// </summary>
    public interface ICommandLineManager
    {
        #region Methods
      
        /// <summary>
        /// Parses the command line arguments.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <returns>
        /// Return boolean flag value, indicate that whether user supply arguments are valid or not
        /// </returns>
        bool Parser(string[] args);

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
        
        /// <summary>
        /// Gets or sets the last check date.
        /// </summary>
        /// <value>
        /// The last check date.
        /// </value>
        DateTime? LastCheckDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is intraday.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is intraday; otherwise, <c>false</c>.
        /// </value>
        bool Intraday { get; set; }

        #endregion
    }
}