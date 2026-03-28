using LI.BusinessLayer.Search.SimilarCase.Data;

namespace LI.BusinessLayer.Search.SimilarCase
{
    /// <summary>
    /// Interface for the similar case provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISimilarCaseProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the similar cases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Similar case service response
        /// </returns>
        SimilarCaseServiceResponse GetSimilarCases(SimilarCaseServiceRequest request);

        #endregion
    }
}
