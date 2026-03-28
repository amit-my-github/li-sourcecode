using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.Content;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Content;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// News list provider class
    /// </summary>
    public class NewsListProvider : BusinessBase, INewsListProvider
    {
        #region Member variables

        /// <summary>
        /// The news repository
        /// </summary>
        private readonly INewsRepository _newsRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NewsListProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="newsRepository">The news repository.</param>
        public NewsListProvider(string subSiteCode, INewsRepository newsRepository)
        {
            _newsRepository = newsRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="newsListRequest">The news list request.</param>
        /// <returns>Returns news list response</returns>
        public NewsListResponse GetNews(NewsListRequest newsListRequest)
        {
            if (newsListRequest == null)
            {
                return null;
            }
            ICollection<NewsDTO> newsData = newsListRequest.IsCompanyMode ? _newsRepository.GetCompanyNews(newsListRequest.StartOffset, ConfigurationParameter.PageSizeForAdminModule, Convert.ToInt32(newsListRequest.CompanyId, CultureInfo.InvariantCulture)) : _newsRepository.GetNews(newsListRequest.StartOffset, ConfigurationParameter.PageSizeForAdminModule, newsListRequest.SubSiteId);
            var responseResult = new List<NewsListItem>();
            if (newsData.HasItem())
            {
                responseResult.AddRange(Mapper.Map<List<NewsDTO>, List<NewsListItem>>(newsData.ToList()));
            }
            foreach (var news in responseResult)
            {
                news.IsExpired = NewsManagement.IsNewsExpired(news.DateAdded, news.ExpiryDays);
            }
            var response = new NewsListResponse
            {
                News = responseResult,
                TotalResult = newsListRequest.IsCompanyMode ? _newsRepository.GetTotalCompanyNews(Convert.ToInt32(newsListRequest.CompanyId, CultureInfo.InvariantCulture)) : _newsRepository.GetTotalNews(newsListRequest.SubSiteId)
            };
            return response;
        }

        #endregion

    }
}
