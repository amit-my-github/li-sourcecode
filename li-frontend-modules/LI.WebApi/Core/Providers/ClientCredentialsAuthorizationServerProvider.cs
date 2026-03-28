using LI.Core.Common.Constants;
using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Core.Security;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.WebApi.Core.Providers
{
    /// <summary>
    /// Client credentials authorization server provider class
    /// </summary>
    public class ClientCredentialsAuthorizationServerProvider : OAuthAuthorizationServerProvider
    {
        #region Member variables

        /// <summary>
        /// The client authentication
        /// </summary>
        private IClientAuthentication _clientAuthentication;
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets the client authentication service.
        /// </summary>
        /// <value>
        /// The client authentication service.
        /// </value>
        public IClientAuthentication ClientAuthenticationService
        {
            get { return _clientAuthentication ?? ObjectFactory.Container.GetInstance<IClientAuthentication>(); }
            set { _clientAuthentication = value; }
        }
        
        #endregion

        #region Methods

        /// <summary>
        /// Called to determine if an incoming request is treated as an Authorize or Token
        /// endpoint. If Options.AuthorizeEndpointPath or Options.TokenEndpointPath
        /// are assigned values, then handling this event is optional and context.IsAuthorizeEndpoint and context.IsTokenEndpoint
        /// will already be true if the request path matches.
        /// </summary>
        /// <param name="context">The context of the event carries information in and results out.</param>
        /// <returns>
        /// Task to enable asynchronous execution
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public override Task MatchEndpoint(OAuthMatchEndpointContext context)
        {
            if (context.IsTokenEndpoint && string.Equals(context.Request.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
            {
                context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });
                context.OwinContext.Response.Headers.Add("Access-Control-Allow-Credentials", new[] { "true" });
                context.OwinContext.Response.Headers.Add("Access-Control-Allow-Headers", new[] { "access-control-allow-origin, x-subsitecode, Content-Type, Accept, Authorization, x-requested-with" });
                context.OwinContext.Response.Headers.Add("Access-Control-Allow-Methods", new[] { "GET, PUT, POST, DELETE, OPTIONS" });
                context.RequestCompleted();
                return Task.FromResult(0);
            }
            return base.MatchEndpoint(context);
        }

        /// <summary>
        /// Called to validate that the origin of the request is a registered "client_id", and that the correct credentials for that client are
        /// present on the request. If the web application accepts Basic authentication credentials,
        /// context.TryGetBasicCredentials(out clientId, out clientSecret) may be called to acquire those values if present in the request header. If the web
        /// application accepts "client_id" and "client_secret" as form encoded POST parameters,
        /// context.TryGetFormCredentials(out clientId, out clientSecret) may be called to acquire those values if present in the request body.
        /// If context.Validated is not called the request will not proceed further.
        /// </summary>
        /// <param name="context">The context of the event carries information in and results out.</param>
        /// <returns>
        /// Task to enable asynchronous execution
        /// </returns>
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            string clientId;
            string clientSecret;
            if (!context.TryGetFormCredentials(out clientId, out clientSecret))
            {
                context.TryGetBasicCredentials(out clientId, out clientSecret);
            }
            var subSiteCode = SubSiteManager.GetSubSiteCode(context.Request.GetHeader(Headers.SubSiteCode));
            var cultureCode = CultureManager.GetCultureCode(context.Request.GetHeader(Headers.Language));
            var result = await ClientAuthenticationService.Authenticate(clientId, clientSecret, subSiteCode, cultureCode);
            if (result)
            {
                await Task.FromResult(context.Validated());
            }
            else
            {
                var message = TextResourceManager.GetResource(TextResourceKeys.AuthenticationIncorrectClientIdOrSecret, cultureCode);
                context.SetError(ErrorCodes.InvalidClient, message);
                ClientAuthenticationService.Log(EventType.ApiTokenRequestFail, clientId, message, cultureCode);
            }
        }

        /// <summary>
        /// Called when a request to the Token endpoint arrives with a "grant_type" of "client_credentials". This occurs when a registered client
        /// application wishes to acquire an "access_token" to interact with protected resources on it's own behalf, rather than on behalf of an authenticated user.
        /// If the web application supports the client credentials it may assume the context.ClientId has been validated by the ValidateClientAuthentication call.
        /// To issue an access token the context.Validated must be called with a new ticket containing the claims about the client application which should be associated
        /// with the access token. The application should take appropriate measures to ensure that the endpoint isn’t abused by malicious callers.
        /// The default behavior is to reject this grant type.
        /// See also http://tools.ietf.org/html/rfc6749#section-4.4.2
        /// </summary>
        /// <param name="context">The context of the event carries information in and results out.</param>
        /// <returns>
        /// Task to enable asynchronous execution
        /// </returns>
        public override async Task GrantClientCredentials(OAuthGrantClientCredentialsContext context)
        {
            context.OwinContext.Response.Headers.Add("Access-Control-Allow-Origin", new[] { "*" });
            var cultureCode = CultureManager.GetCultureCode(context.Request.GetHeader(Headers.Language));
            if (string.IsNullOrWhiteSpace(context.ClientId))
            {
                context.SetError(ErrorCodes.InvalidGrant, TextResourceManager.GetResource(TextResourceKeys.AuthenticationIncorrectClientIdOrSecret, cultureCode));
                ClientAuthenticationService.Log(EventType.ApiTokenRequestFail, string.Empty, TextResourceManager.GetResource(TextResourceKeys.AuthenticationIncorrectClientIdOrSecret, cultureCode), cultureCode);
                return;
            }
            var subSiteCode = SubSiteManager.GetSubSiteCode(context.Request.GetHeader(Headers.SubSiteCode));
            var user = await ClientAuthenticationService.GetApiUserDetail(context.ClientId, subSiteCode, cultureCode);
            if (user == null)
            {
                context.SetError(ErrorCodes.InvalidGrant, TextResourceManager.GetResource(TextResourceKeys.AuthenticationIncorrectClientIdOrSecret, cultureCode));
                ClientAuthenticationService.Log(EventType.ApiTokenRequestFail, context.ClientId, TextResourceManager.GetResource(TextResourceKeys.AuthenticationIncorrectClientIdOrSecret, cultureCode), cultureCode);
                return;
            }
            if (user.AccessibleSubSites == null || !user.AccessibleSubSites.Contains(subSiteCode))
            {
                context.SetError(ErrorCodes.InvalidRole, TextResourceManager.GetResource(TextResourceKeys.AuthenticationInsufficientSubSiteAccess, cultureCode));
                ClientAuthenticationService.Log(EventType.ApiTokenRequestFail, context.ClientId, TextResourceManager.GetResource(TextResourceKeys.AuthenticationInsufficientSubSiteAccess, cultureCode), cultureCode);
                return;
            }
            
            var identity = ClientAuthenticationService.GetIdentity(user, context.Options.AuthenticationType);
            //create metadata to pass on to refresh token provider
            var props = new AuthenticationProperties(new Dictionary<string, string>
                {
                    { AuthenticationPropertyKeys.ClientId, context.ClientId }
                });

            var ticket = new AuthenticationTicket(identity, props);
            context.Validated(ticket);
            ClientAuthenticationService.Log(EventType.ApiTokenRequestSuccess, context.ClientId, string.Empty, cultureCode);
        }

        #endregion
    }
}