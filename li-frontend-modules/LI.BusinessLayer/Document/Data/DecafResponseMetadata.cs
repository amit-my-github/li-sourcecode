using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document.Data
{
	/// <summary>
	/// Decaf response meta data class
	/// </summary>
	[Serializable]
	public class DecafResponseMetadata
	{
		#region Constructor

		/// <summary>
		/// Initializes a new instance of the <see cref="DecafResponseMetadata"/> class.
		/// </summary>
		public DecafResponseMetadata()
		{
			Claims = new List<DecafData>();
			LegalGrounds = new List<DecafData>();
			Particularities = new List<DecafData>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		public string Id { get; set; }

		/// <summary>
		/// Gets or sets the claims.
		/// </summary>
		/// <value>
		/// The claims.
		/// </value>
		public ICollection<DecafData> Claims { get; private set; }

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
