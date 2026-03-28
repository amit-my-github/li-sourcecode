using LI.Model.BusinessModel.Search.SpecialFeature;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// interface for parliament summary provider
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IParliamentSummaryProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the parliament summary.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Parliament summary response
        /// </returns>
        ParliamentSummaryResponse GetParliamentSummary(ParliamentSummaryRequest request);

        #endregion
    }
}
