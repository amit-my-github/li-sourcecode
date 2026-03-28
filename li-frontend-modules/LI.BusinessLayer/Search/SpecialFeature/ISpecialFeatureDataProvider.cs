using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature data provider interface.
    /// </summary>
    public interface ISpecialFeatureDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns document special feature URL</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetUrl(SpecialFeatureDataRequest request);

        /// <summary>
        /// Gets the special feature URL.
        /// </summary>
        /// <param name="documentId">The document identifier.</param>
        /// <param name="specialFeatureName">Name of the special feature.</param>
        /// <returns>
        /// Returns document special feature URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        string GetUrl(string documentId, string specialFeatureName);

        /// <summary>
        /// Gets the special feature documents.
        /// </summary>
        /// <param name="request">The special feature option request.</param>
        /// <returns>
        /// Return special feature documents.
        /// </returns>
        ICollection<SolrDocument> GetSpecialFeatureDocuments(SpecialFeatureOptionRequest request);

        #endregion
    }
}