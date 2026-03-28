using LI.Core.Common.Constants.Library;
using LI.Core.IO.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using WebDav;

namespace LI.Core.IO
{
	/// <summary>
	/// Web dav request handler class.
	/// </summary>
	/// <seealso cref="IWebDavRequestHandler" />
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
	[ExcludeFromCodeCoverage]
	public class WebDavRequestHandler : IWebDavRequestHandler
	{
		#region Methods

		/// <summary>
		/// Uploads the file.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="webDavRequestData">The web dav request data.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// Returns the status whether it is successfully uploaded or not.
		/// </returns>
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "RemoteApplicationUrl")]
		public async Task<bool> UploadFile(WebDavClientConnection clientConnection, WebDavRequestData webDavRequestData, string baseUrl)
		{
			bool isSuccess;
			using (var webDavClient = new WebDavClient(new WebDavClientParams { BaseAddress = clientConnection.BaseAddress, Credentials = clientConnection.Credentials, Timeout = clientConnection.Timeout }))
			{
				var remoteDirectory = await webDavClient.Propfind(baseUrl);
				if (remoteDirectory.IsSuccessful && remoteDirectory.StatusCode == WebDavApiStatusCode.MultiStatus && IsDirectoryExist(remoteDirectory.Resources, baseUrl))
				{
					var uploadStatus = Upload(webDavClient, webDavRequestData, baseUrl);
					isSuccess = uploadStatus.Result;
				}
				else
				{
					throw GetWebDavException(remoteDirectory.StatusCode, "URL not exists/accessible", baseUrl);
				}
			}
			return isSuccess;
		}

		/// <summary>
		/// Creates the directory.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="directoryName">Name of the directory.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// Returns the status stating that directory exists or not.
		/// </returns>
		public async Task<bool> CreateDirectory(WebDavClientConnection clientConnection, string directoryName, string baseUrl)
		{
			var isDirectoryCreated = false;
			using (var webDavClient = new WebDavClient(new WebDavClientParams { BaseAddress = clientConnection.BaseAddress, Credentials = clientConnection.Credentials, Timeout = clientConnection.Timeout }))
			{
				var remoteDirectory = await webDavClient.Propfind(baseUrl);
				if (remoteDirectory.IsSuccessful && remoteDirectory.StatusCode == WebDavApiStatusCode.MultiStatus && IsDirectoryExist(remoteDirectory.Resources, baseUrl))
				{
					if (!string.IsNullOrWhiteSpace(directoryName))
					{
						isDirectoryCreated = await CreateDirectory(webDavClient, directoryName, baseUrl);
					}
				}
				else
				{
					throw GetWebDavException(remoteDirectory.StatusCode, "URL not exists/accessible", baseUrl);
				}
			}
			return isDirectoryCreated;
		}

		/// <summary>
		/// Deletes the file.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <param name="fileName">The file name.</param>
		/// <returns>
		/// Returns the true if file is successfully deleted; otherwise false.
		/// </returns>
		public async Task<bool> DeleteFile(WebDavClientConnection clientConnection, string baseUrl, string fileName)
		{
			var isFileDeleted = false;
			if (!string.IsNullOrWhiteSpace(baseUrl))
			{
				baseUrl = baseUrl.TrimEnd('/') + "/";
				using (var webDavClient = new WebDavClient(new WebDavClientParams { BaseAddress = clientConnection.BaseAddress, Credentials = clientConnection.Credentials, Timeout = clientConnection.Timeout }))
				{
					var remoteDirectory = await webDavClient.Propfind(baseUrl);
					if (remoteDirectory.IsSuccessful && remoteDirectory.StatusCode == WebDavApiStatusCode.MultiStatus && IsDirectoryExist(remoteDirectory.Resources, baseUrl))
					{
						var deleteFile = await webDavClient.Delete(fileName);
						isFileDeleted = deleteFile.StatusCode == (int)HttpStatusCode.NoContent && deleteFile.IsSuccessful;
					}
					else
					{
						throw GetWebDavException(remoteDirectory.StatusCode, "URL not exists/accessible", baseUrl);
					}
				}
			}
			return isFileDeleted;
		}

		/// <summary>
		/// Downloads the file.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <param name="fileName">The file name.</param>
		/// <returns>
		/// Returns the file data as bytes.
		/// </returns>
		public async Task<byte[]> DownloadFile(WebDavClientConnection clientConnection, string baseUrl, string fileName)
		{
			var fileData = new byte[0];
			if (!string.IsNullOrWhiteSpace(baseUrl))
			{
				baseUrl = baseUrl.TrimEnd('/') + "/";
				var path = string.Format(CultureInfo.InvariantCulture, "{0}{1}", baseUrl, fileName);
				using (var webDavClient = new WebDavClient(new WebDavClientParams { BaseAddress = clientConnection.BaseAddress, Credentials = clientConnection.Credentials, Timeout = clientConnection.Timeout }))
				{
					var remoteDirectory = await webDavClient.Propfind(baseUrl);
					if (remoteDirectory.IsSuccessful && remoteDirectory.StatusCode == WebDavApiStatusCode.MultiStatus && IsDirectoryExist(remoteDirectory.Resources, baseUrl))
					{
						var response = await webDavClient.GetProcessedFile(path);
						if (response.IsSuccessful && response.Stream != null)
						{
							using (var memoryStream = new MemoryStream())
							{
								response.Stream.CopyTo(memoryStream);
								fileData = memoryStream.ToArray();
							}
						}
					}
					else
					{
						throw GetWebDavException(remoteDirectory.StatusCode, "URL not exists/accessible", baseUrl);
					}
				}
			}
			return fileData;
		}


		/// <summary>
		/// Uploads the file.
		/// </summary>
		/// <param name="webDavClient">The web dav client.</param>
		/// <param name="request">The request.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// Returns the status stating file has been uploaded or not.
		/// </returns>
		private static async Task<bool> Upload(WebDavClient webDavClient, WebDavRequestData request, string baseUrl)
		{
			if (request != null)
			{
				var fileUploadProcess = await webDavClient.PutFile(request.FilePath, request.FileData);
				return !fileUploadProcess.IsSuccessful || !(fileUploadProcess.IsSuccessful && (fileUploadProcess.StatusCode == (int)HttpStatusCode.NoContent || fileUploadProcess.StatusCode == (int)HttpStatusCode.Created))
					? throw GetWebDavException(fileUploadProcess.StatusCode, string.Concat("Failed to upload file.  ", baseUrl), baseUrl)
					: fileUploadProcess.IsSuccessful;
			}
			return false;
		}

		/// <summary>
		/// Creates the directory.
		/// </summary>
		/// <param name="webDavClient">The web dav client.</param>
		/// <param name="directoryName">Name of the directory.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// Returns the status whether the directory has been created or not
		/// </returns>
		private static async Task<bool> CreateDirectory(WebDavClient webDavClient, string directoryName, string baseUrl)
		{
			var isDirectoryExist = false;
			if (!string.IsNullOrWhiteSpace(directoryName))
			{
				var newVirtualDirectoryPath = string.Concat(baseUrl, directoryName, "/");
				var directoryInformation = await webDavClient.Propfind(newVirtualDirectoryPath);
				if (directoryInformation != null)
				{
					if (directoryInformation.StatusCode == (int)HttpStatusCode.NotFound)
					{
						var createDirectory = await webDavClient.Mkcol(directoryName);
						isDirectoryExist = createDirectory.StatusCode == (int)HttpStatusCode.Created && createDirectory.IsSuccessful;
						if (!isDirectoryExist)
						{
							throw GetWebDavException(createDirectory.StatusCode, "Not able to create directory at " + newVirtualDirectoryPath, baseUrl);
						}
					}
					else
					{
						isDirectoryExist = directoryInformation.IsSuccessful && directoryInformation.StatusCode == WebDavApiStatusCode.MultiStatus && IsDirectoryExist(directoryInformation.Resources, newVirtualDirectoryPath);
						if (!isDirectoryExist)
						{
							throw GetWebDavException(directoryInformation.StatusCode, "Not able to create directory at " + newVirtualDirectoryPath, baseUrl);
						}
					}
				}
				else
				{
					throw GetWebDavException((int)HttpStatusCode.NoContent, newVirtualDirectoryPath, baseUrl);
				}
			}
			return isDirectoryExist;
		}

		/// <summary>
		/// Determines whether is directory exist the specified resources.
		/// </summary>
		/// <param name="resources">The resources.</param>
		/// <param name="virtualDirectoryName">Name of the virtual directory.</param>
		/// <returns>
		///   <c>true</c> if is directory exist the specified resources; otherwise, <c>false</c>.
		/// </returns>
		private static bool IsDirectoryExist(IReadOnlyCollection<WebDavResource> resources, string virtualDirectoryName)
		{
			var isDirectoryExist = false;
			if (resources != null && resources.Count > 0 && virtualDirectoryName != null)
			{
				var allDirectories = resources.Where(x => x.IsCollection);
				var absolutePathOfExpectedDirectory = new Uri(virtualDirectoryName).AbsolutePath;
				isDirectoryExist = allDirectories.Any(x => string.Equals(x.Uri, absolutePathOfExpectedDirectory, StringComparison.OrdinalIgnoreCase));
			}
			return isDirectoryExist;
		}

		/// <summary>
		/// Get the web dav exception.
		/// </summary>
		/// <param name="statusCode">The status code.</param>
		/// <param name="errorMessage">The error message.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// Returns Web dav exception
		/// </returns>
		/// <exception cref="WebDavException"></exception>
		/// <exception cref="InvalidCredentialException"></exception>
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
		private static WebDavException GetWebDavException(int statusCode, string errorMessage, string baseUrl)
		{
			var message = new StringBuilder(Environment.NewLine + "[WebDav Response]: " + errorMessage);
			message.AppendLine(Environment.NewLine + "[StatusCode]: " + statusCode.ToString(CultureInfo.InvariantCulture));
			message.AppendLine(Environment.NewLine + "[RemoteApplicationUrl]: " + baseUrl);
			return statusCode == (int)HttpStatusCode.Unauthorized
				? new WebDavException(message.ToString(), new InvalidCredentialException(baseUrl))
				: new WebDavException(message.ToString());
		}

		#endregion
	}
}