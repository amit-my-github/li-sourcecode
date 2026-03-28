using System.Collections.Generic;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for public source access repository.
    /// </summary>
    public interface IPublicSourcesAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the public sources mapping data.
        /// </summary>
        /// <returns>Retursn publication sources mapping data.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.PublicSourcesAccess> GetPublicSourcesMappingData();

        /// <summary>
        /// Adds the specified public sources accesses.
        /// </summary>
        /// <param name="publicSourcesAccesses">The public sources accesses.</param>
        void Add(ICollection<Entity.PublicSourcesAccess> publicSourcesAccesses);

        /// <summary>
        /// Deletes the specified public sources accesses.
        /// </summary>
        /// <param name="publicSourcesAccesses">The public sources accesses.</param>
        void Delete(ICollection<Entity.PublicSourcesAccess> publicSourcesAccesses);

        #endregion
    }
}