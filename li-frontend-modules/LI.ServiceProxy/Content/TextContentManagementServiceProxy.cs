using LI.Model.BusinessModel.Content;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Text content proxy class for web-text
    /// </summary>
    public class TextContentManagementServiceProxy : ServiceProxyBase, ITextContentManagementServiceProxy
    {
        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="TextContentManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public TextContentManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Content/TextContentManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the contents.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns content list
        /// </returns>
        public TextContentListResponse GetContents(TextContentListRequest requestData)
        {
            return MakeRequest<TextContentListResponse, TextContentListRequest>("GetContents", ServiceRequestType.Post, requestData);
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
            return MakeRequest<string, TextContent>("Save", ServiceRequestType.Post, textContent);
        }

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Text content
        /// </returns>
        public TextContent GetContent(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<TextContent>("GetContent", queryParam);
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public string Delete(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("Delete", queryParam);
        }

        #endregion

    }
}
