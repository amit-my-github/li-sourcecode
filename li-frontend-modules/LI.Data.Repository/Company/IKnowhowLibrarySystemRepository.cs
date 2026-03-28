using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the knowhow library system repository.
    /// </summary>
    public interface IKnowhowLibrarySystemRepository
    {
        #region Methods

        /// <summary>
        /// Gets the library systems.
        /// </summary>
        /// <returns>
        /// Returns key value pair of id and library system name
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is a method")]
        Dictionary<int, string> GetLibrarySystems();

        #endregion
    }
}