using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for Auto complete data service proxy class
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IAutoCompleteDataServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <returns>Return law areas</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<string> GetLawAreas();

        /// <summary>
        /// Gets the authors.
        /// </summary>
        /// <param name="searchAuthor">The search author.</param>
        /// <returns>Return authors</returns>
        ICollection<string> GetAuthors(string searchAuthor);

        /// <summary>
        /// Gets the laws.
        /// </summary>
        /// <param name="searchAuthor">The search author.</param>
        /// <returns>Return law suggestions</returns>
        ICollection<string> GetLaws(string searchAuthor);

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns Document Type List
        /// </returns>
        ICollection<string> GetDocumentTypes(int companyId, string query);

        /// <summary>
        /// Gets the document subtypes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns Document Subtype List
        /// </returns>
        ICollection<string> GetDocumentSubtypes(int companyId, string query);

        #endregion
    }
}