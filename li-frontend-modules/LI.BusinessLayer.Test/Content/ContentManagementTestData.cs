using LI.Data.Entity.DTO;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Suggestions test data class
    /// </summary>
    public static class ContentManagementTestData
    {
        #region Properties

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        public static ContentDTO Content
        {
            get
            {
                return new ContentDTO
                {
                    ID = 1, Description= "Test", Content1= "Text content1", Name= "Content1", SiteID= 3
                };
            }
        }

        /// <summary>
        /// Gets the empty content.
        /// </summary>
        /// <value>
        /// The empty content.
        /// </value>
        public static ContentDTO EmptyContent
        {
            get { return null; }
        }

        #endregion
    }
}
