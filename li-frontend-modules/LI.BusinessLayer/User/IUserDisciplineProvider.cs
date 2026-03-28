using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the user discipline provider.
    /// </summary>
    public interface IUserDisciplineProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the user disciplines.
        /// </summary>
        /// <returns>
        /// Returns user disciplines.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<UserDisciplineData> GetUserDisciplines();

        #endregion
    }
}
