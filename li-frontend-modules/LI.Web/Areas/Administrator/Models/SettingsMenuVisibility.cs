namespace LI.Web.Areas.Administrator.Models
{
	/// <summary>
	/// Settings menu visibility class
	/// </summary>
	public class SettingsMenuVisibility
	{

		/// <summary>
		/// Gets or sets a value indicating whether show website text.
		/// </summary>
		/// <value>
		///   <c>true</c> if show website text; otherwise, <c>false</c>.
		/// </value>
		public bool ShowWebsiteText { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show publisher sso].
		/// </summary>
		/// <value>
		///   <c>true</c> if [show publisher sso]; otherwise, <c>false</c>.
		/// </value>
		public bool ShowPublisherSso { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show email placeholder].
		/// </summary>
		/// <value>
		/// <c>true</c> if [show email placeholder]; otherwise, <c>false</c>.
		/// </value>
		public bool ShowEmailPlaceholder { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether show news text.
		/// </summary>
		/// <value>
		///   <c>true</c> if show news text; otherwise, <c>false</c>.
		/// </value>
		public bool ShowNewsText { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show email template].
		/// </summary>
		/// <value>
		///   <c>true</c> if [show email template]; otherwise, <c>false</c>.
		/// </value>
		public bool ShowEmailTemplate { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show upload file].
		/// </summary>
		/// <value>
		///   <c>true</c> if [show upload file]; otherwise, <c>false</c>.
		/// </value>
		public bool ShowUploadFile { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show fallback setting].
		/// </summary>
		/// <value>
		///   <c>true</c> if [show fallback setting]; otherwise, <c>false</c>.
		/// </value>
		public bool ShowFallbackSetting { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether show source sub site mapping.
		/// </summary>
		/// <value>
		/// <c>true</c> if show source sub site mapping; otherwise, <c>false</c>.
		/// </value>
		public bool ShowSourceSubSiteMapping { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show feature text].
		/// </summary>
		/// <value>
		/// true if show feature text otherwise false.
		/// </value>
		public bool ShowFeatureText { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show website tour].
		/// </summary>
		/// <value>
		/// true if show website tour otherwise false.
		/// </value>
		public bool ShowWebsiteTour { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether show help center.
		/// </summary>
		/// <value>
		/// True if show help center; otherwise false.
		/// </value>
		public bool ShowHelpCenter { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether [show batch job setting].
		/// </summary>
		/// <value>
		///   <c>true</c> if [show batch job setting]; otherwise, <c>false</c>.
		/// </value>
		public bool ShowBatchJobSetting { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether show academic bookshop open access book.
		/// </summary>
		/// <value>
		/// true if show academic bookshop open access book otherwise false.
		/// </value>
		public bool ShowAcademicBookshopOpenAccessBook { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether show law conversion.
		/// </summary>
		/// <value>
		/// true if show law conversion otherwise false.
		/// </value>
		public bool ShowLawConversion { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to show query assistant configuration menu or not.
		/// </summary>
		/// <value>
		/// True, if it shows query assistant configuration; otherwise false.
		/// </value>
		public bool ShowQueryAssistantConfiguration { get; set; }
	}
}