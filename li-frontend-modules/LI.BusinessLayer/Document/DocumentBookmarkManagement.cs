using AutoMapper;
using LI.Core.Extensions;
using LI.Data.Repository.Document;
using LI.Model.BusinessModel.Documents;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document bookmark management class
    /// </summary>
    public class DocumentBookmarkManagement : BusinessBase, IDocumentBookmarkManagement
    {
        #region Member variables

        /// <summary>
        /// The document bookmark repository
        /// </summary>
        private readonly IDocumentBookmarkRepository _documentBookmarkRepository;

        /// <summary>
        /// The document information provider
        /// </summary>
        private readonly IDocumentInformationProvider _documentInformationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentBookmarkManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="documentBookmarkRepository">The document bookmark repository.</param>
        /// <param name="documentInformationProvider">The document information provider.</param>
        public DocumentBookmarkManagement(string subSiteCode, IDocumentBookmarkRepository documentBookmarkRepository, IDocumentInformationProvider documentInformationProvider)
        {
            _documentBookmarkRepository = documentBookmarkRepository;
            _documentInformationProvider = documentInformationProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _documentInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _documentInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Adds the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        public void Add(DocumentBookmark documentBookmark)
        {
            if (documentBookmark != null && documentBookmark.UserId > 0 && documentBookmark.SourceId.HasValue && documentBookmark.SourceId.Value > 0 && documentBookmark.PageNumber > 0)
            {
                var item = Mapper.Map<DocumentBookmark, LI.Data.Entity.DocumentBookmark>(documentBookmark);
                item.CreatedDate = DateTime.Now;
                _documentBookmarkRepository.Add(item);
            }
        }

        /// <summary>
        /// Deletes the specified document bookmark.
        /// </summary>
        /// <param name="documentBookmark">The document bookmark.</param>
        public void Delete(RemoveDocumentBookmark documentBookmark)
        {
            if (documentBookmark != null && documentBookmark.UserId > 0 && documentBookmark.Id > 0)
            {
                _documentBookmarkRepository.Delete(documentBookmark.UserId, documentBookmark.Id);
            }
        }

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceId">The source identifier.</param>
        /// <param name="pageNumber">The page number.</param>
        public void Delete(int userId, int sourceId, int pageNumber)
        {
            if (userId > 0 && pageNumber > 0 && sourceId > 0)
            {
                _documentBookmarkRepository.Delete(userId, sourceId, pageNumber);
            }
        }

        /// <summary>
        /// Updates the name of the bookmark.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="name">The name.</param>
        public void UpdateBookmarkName(long id, string name)
        {
            if (id > 0)
            {
                _documentBookmarkRepository.UpdateBookmarkName(id, name);
            }
        }

        /// <summary>
        /// Gets the document bookmarks.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the document bookmarks.
        /// </returns>
        public ICollection<DocumentBookmark> GetDocumentBookmarks(int userId, string source)
        {
            var documentBookmarks = new List<DocumentBookmark>();
            if (userId > 0 && !string.IsNullOrWhiteSpace(source))
            {
                var sourceId = _documentInformationProvider.GetSourceIdBySource(source);
                if (sourceId.HasValue && sourceId.Value > 0)
                {
                    var digibiebExternalBookmarks = _documentBookmarkRepository.GetDocumentBookmarks(userId, sourceId.Value);
                    if (digibiebExternalBookmarks.HasItem())
                    {
                        documentBookmarks = Mapper.Map<ICollection<LI.Data.Entity.DocumentBookmark>, ICollection<DocumentBookmark>>(digibiebExternalBookmarks).ToList();
                    }
                }
            }
            return documentBookmarks;
        }

        #endregion
    }
}
