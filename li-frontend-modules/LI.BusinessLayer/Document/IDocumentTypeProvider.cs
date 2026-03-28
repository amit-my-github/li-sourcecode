using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for the document type provider.
    /// </summary>
    public interface IDocumentTypeProvider : IBusinessBase
    {
        #region Member variable

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns document type list
        /// </returns>
        ICollection<string> GetDocumentTypes(int companyId, string query);

        /// <summary>
        /// Gets the document subtypes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns document subtype list
        /// </returns>
        ICollection<string> GetDocumentSubtypes(int companyId, string query);

        #endregion
    }
}