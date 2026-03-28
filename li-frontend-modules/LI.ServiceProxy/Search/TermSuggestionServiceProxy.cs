using LI.Model.BusinessModel.Search.Suggestion;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Term suggestion service proxy class.
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="ITermSuggestionServiceProxy" />
    public class TermSuggestionServiceProxy : ServiceProxyBase,ITermSuggestionServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TermSuggestionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public TermSuggestionServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/TermSuggestion/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the interesting term.
        /// </summary>
        /// <param name="interestingTermRequest">The interesting term request.</param>
        /// <returns>
        /// Returns intersting term response.
        /// </returns>
        public InterestingTermResponse GetInterestingTerm(InterestingTermRequest interestingTermRequest)
        {
            return MakeRequest<InterestingTermResponse, InterestingTermRequest>("GetInterestingTerm", ServiceRequestType.Post, interestingTermRequest);
        }

        #endregion
    }
}
