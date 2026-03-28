using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FileUpload;
using System.Globalization;

namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Annotated file helper class
	/// </summary>
	public static class AnnotatedFileHelper
	{
		#region Member variables

		/// <summary>
		/// The annotated document suffix
		/// </summary>
		private const string AnnotatedDocumentSuffix = "highlighted";

		#endregion

		#region Methods

		/// <summary>
		/// Gets the name of the annotated file.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <returns>
		/// Returns annotated file.
		/// </returns>
		public static string GetAnnotatedFileName(string uniqueId)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", uniqueId, AnnotatedDocumentSuffix, FileExtension.Pdf);
		}

		/// <summary>
		/// Gets the base URL.
		/// </summary>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="subsiteCode">The sub site code.</param>
		/// <returns>
		/// Returns base URL.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "subsite")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
		public static string GetBaseUrl(int companyId, string subsiteCode)
		{
			var path = $"{ApplicationConfigurationManager.GetKey(ConfigKeys.OwnCloudPathForFileUpload, subsiteCode, string.Empty).TrimEnd('/')}";
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", path, companyId, FileUploadBaseDirectory.Citations);
		}

		#endregion
	}
}
