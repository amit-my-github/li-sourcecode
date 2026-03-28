using System.Collections.Generic;

namespace LI.Data.Repository.Document
{
    /// <summary>
    /// Interface for the document URL fallback repository.
    /// </summary>
    public interface IDocumentUrlFallbackRepository
    {
        #region Methods

        /// <summary>
        /// Gets the document URL prefixes.
        /// </summary>
        /// <returns>
        /// Returns the document URL prefixes.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetDocumentUrlPrefixes();

        #endregion
    }
}
