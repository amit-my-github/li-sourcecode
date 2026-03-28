using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Security role repository class
    /// </summary>
    public class SecurityRoleRepository : RepositoryBase, ISecurityRoleRepository
    {
        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>
        /// Returns list of security roles
        /// </returns>
        public List<SecurityRoleDTO> GetAllRoles()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return (ctx.SecurityRoles
                        .Select(x => new SecurityRoleDTO
                        {
                            ID = x.ID,
                            Code = x.Code,
                            Name = x.Name,
                            Description = x.Description
                        }).OrderBy(x => x.Name).ToList());
            }
        }
    }
}
