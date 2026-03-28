using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.AlertsSender
{
    /// <summary>
    /// Interface for the  publication title.
    /// </summary>
    public interface IPublicationTitleCaching
    {
        /// <summary>
        /// Gets the publication title.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns publication title details
        /// </returns>
        ICollection<PublicationTitleDTO> GetPublicationTitle(string subSiteCode);
    }
}