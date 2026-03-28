namespace LI.Web.Areas.Administrator.ViewModel
{
	/// <summary>
	/// Query assistant configuration change status view model class
	/// </summary>
	public class QueryAssistantConfigurationChangeStatusViewModel
	{
		#region Properties

		/// <summary>
		/// Gets or sets a value indicating whether this instance is active.
		/// </summary>
		/// <value>
		/// True, if configuration is active; otherwise false.
		/// </value>
		public bool IsActive { get; set; }

		/// <summary>
		/// Gets or sets the message.
		/// </summary>
		/// <value>
		/// The message.
		/// </value>
		public string Message{ get; set; }

		#endregion
	}
}