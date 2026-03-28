using LI.BusinessApi.Results;
using System;
using System.Net.Http.Headers;
using System.Web.Http.Filters;

namespace LI.BusinessApi.Filters
{
    /// <summary>
    /// HTTP authentication challenge context extensions class
    /// </summary>
    public static class HttpAuthenticationChallengeContextExtensions
    {
        #region Methods

        /// <summary>
        /// Add challenges.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="scheme">The scheme.</param>
        public static void ChallengeWith(this HttpAuthenticationChallengeContext context, string scheme)
        {
            ChallengeWith(context, new AuthenticationHeaderValue(scheme));
        }

        /// <summary>
        /// Add challenges.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="scheme">The scheme.</param>
        /// <param name="parameter">The parameter.</param>
        public static void ChallengeWith(this HttpAuthenticationChallengeContext context, string scheme, string parameter)
        {
            ChallengeWith(context, new AuthenticationHeaderValue(scheme, parameter));
        }

        /// <summary>
        /// Add challenges.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="challenge">The challenge.</param>
        /// <exception cref="System.ArgumentNullException">context</exception>
        public static void ChallengeWith(this HttpAuthenticationChallengeContext context, AuthenticationHeaderValue challenge)
        {
            if (context == null)
            {
                throw new ArgumentNullException("context");
            }
            context.Result = new AddChallengeOnUnauthorizedResult(challenge, context.Result);
        }

        #endregion
    }
}
