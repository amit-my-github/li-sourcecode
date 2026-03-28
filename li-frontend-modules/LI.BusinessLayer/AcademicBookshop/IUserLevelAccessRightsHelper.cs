using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// User level access right helper interface
    /// </summary>
    public interface IUserLevelAccessRightsHelper : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the access of books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isbns">The isbn numbers.</param>
        /// <param name="requestedFrom">The requested from.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbns")]
        void AddAccessOfBooks(int userId, ICollection<string> isbns, string requestedFrom);

        /// <summary>
        /// Deletes the access of books.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isbns">The isbns.</param>
        /// <param name="requestedFrom">The requested from.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbns")]
        void DeleteAccessOfBooks(int userId, ICollection<string> isbns, string requestedFrom);

        #endregion
    }
}