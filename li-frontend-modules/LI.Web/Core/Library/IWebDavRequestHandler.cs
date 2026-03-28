using LI.Web.Areas.Administrator.Models.Library;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.Web.Core.Library
{
    /// <summary>
    /// Interface for the i web dav request handler.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
    public interface IWebDavRequestHandler
    {
        #region Properties

        /// <summary>
        /// Gets or sets the remote path.
        /// </summary>
        /// <value>
        /// The remote path.
        /// </value>
        string RemotePath { get; set; }

        /// <summary>
        /// Gets or sets the user name.
        /// </summary>
        /// <value>
        /// The user name.
        /// </value>
        string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        string Password { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Puts the files.
        /// </summary>
        /// <param name="directoryName">Name of the directory.</param>
        /// <param name="libraryBookFiles">The library book files.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        Task<bool> PutFiles(string directoryName, ICollection<LibraryBookFile> libraryBookFiles);

        #endregion
    }
}