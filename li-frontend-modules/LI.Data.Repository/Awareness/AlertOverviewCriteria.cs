using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Alert overview criteria class
    /// </summary>
    public class AlertOverviewCriteria
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertOverviewCriteria"/> class.
        /// </summary>
        public AlertOverviewCriteria()
        {
            ShareTypes = new List<string>();
            Types = new List<string>();
            SendAlertEmail = new List<int>();
            TagIds = new List<string>();
            UserIds = new List<string>();
            SearchText = string.Empty;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the page no.
        /// </summary>
        /// <value>
        /// The page no.
        /// </value>
        public int FromRow { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int ToRow { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets the types.
        /// </summary>
        /// <value>
        /// The types.
        /// </value>
        public ICollection<string> Types { get; private set; }

        /// <summary>
        /// Gets the share types.
        /// </summary>
        /// <value>
        /// The share types.
        /// </value>
        public ICollection<string> ShareTypes { get; private set; }

        /// <summary>
        /// Gets the send alert email.
        /// </summary>
        /// <value>
        /// The send alert email.
        /// </value>
        public ICollection<int> SendAlertEmail { get; private set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets the tag ids.
        /// </summary>
        /// <value>
        /// The tag ids.
        /// </value>
        public ICollection<string> TagIds { get; private set; }

        /// <summary>
        /// Gets the user ids.
        /// </summary>
        /// <value>
        /// The user ids.
        /// </value>
        public ICollection<string> UserIds { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is apply PHP alert.
        /// </summary>
        /// <value>
        /// Return true if this instance is apply PHP alert; otherwise, false.
        /// </value>
        public bool IsApplyPhpAlert { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is apply news letter clause.
        /// </summary>
        /// <value>
        /// Return true if this instance is apply news letter clause; otherwise, false.
        /// </value>
        public bool IsApplyNewsletterClause { get; set; }

        #endregion
    }
}
