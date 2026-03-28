using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Content;
using LI.Model.BusinessModel.Content;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Content management class
    /// </summary>
    public class ContentManagement : BusinessBase, IContentManagement
    {
        #region Member variables

        /// <summary>
        /// The content repository
        /// </summary>
        private readonly IContentRepository _contentRepository;

        /// <summary>
        /// The log
        /// </summary>
        private readonly Logging.ILogger _log;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;
        
        /// <summary>
        /// The content cache
        /// </summary>
        private readonly IContentCache _contentCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="contentRepository">The content repository.</param>
        /// <param name="log">The log.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="contentCache">The content cache.</param>
        public ContentManagement(string subSiteCode, IContentRepository contentRepository, Logging.ILogger log, ISubSiteInformation subSiteInformation, IContentCache contentCache)
        {
            _contentRepository = contentRepository;
            _log = log;
            _subSiteInformation = subSiteInformation;
            _contentCache = contentCache;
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
            _log.SubSiteCode = subSiteCode;
            _contentCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _contentCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified text content.
        /// </summary>
        /// <param name="textContent">Content of the text.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public string Save(TextContent textContent)
        {
            var content = Mapper.Map<TextContent, LI.Data.Entity.Content>(textContent);
            if (textContent == null)
            {
                return ResponseStatus.NotFound;
            }
            if (IsContentExist(content))
            {
                return ResponseStatus.Duplicate;
            }
            _contentRepository.Save(content);
            _contentCache.Expire();
            SetLogContent(textContent);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns the content
        /// </returns>
        public TextContent GetContent(int id)
        {
            var contentData = _contentRepository.GetContent(id);
            return Mapper.Map<ContentDTO, TextContent>(contentData);
        }

        /// <summary>
        /// Deletes the specified content identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public string Delete(int id)
        {
            var status = _contentRepository.Delete(id);
            if (status)
            {
                _contentCache.Expire();
                return ResponseStatus.Success;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Determines whether the specified text content is exist.
        /// </summary>
        /// <param name="textContent">Content of the text.</param>
        /// <returns>Returns true if exists; otherwise false.</returns>
        private bool IsContentExist(LI.Data.Entity.Content textContent)
        {
            return _contentRepository.IsContentExist(textContent);
        }

        /// <summary>
        /// Set the application log of content.
        /// </summary>
        /// <param name="textContent">Content of the text.</param>
        private void SetLogContent(TextContent textContent)
        {
            var applicationUsageLogData = new ApplicationUsageLog
                {
                    EventId = textContent.Id.HasValue ? EventType.ContentEdited : EventType.ContentCreated,
                    ChangesMade = GetChangeModeContent(textContent),
                    UserId = textContent.UserId,
                    ChangesMadeByUserId = textContent.UserId,
                    Timestamp = DateTime.Now,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
                };
            _log.LogApplicationUsage(applicationUsageLogData);

        }

        /// <summary>
        /// Set the change log of content.
        /// </summary>
        /// <param name="textContent">Content of the text.</param>
        private static string GetChangeModeContent(TextContent textContent)
        {
            return textContent.Id.HasValue ? string.Format(CultureInfo.InvariantCulture, "{0} {1}", "Website text content edited =", textContent.Name) : string.Format(CultureInfo.InvariantCulture, "{0} {1}", "New Website text content Created =", textContent.Name);

        }

        #endregion

    }
}
