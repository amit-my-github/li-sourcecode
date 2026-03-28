namespace LI.Model.BusinessModel.Search.SpecialFeature
{
    /// <summary>
    /// Parliament summary response class
    /// </summary>
    public class ParliamentSummaryResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document title.
        /// </summary>
        /// <value>
        /// The document title.
        /// </value>
        public string DocumentTitle { get; set; }

        /// <summary>
        /// Gets or sets the synonyms.
        /// </summary>
        /// <value>
        /// The synonyms.
        /// </value>
        public string Synonyms { get; set; }

        /// <summary>
        /// Gets or sets the law identifier.
        /// </summary>
        /// <value>
        /// The law identifier.
        /// </value>
        public string LawId { get; set; }

        /// <summary>
        /// Gets or sets the issuing institution.
        /// </summary>
        /// <value>
        /// The issuing institution.
        /// </value>
        public string IssuingInstitution { get; set; } 

        #endregion
    }
}
