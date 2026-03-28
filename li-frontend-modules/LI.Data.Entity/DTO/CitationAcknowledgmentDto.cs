namespace LI.Data.Entity.DTO
{
	/// <summary>
	/// Citation acknowledgment dto class
	/// </summary>
	/// <seealso cref="CitationAcknowledgment" />
	public class CitationAcknowledgmentDto : CitationAcknowledgment
	{
		#region Properties

		/// <summary>
		/// Gets or sets the company identifier.
		/// </summary>
		/// <value>
		/// The company identifier.
		/// </value>
		public int CompanyId { get; set; }

		#endregion

	}
}
