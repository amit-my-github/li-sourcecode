using LI.Core.Common.Constants;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace LI.BusinessApi.Filters
{
    /// <summary>
    /// Identity basic authentication attribute class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class IdentityBasicAuthenticationAttribute : BasicAuthenticationAttribute
    {
        #region Methods

        /// <summary>
        /// Authenticates the request.
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="password">The password.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>
        /// Returns Task
        /// </returns>
        protected override async Task<IPrincipal> AuthenticateAsync(string userName, string password, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!(string.Equals(userName, BusinessApiCredential.UserName, StringComparison.Ordinal) && string.Equals(password, BusinessApiCredential.Password, StringComparison.Ordinal)))
            {
                return null;
            }

            //Create a ClaimsIdentity with all the claims for this user.
            var nameClaim = new Claim(ClaimTypes.Name, userName);
            var claims = new List<Claim> { nameClaim };

            //Important to set the identity this way, otherwise IsAuthenticated will be false see: http://leastprivilege.com/2012/09/24/claimsidentity-isauthenticated-and-authenticationtype-in-net-4-5/
            var identity = new ClaimsIdentity(claims, AuthenticationTypes.Basic);
            var principal = new ClaimsPrincipal(identity);
            return await Task.FromResult(principal);
        }

        #endregion
    }
}
