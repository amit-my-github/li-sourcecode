using System.Collections.Generic;

namespace WeblinksMigration
{
    /// <summary>
    /// Interface for the command line parser.
    /// </summary>
    public interface ICommandLineParser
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
        List<long> DossierIds { get; set; }

      
        #endregion
    }
}