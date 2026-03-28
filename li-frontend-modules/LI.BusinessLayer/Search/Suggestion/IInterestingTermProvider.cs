using LI.Model.BusinessModel.Search.Suggestion;

namespace LI.BusinessLayer.Search.Suggestion
{
    /// <summary>
    /// Interesting term provider class.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IInterestingTermProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the specified intersting term requst.
        /// </summary>
        /// <param name="request">The intersting term requst.</param>
        /// <returns>Rreturns intersting terms as response.</returns>
        InterestingTermResponse GetTerms(InterestingTermRequest request);

        #endregion
    }
}
