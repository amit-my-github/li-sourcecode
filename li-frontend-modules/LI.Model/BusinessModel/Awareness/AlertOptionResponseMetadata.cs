namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert option response metadata class
    /// </summary>
    public class AlertOptionResponseMetadata
    {
        #region Properties           
             
        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is subscribed for email.
        /// </summary>
        /// <value>
        ///true, if is subscribed for email; otherwise, false.
        /// </value>
        public bool? IsSubscribedForEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is shared alert.
        /// </summary>
        /// <value>
        /// True, if is shared alert; otherwise, false.
        /// </value>
        public bool IsSharedAlert { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is send alert email.
        /// </summary>
        /// <value>
        /// True, if is send alert email; otherwise, false.
        /// </value>
        public bool IsSendAlertEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show change owner.
        /// </summary>
        /// <value>
        /// True, if show change owner; otherwise, false.
        /// </value>
        public bool ShowChangeOwner { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show delete alert link.
        /// </summary>
        /// <value>
        /// True, if show delete alert link; otherwise, false.
        /// </value>
        public bool ShowDeleteAlertLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show edit tag.
        /// </summary>
        /// <value>
        /// True, if show edit tag; otherwise, false.
        /// </value>
        public bool ShowEditTag { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show change search link.
        /// </summary>
        /// <value>
        /// True, if show change search link; otherwise, false.
        /// </value>
        public bool ShowChangeSearchLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is editable note.
        /// </summary>
        /// <value>
        /// True, if this instance is editable note; otherwise, false.
        /// </value>
        public bool IsEditableNote { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show sharing link.
        /// </summary>
        /// <value>
        /// True, if show sharing link; otherwise, false.
        /// </value>
        public bool ShowSharingLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is edit profile search visible.
        /// </summary>
        /// <value>
        /// True, if this instance is edit profile search visible; otherwise, false.
        /// </value>
        public bool IsEditProfileSearchVisible { get;set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is alert shared with other user.
        /// </summary>
        /// <value>
        /// True, if alert shared with other user; otherwise, false.
        /// </value>
        public bool IsAlertSharedWithOtherUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether alert is there on homepage or not.
        /// </summary>
        /// <value>
        /// <c>true</c> if alert is there on homepage; otherwise <c>false</c>.
        /// </value>
        public bool IsAlertOnHomepage { get; set; }

        #endregion
    }
}
