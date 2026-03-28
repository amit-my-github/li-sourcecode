using LI.Model.BusinessModel.Content;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the news list provider.
    /// </summary>
    public interface INewsListProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the news.
        /// </summary>
        /// <param name="newsListRequest">The news list request.</param>
        /// <returns>Returns news list response.</returns>
        NewsListResponse GetNews(NewsListRequest newsListRequest);

        #endregion

    }
}
