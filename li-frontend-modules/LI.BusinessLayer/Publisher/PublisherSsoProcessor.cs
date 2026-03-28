using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Sso;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Core.Security.Cryptography;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Publisher;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso processor class
    /// </summary>
    public class PublisherSsoProcessor : BusinessBase, IPublisherSsoProcessor
    {
        #region Member variables

        /// <summary>
        /// The publisher sso cache
        /// </summary>
        private readonly IPublisherSsoCache _publisherSsoCache;

        /// <summary>
        /// The company sso detail repository
        /// </summary>
        private readonly ICompanySsoRepository _companySsoRepository;

        /// <summary>
        /// The publisher sso token generator
        /// </summary>
        private readonly IPublisherSsoTokenGenerator _publisherSsoTokenGenerator;

        /// <summary>
        /// The feature access provider
        /// </summary>
        private readonly IFeatureAccessProvider _featureAccessProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoProcessor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publisherSsoCache">The publisher sso cache.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        /// <param name="publisherSsoTokenGenerator">The aes256Cbc tokenGenerator.</param>
        /// <param name="featureAccessProvider">The feature access provider.</param>
        public PublisherSsoProcessor(string subSiteCode, IPublisherSsoCache publisherSsoCache, ICompanySsoRepository companySsoRepository, IPublisherSsoTokenGenerator publisherSsoTokenGenerator, IFeatureAccessProvider featureAccessProvider)
        {
            _publisherSsoCache = publisherSsoCache;
            _publisherSsoTokenGenerator = publisherSsoTokenGenerator;
            _companySsoRepository = companySsoRepository;
            _featureAccessProvider = featureAccessProvider;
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
            _publisherSsoTokenGenerator.SubSiteCode = subSiteCode;
            _featureAccessProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _publisherSsoCache.UiCultureCode = uiCultureCode;
            _publisherSsoTokenGenerator.UiCultureCode = uiCultureCode;
            _featureAccessProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Apply the publisher sso.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return publisher SSO response</returns>
        public PublisherSsoProcessResponse ApplySso(PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse();
            var publisherSsoDetail = GetPublisherSsoInformation(request.DocumentUrl);
            if (publisherSsoDetail != null && !string.IsNullOrWhiteSpace(publisherSsoDetail.Protocol))
            {
                var companySsoDetail = _companySsoRepository.GetSsoDetails(request.CompanyId, publisherSsoDetail.Id ?? 0);
                if (companySsoDetail != null)
                {
                    var protocol = publisherSsoDetail.Protocol.Trim();
                    if (string.Equals(protocol, PublisherSsoRequestProtocol.Soap, StringComparison.OrdinalIgnoreCase))
                    {
                        response = SoapProtocolProcess(publisherSsoDetail, companySsoDetail, request);
                    }
                    else if (string.Equals(protocol, PublisherSsoRequestProtocol.HttpGet, StringComparison.OrdinalIgnoreCase) || string.Equals(publisherSsoDetail.Protocol.Trim(), PublisherSsoRequestProtocol.HttpPost, StringComparison.OrdinalIgnoreCase))
                    {
                        response = HttpProtocolProcess(publisherSsoDetail, companySsoDetail, request);
                    }
                    else if (string.Equals(protocol, PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, StringComparison.OrdinalIgnoreCase) || string.Equals(protocol, PublisherSsoRequestProtocol.OAuthPasswordGrantBju, StringComparison.OrdinalIgnoreCase))
                    {
                        response = OAuthPasswordGrantProtocolProcess(publisherSsoDetail, companySsoDetail, request);
                    }
                    else if (string.Equals(protocol, PublisherSsoRequestProtocol.OAuthClientCredential, StringComparison.OrdinalIgnoreCase))
                    {
                        response = OAuthClientCredentialProtocolProcess(publisherSsoDetail, request);
                    }
                    else if (string.Equals(protocol, PublisherSsoRequestProtocol.Saml, StringComparison.OrdinalIgnoreCase))
                    {
                        response = SamlProtocolProcess(publisherSsoDetail, request);
                    }
                    else if (string.Equals(protocol, PublisherSsoRequestProtocol.JwtBju, StringComparison.OrdinalIgnoreCase))
                    {
                        response = JwtBjuProtocolProcess(publisherSsoDetail, request);
                    }
                    else if (string.Equals(protocol, PublisherSsoRequestProtocol.Aes, StringComparison.OrdinalIgnoreCase))
                    {
                        response = AesProtocolProcess(publisherSsoDetail, request);
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// SoapProtocol Process
        /// </summary>
        /// <param name="publisherSsoDetail"></param>
        /// <param name="companySsoDetail"></param>
        /// <param name="request"></param>
        /// <returns>Return publisher sso process response</returns>
        private PublisherSsoProcessResponse SoapProtocolProcess(PublisherSso publisherSsoDetail, CompanySSO companySsoDetail, PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse { SsoProtocol = publisherSsoDetail.Protocol };
            var sessionRequestVariable = companySsoDetail.SessionRequestVariable != null ? companySsoDetail.SessionRequestVariable.Trim() : string.Empty;
            if (!string.IsNullOrWhiteSpace(publisherSsoDetail.SoapFunctionValue))
            {
                FormatSessionRequestVariables(publisherSsoDetail.SoapFunctionValue, ref sessionRequestVariable);
            }
            var soapRequest = new SoapRequest
            {
                SsoId = publisherSsoDetail.Id ?? 0,
                ProxyClassPath = publisherSsoDetail.SoapProxyClassFilePath,
                ProxyClassType = publisherSsoDetail.SoapProxyClassType,
                SoapFunctionName = publisherSsoDetail.SoapFunctionName,
                SessionRequestVariable = sessionRequestVariable,
                InitialSessionRequestUrl = publisherSsoDetail.SessionRequestUrl,
                IpAddress = request.IpAddress
            };
            var sessionCode = _publisherSsoTokenGenerator.GenerateSoapToken(soapRequest);
            if (!string.IsNullOrWhiteSpace(sessionCode) && !string.IsNullOrWhiteSpace(request.DocumentUrl))
            {
                var urlCleanupResult = UrlProvider.RemoveUrlBookmark(request.DocumentUrl);
                request.DocumentUrl = urlCleanupResult.Url;
                var regexCompanyParameters = new Regex(PublisherSsoParameter.CompanyIdRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                var documentUrl = ParseUrl(request.DocumentUrl);
                response.DocumentUrl = request.DocumentUrl + (!string.IsNullOrWhiteSpace(documentUrl.Query) ? "&" : "?") + publisherSsoDetail.SessionRequestId + "=" + sessionCode.ToUrlEncode();
                var extraParameters = publisherSsoDetail.ExtraUrlParameter;
                if (!string.IsNullOrWhiteSpace(extraParameters))
                {
                    extraParameters = regexCompanyParameters.Replace(extraParameters, Convert.ToString(request.CompanyId, CultureInfo.InvariantCulture));
                    response.DocumentUrl = response.DocumentUrl + "&" + extraParameters;
                }
                if (!string.IsNullOrWhiteSpace(urlCleanupResult.Bookmark))
                {
                    response.DocumentUrl += urlCleanupResult.Bookmark;
                }
                response.IsSsoORecognized = true;
            }
            return response;
        }

        /// <summary>
        /// Format session request variables
        /// </summary>
        /// <param name="soapFunctionValue"></param>
        /// <param name="methodParameters"></param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.Int32.ToString")]
        private static void FormatSessionRequestVariables(string soapFunctionValue, ref string methodParameters)
        {
            var regPlaceHolder = new Regex(@"\{\d+\}", RegexOptions.None, TimeSpan.FromSeconds(60));
            var match = regPlaceHolder.Matches(soapFunctionValue);
            if (!string.IsNullOrEmpty(methodParameters))
            {
                var parameters = methodParameters.Trim().Split(',');
                if (match.Count > 0 && parameters.Length == match.Count)
                {
                    for (int counter = 1, loopTo = parameters.Length; counter <= loopTo; counter++)
                    {
                        soapFunctionValue = soapFunctionValue.Trim().Replace("{" + counter + "}", parameters[counter - 1]);
                        methodParameters = soapFunctionValue;
                    }
                }
            }
        }

        /// <summary>
        /// HTTPs the protocol process.
        /// </summary>
        /// <param name="publisherSsoDetail">The publisher sso detail.</param>
        /// <param name="companySsoDetail">The company sso.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return publisher sso process response</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.Int32.ToString")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private PublisherSsoProcessResponse HttpProtocolProcess(PublisherSso publisherSsoDetail, CompanySSO companySsoDetail, PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse();
            var documentUrl = ParseUrl(request.DocumentUrl);
            response.SsoProtocol = publisherSsoDetail.Protocol;
            var regexCompanyParameters = new Regex(PublisherSsoParameter.CompanyIdRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            var sessionRequestUrl = regexCompanyParameters.Replace(publisherSsoDetail.SessionRequestUrl, Convert.ToString(request.CompanyId, CultureInfo.InvariantCulture));
            var sessionRequestDetail = companySsoDetail != null ? companySsoDetail.SessionRequestVariable.Trim() : string.Empty;
            sessionRequestDetail = sessionRequestDetail.Replace(@"\,", "±");
            var sessionDetails = sessionRequestDetail.Split(",".ToCharArray());
            var counter = 0;
            foreach (var value in sessionDetails)
            {
                counter += 1;
                sessionRequestUrl = sessionRequestUrl.Replace("{" + counter + "}", value.Replace("±", ","));
            }
            var postRequestParameters = "";
            string protocolName;
            if (string.Equals(publisherSsoDetail.Protocol.Trim(), PublisherSsoRequestProtocol.HttpGet, StringComparison.OrdinalIgnoreCase))
            {
                protocolName = PublisherSsoRequestProtocol.HttpGet;
            }
            else
            {
                protocolName = PublisherSsoRequestProtocol.HttpPost;
                var index = sessionRequestUrl.IndexOf("?", StringComparison.Ordinal);
                if (index != -1 && sessionRequestUrl.Length >= index + 1)
                {
                    postRequestParameters = sessionRequestUrl.Substring(index + 1);
                    sessionRequestUrl = sessionRequestUrl.Substring(0, index);
                }
            }
            try
            {
                var token = _publisherSsoTokenGenerator.GenerateHttpToken(new HttpTokenRequest { RequestUrl = sessionRequestUrl, ProtocolName = protocolName, PostRequestParameters = postRequestParameters });
                if (!string.IsNullOrWhiteSpace(token))
                {
                    if (token.Trim() == "0")
                    {
                        response.IsSsoORecognized = false;
                    }
                    if (!string.IsNullOrEmpty(request.DocumentUrl) && token.Trim() != "0")
                    {
                        var urlCleanupResult = UrlProvider.RemoveUrlBookmark(request.DocumentUrl);
                        request.DocumentUrl = urlCleanupResult.Url;
                        response.DocumentUrl = !string.IsNullOrWhiteSpace(documentUrl.Query)
                            ? request.DocumentUrl + "&" + publisherSsoDetail.SessionRequestId + "=" + token.ToUrlEncode()
                            : request.DocumentUrl + "?" + publisherSsoDetail.SessionRequestId + "=" + token.ToUrlEncode();
                        var extraParameters = publisherSsoDetail.ExtraUrlParameter;
                        if (!string.IsNullOrWhiteSpace(extraParameters))
                        {
                            extraParameters = regexCompanyParameters.Replace(extraParameters, Convert.ToString(request.CompanyId, CultureInfo.InvariantCulture));
                            response.DocumentUrl = response.DocumentUrl + "&" + extraParameters;
                        }
                        if (!string.IsNullOrWhiteSpace(urlCleanupResult.Bookmark))
                        {
                            response.DocumentUrl += urlCleanupResult.Bookmark;
                        }
                        response.IsSsoORecognized = true;
                    }
                }
            }
            catch (Exception ex)
            {
                var extraMessage = "Error while invoking Publisher SSO HTTP: " + publisherSsoDetail.SessionRequestUrl + Environment.NewLine;
                extraMessage += "HTTP Method: " + protocolName;
                if (!ex.Data.Contains("SSOInvokeData"))
                {
                    ex.Data.Add("SSOInvokeData", extraMessage);
                }
                throw;
            }
            return response;
        }

        /// <summary>
        /// The authentication password grant protocol process.
        /// </summary>
        /// <param name="publisherSsoDetail">The publisher sso detail.</param>
        /// <param name="companySsoDetail">The company sso.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return publisher sso process response</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private PublisherSsoProcessResponse OAuthPasswordGrantProtocolProcess(PublisherSso publisherSsoDetail, CompanySSO companySsoDetail, PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse { SsoProtocol = publisherSsoDetail.Protocol };
            string[] sessionRequestVariables = null;
            if (!string.IsNullOrWhiteSpace(companySsoDetail.SessionRequestVariable))
            {
                var sessionRequestVariable = companySsoDetail.SessionRequestVariable.Trim();
                sessionRequestVariable = sessionRequestVariable.Replace(@"\,", "±");
                sessionRequestVariables = sessionRequestVariable.Split(",".ToCharArray());
            }
            var authenticationInfo = publisherSsoDetail.OAuthUserName + ":" + publisherSsoDetail.OAuthPassword;
            authenticationInfo = Convert.ToBase64String(Encoding.Default.GetBytes(authenticationInfo));
            var companyOAuthUserName = string.Empty;
            var companyOAuthPassword = string.Empty;
            if (sessionRequestVariables != null && sessionRequestVariables.Length > 1)
            {
                companyOAuthUserName = sessionRequestVariables[0].Replace("±", ",");
                companyOAuthPassword = sessionRequestVariables[1].Replace("±", ",");
            }
            try
            {
                var oauthRequest = new OAuthTokenRequest
                {
                    ProtocolName = publisherSsoDetail.Protocol.Trim(),
                    RequestUrl = publisherSsoDetail.SessionRequestUrl,
                    AuthenticationInformation = authenticationInfo,
                    Scope = publisherSsoDetail.OAuthScope,
                    CompanyOAuthUserName = companyOAuthUserName,
                    CompanyOAuthPassword = companyOAuthPassword
                };
                var token = _publisherSsoTokenGenerator.GenerateOAuthToken(oauthRequest);
                if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(request.DocumentUrl))
                {
                    response.IsSsoORecognized = false;
                }
                if (!string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(request.DocumentUrl))
                {
                    if (string.Equals(publisherSsoDetail.Protocol.Trim(), PublisherSsoRequestProtocol.OAuthPasswordGrantBju, StringComparison.OrdinalIgnoreCase))
                    {
                        var documentUrl = ParseUrl(request.DocumentUrl);
                        response.DocumentUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}={3}", request.DocumentUrl, !string.IsNullOrWhiteSpace(documentUrl.Query) ? "&" : "?", publisherSsoDetail.SessionRequestId, token.ToUrlEncode());
                    }
                    else
                    {
                        var sduSsoUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SduSsoUrl, SubSiteCode);
                        response.DocumentUrl = string.Format(CultureInfo.InvariantCulture, sduSsoUrl ?? string.Empty, request.DocumentUrl.ToUrlEncode(), token.ToUrlEncode());
                    }
                    var extraParameters = publisherSsoDetail.ExtraUrlParameter;
                    if (!string.IsNullOrWhiteSpace(extraParameters))
                    {
                        var regexCompanyParameters = new Regex(PublisherSsoParameter.CompanyIdRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                        extraParameters = regexCompanyParameters.Replace(extraParameters, Convert.ToString(request.CompanyId, CultureInfo.InvariantCulture));
                        response.DocumentUrl = response.DocumentUrl + "&" + extraParameters;
                    }
                    response.IsSsoORecognized = true;
                }
            }
            catch (Exception ex)
            {
                var extraMessage = "Error while invoking Publisher SSO HTTP: " + publisherSsoDetail.SessionRequestUrl + Environment.NewLine;
                extraMessage += "HTTP Method: " + publisherSsoDetail.Protocol;
                if (!ex.Data.Contains("SSOInvokeData"))
                {
                    ex.Data.Add("SSOInvokeData", extraMessage);
                }
                throw;
            }
            return response;
        }

        /// <summary>
        /// The authentication client credential protocol process.
        /// </summary>
        /// <param name="publisherSsoDetail">The publisher sso details.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return publisher sso process response</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private PublisherSsoProcessResponse OAuthClientCredentialProtocolProcess(PublisherSso publisherSsoDetail, PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse { SsoProtocol = publisherSsoDetail.Protocol };
            try
            {
                var oauthRequest = new OAuthTokenRequest
                {
                    ProtocolName = publisherSsoDetail.Protocol.Trim(),
                    RequestUrl = publisherSsoDetail.SessionRequestUrl,
                    Scope = !string.IsNullOrWhiteSpace(publisherSsoDetail.OAuthScope) ? publisherSsoDetail.OAuthScope : string.Empty,
                    CompanyOAuthUserName = !string.IsNullOrWhiteSpace(publisherSsoDetail.OAuthUserName) ? publisherSsoDetail.OAuthUserName : string.Empty,
                    CompanyOAuthPassword = !string.IsNullOrWhiteSpace(publisherSsoDetail.OAuthPassword) ? publisherSsoDetail.OAuthPassword : string.Empty
                };
                var token = _publisherSsoTokenGenerator.GenerateOAuthToken(oauthRequest);
                if (!string.IsNullOrWhiteSpace(request.DocumentUrl) && !string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(publisherSsoDetail.SessionRequestId))
                {
                    response.DocumentUrl = request.DocumentUrl + "?" + publisherSsoDetail.SessionRequestId + "=" + token.ToUrlEncode();
                    var extraParameters = publisherSsoDetail.ExtraUrlParameter;
                    if (!string.IsNullOrWhiteSpace(extraParameters))
                    {
                        response.DocumentUrl = response.DocumentUrl + "&" + extraParameters;
                    }
                    response.IsSsoORecognized = true;
                }
            }
            catch (Exception ex)
            {
                var extraMessage = "Error while invoking Publisher SSO OAuthClientCredential: " + publisherSsoDetail.SessionRequestUrl + Environment.NewLine;
                extraMessage += "OAuthClientCredential Method: " + publisherSsoDetail.Protocol;
                if (!ex.Data.Contains("OAuthClientCredential"))
                {
                    ex.Data.Add("OAuthClientCredential", extraMessage);
                }
                throw;
            }
            return response;
        }

        /// <summary>
        /// Saml the protocol process.
        /// </summary>
        /// <param name="publisherSsoDetail">The sso details.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return publisher sso process response</returns>
        private PublisherSsoProcessResponse SamlProtocolProcess(PublisherSso publisherSsoDetail, PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse { SsoProtocol = publisherSsoDetail.Protocol };
            var urlParameters = publisherSsoDetail.UrlParameters;
            if (!string.IsNullOrWhiteSpace(request.DocumentUrl) && !string.IsNullOrWhiteSpace(urlParameters))
            {
                var documentUrl = ParseUrl(request.DocumentUrl);
                response.DocumentUrl = GetDocumentUrl(request, documentUrl, urlParameters);
                response.IsSsoORecognized = true;
            }
            return response;
        }

        /// <summary>
        /// Gets the document URL.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="documentUrl">The document URL.</param>
        /// <param name="urlParameters">The URL parameters.</param>
        /// <returns>Return document URL</returns>
        private string GetDocumentUrl(PublisherSsoProcessRequest request, Uri documentUrl, string urlParameters)
        {
            var finalDocumentUrl = request.DocumentUrl;
            if (_featureAccessProvider.IsEnable(request.UserId, FeatureCode.NewNavigator))
            {
                finalDocumentUrl = GetNewDocumentUrl(request.DocumentUrl, ConfigKeys.OldNavigatorUrlCollection, ConfigKeys.NewNavigatorUrl);
            }
            if (_featureAccessProvider.IsEnable(request.UserId, FeatureCode.NewInView))
            {
                finalDocumentUrl = GetNewDocumentUrl(request.DocumentUrl, ConfigKeys.OldWoltersKluwerPlatformUrlCollection, ConfigKeys.NewInViewUrl);
            }
            return string.Concat(finalDocumentUrl, !string.IsNullOrWhiteSpace(documentUrl.Query) ? "&" : "?", urlParameters);
        }

        /// <summary>
        /// JWTs the bju protocol process.
        /// </summary>
        /// <param name="publisherSsoDetail">The publisher sso detail.</param>
        /// <param name="request">The request.</param>
        /// <returns>Return publisher sso process response</returns>
        private PublisherSsoProcessResponse JwtBjuProtocolProcess(PublisherSso publisherSsoDetail, PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse { SsoProtocol = publisherSsoDetail.Protocol };
            var token = _publisherSsoTokenGenerator.GenerateJwtBjuToken(new JwtRequest { CompanyId = request.CompanyId, SsoId = publisherSsoDetail.Id, Subject = request.Isbn });
            if (!string.IsNullOrWhiteSpace(token))
            {
                var documentUrl = ParseUrl(request.DocumentUrl);
                response.DocumentUrl = request.DocumentUrl + (!string.IsNullOrWhiteSpace(documentUrl.Query) ? "&" : "?") + publisherSsoDetail.SessionRequestId + "=" + token.ToUrlEncode();
                var urlParameters = publisherSsoDetail.UrlParameters;
                if (!string.IsNullOrWhiteSpace(urlParameters))
                {
                    var regexCompanyParameters = new Regex(PublisherSsoParameter.CompanyIdRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                    urlParameters = regexCompanyParameters.Replace(urlParameters, Convert.ToString(request.CompanyId, CultureInfo.InvariantCulture));
                    response.DocumentUrl = response.DocumentUrl + "&" + urlParameters;
                }
                response.IsSsoORecognized = true;
            }
            return response;
        }

        /// <summary>
        /// Aes the protocol process.
        /// </summary>
        /// <param name="publisherSsoDetail">The publisher sso detail.</param>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        private PublisherSsoProcessResponse AesProtocolProcess(PublisherSso publisherSsoDetail, PublisherSsoProcessRequest request)
        {
            var response = new PublisherSsoProcessResponse { SsoProtocol = publisherSsoDetail.Protocol };
            var decryptKey = CryptoServiceProvider.DecryptAES(publisherSsoDetail.JwtSecret ?? string.Empty);
            var key = decryptKey.Split("##".ToCharArray());
            if (key.Length > 1)
            {
                var secretKey = key[0];
                var iv = key[2];
                var issuer = publisherSsoDetail.JwtIssuer ?? string.Empty;
                var documentUrl = ParseUrl(request.DocumentUrl);
                var aesRequest = new AesRequest { UserId = request.UserId, Key = secretKey, InitializationVector = iv, Issuer = issuer };
                var token = _publisherSsoTokenGenerator.GenerateAesToken(aesRequest);
                if (!string.IsNullOrWhiteSpace(token))
                {
                    response.DocumentUrl = request.DocumentUrl + (!string.IsNullOrWhiteSpace(documentUrl.Query) ? "&" : "?") + publisherSsoDetail.SessionRequestId + "=" + token.ToUrlEncode();
                    response.IsSsoORecognized = true;
                }
            }
            return response;
        }

        /// <summary>
        /// Parse the URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Return parse URL</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private static Uri ParseUrl(string url)
        {
            Uri returnUrl = null;
            if (!string.IsNullOrWhiteSpace(url))
            {
                url = url.Replace("'", "");
                try
                {
                    returnUrl = new Uri(url);
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Warn("[Unable to parse the Url]: " + url + " " + ex);
                }
            }
            return returnUrl;
        }

        /// <summary>
        /// Get PublisherSsoInformation
        /// </summary>
        /// <param name="urlPrefix"></param>
        /// <returns>Return publisher sso information</returns>
        private PublisherSso GetPublisherSsoInformation(string urlPrefix)
        {
            var documentDomainUrl = string.Empty;
            if (!string.IsNullOrWhiteSpace(urlPrefix))
            {
                var documentUrl = ParseUrl(urlPrefix);
                if (documentUrl != null)
                {
                    documentDomainUrl = documentUrl.Scheme + Uri.SchemeDelimiter + documentUrl.Host;
                }
            }
            PublisherSso publisherSso = null;
            if (!string.IsNullOrWhiteSpace(documentDomainUrl))
            {
                var cache = _publisherSsoCache.GetPublisherSsoInformationCache();
                var ssoDetails = cache?.Where(x => x.DocumentUrlPrefix.Contains(documentDomainUrl)).Select(x => x).FirstOrDefault();
                if (ssoDetails != null)
                {
                    publisherSso = Mapper.Map<SsoDetailDTO, PublisherSso>(ssoDetails);
                }
            }
            return publisherSso;
        }

        /// <summary>
        /// Gets the new document URL.
        /// </summary>
        /// <param name="documentUrl">The document URL.</param>
        /// <param name="oldUrlCollectionConfigKey">The old URL collection configuration key.</param>
        /// <param name="newUrlConfigKey">The new URL configuration key.</param>
        /// <returns>
        /// Returns new document URL.
        /// </returns>
        private string GetNewDocumentUrl(string documentUrl, string oldUrlCollectionConfigKey, string newUrlConfigKey)
        {
            var finalDocumentUrl = documentUrl;
            var oldUrlCollectionConfigValue = ApplicationConfigurationManager.GetKey<string>(oldUrlCollectionConfigKey, SubSiteCode);
            if (!string.IsNullOrWhiteSpace(oldUrlCollectionConfigValue))
            {
                var oldUrlCollection = oldUrlCollectionConfigValue.Split('|');
                if (oldUrlCollection.Length > 0 && Array.Exists(oldUrlCollection, x => finalDocumentUrl.StartsWith(x, StringComparison.Ordinal)))
                {
                    var newUrl = ApplicationConfigurationManager.GetKey<string>(newUrlConfigKey, SubSiteCode);
                    if (!string.IsNullOrWhiteSpace(newUrl))
                    {
                        finalDocumentUrl = oldUrlCollection.Aggregate(finalDocumentUrl, (currentUrl, oldUrl) => currentUrl.Replace(oldUrl.Trim(), newUrl.Trim()));
                    }
                }
            }
            return finalDocumentUrl;
        }

        #endregion
    }
}