using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Alert report preview view model class
    /// </summary>
    public class AlertReportPreviewViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertReportPreviewViewModel"/> class.
        /// </summary>
        public AlertReportPreviewViewModel()
        {
            AdvanceFilters = new List<string>();
            AlertInfo = new Dictionary<string, ICollection<string>>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the alert.
        /// </summary>
        /// <value>
        /// The name of the alert.
        /// </value>
        public string AlertName { get; set; }

        /// <summary>
        /// Gets or sets the owner.
        /// </summary>
        /// <value>
        /// The owner.
        /// </value>
        public string Owner { get; set; }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        /// <value>
        /// The date.
        /// </value>
        public string Date { get; set; }

        /// <summary>
        /// Gets or sets the date modified.
        /// </summary>
        /// <value>
        /// The date modified.
        /// </value>
        public string DateModified { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public string SharingType { get; set; }

        /// <summary>
        /// Gets or sets the sharing type identifier.
        /// </summary>
        /// <value>
        /// The sharing type identifier.
        /// </value>
        public int SharingTypeId { get; set; }

        /// <summary>
        /// Gets or sets the parts.
        /// </summary>
        /// <value>
        /// The parts.
        /// </value>
        public string Parts { get; set; }

        /// <summary>
        /// Gets or sets the site.
        /// </summary>
        /// <value>
        /// The site.
        /// </value>
        public string Site { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the frequency.
        /// </summary>
        /// <value>
        /// The frequency.
        /// </value>
        public string Frequency { get; set; }

        /// <summary>
        /// Gets or sets the last email.
        /// </summary>
        /// <value>
        /// The last email.
        /// </value>
        public string LastEmail { get; set; }

        /// <summary>
        /// Gets or sets the total.
        /// </summary>
        /// <value>
        /// The total.
        /// </value>
        public string Total { get; set; }

        /// <summary>
        /// Gets or sets the shared with.
        /// </summary>
        /// <value>
        /// The shared with.
        /// </value>
        public ICollection<string> SharedWith { get; set; }

        /// <summary>
        /// Gets or sets the main notes.
        /// </summary>
        /// <value>
        /// The main notes.
        /// </value>
        public string MainNotes { get; set; }

        /// <summary>
        /// Gets or sets the search filters.
        /// </summary>
        /// <value>
        /// The search filters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists")]
        public List<string> SearchFilters { get; set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<string>> AlertInfo { get; private set; }

        /// <summary>
        /// Gets a value indicating whether to show alert identifier or not.
        /// </summary>
        /// <value>
        ///  Returns true if show alert identifier is true otherwise returns false.
        /// </value>
        public bool ShowAlertId { get; set; }

        /// <summary>
        /// Gets or sets the alert tags.
        /// </summary>
        /// <value>
        /// The Alert Tags.
        /// </value>
        public string Tags { get; set; }

        /// <summary>
        /// Indicates whether noalerttoowner flag is set or not, for alert .
        /// </summary>
        /// <value>
        /// The noalerttoowner flag.
        /// </value>
        public bool NoAlertToOwner { get; set; }

        /// <summary>
        /// Gets or sets the total number of mails sent.
        /// </summary>
        /// <value>
        /// The total number of mails sent.
        /// </value>
        public int TotalMailSent { get; set; }

        /// <summary>
        /// Indicates whether logged in user is LIAdmin.
        /// </summary>
        /// <value>
        /// The LIAdmin Indicator.
        /// </value>
        public bool IsLIAdmin { get; set; }

        /// <summary>
        /// Gets or sets the sent alerts.
        /// </summary>
        /// <value>
        /// The sent alerts.
        /// </value>
        public ICollection<SentAlert> SentAlertsInfo { get; set; }

        /// <summary>
        /// Gets or sets the days.
        /// </summary>
        /// <value>
        /// The days.
        /// </value>
        public ICollection<string> Days { get; set; }

        /// <summary>
        /// Gets or sets the advance filters.
        /// </summary>
        /// <value>
        /// The advance filters.
        /// </value>
        public ICollection<string> AdvanceFilters { get; private set; }

        #endregion
    }
}