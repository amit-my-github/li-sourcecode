using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher code mapping provider.
    /// </summary>
    public interface IPublisherCodeMappingProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets code mapping of all publishers.
        /// </summary>
        /// <returns>
        /// Returns all publication title codes mapping details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IDictionary<string, ICollection<PublicationTitleDTO>> GetAllPublisherCodeMapping();

        /// <summary>
        /// Expires the publisher code mapping cache.
        /// </summary>
        void ExpirePublisherCodeMappingCache();

        #endregion
    }
}
