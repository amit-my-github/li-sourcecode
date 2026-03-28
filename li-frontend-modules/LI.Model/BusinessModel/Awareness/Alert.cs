using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1724:TypeNamesShouldNotMatchNamespaces")]
    public class Alert
    {

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is external pre selection profile used.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is external pre selection profile used; otherwise, <c>false</c>.
        /// </value>
        public bool IsExternalPreSelectionProfileUsed { get; set; }

        /// <summary>
        /// Gets or sets the date created.
        /// </summary>
        /// <value>
        /// The date created.
        /// </value>
        public System.DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the filter queries item.
        /// </summary>
        /// <value>
        /// The filter queries item.
        /// </value>
        public ICollection<string> FilterQueriesItem { get; set; }

        /// <summary>
        /// Gets or sets the past preselection profile data.
        /// </summary>
        /// <value>
        /// The past preselection profile data.
        /// </value>
        public string PastPreSelectionProfileData { get; set; }

        /// <summary>
        /// Gets or sets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        public AlertSearchInformation SearchInfo { get; set; }

        /// <summary>
        /// Gets or sets the copy to.
        /// </summary>
        /// <value>
        /// The copy to.
        /// </value>
        public string CopyTo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [no alert to owner].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [no alert to owner]; otherwise, <c>false</c>.
        /// </value>
        public bool NoAlertToOwner { get; set; }

        /// <summary>
        /// Gets or sets the date modified.
        /// </summary>
        /// <value>
        /// The date modified.
        /// </value>
        public System.DateTime? DateModified { get; set; }

        /// <summary>
        /// Gets or sets the criteria modified on.
        /// </summary>
        /// <value>
        /// The criteria modified on.
        /// </value>
        public System.DateTime? CriteriaModifiedOn { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public System.DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the frequency.
        /// </summary>
        /// <value>
        /// The frequency.
        /// </value>
        public string Frequency { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Alert"/> is active.
        /// </summary>
        /// <value>
        ///   <c>true</c> if active; otherwise, <c>false</c>.
        /// </value>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [mark deleted].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [mark deleted]; otherwise, <c>false</c>.
        /// </value>
        public bool MarkDeleted { get; set; }

        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site identifier.
        /// </value>
        public int SiteId { get; set; }

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }

        /// <summary>
        /// Gets or sets the day.
        /// </summary>
        /// <value>
        /// The day.
        /// </value>
        public int Day { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is separate cc.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is separate cc; otherwise, <c>false</c>.
        /// </value>
        public bool IsSeparateCc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether connected with newsletter or not.
        /// </summary>
        /// <value>
        /// <c>true</c> if connected with newletter then true else false
        /// </value>
        public bool ConnectedWithNewsletter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether send alert email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if send alert email; otherwise, <c>false</c>.
        /// </value>
        public bool SendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets the excluded filter queries.
        /// </summary>
        /// <value>
        /// The excluded filter queries.
        /// </value>
        public ICollection<string> ExcludedFilterQueries { get; set; }

    }

}