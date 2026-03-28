using LI.SolrClient.Results;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature document information provider interface.
    /// </summary>
    public interface ISpecialFeatureDocumentInformationProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        int CompanyId { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the document information.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>Returns Solr document.</returns>
        SolrDocument GetDocumentInformation(string documentId);

        /// <summary>
        /// Gets the document identifier by law identifier.
        /// </summary>
        /// <param name="lawId">The law identifier.</param>
        /// <returns>Returns document identifier by law identifier.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ByLaw")]
        string GetDocumentIdByLawId(string lawId);

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        #endregion
    }
}