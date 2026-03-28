using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Application settings repository class
    /// </summary>
    public class ApplicationSettingsRepository : RepositoryBase, IApplicationSettingsRepository
    {
        #region Methods

        /// <summary>
        /// Gets the application settings.
        /// </summary>
        /// <returns>
        /// Returns application settings
        /// </returns>
        public ICollection<ApplicationSettingDTO> GetApplicationSettings()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ApplicationSettings.Select(c => new ApplicationSettingDTO {ID = c.ID, Keyword = c.Keyword, Value = c.Value}).ToList();
            }
        }

        #endregion
    }
}