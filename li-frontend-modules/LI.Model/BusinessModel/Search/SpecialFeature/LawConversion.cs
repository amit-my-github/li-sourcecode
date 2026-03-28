namespace LI.Model.BusinessModel.Search.SpecialFeature
{
    /// <summary>
    /// Law conversion class
    /// </summary>
    public class LawConversion
    {
        #region Properties

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets from label.
        /// </summary>
        /// <value>
        /// From label.
        /// </value>
        public string FromLabel { get; set; }

        /// <summary>
        /// Gets or sets from URL.
        /// </summary>
        /// <value>
        /// From URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string FromUrl { get; set; }

        /// <summary>
        /// Converts to label.
        /// </summary>
        /// <value>
        /// To label.
        /// </value>
        public string ToLabel { get; set; }

        /// <summary>
        /// Converts to url.
        /// </summary>
        /// <value>
        /// To URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string ToUrl { get; set; }

        /// <summary>
        /// Gets or sets the article AMVB.
        /// </summary>
        /// <value>
        /// The article AMVB.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Mvb")]
        public string ArticleAMvb { get; set; }

        /// <summary>
        /// Gets or sets the comment.
        /// </summary>
        /// <value>
        /// The comment.
        /// </value>
        public string Comment { get; set; }

        /// <summary>
        /// Gets or sets the creation date.
        /// </summary>
        /// <value>
        /// The creation date.
        /// </value>
        public string CreationDate { get; set; }

        #endregion
    }
}
