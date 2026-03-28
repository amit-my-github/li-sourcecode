using System.Collections.Generic;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// News list response class 
    /// </summary>
    public class NewsListResponse
    {

        /// <summary>
        /// Gets or sets the news.
        /// </summary>
        /// <value>
        /// The news.
        /// </value>
        public List<NewsListItem> News { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

    }
}
