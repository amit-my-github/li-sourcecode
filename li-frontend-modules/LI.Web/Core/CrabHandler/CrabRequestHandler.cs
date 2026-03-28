using LI.Logging.Log4NetLogger;
using LI.Web.Core.Configuration;
using RestSharp;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using ResponseStatus = LI.Core.Common.Constants.ResponseStatus;

namespace LI.Web.Core.CrabHandler
{
	/// <summary>
	/// Crab request handler class
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class CrabRequestHandler : ICrabRequestHandler
	{
		#region Methods

		/// <summary>
		/// Post file to back-end service.
		/// </summary>
		/// <param name="fileName">Name of the file.</param>
		/// <param name="fileData">The file data.</param>
		/// <param name="guid">The unique identifier.</param>
		/// <param name="internalAccessCode">The internal access code.</param>
		/// <returns>
		/// Returns status of crab request action result.
		/// </returns>
		[SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
		[ExcludeFromCodeCoverage]
		public string PostFile(string fileName, byte[] fileData, string guid, string internalAccessCode)
		{
			string responseText = string.Empty;
			var crabUrl = AppSettingManager.CitationExtractionCrabUrl;
			if (!string.IsNullOrWhiteSpace(crabUrl))
			{
				try
				{
					var client = new RestClient(crabUrl);
					var request = new RestRequest
					{
						Method = Method.Post
					};
					request.AddFile("file", fileData, fileName, "application/pdf");
					request.AddParameter("id", guid);
					request.AddParameter("internalAccessCode", internalAccessCode);
					var response = client.Execute(request);
					if (response != null && response.StatusCode != HttpStatusCode.OK)
					{
						ApplicationLogManager.Logger.Error(response.Content + Environment.NewLine + "[RemoteApplicationUrl]: " + crabUrl);
					}
					if (response != null && response.StatusCode == HttpStatusCode.OK)
					{
						if (string.Equals(response.Content, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
						{
							responseText = ResponseStatus.Success;
						}
						if (string.Equals(response.Content, ResponseStatus.Fail, StringComparison.OrdinalIgnoreCase))
						{
							responseText = ResponseStatus.InvalidOcrFile;
						}
					}
				}
				catch (WebException exception)
				{
					responseText = ResponseStatus.Invalid;
					ApplicationLogManager.Logger.Error(exception + Environment.NewLine + "[RemoteApplicationUrl]: " + crabUrl);
				}
			}
			return responseText;
		}

		#endregion
	}
}