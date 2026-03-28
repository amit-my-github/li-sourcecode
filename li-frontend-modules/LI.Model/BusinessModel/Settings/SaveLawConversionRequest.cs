namespace LI.Model.BusinessModel.Settings
{
    /// <summary>
    /// Save law conversion request class
    /// </summary>
    public class SaveLawConversionRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveLawConversionRequest"/> class.
        /// </summary>
        public SaveLawConversionRequest()
        {
            FromSearchNumber = string.Empty;
            ToSearchNumber = string.Empty;
            FromLawName = string.Empty;
            FromLabel = string.Empty;
            FromType = string.Empty;
            ToLawName = string.Empty;
            ToLabel = string.Empty;
            ToType = string.Empty;
            Subject = string.Empty;
            Comment = string.Empty;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets from search number.
        /// </summary>
        /// <value>
        /// From search number.
        /// </value>
        public string FromSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets to search number.
        /// </summary>
        /// <value>
        /// To search number.
        /// </value>
        public string ToSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets from label.
        /// </summary>
        /// <value>
        /// From label.
        /// </value>
        public string FromLabel { get; set; }

        /// <summary>
        /// Converts to label.
        /// </summary>
        /// <value>
        /// To label.
        /// </value>
        public string ToLabel { get; set; }

        /// <summary>
        /// Gets or sets the name of from law.
        /// </summary>
        /// <value>
        /// The name of from law.
        /// </value>
        public string FromLawName { get; set; }

        /// <summary>
        /// Converts to law name.
        /// </summary>
        /// <value>
        /// The name of to law.
        /// </value>
        public string ToLawName { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets from type.
        /// </summary>
        /// <value>
        /// From type.
        /// </value>
        public string FromType { get; set; }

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

        #endregion
    }
}