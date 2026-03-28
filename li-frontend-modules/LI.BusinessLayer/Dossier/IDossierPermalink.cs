namespace LI.BusinessLayer.Dossier
{
	/// <summary>
	/// Interface for the dossier permalink.
	/// </summary>
	public interface IDossierPermalink : IBusinessBase
	{
		#region Methods

		/// <summary>
		/// Gets the dossier permalink.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <returns>
		/// Returns dossier permalink 
		/// </returns>
		string GetDossierPermalink(long dossierId);

		/// <summary>
		/// Gets the dossier note permalink.
		/// </summary>
		/// <param name="uuid">The UUID.</param>
		/// <returns>
		/// Returns dossier note permalink
		/// </returns>
		string GetDossierNotePermalink(string uuid);

		/// <summary>
		/// Gets the subdossier permalink.
		/// </summary>
		/// <param name="dossierId">The dossier identifier.</param>
		/// <param name="subDossierId">The sub dossier identifier.</param>
		/// <returns>
		/// Returns subdossier permalink
		/// </returns>
		string GetSubDossierPermalink(long dossierId, long subDossierId);

		/// <summary>
		/// Gets the document permalink.
		/// </summary>
		/// <param name="documentUrl">The document URL.</param>
		/// <returns>
		/// Returns document permalink
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
		string GetDocumentPermalink(string documentUrl);

		/// <summary>
		/// Gets the citation permalink.
		/// </summary>
		/// <param name="citationId">The citation identifier.</param>
		/// <returns>
		/// Returns citation permalink.
		/// </returns>
		string GetCitationPermalink(string citationId);

		#endregion
	}
}