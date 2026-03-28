using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Dossier results request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class DossierResultsRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the note identifier.
        /// </summary>
        /// <value>
        /// The note identifier.
        /// </value>
        public long? NoteId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        [BindAlias("sType")]
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [BindAlias("q")]
        public string SearchText { get; set; }
        
        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the initiate from.
        /// </summary>
        /// <value>
        /// The initiate from.
        /// </value>
        public string InitiateFrom { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The ShareViaLink Title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The ShareViaLink URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The ShareViaLink description.
        /// </value>
        [AllowHtml]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Share title.
        /// </summary>
        /// <value>
        /// The ShareViaLink Share Title.
        /// </value>
        public string ShareTitle { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        [BindAlias("fq")]
        public ICollection<string> Filters { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        [BindAlias("nofq")]
        public ICollection<string> ExcludedFilters { get; set; }

        /// <summary>
        /// Gets or sets the execution mode.
        /// </summary>
        /// <value>
        /// The execution mode.
        /// </value>
        public string ExecutionMode { get; set; }

        /// <summary>
        /// Gets or sets the LastSearchDate.
        /// </summary>
        /// <value>
        /// The LastSearchDate.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the days.
        /// </summary>
        /// <value>
        /// The days.
        /// </value>
        public int? Days { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable NPS manually.
        /// </summary>
        /// <value>
        ///   <c>true</c> if NPS is enable manually; otherwise, <c>false</c>.
        /// </value>
        [BindAlias("nps")]
        public bool EnableNpsManually { get; set; }

        /// <summary>
        /// Gets or sets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        [BindAlias("usagetype")]
        public string NpsUsageType { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether NPS data is stored or not.
		/// </summary>
		/// <value>
		/// True, if NPS data is stored; otherwise false.
		/// </value>
		[BindAlias("storenps")]
		public bool IsNpsStored { get; set; }

		#endregion
	}
}