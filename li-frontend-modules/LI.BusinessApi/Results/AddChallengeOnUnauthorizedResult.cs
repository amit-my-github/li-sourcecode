using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace LI.BusinessApi.Results
{
    /// <summary>
    /// Add challenge on unauthorized result class
    /// </summary>
    public class AddChallengeOnUnauthorizedResult : IHttpActionResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddChallengeOnUnauthorizedResult"/> class.
        /// </summary>
        /// <param name="challenge">The challenge.</param>
        /// <param name="innerResult">The inner result.</param>
        public AddChallengeOnUnauthorizedResult(AuthenticationHeaderValue challenge, IHttpActionResult innerResult)
        {
            Challenge = challenge;
            InnerResult = innerResult;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the challenge.
        /// </summary>
        /// <value>
        /// The challenge.
        /// </value>
        public AuthenticationHeaderValue Challenge { get; private set; }

        /// <summary>
        /// Gets the inner result.
        /// </summary>
        /// <value>
        /// The inner result.
        /// </value>
        public IHttpActionResult InnerResult { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Creates an <see cref="T:System.Net.Http.HttpResponseMessage" /> asynchronously.
        /// </summary>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that, when completed, contains the <see cref="T:System.Net.Http.HttpResponseMessage" />.
        /// </returns>
        public async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            var response = await InnerResult.ExecuteAsync(cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized && response.Headers.WwwAuthenticate.All(h => h.Scheme != Challenge.Scheme))
            {
                // Only add one challenge per authentication scheme.
                response.Headers.WwwAuthenticate.Add(Challenge);
            }
            return response;
        }

        #endregion
    }
}
