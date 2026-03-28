using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Source
{
    /// <summary>
    /// Interface for the internal document source repository.
    /// </summary>
    public interface IInternalDocumentSourceRepository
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
        /// Adds the specified internal document source.
        /// </summary>
        /// <param name="internalDocumentSource">The internal document source.</param>
        void Add(InternalDocumentSource internalDocumentSource);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
