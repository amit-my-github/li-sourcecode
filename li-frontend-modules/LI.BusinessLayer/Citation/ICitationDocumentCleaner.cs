namespace LI.BusinessLayer.Citation
{
	/// <summary>
	/// Interface for the citation document cleaner.
	/// </summary>
	/// <seealso cref="IBusinessBase" />
	public interface ICitationDocumentCleaner : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Cleanups citation extraction related pdf.
		/// </summary>
		/// <returns></returns>
		void Cleanup();

		/// <summary>
		/// Determines whether file is deleted for the specified unique identifier.
		/// </summary>
		/// <param name="uniqueId">The unique identifier.</param>
		/// <param name="fileLocation">The file location.</param>
		/// <param name="baseUrl">The base URL.</param>
		/// <returns>
		/// True, if file is deleted for the specified unique identifier; otherwise false.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "2#")]
		bool IsFileDeleted(string uniqueId, string fileLocation, string baseUrl);

		#endregion
	}
}
