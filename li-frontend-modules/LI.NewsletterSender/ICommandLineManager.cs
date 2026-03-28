using System.Collections.Generic;

namespace LI.NewsletterSender
{
    /// <summary>
    /// Interface for command line manager.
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
        /// Gets or sets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        ICollection<long> DossierIds { get; }

        #endregion
    }
}
