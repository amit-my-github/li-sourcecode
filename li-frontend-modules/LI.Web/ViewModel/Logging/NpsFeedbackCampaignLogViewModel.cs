using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel.Logging
{

    /// <summary>
    /// NPS feedback campaign log view model class
    /// </summary>
    public class NpsFeedbackCampaignLogViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the URL triggered.
        /// </summary>
        /// <value>
        /// The URL triggered.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [Required]
        public string UrlTriggered { get; set; }

        /// <summary>
        /// Gets or sets the type of the log.
        /// </summary>
        /// <value>
        /// The type of the log.
        /// </value>
        [Required]
        public string LogType { get; set; }

        /// <summary>
        /// Gets or sets the triggered from.
        /// </summary>
        /// <value>
        /// The triggered from.
        /// </value>
        [Required]
        public string TriggeredFrom { get; set; }

        /// <summary>
        /// Gets or sets the tracking identifier.
        /// </summary>
        /// <value>
        /// The tracking identifier.
        /// </value>
        [Required]
        public string TrackingId { get; set; }

        #endregion
    }
}