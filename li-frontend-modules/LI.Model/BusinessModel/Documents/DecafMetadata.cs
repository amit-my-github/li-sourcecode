using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
	/// <summary>
	/// Decaf metadata class
	/// </summary>
	public class DecafMetadata
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="DecafMetadata"/> class.
		/// </summary>
		public DecafMetadata()
		{
			Claims = new List<DecafData>();
			LegalGrounds = new List<DecafData>();
			Particularities = new List<DecafData>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets the claims.
		/// </summary>
		/// <value>
		/// The claims.
		/// </value>
		public ICollection<DecafData> Claims { get; private set; }

		/// <summary>
		/// Gets or sets the in view request URL.
		/// </summary>
		/// <value>
		/// The in view request URL.
		/// </value>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
		public string InViewRequestUrl { get; set; }

		/// <summary>
		/// Gets or sets the document identifier.
		/// </summary>
		/// <value>
		/// The document identifier.
		/// </value>
		public string DocumentId { get; set; }

		/// <summary>
		/// Gets the legal grounds.
		/// </summary>
		/// <value>
		/// The legal grounds.
		/// </value>
		public ICollection<DecafData> LegalGrounds { get; private set; }

		/// <summary>
		/// Gets the particularities.
		/// </summary>
		/// <value>
		/// The particularities.
		/// </value>
		public ICollection<DecafData> Particularities { get; private set; }

		#endregion
	}
}
