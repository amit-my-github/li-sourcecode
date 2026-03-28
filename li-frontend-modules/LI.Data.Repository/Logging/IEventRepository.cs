using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Logging
{
    /// <summary>
    /// Interface for the event repository.
    /// </summary>
    public interface IEventRepository
    {
        #region Methods

        /// <summary>
        /// Gets the events.
        /// </summary>
        /// <returns>
        /// Returns events
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<EventDTO> GetEvents();

        #endregion
    }
}
