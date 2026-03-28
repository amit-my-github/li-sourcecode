using LI.Model.BusinessModel.Search.Suggestion;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Term suggestion service proxy interface.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface ITermSuggestionServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the interesting term.
        /// </summary>
        /// <param name="interestingTermRequest">The interesting term request.</param>
        /// <returns>
        /// Returns intersting term response.
        /// </returns>
        InterestingTermResponse GetInterestingTerm(InterestingTermRequest interestingTermRequest);

        #endregion
    }
}
