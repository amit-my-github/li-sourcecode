using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LI.Services.DataContracts
{
	/// <summary>
	/// Citation acknowledgment request
	/// </summary>
	[DataContract]
	public class CitationAcknowledgmentRequest
	{
		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="CitationAcknowledgmentRequest"/> class.
		/// </summary>
		public CitationAcknowledgmentRequest()
		{
			Citations = new List<Citations>();
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the unique identifier.
		/// </summary>
		/// <value>
		/// The unique identifier.
		/// </value>
		[DataMember]
		public string UniqueId { get; set; }

		/// <summary>
		/// Gets the citations.
		/// </summary>
		/// <value>
		/// The citations.
		/// </value>
		[DataMember]
		public ICollection<Citations> Citations { get; private set; }

		#endregion
	}
}