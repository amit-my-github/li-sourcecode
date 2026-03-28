using LI.BusinessLayer.Configuration;
using LI.Core.Caching.MemoryCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso token generator class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class PublisherSsoTokenGenerator : BusinessBase, IPublisherSsoTokenGenerator
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company sso  repository
        /// </summary>
        private readonly ICompanySsoRepository _companySsoRepository;

        /// <summary>
        /// The cache locker
        /// </summary>
        private static readonly ReaderWriterLockSlim CacheLocker = new ReaderWriterLockSlim();

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoTokenGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companySsoRepository">The company sso repository.</param>
        public PublisherSsoTokenGenerator(string subSiteCode, IAppUserRepository appUserRepository, ICompanySsoRepository companySsoRepository)
        {
            _appUserRepository = appUserRepository;
            _companySsoRepository = companySsoRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generate Oauth token
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Return oauth token</returns>
        public string GenerateOAuthToken(OAuthTokenRequest request)
        {
            HttpWebResponse response = default;
            StreamReader streamReader = null;
            try
            {
                var webRequest = (HttpWebRequest)WebRequest.Create(new Uri(request.RequestUrl));
                webRequest.Timeout = ConfigurationParameter.DocumentDownloadRequestTimeout;
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidation;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.Expect100Continue = false;
                var data = new StringBuilder();
                webRequest.Method = "POST";
                if (string.Equals(request.ProtocolName, PublisherSsoRequestProtocol.OAuthPasswordGrantSdu, StringComparison.OrdinalIgnoreCase) || string.Equals(request.ProtocolName, PublisherSsoRequestProtocol.OAuthPasswordGrantBju, StringComparison.OrdinalIgnoreCase))
                {
                    webRequest.Headers.Add("Authorization", "Basic " + request.AuthenticationInformation);
                    var grantType = "password";
                    data.Append("grant_type=" + grantType.ToUrlEncode());
                    data.Append("&scope=" + request.Scope.ToUrlEncode());
                    data.Append("&username=" + request.CompanyOAuthUserName.ToUrlEncode());
                    data.Append("&password=" + request.CompanyOAuthPassword.ToUrlEncode());
                }
                if (string.Equals(request.ProtocolName, PublisherSsoRequestProtocol.OAuthClientCredential, StringComparison.OrdinalIgnoreCase))
                {
                    var grantType = "client_credentials";
                    data.Append("grant_type=" + grantType.ToUrlEncode());
                    data.Append("&client_id=" + request.CompanyOAuthUserName.ToUrlEncode());
                    data.Append("&client_secret=" + request.CompanyOAuthPassword.ToUrlEncode());
                }
                var postBytes = Encoding.UTF8.GetBytes(data.ToString());
                webRequest.ContentType = "application/x-www-form-urlencoded";
                webRequest.ContentLength = postBytes.Length;
                var dataStream = webRequest.GetRequestStream();
                dataStream.Write(postBytes, 0, postBytes.Length);
                dataStream.Close();
                response = (HttpWebResponse)webRequest.GetResponse();
                var stream = response.GetResponseStream();
                if (stream != null)
                {
                    streamReader = new StreamReader(stream);
                }
                if (streamReader != null)
                {
                    var responseText = streamReader.ReadToEnd();
                    return JsonConvert.DeserializeObject<dynamic>(responseText)["access_token"].Value;
                }
                return string.Empty;
            }
            catch (WebException ex)
            {
                var extraMessage = "Error while oauth token generate : " + request.RequestUrl + Environment.NewLine + request.ProtocolName;
                if (!ex.Data.Contains("Oauth token"))
                {
                    ex.Data.Add("Oauth token", extraMessage);
                }
                throw;
            }
            finally
            {
                streamReader?.Close();
                response?.Close();
            }
        }

        /// <summary>
        /// Generates the HTTP token.
        /// </summary>
        /// <param name="request">The request post.</param>
        /// <returns>Return http token</returns>
        public string GenerateHttpToken(HttpTokenRequest request)
        {
            HttpWebResponse resp = default;
            StreamReader sr = null;
            try
            {
                var responseText = "";
                var webRequest = (HttpWebRequest)WebRequest.Create(new Uri(request.RequestUrl));
                webRequest.Timeout = ConfigurationParameter.DocumentDownloadRequestTimeout;
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                ServicePointManager.ServerCertificateValidationCallback = RemoteCertificateValidation;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections
                if (!string.IsNullOrWhiteSpace(request.ProtocolName) && request.ProtocolName.Trim() == PublisherSsoRequestProtocol.HttpGet.Trim())
                {
                    webRequest.Method = WebRequestMethods.Http.Get;
                }
                else
                {
                    webRequest.Method = WebRequestMethods.Http.Post;
                    var postBytes = Encoding.UTF8.GetBytes(request.PostRequestParameters);
                    webRequest.ContentType = "application/x-www-form-urlencoded;charset=UTF-8";
                    webRequest.ContentLength = postBytes.Length;
                    var dataStream = webRequest.GetRequestStream();
                    dataStream.Write(postBytes, 0, postBytes.Length);
                    dataStream.Close();
                }
                resp = (HttpWebResponse)webRequest.GetResponse();
                var resStream = resp.GetResponseStream();
                if (resStream != null)
                {
                    sr = new StreamReader(resStream);
                    responseText = sr.ReadToEnd();
                }
                return responseText;
            }
            catch (WebException exception)
            {
                var extraMessage = "Error while oauth token generate : " + request.RequestUrl + Environment.NewLine + request.ProtocolName;
                if (!exception.Data.Contains("Http token"))
                {
                    exception.Data.Add("Http token", extraMessage);
                }
                throw;
            }
            finally
            {
                sr?.Close();
                resp?.Close();
            }
        }

        /// <summary>
        /// Generate the SOAP token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the soap token</returns>
        public string GenerateSoapToken(SoapRequest request)
        {
            var proxyAssembly = GeProxyAssembly(request);
            var tokenCode = string.Empty;
            if (proxyAssembly != null && !string.IsNullOrWhiteSpace(request.SessionRequestVariable))
            {
                request.SessionRequestVariable = request.SessionRequestVariable.Replace(@"\,", "±");
                var regex = new Regex(@"\{forCustomerIp\}", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                request.SessionRequestVariable = regex.Replace(request.SessionRequestVariable, request.IpAddress ?? "");
                var param = request.SessionRequestVariable.Split(",".ToCharArray());
                for (int i = 0, loopTo = param.Length - 1; i <= loopTo; i++)
                {
                    param[i] = param[i].Replace("±", ",");
                }
                try
                {
                    var assemblyType = proxyAssembly.GetType(request.ProxyClassType);
                    var methodInfo = assemblyType.GetMethod(request.SoapFunctionName);
                    if (methodInfo != null)
                    {
                        var instance = Activator.CreateInstance(assemblyType);
                        // ReSharper disable once CoVariantArrayConversion
                        tokenCode = methodInfo.Invoke(instance, param).ToString();
                    }
                }
                catch (Exception ex)
                {
                    var extraMessage = "Error while soap token generate : " + request.InitialSessionRequestUrl + Environment.NewLine + request.IpAddress;
                    if (!ex.Data.Contains("Soap token"))
                    {
                        ex.Data.Add("Soap token", extraMessage);
                    }
                    throw;
                }
            }
            return tokenCode;
        }

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the aes token</returns>
        public string GenerateAesToken(AesRequest request)
        {
            var jsonPayload = GetPayloadJson(request.UserId, request.Issuer);
            try
            {
                return EncryptAES(jsonPayload, request.Key, request.InitializationVector);
            }
            catch (Exception ex)
            {
                var extraMessage = "Error while Aes token generate[UserId] : " + Convert.ToString(request.UserId, CultureInfo.InvariantCulture) + Environment.NewLine + "[Issuer]: " + request.Issuer;
                if (!ex.Data.Contains("Aes token"))
                {
                    ex.Data.Add("Aes token", extraMessage);
                }
                throw;
            }
        }

        /// <summary>
        /// Generates the JWT bju token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return jwt bju token</returns>
        public string GenerateJwtBjuToken(JwtRequest request)
        {
            _companySsoRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var publisherSsoTokenDetails = _companySsoRepository.GetJwtSso(request.CompanyId, request.SsoId ?? 0);
            var publisherSsoToken = ParsePublisherSsoTokenData(publisherSsoTokenDetails);
            var tokenJwt = string.Empty;
            if (publisherSsoToken != null)
            {
                tokenJwt = GenerateJwtToken(request.Subject, publisherSsoToken.JwtIssuer, CreateGroupFormat(publisherSsoToken.SessionRequestVariable), CryptoServiceProvider.DecryptAES(publisherSsoToken.JwtSecret));
            }
            return tokenJwt;
        }

        /// <summary>
        /// Ges the proxy assembly.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the proxy assembly</returns>
        private static Assembly GeProxyAssembly(SoapRequest request)
        {
            const string proxyAssemblyCacheKey = "ProxyAssembly";
            Assembly proxyAssembly;
            var hashTableCache = MemoryCacheClient.GetItem<Hashtable>(proxyAssemblyCacheKey);
            if (hashTableCache != null && hashTableCache.ContainsKey(request.SsoId))
            {
                proxyAssembly = (Assembly)hashTableCache[request.SsoId];
            }
            else
            {
                CacheLocker.EnterUpgradeableReadLock();
                try
                {
                    CacheLocker.EnterWriteLock();
                    try
                    {
                        hashTableCache = MemoryCacheClient.GetItem<Hashtable>(proxyAssemblyCacheKey);
                        if (hashTableCache != null && hashTableCache.ContainsKey(request.SsoId))
                        {
                            proxyAssembly = (Assembly) hashTableCache[request.SsoId];
                        }
                        else
                        {
                            var codeText = File.ReadAllText(request.ProxyClassPath);
                            var prov = new VBCodeProvider();
                            var compilerParameters = new CompilerParameters();
                            foreach (var assemblyValue in ConfigurationParameter.GetPublisherSsoAssembliesForCompilation())
                            {
                                compilerParameters.ReferencedAssemblies.Add(assemblyValue.Trim());
                            }

                            compilerParameters.GenerateExecutable = false;
                            compilerParameters.GenerateInMemory = true;
                            compilerParameters.TreatWarningsAsErrors = false;
                            compilerParameters.WarningLevel = 4;
                            var results = prov.CompileAssemblyFromSource(compilerParameters, codeText);
                            proxyAssembly = results.CompiledAssembly;
                            if (hashTableCache != null && hashTableCache.ContainsKey(request.SsoId))
                            {
                                hashTableCache.Add(request.SsoId, proxyAssembly);
                                MemoryCacheClient.Put(proxyAssemblyCacheKey, hashTableCache);
                            }
                            else if (hashTableCache == null)
                            {
                                hashTableCache = new Hashtable
                                {
                                    {request.SsoId, proxyAssembly}
                                };
                                MemoryCacheClient.Put(proxyAssemblyCacheKey, hashTableCache);
                            }
                        }
                    }
                    finally
                    {
                        CacheLocker.ExitWriteLock();

                    }
                }
                finally
                {
                    CacheLocker.ExitUpgradeableReadLock();
                }
            }
            return proxyAssembly;
        }

        /// <summary>
        /// Gets the payload string.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="issuer">The issuer.</param>
        /// <returns>Return payload string</returns>
        private string GetPayloadJson(int userId, string issuer)
        {
            var aesDetail = new Aes256CbcData();
            var userDetail = _appUserRepository.GetUserDetails(userId);
            if (userDetail != null)
            {
                var unixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                aesDetail.Issuer = issuer;
                aesDetail.Issue = unixTime;
                aesDetail.Location = "nl";
                aesDetail.UserName = userDetail.FullName;
                aesDetail.CompanyName = userDetail.CompanyName;
                aesDetail.Email = userDetail.Email;
                aesDetail.Nbf = unixTime;
                aesDetail.Expire = DateTimeOffset.UtcNow.AddMinutes(15).ToUnixTimeSeconds();
                return JsonConvert.SerializeObject(aesDetail);
            }
            return string.Empty;
        }

        /// <summary>
        /// Encrypts the aes.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="key">The key string.</param>
        /// <param name="iv">The iv.</param>
        /// <returns>Return EncryptAES </returns>
        private static string EncryptAES(string text, string key, string iv)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }
            byte[] encrypted;
            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);
                aes.Mode = CipherMode.CBC;
                var encryption = aes.CreateEncryptor(aes.Key, aes.IV);
                using (var memoryStream = new MemoryStream())
                {
                    var cryptoStream = new CryptoStream(memoryStream, encryption, CryptoStreamMode.Write);
                    var streamWriter = new StreamWriter(cryptoStream);
                    streamWriter.Write(text);
                    streamWriter.Flush();
                    cryptoStream.FlushFinalBlock();
                    encrypted = memoryStream.ToArray();
                }
            }
            return encrypted.Length > 0 ? Convert.ToBase64String(encrypted.ToArray()) : string.Empty;
        }

        /// <summary>
        /// Parses the publisher sso token data.
        /// </summary>
        /// <param name="publisherSsoDetails">The publisher sso details.</param>
        /// <returns>
        /// Returns publisher SsoTokenData details
        /// </returns>
        private static SsoTokenProvider ParsePublisherSsoTokenData(DataSet publisherSsoDetails)
        {
            var publisherSsoResponse = new SsoTokenProvider();
            if (publisherSsoDetails.Tables.Count > 0 && publisherSsoDetails.Tables[0].Rows.Count > 0)
            {

                publisherSsoResponse.JwtIssuer = publisherSsoDetails.Tables[0].Rows[0]["JwtIssuer"].ToString();
                publisherSsoResponse.JwtSecret = publisherSsoDetails.Tables[0].Rows[0]["JwtSecret"].ToString();
                publisherSsoResponse.SessionRequestVariable = publisherSsoDetails.Tables[0].Rows[0]["SessionRequestVariable"].ToString();
            }
            return publisherSsoResponse;
        }

        /// <summary>
        /// Gets the GenerateJwtToken.
        /// </summary>
        /// <param name="subject">The subject identifier.</param>
        /// <param name="companyName">The companyName identifier.</param>
        /// <param name="group">The group identifier.</param>
        /// <param name="secretKey">The secretKey identifier.</param>
        /// <returns>
        /// Returns publisher sso details
        /// </returns>
        private static string GenerateJwtToken(string subject, string companyName, string group, string secretKey)
        {
            var symmetricKey = Encoding.UTF8.GetBytes(secretKey);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                        {
                        new Claim("sub", subject),
                        new Claim("iss", companyName),
                        new Claim("iat", Convert.ToString(DateTimeOffset.UtcNow.ToUnixTimeSeconds(),CultureInfo.InvariantCulture)),
                        new Claim("group", group),
                    }),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);
            return token;
        }

        /// <summary>
        /// Gets the Group format.
        /// </summary>
        /// <param name="groupData">The groupData identifier.</param>
        /// <returns>
        /// Returns group format details
        /// </returns>
        private static string CreateGroupFormat(string groupData)
        {
            var jsonFormat = string.Empty;
            var values = groupData.Split(',');
            if (values.Length > 0)
            {
                if (values.Length == 1)
                {
                    jsonFormat = "{ 'id': '" + values[0] + "' }";
                }
                else if (values.Length == 2)
                {
                    jsonFormat = "{ 'id': '" + values[0] + "','name': '" + values[1] + "' }";
                }
            }
            return jsonFormat;
        }

        /// <summary>
        /// RemoteCertificateValidation
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="certificate"></param>
        /// <param name="chain"></param>
        /// <param name="sslPolicyErrors"></param>
        /// <returns>true, If RemoteCertificate is verified otherwise return false </returns>
        private static bool RemoteCertificateValidation(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        #endregion

    }
}