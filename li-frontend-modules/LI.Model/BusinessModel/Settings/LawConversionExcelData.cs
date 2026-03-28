namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Law conversion excel data class
    /// </summary>
    public class LawConversionExcelData
    {
        #region Properties

        /// <summary>
        /// Gets or sets from search number.
        /// </summary>
        /// <value>
        /// From search number.
        /// </value>
        public string FromSearchNumber { get; set; }

        /// <summary>
        /// Converts to search number.
        /// </summary>
        /// <value>
        /// To search number.
        /// </value>
        public string ToSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of from law.
        /// </summary>
        /// <value>
        /// The name of from law.
        /// </value>
        public string FromLawName { get; set; }

        /// <summary>
        /// Gets or sets from label.
        /// </summary>
        /// <value>
        /// From label.
        /// </value>
        public string FromLabel { get; set; }

        /// <summary>
        /// Gets or sets from type.
        /// </summary>
        /// <value>
        /// From type.
        /// </value>
        public string FromType { get; set; }

        /// <summary>
        /// Converts to law name.
        /// </summary>
        /// <value>
        /// The name of to law.
        /// </value>
        public string ToLawName { get; set; }

        /// <summary>
        /// Converts to label.
        /// </summary>
        /// <value>
        /// To label.
        /// </value>
        public string ToLabel { get; set; }

        /// <summary>
        /// Converts to type.
        /// </summary>
        /// <value>
        /// To type.
        /// </value>
        public string ToType { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        /// <value>
        /// The comment.
        /// </value>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        #endregion
    }
}