namespace LI.Model.BusinessModel.Dossier
{

	/// <summary>
	/// Citation extraction request class
	/// </summary>
	public class CitationExtractionRequest
	{
		#region Properties

		/// <summary>
		/// Gets or sets the name of the dossier.
		/// </summary>
		/// <value>
		/// The name of the dossier.
		/// </value>
		public string DossierName { get; set; }

		/// <summary>
		/// Gets or sets the unique identifier.
		/// </summary>
		/// <value>
		/// The unique identifier.
		/// </value>
		public string Guid { get; set; }

		/// <summary>
		/// Gets or sets the user identifier.
		/// </summary>
		/// <value>
		/// The user identifier.
		/// </value>
		public int UserId { get; set; }

		/// <summary>
		/// Gets or sets the company identifier.
		/// </summary>
		/// <value>
		/// The company identifier.
		/// </value>
		public int CompanyId { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether user wants to create dossier or not.
		/// </summary>
		/// <value>
		/// True, if user wants to create dossier; otherwise false.
		/// </value>
		public bool WantToCreateDossier { get; set; }

		#endregion
	}
}
