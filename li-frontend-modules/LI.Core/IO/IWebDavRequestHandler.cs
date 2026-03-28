using LI.Core.IO.Data;
using System.Threading.Tasks;

namespace LI.Core.IO
{
	/// <summary>
	/// Interface for web dav request handler class.
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
	public interface IWebDavRequestHandler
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
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "2#")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dav")]
		Task<bool> UploadFile(WebDavClientConnection clientConnection, WebDavRequestData webDavRequestData, string baseUrl);

		/// <summary>
		/// Creates the directory.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="directoryName">Name of the directory.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// Returns the status stating that directory exists or not.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "2#")]
		Task<bool> CreateDirectory(WebDavClientConnection clientConnection, string directoryName, string baseUrl);

		/// <summary>
		/// Deletes the file.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <param name="fileName">The file name.</param>
		/// <returns>
		/// Returns the true if file is successfully deleted; otherwise false.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
		Task<bool> DeleteFile(WebDavClientConnection clientConnection, string baseUrl, string fileName);

		/// <summary>
		/// Downloads the file.
		/// </summary>
		/// <param name="clientConnection">The client connection.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <param name="fileName">Name of the file.</param>
		/// <returns>
		/// Returns the bytes of the file.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
		Task<byte[]> DownloadFile(WebDavClientConnection clientConnection, string baseUrl, string fileName);

		#endregion
	}
}
