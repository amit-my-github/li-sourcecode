using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
	/// <summary>
	/// Citations class
	/// </summary>
	[DataContract]
	public class Citations
	{
		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>
		/// The text.
		/// </value>
		[DataMember]
		public ICollection<string> Text { get; set; }

		/// <summary>
		/// Gets or sets the document identifier.
		/// </summary>
		/// <value>
		/// The document identifier.
		/// </value>
		[DataMember]
		public string DocumentId { get; set; }

		/// <summary>
		/// Gets or sets the citation.
		/// </summary>
		/// <value>
		/// The citation.
		/// </value>
		[DataMember]
		public string Citation { get; set; }
	}
}
