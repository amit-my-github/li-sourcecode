namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Law conversion import entry class
    /// </summary>
    public class LawConversionImportEntry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionImportEntry"/> class.
        /// </summary>
        public LawConversionImportEntry()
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
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [Newtonsoft.Json.JsonProperty("id", DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Ignore)]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets from search number.
        /// </summary>
        /// <value>
        /// From search number.
        /// </value>
        [Newtonsoft.Json.JsonProperty("fromSearchNumber")]
        public string FromSearchNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of from law.
        /// </summary>
        /// <value>
        /// The name of from law.
        /// </value>
        [Newtonsoft.Json.JsonProperty("fromLawName")]
        public string FromLawName { get; set; }

        /// <summary>
        /// Gets or sets from label.
        /// </summary>
        /// <value>
        /// From label.
        /// </value>
        [Newtonsoft.Json.JsonProperty("fromLabel")]
        public string FromLabel { get; set; }

        /// <summary>
        /// Gets or sets from type.
        /// </summary>
        /// <value>
        /// From type.
        /// </value>
        [Newtonsoft.Json.JsonProperty("fromType")]
        public string FromType { get; set; }

        /// <summary>
        /// Converts to search number.
        /// </summary>
        /// <value>
        /// To search number.
        /// </value>
        [Newtonsoft.Json.JsonProperty("toSearchNumber")]
        public string ToSearchNumber { get; set; }

        /// <summary>
        /// Converts to law name.
        /// </summary>
        /// <value>
        /// The name of to law.
        /// </value>
        [Newtonsoft.Json.JsonProperty("toLawName")]
        public string ToLawName { get; set; }

        /// <summary>
        /// Converts to label.
        /// </summary>
        /// <value>
        /// To label.
        /// </value>
        [Newtonsoft.Json.JsonProperty("toLabel")]
        public string ToLabel { get; set; }

        /// <summary>
        /// Converts to type.
        /// </summary>
        /// <value>
        /// To type.
        /// </value>
        [Newtonsoft.Json.JsonProperty("toType")]
        public string ToType { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        [Newtonsoft.Json.JsonProperty("subject")]
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        /// <value>
        /// The comment.
        /// </value>
        [Newtonsoft.Json.JsonProperty("comment")]
        public string Comment { get; set; }

        #endregion
    }
}
