using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document fallback repository.
    /// </summary>
    public interface IDocumentFallbackRepository
    {
        #region Methods

        /// <summary>
        /// Gets all.
        /// </summary>
        /// <returns>
        /// Returns all document fallback data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<DocumentFallback> GetAll();

        /// <summary>
        /// Gets the document fallback settings.
        /// </summary>
        /// <returns>
        /// Returns document fallback.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<DocumentFallbackDTO> GetDocumentFallbackSettings();

        /// <summary>
        /// Determines whether is fallback exist the specified publisher name.
        /// </summary>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <param name="sourceName">Name of the source.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///    Returns true if fallback exists otherwise false.
        /// </returns>
        bool IsFallbackExist(string publisherName, string sourceName, int companyId);

        /// <summary>
        /// Deletes the specified fallback identifier.
        /// </summary>
        /// <param name="documentFallbackId">The document fallback identifier.</param>
        void Delete(long documentFallbackId);

        /// <summary>
        /// Gets the document fallback by identifier.
        /// </summary>
        /// <param name="documentFallbackId">The document fallback identifier.</param>
        /// <returns>
        /// Returns Document Fallback
        /// </returns>
        DocumentFallback GetDocumentFallbackById(long documentFallbackId);

        /// <summary>
        /// Adds the specified document fallback.
        /// </summary>
        /// <param name="documentFallback">The document fallback.</param>
        void Add(DocumentFallback documentFallback);

        #endregion
    }
}