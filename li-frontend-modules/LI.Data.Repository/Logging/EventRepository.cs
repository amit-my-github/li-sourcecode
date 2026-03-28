using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Logging
{
    /// <summary>
    /// Event repository class
    /// </summary>
    public class EventRepository : RepositoryBase, IEventRepository
    {
        #region Methods

        /// <summary>
        /// Gets the events.
        /// </summary>
        /// <returns>
        /// Returns events
        /// </returns>
        public ICollection<EventDTO> GetEvents()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Events.Select(x => new EventDTO {EventID = x.EventID, AppID = x.AppID}).ToList();
            }
        }

        #endregion
    }
}
