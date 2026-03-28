using LI.Model.BusinessModel.Documents;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Document information service proxy class
    /// </summary>
    public class DocumentInformationServiceProxy : ServiceProxyBase, IDocumentInformationServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentInformationServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DocumentInformationServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DocumentInformation";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the law detail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Law detail 
        /// </returns>
        public LawDetailResponse GetLawDetail(LawDetailRequest request)
        {
            return MakeRequest<LawDetailResponse, LawDetailRequest>("GetLawDetail", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the document by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Document
        /// </returns>
        public DocumentResponse GetDocumentById(string id)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"id", id}
            };
            return GetRequest<DocumentResponse>("GetDocumentById", queryParam);
        }

        /// <summary>
        /// Gets the document metadata.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Document metadata
        /// </returns>
        public DocumentMetadata GetDocumentMetadata(DocumentMetadataRequest request)
        {
            return MakeRequest<DocumentMetadata, DocumentMetadataRequest>("GetDocumentMetadata", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the document identifier by search number.
        /// </summary>
        /// <param name="searchNumber">The search number.</param>
        /// <returns>
        /// Returns the document id
        /// </returns>
        public string GetDocumentIdBySearchNumber(string searchNumber)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"searchNumber", searchNumber}
            };
            return GetRequest<string>("GetDocumentIdBySearchNumber", queryParam);
        }

        /// <summary>
        /// Gets the document chapter detail by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns document chapter details</returns>
        public ICollection<DocumentChapterDetail> GetDocumentChapterDetailBySource(string source, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"source", source},
                {"userId", userId.ToString(CultureInfo.InvariantCulture) }
            };
            return GetRequest<ICollection<DocumentChapterDetail>>("GetDocumentChapterDetailBySource", queryParam);
        }

        /// <summary>
        /// Gets the document by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns Document response
        /// </returns>
        public DocumentResponse GetDocumentBySource(string source)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"source", source}
            };
            return GetRequest<DocumentResponse>("GetDocumentBySource", queryParam);

        }

        /// <summary>
        /// Determines whether an ecli number exist in solr document.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        ///   <c>true</c> if an ecli number exist in solr document; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEcliNumberExist(string searchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"searchText", searchText}
            };
            return GetRequest<bool>("IsEcliNumberExist", queryParam);
        }

        #endregion
    }
}
