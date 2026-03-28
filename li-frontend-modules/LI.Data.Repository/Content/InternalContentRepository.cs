using LI.Core.Common.Constants.Content;
using LI.Core.Extensions;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using InternalContent = LI.Data.Entity.InternalContent;

namespace LI.Data.Repository.Content
{
    /// <summary>
    /// Internal content repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IInternalContentRepository" />
    public class InternalContentRepository : RepositoryBase, IInternalContentRepository
    {
        #region Methods

        /// <summary>
        /// Gets the specified internal content identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Return internal content
        /// </returns>
        public InternalContent GetInternalContent(long? internalContentId, int companyId, string documentId)
        {
            if (!internalContentId.HasValue && string.IsNullOrEmpty(documentId)) return null;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.InternalContents.Where(x => x.CompanyId == companyId && !x.MarkDeleted);
                if (internalContentId > 0)
                {
                    query = query.Where(x => x.Id == internalContentId);
                }
                if (!string.IsNullOrWhiteSpace(documentId))
                {
                    query = query.Where(x => string.Equals(x.DocumentId, documentId));
                }
                return query.Select(x => x).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether the specified internal content identifier is exist.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified internal content identifier is exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsExist(long internalContentId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.InternalContents.Count(x => x.Id == internalContentId && x.CompanyId == companyId && !x.MarkDeleted) == 1;
            }
        }

        /// <summary>
        /// Gets the internal content document identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns internal content document identifier
        /// </returns>
        public string GetInternalContentDocumentId(long internalContentId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.InternalContents.FirstOrDefault(x => x.Id == internalContentId && x.CompanyId == companyId && !x.MarkDeleted)?.DocumentId;
            }
        }

        /// <summary>
        /// Gets the internal contents.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return internal contents</returns>
        public ICollection<InternalContent> GetInternalContents(ICollection<string> documentIds, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.InternalContents.Where(x => documentIds.Contains(x.DocumentId) && x.CompanyId == companyId && !x.MarkDeleted).ToList();
            }
        }

        /// <summary>
        /// Gets the internal content document associated entity identifier.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns internal content document associated entity identifier
        /// </returns>
        public IDictionary<string, long> GetInternalContentIds(ICollection<string> documentIds, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var internalDocuments = new Dictionary<string, long>();
                var internalContentDocuments = ctx.InternalContents.Where(x => documentIds.Contains(x.DocumentId) && x.CompanyId == companyId && !x.MarkDeleted).Select(x => new { x.Id, x.DocumentId }).ToList();
                if (internalContentDocuments.Count > 0)
                {
                    internalDocuments.AddRange(internalContentDocuments.ToDictionary(x => x.DocumentId, x => x.Id));
                }
                return internalDocuments;
            }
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
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.InternalContents.Count(x => documentIds.Contains(x.DocumentId) && x.CompanyId == companyId && !x.MarkDeleted);
            }
        }

        /// <summary>
        /// Adds the specified internal content.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        public long Add(InternalContent internalContent)
        {
            long internalContentId = 0;
            if (internalContent != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    internalContent.DateCreated = DateTime.Now;
                    internalContent.Version = InternalContentVersion.Version2;
                    ctx.InternalContents.Add(internalContent);
                    ctx.SaveChanges();
                    internalContentId = internalContent.Id;
                }
            }
            return internalContentId;
        }

        /// <summary>
        /// Updates the specified internal content.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        /// <returns>Return status of update</returns>
        public bool Update(InternalContent internalContent)
        {
            var status = false;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var content = ctx.InternalContents.FirstOrDefault(x => x.Id == internalContent.Id && x.CompanyId == internalContent.CompanyId && !x.MarkDeleted);
                if (content != null)
                {
                    content.Title = internalContent.Title;
                    content.DocumentType = internalContent.DocumentType;
                    content.Topic = internalContent.Topic;
                    content.PublicationDate = internalContent.PublicationDate;
                    content.EnactmentDate = internalContent.EnactmentDate;
                    content.Language = internalContent.Language;
                    content.Text = internalContent.Text;
                    content.RelationType = internalContent.RelationType;
                    content.LawName = internalContent.LawName;
                    content.SearchNumber = internalContent.SearchNumber;
                    content.Institution = internalContent.Institution;
                    content.IsOpenInViewer = internalContent.IsOpenInViewer;
                    content.IsUploadedToBackEnd = internalContent.IsUploadedToBackEnd;
                    content.IsFileUploaded = internalContent.IsFileUploaded;
                    content.UploadedFileName = internalContent.UploadedFileName;
                    content.FileLocation = internalContent.FileLocation;
                    content.DateModified = DateTime.Now;
                    content.Version = InternalContentVersion.Version2;
                    ctx.SaveChanges();
                    status = true;
                }
            }
            return status;
        }

        /// <summary>
        /// Updates the internal content upload information.
        /// </summary>
        /// <param name="internalContent">Content of the internal.</param>
        public void UpdateInternalContentUploadInformation(InternalContent internalContent)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var content = ctx.InternalContents.FirstOrDefault(x => x.Id == internalContent.Id && x.CompanyId == internalContent.CompanyId && !x.MarkDeleted);
                if (content != null)
                {
                    if (!string.IsNullOrWhiteSpace(internalContent.DocumentId))
                    {
                        content.DocumentId = internalContent.DocumentId;
                    }
                    content.IsFileUploaded = internalContent.IsFileUploaded;
                    content.UploadedFileName = internalContent.UploadedFileName;
                    content.IsUploadedToBackEnd = internalContent.IsUploadedToBackEnd;
                    content.FileLocation = internalContent.FileLocation;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the internal content document identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        public void UpdateInternalContentDocumentIdentifier(long internalContentId, int companyId, string documentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var content = ctx.InternalContents.FirstOrDefault(x => x.Id == internalContentId && x.CompanyId == companyId && !x.MarkDeleted);
                if (content != null)
                {
                    content.DocumentId = documentId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the document id.
        /// </summary>
        /// <param name="oldDocumentId">The old document identifier.</param>
        /// <param name="newDocumentId">The new document identifier.</param>
        public void UpdateDocumentId(string oldDocumentId, string newDocumentId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var documentData = ctx.InternalContents.Where(x => x.DocumentId == oldDocumentId).ToList();
                if (documentData.Count > 0)
                {
                    foreach (var data in documentData)
                    {
                        data.DocumentId = newDocumentId;
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the specified internal content identifier.
        /// </summary>
        /// <param name="internalContentId">The internal content identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return status of delete operation</returns>
        public bool Delete(long internalContentId, int companyId)
        {
            var isDeleted = false;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var internalContent = ctx.InternalContents.FirstOrDefault(x => x.Id == internalContentId && x.CompanyId == companyId && !x.MarkDeleted);
                if (internalContent != null)
                {
                    internalContent.MarkDeleted = true;
                    internalContent.DateDeleted = DateTime.Now;
                    ctx.SaveChanges();
                    isDeleted = true;
                }
            }
            return isDeleted;
        }

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var internalContents = ctx.InternalContents.Where(x => companyIds.Contains(x.CompanyId)).ToList();
                    foreach (var internalContent in internalContents)
                    {
                        var internalContentAuthors = ctx.InternalContentAuthors.Where(x => x.InternalContentId == internalContent.Id).ToList();
                        if (internalContentAuthors.Count > 0)
                        {
                            ctx.InternalContentAuthors.RemoveRange(internalContentAuthors);
                        }

                        var internalContentLawAreas = ctx.InternalContentLawAreas.Where(x => x.InternalContentId == internalContent.Id).ToList();
                        if (internalContentLawAreas.Count > 0)
                        {
                            ctx.InternalContentLawAreas.RemoveRange(internalContentLawAreas);
                        }

                        var internalContentKeywords = ctx.InternalContentKeywords.Where(x => x.InternalContentId == internalContent.Id).ToList();
                        if (internalContentKeywords.Count > 0)
                        {
                            ctx.InternalContentKeywords.RemoveRange(internalContentKeywords);
                        }

                        ctx.InternalContents.Remove(internalContent);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
