namespace LI.Web.ViewModel
{
	/// <summary>
	/// Citation extraction view model class
	/// </summary>
	public class CitationExtractionViewModel
	{
		/// <summary>
		/// Gets or sets the front end action message view model.
		/// </summary>
		/// <value>
		/// The front end action message view model.
		/// </value>
		public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

		/// <summary>
		/// Gets or sets the citation identifier.
		/// </summary>
		/// <value>
		/// The citation identifier.
		/// </value>
		public string CitationId { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether request is valid or not.
		/// </summary>
		/// <value>
		/// True, if request is valid; otherwise false.
		/// </value>
		public bool IsRequestValid { get; set; }
	}
}