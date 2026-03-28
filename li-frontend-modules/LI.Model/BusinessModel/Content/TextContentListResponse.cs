using System.Collections.Generic;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// TextContent list response class
    /// </summary>
    public class TextContentListResponse
    {
        /// <summary>
        /// Gets or sets the text contents.
        /// </summary>
        /// <value>
        /// The text contents.
        /// </value>
        public List<TextContent> TextContents { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

    }
}
