namespace LI.Model.BusinessModel.Reports.Nps
{
	/// <summary>
	/// NPS responses report data class
	/// </summary>
	public class NpsResponsesReportData
	{
		#region Properties

		/// <summary>
		/// Gets or sets the identifier.
		/// </summary>
		/// <value>
		/// The identifier.
		/// </value>
		public long Id { get; set; }

		/// <summary>
		/// Gets or sets the campaign date.
		/// </summary>
		/// <value>
		/// The campaign date.
		/// </value>
		public string CampaignDate { get; set; }

		/// <summary>
		/// Gets or sets the name of the company.
		/// </summary>
		/// <value>
		/// The name of the company.
		/// </value>
		public string CompanyName { get; set; }

		/// <summary>
		/// Gets or sets the name of the user.
		/// </summary>
		/// <value>
		/// The name of the user.
		/// </value>
		public string UserName { get; set; }

		/// <summary>
		/// Gets or sets the score.
		/// </summary>
		/// <value>
		/// The score.
		/// </value>
		public short Score { get; set; }

		/// <summary>
		/// Gets or sets the comment.
		/// </summary>
		/// <value>
		/// The comment.
		/// </value>
		public string Comment { get; set; }

		/// <summary>
		/// Gets or sets the contact.
		/// </summary>
		/// <value>
		/// The contact.
		/// </value>
		public string Contact { get; set; }

		/// <summary>
		/// Gets or sets the user identifier.
		/// </summary>
		/// <value>
		/// The user identifier.
		/// </value>
		public int UserId { get; set; }

		/// <summary>
		/// Gets or sets the type of the usage.
		/// </summary>
		/// <value>
		/// The type of the usage.
		/// </value>
		public string UsageType { get; set; }

		/// <summary>
		/// Gets the survey drivers.
		/// </summary>
		/// <value>
		/// The survey drivers.
		/// </value>
		public string SurveyDrivers { get; set; }

		/// <summary>
		/// Gets or sets the type of the user.
		/// </summary>
		/// <value>
		/// The type of the user.
		/// </value>
		public string UserType { get; set; }

		/// <summary>
		/// Gets or sets the remarks.
		/// </summary>
		/// <value>
		/// The remarks.
		/// </value>
		public string Remarks { get; set; }

		#endregion
	}
}
