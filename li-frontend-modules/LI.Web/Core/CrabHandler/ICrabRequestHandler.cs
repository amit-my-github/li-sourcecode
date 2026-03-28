namespace LI.Web.Core.CrabHandler
{
	/// <summary>
	/// Interface for the crab request handler.
	/// </summary>
	public interface ICrabRequestHandler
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
		string PostFile(string fileName, byte[] fileData, string guid, string internalAccessCode);

		#endregion
	}
}