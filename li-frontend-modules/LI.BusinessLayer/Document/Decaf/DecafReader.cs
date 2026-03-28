using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Logging.Log4NetLogger;
using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Document.Decaf
{
	/// <summary>
	/// Decisions, claims, arguments and facts related information reader class.
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="IDecafReader" />
	[ExcludeFromCodeCoverage]
	public class DecafReader : BusinessBase, IDecafReader
	{
		#region Constructor and Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="DecafReader"/> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		public DecafReader(string subSiteCode)
		{
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Downloads the data.
		/// </summary>
		/// <param name="requestUrl">The request URL.</param>
		/// <param name="token">The token.</param>
		/// <returns>
		/// Returns JSON string.
		/// </returns>
		/// <exception cref="Exception"></exception>
		[SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
		public string DownloadData(string requestUrl, string token)
		{
			var data = string.Empty;
			if (!string.IsNullOrWhiteSpace(requestUrl))
			{
				HttpWebResponse resp = null;
				Stream resStream = null;
				var timer = new System.Diagnostics.Stopwatch();
				var request = (HttpWebRequest)WebRequest.Create(new Uri(requestUrl));
				if (string.IsNullOrWhiteSpace(token)) return data;
				timer.Start();
				request.Headers.Add("Authorization", "Bearer " + token);
				try
				{
					request.Accept = "application/json";
					request.Timeout = ConfigurationParameter.DecafRequestTimeout;
					resp = (HttpWebResponse)request.GetResponse();
					resStream = resp.GetResponseStream();
					if (resStream != null)
					{
						using (var sr = new StreamReader(resStream, Encoding.GetEncoding("utf-8")))
						{
							resStream = null;
							data = sr.ReadToEnd();
						}
					}
				}
				catch (WebException exception)
				{
					var response = (HttpWebResponse)exception.Response;
					var responseText = string.Empty;
					if (response != null)
					{
						if (response.StatusCode == HttpStatusCode.NotFound)
						{
							return data;
						}
						var responseStream = response.GetResponseStream();
						if (responseStream != null)
						{
							using (var reader = new StreamReader(responseStream))
							{
								responseText = reader.ReadToEnd();
							}
						}
						response.Close();
					}
					ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[Error Message]: " + responseText + Environment.NewLine + "[RemoteApplicationUrl]: " + requestUrl);
				}
				finally
				{
					resStream?.Close();
					resp?.Close();
					timer.Stop();
					var urlData = requestUrl.Split('?').ToList();
					var searchNumber = urlData[urlData.Count - 1].ToUrlDecode();
					ApplicationLogManager.Logger.Debug(string.Format(CultureInfo.InvariantCulture, "[Time taken] to fetch the DECAF response for {0} is : {1} ms", searchNumber, timer.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture)));
				}
			}
			return data;
		}

		/// <summary>
		/// Gets the authentication token.
		/// </summary>
		/// <returns>
		/// Returns the token.
		/// </returns>
		public string GetAccessToken()
		{
			HttpWebResponse response = null;
			StreamReader streamReader = null;
			var tokenUrl = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.DecafTokenUrl, SubSiteCode);
			try
			{
				var webRequest = (HttpWebRequest)WebRequest.Create(new Uri(tokenUrl));
				webRequest.Timeout = ConfigurationParameter.DecafRequestTimeout;
				var data = new StringBuilder();
				webRequest.Method = "POST";
				var grantType = "client_credentials";
				data.Append("grant_type=" + grantType.ToUrlEncode());
				data.Append("&client_id=" + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.DecafClientId, SubSiteCode));
				data.Append("&client_secret=" + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.DecafClientSecret, SubSiteCode));
				data.Append("&scope=" + ApplicationConfigurationManager.GetKey<string>(ConfigKeys.DecafScope, SubSiteCode).ToUrlEncode());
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
			}
			catch (WebException ex)
			{
				ApplicationLogManager.Logger.Error("Error while generating authorization token : " + ex + Environment.NewLine + "[TokenUrl]: " + tokenUrl);
			}
			finally
			{
				streamReader?.Close();
				response?.Close();
			}
			return string.Empty;
		}

		#endregion

	}
}