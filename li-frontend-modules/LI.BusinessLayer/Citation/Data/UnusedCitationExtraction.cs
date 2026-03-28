using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Citation.Data
{
	/// <summary>
	/// Unused citation extraction class
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class UnusedCitationExtraction
	{
		#region Properties

		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>
		/// The text.
		/// </value>
		public string Text { get; set; }

		/// <summary>
		/// Gets or sets the document URL.
		/// </summary>
		/// <value>
		/// The document URL.
		/// </value>
		[SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
		public string DocumentUrl { get; set; }

		#endregion
	}
}
