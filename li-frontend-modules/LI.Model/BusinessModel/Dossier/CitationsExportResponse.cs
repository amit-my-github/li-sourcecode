namespace LI.Model.BusinessModel.Dossier
{
	/// <summary>
	/// Citations export request class
	/// </summary>
	public class CitationsExportResponse
	{
		#region Properties

		/// <summary>
		/// Gets or sets the file data.
		/// </summary>
		/// <value>
		/// The file data.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
		public byte[] FileData { get; set;}

		/// <summary>
		/// Gets or sets the status.
		/// </summary>
		/// <value>
		/// The status.
		/// </value>
		public string Status { get; set;}

		#endregion

	}
}
