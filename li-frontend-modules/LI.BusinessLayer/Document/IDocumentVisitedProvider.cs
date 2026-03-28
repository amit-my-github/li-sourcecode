using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Interface for document visited provider
    /// </summary>
    public interface IDocumentVisitedProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the visited documents.
        /// </summary>
        /// <param name="documentVisitedRequest">The document visited request.</param>
        /// <returns>Returns list visited documents</returns>
        ICollection<string> GetVisitedDocuments(DocumentVisitedRequest documentVisitedRequest);

        #endregion
    }
}