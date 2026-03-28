using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness.SourceSearch
{
    /// <summary>
    /// Interface for the i publication title.
    /// </summary>
    public interface IPublicationTitle : IBusinessBase
    {
        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <returns>
        /// Returns List of publication titles
        /// </returns>
        ICollection<PublicationTitleDTO> GetPublicationTitles();
    }
}