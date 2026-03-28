using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Application
{
    /// <summary>
    /// Application repository class. 
    /// </summary>
    public class ApplicationRepository : RepositoryBase, IApplicationRepository
    {
        #region Methods

        /// <summary>
        /// Gets the application types.
        /// </summary>
        /// <returns>Returns the application types</returns>
        public ICollection<Entity.Application> GetApplicationTypes()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Applications.Where(item => item.IsEnabled).Select(item => item).ToList();
            }
        }

        /// <summary>
        /// Gets the application type by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns application name
        /// </returns>
        public string GetApplicationTypeById(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Applications.Where(item => item.AppID == id).Select(item => item.AppName).FirstOrDefault();
            }
        }

        #endregion
    }
}
