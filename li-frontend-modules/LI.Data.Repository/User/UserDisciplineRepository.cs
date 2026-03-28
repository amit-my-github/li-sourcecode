using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// User discipline repository class
    /// </summary>
    public class UserDisciplineRepository : RepositoryBase, IUserDisciplineRepository
    {
        #region Methods

        /// <summary>
        /// Gets the disciplines.
        /// </summary>
        /// <returns>
        /// Returns disciplines.
        /// </returns>
        public ICollection<UserDisciplineDTO> GetDisciplines()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.UserDisciplines.OrderBy(d => d.Discipline).Select(d => new UserDisciplineDTO
                {
                    Id = d.Id,
                    Discipline = d.Discipline
                }).ToList();
            }
        }

        #endregion
    }
}
