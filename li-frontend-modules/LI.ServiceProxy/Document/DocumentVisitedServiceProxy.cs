using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document visited service proxy class
    /// </summary>
    public class DocumentVisitedServiceProxy : ServiceProxyBase, IDocumentVisitedServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the DocumentVisitedServiceProxy class
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentVisitedServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentVisited";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the visited documents.
        /// </summary>
        /// <param name="documentVisitedRequest">The document visited request.</param>
        /// <returns>Returns the list of visited documents</returns>
        public ICollection<string> GetVisitedDocuments(DocumentVisitedRequest documentVisitedRequest)
        {
            return MakeRequest<ICollection<string>, DocumentVisitedRequest>("GetVisitedDocuments", ServiceRequestType.Post, documentVisitedRequest);
        }

        #endregion
    }
}