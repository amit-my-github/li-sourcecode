using System.Collections.Generic;

namespace LI.Web.ViewModel
{
	/// <summary>
	/// Dossier results view model class.
	/// </summary>
	public class DossierResultsViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierResultsViewModel"/> class.
        /// </summary>
        public DossierResultsViewModel()
        {
            NavigationLabels= new List<KeyValuePair<string, string>>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the dossier search request view model.
        /// </summary>
        /// <value>
        /// The dossier search request view model.
        /// </value>
        public DossierSearchRequestViewModel DossierSearchRequestViewModel { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is share via link.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is share via link; otherwise, <c>false</c>.
        /// </value>
        public bool IsShareViaLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document visited log enabled.
        /// </summary>
        /// <value>
        /// True, if this instance is document visited log enabled; otherwise, false.
        /// </value>
        public bool IsDocumentVisitedLogEnabled { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long? NoteId { get; set; }

        /// <summary>
        /// Gets or sets the navigation labels.
        /// </summary>
        /// <value>
        /// The navigation labels.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> NavigationLabels { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is triggered manually.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is triggered manually; otherwise, <c>false</c>.
        /// </value>
        public bool IsTriggeredManually { get; set; }

        /// <summary>
        /// Gets or sets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        public string NpsUsageType { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether NPS data is stored or not.
		/// </summary>
		/// <value>
		/// True, if NPS data is stored; otherwise false.
		/// </value>
		public bool IsNpsStored { get; set; }

		#endregion
	}
}