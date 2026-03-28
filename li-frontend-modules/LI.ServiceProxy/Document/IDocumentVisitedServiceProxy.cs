using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Interface for document visited service proxy
    /// </summary>
    public interface IDocumentVisitedServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the visited documents.
        /// </summary>
        /// <param name="documentVisitedRequest">The document visited request.</param>
        /// <returns>Returns the list of visited documents</returns>
        ICollection<string> GetVisitedDocuments(DocumentVisitedRequest documentVisitedRequest);

        #endregion
    }
}
