using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface of public source language access repository class.
    /// </summary>
    public interface IPublicSourcesLanguageAccessRepository 
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the public sources languages mapping data.
        /// </summary>
        /// <returns>
        /// Returns the mapped data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublicSourcesLanguageAccess> GetPublicSourcesLanguagesMappingData();

        /// <summary>
        /// Adds the specified public sources language accesses.
        /// </summary>
        /// <param name="publicSourcesLanguageAccesses">The public sources language accesses.</param>
        void Add(ICollection<PublicSourcesLanguageAccess> publicSourcesLanguageAccesses);

        /// <summary>
        /// Deletes the specified public sources language accesses.
        /// </summary>
        /// <param name="publicSourcesLanguageAccesses">The public sources language accesses.</param>
        void Delete(ICollection<PublicSourcesLanguageAccess> publicSourcesLanguageAccesses);

        #endregion
    }
}
