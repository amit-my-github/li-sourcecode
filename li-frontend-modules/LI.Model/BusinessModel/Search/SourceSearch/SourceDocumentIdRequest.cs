namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source document mapping request class
    /// </summary>
    public class SourceDocumentIdRequest
    {
        #region Properties

        /// <summary>
        /// The source identifier
        /// </summary>
        public int SourceId { get; set; }

        /// <summary>
        /// The user identifier
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// The company identifier
        /// </summary>
        public int CompanyId { get; set; }

        #endregion
    }
}
