using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso authentication manager class
    /// </summary>
    public class PublisherSsoAuthenticationManager : BusinessBase, IPublisherSsoAuthenticationManager
    {
        #region Member variables

        /// <summary>
        /// The publisher sso authentication unit of work
        /// </summary>
        private readonly IPublisherSsoAuthenticationUnitOfWork _publisherSsoAuthenticationUnitOfWork;

        /// <summary>
        /// The custom cache client
        /// </summary>
        private readonly ICustomCacheClient _customCacheClient;

        /// <summary>
        /// The publisher sso cache
        /// </summary>
        private readonly IPublisherSsoCache _publisherSsoCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoAuthenticationManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publisherSsoAuthenticationUnitOfWork">The publisher sso authentication unit of work.</param>
        /// <param name="customCacheClient">The custom cache client.</param>
        /// <param name="publisherSsoCache">The publisher sso cache.</param>
        public PublisherSsoAuthenticationManager(string subSiteCode, IPublisherSsoAuthenticationUnitOfWork publisherSsoAuthenticationUnitOfWork, ICustomCacheClient customCacheClient, IPublisherSsoCache publisherSsoCache)
        {
            _publisherSsoAuthenticationUnitOfWork = publisherSsoAuthenticationUnitOfWork;
            _customCacheClient = customCacheClient;
            _publisherSsoCache = publisherSsoCache;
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
            _publisherSsoCache.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _publisherSsoCache.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Authenticates the specified authenticate publisher sso request.
        /// </summary>
        /// <param name="authenticatePublisherSsoRequest">The authenticate publisher sso request.</param>
        /// <returns>
        /// Returns Authenticate publisher sso response
        /// </returns>
        public AuthenticatePublisherSsoResponse Authenticate(AuthenticatePublisherSsoRequest authenticatePublisherSsoRequest)
        {
            if (authenticatePublisherSsoRequest != null)
            {
                _publisherSsoAuthenticationUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                var authenticatePublisherSsoResponse = new AuthenticatePublisherSsoResponse();
                var publisherSsoCaches = _publisherSsoCache.GetPublisherSsoInformationCache();
                if (publisherSsoCaches != null && publisherSsoCaches.Count > 0)
                {
                    authenticatePublisherSsoResponse.AgentConfigFilePath = publisherSsoCaches.Where(x => x.ID == authenticatePublisherSsoRequest.SsoId).Select(x => x.AgentConfigFilePath).FirstOrDefault();
                }

                DataRow[] dataRowSamlData;
                var companySamlData = _publisherSsoAuthenticationUnitOfWork.CompanySsoSamlDataRepository.GetSamlData(authenticatePublisherSsoRequest.SsoId, authenticatePublisherSsoRequest.UserId);
                if (companySamlData != null && companySamlData.Tables.Count > 0 && companySamlData.Tables[0].Rows.Count > 0)
                {
                    dataRowSamlData = companySamlData.Tables[0].Select().ToArray();
                }
                else
                {
                    var defaultSamlData = _customCacheClient.GetItem<DataSet>(CustomCacheKeys.DefaultSamlData);
                    if (defaultSamlData == null)
                    {
                        defaultSamlData = _publisherSsoAuthenticationUnitOfWork.SsoSamlDataRepository.GetSamlData();
                        _customCacheClient.Put(CustomCacheKeys.DefaultSamlData, defaultSamlData, DateTime.Now.AddHours(8));
                    }

                    dataRowSamlData = defaultSamlData.Tables[0].Select(string.Format(CultureInfo.InvariantCulture, "SSOID = {0}", authenticatePublisherSsoRequest.SsoId)).ToArray();
                }

                var userEmail = string.Empty;
                var companyId = 0;
                var companyData = _publisherSsoAuthenticationUnitOfWork.AppUserRepository.GetUserWithSso(authenticatePublisherSsoRequest.UserId);
                if (companyData != null)
                {
                    companyId = companyData.CompID;
                    userEmail = companyData.UseAlternativeUserIdentification ? !string.IsNullOrWhiteSpace(companyData.Email) && companyData.IsEmailVerified.HasValue ? companyData.Email : companyData.AlternativeUserID : companyData.Email;
                }

                var userData = new Dictionary<string, string>();
                if (dataRowSamlData.HasItem() && companyId > 0)
                {
                    foreach (DataRow dataRow in dataRowSamlData)
                    {
                        var key = dataRow.Field<string>("ParamName");
                        if (userData.ContainsKey(key))
                        {
                            userData[key] = ParseSamlData(dataRow.Field<string>("ParamValue"), authenticatePublisherSsoRequest.UserId, companyId, authenticatePublisherSsoRequest.SsoId, userEmail);
                        }
                        else
                        {
                            userData.Add(key, ParseSamlData(dataRow.Field<string>("ParamValue"), authenticatePublisherSsoRequest.UserId, companyId, authenticatePublisherSsoRequest.SsoId, userEmail));
                        }
                    }
                }

                authenticatePublisherSsoResponse.UserInfo.AddRange(userData);
                return authenticatePublisherSsoResponse;
            }

            return null;
        }

        /// <summary>
        /// Expires the publisher sso saml cache.
        /// </summary>
        public void ExpirePublisherSsoSamlCache()
        {
            _customCacheClient.SetExpired(CustomCacheKeys.DefaultSamlData);
        }

        /// <summary>
        /// Parses the saml data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <param name="userEmailAddress">The user email address.</param>
        /// <returns>
        /// Returns user info
        /// </returns>
        private string ParseSamlData(string data, int userId, int companyId, long ssoId, string userEmailAddress)
        {
            StringBuilder returnValue = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(data))
            {
                data = data.Trim();
                var matchedValues = Regex.Matches(data, SamlData.SingleValueRegexPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                if (matchedValues.Count > 0)
                {
                    foreach (Match matchValue in matchedValues)
                    {
                        var dataFormat = matchValue.Value.Trim();
                        if (string.Equals(dataFormat, SamlData.UserGuid, StringComparison.OrdinalIgnoreCase))
                        {
                            // Pass User's GUID
                            var userGuid = _publisherSsoAuthenticationUnitOfWork.AppUserRepository.GetUserGuid(userId);
                            if (!string.IsNullOrWhiteSpace(userGuid))
                            {
                                //GUID exists in DB
                                returnValue.Append(userGuid);
                            }
                            else
                            {
                                //GUID doesn't exist in DB -> Create new one, and update in DB
                                userGuid = Guid.NewGuid().ToString();
                                _publisherSsoAuthenticationUnitOfWork.AppUserRepository.UpdateUserGuid(userId, userGuid);
                                returnValue.Append(userGuid);
                            }
                        }
                        else if (string.Equals(dataFormat, SamlData.UserEmailDomain, StringComparison.OrdinalIgnoreCase))
                        {
                            //Pass User's email domain
                            if (!string.IsNullOrWhiteSpace(userEmailAddress) && userEmailAddress.IndexOf("@", StringComparison.Ordinal) != -1)
                            {
                                var localPart = userEmailAddress.Substring(0, userEmailAddress.IndexOf("@", StringComparison.Ordinal));
                                var domainPart = userEmailAddress.Replace(localPart + "@", string.Empty);
                                returnValue.Append(domainPart);
                            }
                        }
                        else if (string.Equals(dataFormat, SamlData.CompanySsoId, StringComparison.OrdinalIgnoreCase))
                        {
                            var sessionRequestVariable = _publisherSsoAuthenticationUnitOfWork.CompanySsoRepository.GetSessionRequestVariable(companyId, ssoId);
                            if (!string.IsNullOrWhiteSpace(sessionRequestVariable))
                            {
                                returnValue.Append(sessionRequestVariable);
                            }
                        }
                        else if (Regex.IsMatch(dataFormat, SamlData.DbFieldRegexPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                        {
                            //Pass DB Field's value
                            var match = Regex.Match(dataFormat, SamlData.DbFieldRegexPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                            if (match.Groups.Count > 0)
                            {
                                var tableName = match.Groups["TableName"].Value;
                                var fieldName = match.Groups["FieldName"].Value;
                                returnValue.Append(_publisherSsoAuthenticationUnitOfWork.AppUserRepository.GetUserDataDynamic(userId, tableName, fieldName));
                            }
                        }
                        else if (Regex.IsMatch(dataFormat, SamlData.LiteralRegexPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)))
                        {
                            //Pass literal value
                            var match = Regex.Match(dataFormat, SamlData.LiteralRegexPattern, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                            if (match.Groups.Count > 0)
                            {
                                returnValue.Append(match.Groups["LiteralValue"].Value);
                            }
                        }
                    }
                }
                else
                {
                    //No matches, based on agreed format {xxx} .. Pass input as is
                    returnValue.Append(data);
                }
            }
            return returnValue.ToString();
        }

        #endregion
    }

}
