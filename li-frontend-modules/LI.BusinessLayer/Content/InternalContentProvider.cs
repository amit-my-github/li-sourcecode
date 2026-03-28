using AutoMapper;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Content;
using LI.Model.BusinessModel.Content;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Internal content provider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IInternalContentProvider" />
    public class InternalContentProvider : BusinessBase, IInternalContentProvider
    {
        #region Member variables

        /// <summary>
        /// The internal content unit of work
        /// </summary>
        private readonly IInternalContentUnitOfWork _internalContentUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalContentProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="internalContentUnitOfWork">The internal content unit of work.</param>
        public InternalContentProvider(string subSiteCode, IInternalContentUnitOfWork internalContentUnitOfWork)
        {
            _internalContentUnitOfWork = internalContentUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content of the internal.
        /// </summary>
        /// <param name="internalContentRequest">The internal content request.</param>
        /// <returns>
        /// Return internal content details
        /// </returns>
        public InternalContentDetail GetInternalContent(InternalContentRequest internalContentRequest)
        {
            InternalContentDetail internalContentDetail = null;
            if (internalContentRequest != null && internalContentRequest.CompanyId > 0 && (internalContentRequest.InternalContentId > 0 || !string.IsNullOrWhiteSpace(internalContentRequest.DocumentId)))
            {
                var internalContent = _internalContentUnitOfWork.InternalContentRepository.GetInternalContent(internalContentRequest.InternalContentId, internalContentRequest.CompanyId, internalContentRequest.DocumentId);
                if (internalContent != null)
                {
                    internalContentDetail = Mapper.Map<InternalContent, InternalContentDetail>(internalContent);
                    var authors = _internalContentUnitOfWork.InternalContentAuthorRepository.GetAuthors(internalContent.Id);
                    if (authors.HasItem())
                    {
                        internalContentDetail.Authors.AddRange(authors.Select(x => x.Author).ToList());
                    }

                    var lawAreas = _internalContentUnitOfWork.InternalContentLawAreaRepository.GetLawAreas(internalContent.Id);
                    if (lawAreas.HasItem())
                    {
                        internalContentDetail.LawAreas.AddRange(lawAreas.Select(x => x.LawArea).ToList());
                    }

                    var keywords = _internalContentUnitOfWork.InternalContentKeywordRepository.GetKeywords(internalContent.Id);
                    if (keywords.HasItem())
                    {
                        internalContentDetail.Keywords.AddRange(keywords.Select(x => x.Keyword).ToList());
                    }
                }
            }
            return internalContentDetail;
        }

        /// <summary>
        /// Gets the internal content document count.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return internal content document count
        /// </returns>
        public int GetInternalContentDocumentCount(ICollection<string> documentIds, int companyId)
        {
            var documentCount = 0;
            if (documentIds != null && documentIds.Count > 0 && companyId > 0)
            {
                documentCount = _internalContentUnitOfWork.InternalContentRepository.GetInternalContentDocumentCount(documentIds, companyId);
            }
            return documentCount;
        }

        #endregion

    }
}
