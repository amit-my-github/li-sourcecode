using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Interface for the application settings repository.
    /// </summary>
    public interface IApplicationSettingsRepository
    {
        #region Methods

        /// <summary>
        /// Gets the application settings.
        /// </summary>
        /// <returns>
        /// Returns application settings
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<ApplicationSettingDTO> GetApplicationSettings();

        #endregion
    }
}