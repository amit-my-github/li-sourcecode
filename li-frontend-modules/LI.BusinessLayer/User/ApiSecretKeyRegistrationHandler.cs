using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Api secret key registration handler class.
    /// </summary>
    public class ApiSecretKeyRegistrationHandler : BusinessBase, IApiSecretKeyRegistrationHandler
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;
        
        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiSecretKeyRegistrationHandler" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public ApiSecretKeyRegistrationHandler(string subSiteCode, IAppUserRepository appUserRepository, IAuthorizer authorizer, ILogger logger, ISubSiteInformation subSiteInformation)
        {
            _appUserRepository = appUserRepository;
            _authorizer = authorizer;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _authorizer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _authorizer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the API key.
        /// </summary>
        /// <param name="apiKeyRequest">The API key request.</param>
        /// <returns>
        /// Generate api secret key and return api key response.
        /// </returns>
        public ApiKeyResponse GenerateApiKey(ApiKeyRequest apiKeyRequest)
        {
            string apiSecretKey = string.Empty;
            if (apiKeyRequest == null)
            {
                return new ApiKeyResponse { Status = ResponseStatus.NoAccess, ApiKey = apiSecretKey };
            }
            if (apiKeyRequest.LoggedInUserId.HasValue && !_authorizer.AuthorizeEditUserAccess(apiKeyRequest.LoggedInUserId.Value, new List<int> {apiKeyRequest.UserId}))
            {
                return new ApiKeyResponse {Status = ResponseStatus.NoAccess, ApiKey = apiSecretKey};
            }
            apiSecretKey = GetApiSecretKey();
            var hashedApiKey = CryptoServiceProvider.CreatePbkdf2Hash(apiSecretKey);
            while (IsApiSecretKeyExist(hashedApiKey))
            {
                apiSecretKey = GetApiSecretKey();
                hashedApiKey = CryptoServiceProvider.CreatePbkdf2Hash(apiSecretKey);
            }
            _appUserRepository.UpdateApiSecretKey(apiKeyRequest.UserId, hashedApiKey);
            SecurityLog(apiKeyRequest.UserId, apiKeyRequest.LoggedInUserId);
            return new ApiKeyResponse { Status = ResponseStatus.Success, ApiKey = apiSecretKey };
        }

        /// <summary>
        /// Determines whether is API secret key exist the specified API secret key.
        /// </summary>
        /// <param name="apiSecretKey">The API secret key.</param>
        /// <returns>Return true if api secret key exist else return false.</returns>
        private bool IsApiSecretKeyExist(string apiSecretKey)
        {
            return _appUserRepository.IsApiSecretKeyExist(apiSecretKey);
        }

        /// <summary>
        /// Gets the API secret key.
        /// </summary>
        /// <returns>Generate api secret key and return key value.</returns>
        private static string GetApiSecretKey()
        {
            return Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Security log.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="generatedBy">The generated by.</param>
        private void SecurityLog(int userId, int? generatedBy)
        {
            var log = new SecurityLog
            {
                EventId = EventType.ApiKeyGenerated,
                UserId = userId,
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
            };
            if (generatedBy.HasValue && generatedBy.Value > 0)
            {
                log.Remark = "[GeneratedBy]: " + generatedBy.Value.ToString(CultureInfo.InvariantCulture);
            }
            _logger.LogSecurity(log);
        }

        #endregion

    }
}
