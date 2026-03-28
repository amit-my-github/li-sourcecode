using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.Content;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Content;
using System.Collections.Generic;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Content list provider class
    /// </summary>
    /// <seealso cref="LI.BusinessLayer.BusinessBase" />
    /// <seealso cref="LI.BusinessLayer.Content.IContentListProvider" />
    public class ContentListProvider : BusinessBase, IContentListProvider
    {
        #region Member variables

        /// <summary>
        /// The content repository
        /// </summary>
        private readonly IContentRepository _contentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentListProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="contentRepository">The content repository.</param>
        public ContentListProvider(string subSiteCode, IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Text content list response
        /// </returns>
        public TextContentListResponse GetContents(TextContentListRequest requestData)
        {
            TextContentListResponse response = null;
            if (requestData != null)
            {
                var contentData = _contentRepository.GetContents(requestData.StartOffset, ConfigurationParameter.PageSizeForAdminModule, requestData.SubSiteId, requestData.CultureCode);
                if (contentData.HasItem())
                {
                    response = new TextContentListResponse
                    {
                        TextContents = Mapper.Map<List<ContentDTO>, List<TextContent>>(contentData),
                        TotalResult = TotalRecord(requestData.SubSiteId, requestData.CultureCode)
                    };
                }
            }
            return response;
        }

        /// <summary>
        /// Totals the record.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="cultureCode">The culture code.</param>
        /// <returns>
        /// Returns total
        /// </returns>
        private int TotalRecord(int? siteId, string cultureCode)
        {
            return _contentRepository.TotalRecord(siteId, cultureCode);
        }

        #endregion

    }
}
