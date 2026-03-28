using System.Collections.Generic;

namespace LI.Data.Repository.Application
{
    /// <summary>
    /// Interface for application class.
    /// </summary>
    public interface IApplicationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the application types.
        /// </summary>
        /// <returns>Returns the application types</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.Application> GetApplicationTypes();

        /// <summary>
        /// Gets the application type by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns application name
        /// </returns>
        string GetApplicationTypeById(int id);

        #endregion
    }
}
