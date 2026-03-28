namespace LI.Model.BusinessModel.Settings
{
	/// <summary>
	/// Query assistant status update request class
	/// </summary>
	public class QueryAssistantStatusUpdateRequest
	{
		#region Properties

		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		public int Id { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether this instance is active.
		/// </summary>
		/// <value>
		/// True, if configuration is active; otherwise false.
		/// </value>
		public bool IsActive { get; set; }

		/// <summary>
		/// Gets or sets the user identifier.
		/// </summary>
		/// <value>
		/// The user identifier.
		/// </value>
		public int UserId { get; set; }

		#endregion
	}
}
