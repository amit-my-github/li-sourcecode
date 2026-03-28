using LI.Model.BusinessModel.SearchV2;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Alternative publication provider interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlternativePublicationProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the excluded document identifier.
        /// </summary>
        /// <value>
        /// The excluded document identifier.
        /// </value>
        string ExcludedDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the search number query.
        /// </summary>
        /// <value>
        /// The search number query.
        /// </value>
        string SearchNumberQuery { get; set; }
        
        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <returns>Returns alternative publications.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        AlternativePublicationResponse GetPublications();

        #endregion
    }
}