using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Document.Data
{
	/// <summary>
	/// Decisions, claims, arguments and facts related response
	/// </summary>
	[Serializable]
	public class DecafResponse
	{
		#region Constructor

		/// <summary>
		/// Initializes a new instance of the <see cref="DecafResponse"/> class.
		/// </summary>
		public DecafResponse()
		{
			DecafData = new List<DecafResponseMetadata>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the decaf data.
		/// </summary>
		/// <value>
		/// The decaf data.
		/// </value>
		[JsonProperty("value")]
		public ICollection<DecafResponseMetadata> DecafData { get; private set; }

		#endregion
	}
}
