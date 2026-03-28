namespace LI.Web.ViewModel
{
	/// <summary>
	/// Dossiers view model class
	/// </summary>
	public class DossiersViewModel
	{
		#region Properties

		/// <summary>
		/// Gets or sets a value indicating whether automatic launch dossiers tour.
		/// </summary>
		/// <value>
		/// True if automatic launch dossiers tour otherwise false.
		/// </value>
		public bool AutoLaunchDossiersTour { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether automatic launch newsletters tour.
		/// </summary>
		/// <value>
		/// True if automatic launch newsletters tour otherwise false.
		/// </value>
		public bool AutoLaunchNewslettersTour { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is public dossier request.
		/// </summary>
		/// <value>
		/// True if user request for public dossier page.
		/// </value>
		public bool IsPublicDossierRequest { get; set; }

		/// <summary>
		/// Gets or sets the sort by.
		/// </summary>
		/// <value>
		/// The sort by.
		/// </value>
		public string SortBy { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is triggered manually.
		/// </summary>
		/// <value>
		/// True, if this instance is triggered manually; otherwise false.
		/// </value>
		public bool IsTriggeredManually { get; set; }

		/// <summary>
		/// Gets or sets the type of the NPS usage.
		/// </summary>
		/// <value>
		/// The type of the NPS usage.
		/// </value>
		public string NpsUsageType { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether NPS data is stored or not.
		/// </summary>
		/// <value>
		/// True, if NPS data is stored; otherwise false.
		/// </value>
		public bool IsNpsStored { get; set; }

		/// <summary>
		/// Gets or sets the citation identifier.
		/// </summary>
		/// <value>
		/// The citation identifier.
		/// </value>
		public string CitationId { get; set; }

		#endregion
	}
}