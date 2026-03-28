using System.Collections.Generic;
using LI.Data.Entity.DTO;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the user discipline repository.
    /// </summary>
    public interface IUserDisciplineRepository
    {
        #region Methods

        /// <summary>
        /// Gets the disciplines.
        /// </summary>
        /// <returns>
        /// Returns disciplines.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<UserDisciplineDTO> GetDisciplines();

        #endregion
    }
}
