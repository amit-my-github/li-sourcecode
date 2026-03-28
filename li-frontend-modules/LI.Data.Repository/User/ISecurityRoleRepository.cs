using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the security role repository.
    /// </summary>
    public interface ISecurityRoleRepository
    {
        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>
        /// Returns list of security roles
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        List<SecurityRoleDTO> GetAllRoles();
    }
}
