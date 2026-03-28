using LI.BusinessLayer.AcademicBookshop.Data;
using LI.BusinessLayer.AcademicBookshop.Data.Intershop.Response;
using LI.BusinessLayer.Exceptions;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Logging.Log4NetLogger;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Intershop request invoker
    /// </summary>
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Intershop")]
    [ExcludeFromCodeCoverage]
    public class IntershopServiceInvoker : BusinessBase, IIntershopServiceInvoker
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="IntershopServiceInvoker"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public IntershopServiceInvoker(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method
        
        /// <summary>
        /// Invokes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return response of request</returns>
        /// <exception cref="IntershopServiceException"></exception>
        public ServiceResponse Invoke(IntershopServiceRequest request)
        {
            ServiceResponse serviceResponse = null;
            if (request != null && !string.IsNullOrWhiteSpace(request.Url) && !string.IsNullOrWhiteSpace(request.Method))
            {
                HttpWebResponse resp = null;
                try
                {
#pragma warning disable S4830 // Server certificates should be verified during SSL/TLS connections
                    ServicePointManager.ServerCertificateValidationCallback += (o, c, ch, er) => true;
#pragma warning restore S4830 // Server certificates should be verified during SSL/TLS connections
                    var req = (HttpWebRequest)WebRequest.Create(new Uri(request.Url));
                    req.Accept = ContentType.ApplicationJson;
                    req.Method = request.Method;
                    req.ContentType = ContentType.ApplicationJson;
                    req.Timeout = 30000;
                    SetRequestHeader(request, req);
                    Stream resStream;
                    if (!string.IsNullOrWhiteSpace(request.BodyData))
                    {
                        var byteArray = Encoding.UTF8.GetBytes(request.BodyData);
                        req.ContentLength = byteArray.Length;
                        using (resStream = req.GetRequestStream())
                        {
                            resStream.Write(byteArray, 0, byteArray.Length);
                        }
                    }

                    resp = (HttpWebResponse)req.GetResponse();
                    serviceResponse = new ServiceResponse { HttpStatusCode = resp.StatusCode };
                    var responseContentType = GetContentType(resp.ContentType);
                    resStream = resp.GetResponseStream();
                    if (resStream != null)
                    {
                        using (var sr = new StreamReader(resStream, Encoding.UTF8))
                        {
                            serviceResponse.Response = sr.ReadToEnd();
                        }
                    }
                    if (serviceResponse.HttpStatusCode == HttpStatusCode.OK && !string.Equals(responseContentType, ContentType.ApplicationJson, StringComparison.OrdinalIgnoreCase))
                    {
                        var message = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "[ContentType]:{0} ", resp.ContentType));
                        message.Append(serviceResponse.Response);
                        throw new IntershopServiceException(message.ToString());
                    }
                }
                catch (WebException exception)
                {
                    var response = (HttpWebResponse)exception.Response;
                    var responseText = string.Empty;
                    if (response != null)
                    {
                        var responseStream = response.GetResponseStream();
                        if (responseStream != null)
                        {
                            using (var reader = new StreamReader(responseStream))
                            {
                                responseText = reader.ReadToEnd();
                            }
                        }
                        response.Close();
                        serviceResponse = new ServiceResponse { HttpStatusCode = response.StatusCode };
                    }
                    else
                    {
                        serviceResponse = new ServiceResponse { HttpStatusCode = HttpStatusCode.ServiceUnavailable };
                    }
                    ApplicationLogManager.Logger.Error(GetExceptionMessage(request.Url, exception, responseText));
                }
                catch (IntershopServiceException exception)
                {
                    throw new IntershopServiceException(GetExceptionMessage(request.Url, exception, null));
                }
                finally
                {
                    resp?.Close();
                }
            }
            return serviceResponse;
        }

        /// <summary>
        /// Sets the request header.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="req">The req.</param>
        private static void SetRequestHeader(IntershopServiceRequest request, HttpWebRequest req)
        {
            if (!string.IsNullOrWhiteSpace(request.AuthenticationToken))
            {
                req.Headers.Add("Cookie", string.Format(CultureInfo.InvariantCulture, "authentication-token={0}", request.AuthenticationToken));
            }

            if (!string.IsNullOrWhiteSpace(request.AdminToken))
            {
                req.Headers.Add("AdminToken", request.AdminToken);
            }

            if (request.IsUpdateOrderAddressRequest)
            {
                req.Headers.Add("EnableCustomerUpdate", "false");
            }
        }

        /// <summary>
        /// Gets the exception message.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="exception">The exception.</param>
        /// <param name="responseText">The response text.</param>
        /// <returns>Return exception message</returns>
        private static string GetExceptionMessage(string requestUrl, Exception exception, string responseText)
        {
            var message = new StringBuilder();
            message.Append(BookshopLoggingInfo.Bookshop);
            message.Append(BookshopLoggingInfo.IntershopException + exception);
            if (!string.IsNullOrWhiteSpace(responseText)) message.Append(BookshopLoggingInfo.ResponseMessage + responseText);
            message.AppendLine(" [RemoteApplicationUrl]: " + requestUrl);
            return message.ToString();
        }

        /// <summary>
        /// Gets the type of the content.
        /// </summary>
        /// <param name="contentType">Type of the content.</param>
        /// <returns>Return content type</returns>
        private static string GetContentType(string contentType)
        {
            if (!string.IsNullOrWhiteSpace(contentType))
            {
                var result = contentType.Split(';');
                contentType = result.Length > 0 ? result[0] : string.Empty;
            }
            return contentType;
        }

        #endregion
    }
}
